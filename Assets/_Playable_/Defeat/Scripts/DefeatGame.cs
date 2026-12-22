using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DefeatPlayable
{
    /// <summary>
    /// Flow (fixed 20 s):
    /// 1. Hand points at the sword button -> tap it (or the screen) -> the sword appears.
    /// 2. Drag the sword to poke the plank / monsters into the acid. Only 5 can fall: the middle one is anchored.
    /// 3. At 10 s the bomb button + "TAP To DROP BOMB" hint appear.
    ///    - Bomb tapped: one explosion kills everybody -> YOU WIN.
    ///    - Time runs out without the bomb -> YOU LOSE.
    /// 4. End card: only LifeCycle.GameEnded(); the store opens on the next tap.
    /// </summary>
    public class DefeatGame : MonoBehaviour
    {
        public enum Phase
        {
            Tutorial,
            Play,
            Bombing,
            End
        }

        public static DefeatGame Instance;

        [Header("Luna")] [LunaPlaygroundField("Game Time (seconds)")] [SerializeField]
        private float _gameTime = 20f;

        [LunaPlaygroundField("Bomb Hint Time (seconds)")] [SerializeField]
        private float _bombHintTime = 10f;

        [Tooltip("Seconds after the 5th monster is knocked off before the bomb appears (if before the hint time).")]
        [SerializeField] private float _bombAfterSwordDelay = 0.6f;

        [Tooltip("How far (screen pixels) the finger must drag before the drag tutorial hides.")]
        [SerializeField] private float _dragHintHidePixels = 25f;

        [Tooltip("Seconds without dragging before the drag tutorial shows again.")]
        [SerializeField] private float _dragHintIdleTime = 2f;

        [Header("Gameplay")] [SerializeField] private Camera _camera;
        [SerializeField] private Monster[] _monsters;
        [SerializeField] private PlankBalance _plank;
        [SerializeField] private Weapon _weapon;
        [SerializeField] private Bomb _bomb;
        [SerializeField] private float _bombForce = 7f;
        [SerializeField] private float _bombRadius = 3f;
        [SerializeField] private float _winDelay = 1.8f;

        [Header("UI")] [SerializeField] private GameObject _header;
        [SerializeField] private GameObject _buttons;
        [SerializeField] private Button _swordButton;
        [SerializeField] private GameObject _swordSelected;
        [SerializeField] private GameObject _swordHand;
        [SerializeField] private Button _bombButton;
        [SerializeField] private GameObject _bombHand;
        [SerializeField] private GameObject _bombHint;
        [SerializeField] private GameObject _dragHint;
        [SerializeField] private RectTransform _dragHand;
        [SerializeField] private Vector2 _dragHandMove = new Vector2(400f, 0f);

        [Header("End")] [SerializeField] private GameObject _winScene;
        [SerializeField] private GameObject _failScene;
        [SerializeField] private Button _winStore;
        [SerializeField] private Button _failStore;
        [SerializeField] private Button _footer;

        [Header("FX")] [SerializeField] private ParticleSystem _acidSplashPrefab;
        [SerializeField] private ParticleSystem _hitPrefab;

        [Header("Audio")] [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _sfx;
        [SerializeField] private AudioClip _clickClip;
        [SerializeField] private AudioClip _acidClip;
        [SerializeField] private AudioClip _bombStartClip;
        [SerializeField] private AudioClip _bombBoomClip;
        [SerializeField] private AudioClip _slashClip;
        [Tooltip("Minimum seconds between two slash sounds (one swipe touches many limbs).")]
        [SerializeField] private float _slashSfxInterval = 0.15f;

        private Phase _phase = Phase.Tutorial;
        private float _startTime;
        private float _explodedTime = -1f;
        private float _allDownTime = -1f;
        private Vector3 _pressScreen;
        private float _lastDragEnd = -100f;
        private float _lastSlashSfx = -100f;
        private float _endShownTime;
        private bool _bombShown;
        private bool _dragging;
        private bool _storeReady;
        private GameObject _endScene;
        private float _lastHitSfx;

        public Phase CurrentPhase => _phase;
        public float PlankCenterX => _plank != null ? _plank.Body.position.x : 0f;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (_swordButton != null) _swordButton.onClick.AddListener(OnSwordButton);
            if (_bombButton != null) _bombButton.onClick.AddListener(OnBombButton);
            if (_winStore != null) _winStore.onClick.AddListener(GoToStore);
            if (_failStore != null) _failStore.onClick.AddListener(GoToStore);
            if (_footer != null) _footer.onClick.AddListener(GoToStore);

            SetActive(_buttons, true);
            SetActive(_header, true);
            SetActive(_swordHand, true);
            SetActive(_swordSelected, false);
            SetActive(_bombButton != null ? _bombButton.gameObject : null, false);
            SetActive(_bombHand, false);
            SetActive(_bombHint, false);
            SetActive(_dragHint, false);
            SetActive(_winScene, false);
            SetActive(_failScene, false);
            if (_weapon != null) _weapon.Hide();
            if (_bomb != null) _bomb.gameObject.SetActive(false);

            Pulse(_swordHand != null ? _swordHand.transform : null);
            Pulse(_bombHand != null ? _bombHand.transform : null);
            Pulse(_bombHint != null ? _bombHint.transform : null, 1.06f);
            // TutorialSweep (world-space sweep across the monsters) drives the hand when present
            if (_dragHand != null && _dragHand.GetComponent<TutorialSweep>() == null)
            {
                try
                {
                    Vector2 start = _dragHand.anchoredPosition;
                    _dragHand.DOAnchorPos(start + _dragHandMove, 0.9f).SetEase(Ease.InOutSine)
                        .SetLoops(-1, LoopType.Yoyo).SetLink(_dragHand.gameObject);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning("[DefeatGame] drag hand tween: " + e.Message);
                }
            }

            IgnoreMonsterCollisions();
            if (_weapon != null)
            {
                var obstacles = new System.Collections.Generic.List<Collider2D>();
                for (int i = 0; i < _monsters.Length; i++)
                {
                    if (_monsters[i] != null) obstacles.AddRange(_monsters[i].GetComponentsInChildren<Collider2D>(true));
                }

                _weapon.SetObstacles(obstacles.ToArray());
            }
            if (_music != null && _music.clip != null) _music.Play();
            _startTime = Time.time;
        }

        /// <summary>
        /// The monsters stand packed shoulder to shoulder (like the reference); if they collide with each other
        /// they push apart and fan outwards. Let them overlap so each one stays upright.
        /// </summary>
        private void IgnoreMonsterCollisions()
        {
            var cols = new Collider2D[_monsters.Length][];
            for (int i = 0; i < _monsters.Length; i++)
            {
                cols[i] = _monsters[i] != null ? _monsters[i].GetComponentsInChildren<Collider2D>(true) : new Collider2D[0];
            }

            for (int a = 0; a < cols.Length; a++)
            {
                for (int b = a + 1; b < cols.Length; b++)
                {
                    for (int i = 0; i < cols[a].Length; i++)
                    {
                        for (int j = 0; j < cols[b].Length; j++) Physics2D.IgnoreCollision(cols[a][i], cols[b][j], true);
                    }
                }
            }
        }

        // ------------------------------------------------------------ loop

        private void Update()
        {
            if (_phase == Phase.End)
            {
                if (!_storeReady && Time.time - _endShownTime >= 0.35f)
                {
                    _storeReady = true;
                    if (_winStore != null) _winStore.interactable = true;
                    if (_failStore != null) _failStore.interactable = true;
                }

                return;
            }

            float elapsed = Time.time - _startTime;

            if (!_bombShown && _phase != Phase.Bombing)
            {
                // bomb appears at the hint time, or right after the sword has done all it can (5 down)
                if (elapsed >= _bombHintTime) ShowBombHint();
                else if (_phase == Phase.Play && AllKnockableDown())
                {
                    if (_allDownTime < 0f) _allDownTime = Time.time;
                    else if (Time.time - _allDownTime >= _bombAfterSwordDelay) ShowBombHint();
                }
            }

            if (_phase == Phase.Bombing)
            {
                if (_explodedTime > 0f && Time.time - _explodedTime >= _winDelay) ShowEnd(true);
                return;
            }

            if (elapsed >= _gameTime)
            {
                ShowEnd(false);
                return;
            }

            HandleInput();
            CheckPlankTilt();

            // idle with the sword selected: bring the drag tutorial back (until the bomb takes over)
            if (_phase == Phase.Play && !_dragging && !_bombShown && Time.time - _lastDragEnd >= _dragHintIdleTime)
            {
                SetActive(_dragHint, true);
            }
        }

        private void HandleInput()
        {
            if (Input.GetMouseButtonDown(0) && !IsOverUI())
            {
                EnsureMusic();
                if (_phase == Phase.Tutorial) SelectSword();
                _dragging = true;
                _pressScreen = Input.mousePosition;
                // like the reference: the sword appears right under the finger (no flight across the monsters)
                if (_weapon != null && _phase == Phase.Play) ShowWeaponAt(FingerWorld());
            }

            if (_dragging && Input.GetMouseButton(0) && _weapon != null && _phase == Phase.Play)
            {
                _weapon.SetTarget(FingerWorld());
                // the drag tutorial stays until the player really drags the sword (a plain tap keeps it visible)
                if ((Input.mousePosition - _pressScreen).sqrMagnitude > _dragHintHidePixels * _dragHintHidePixels)
                {
                    SetActive(_dragHint, false);
                }
            }

            if (Input.GetMouseButtonUp(0) && _dragging)
            {
                _dragging = false;
                _lastDragEnd = Time.time;
                if (_weapon != null) _weapon.Hide();
            }
        }

        private Vector2 FingerWorld()
        {
            Vector3 w = _camera.ScreenToWorldPoint(Input.mousePosition);
            return new Vector2(w.x, w.y);
        }

        private void ShowWeaponAt(Vector2 position)
        {
            _weapon.Show(position);
        }

        /// <summary>The sword collider just got enabled: re-apply the anchored monster's IgnoreCollision.</summary>
        public void OnWeaponSolid()
        {
            for (int i = 0; i < _monsters.Length; i++)
            {
                if (_monsters[i] != null) _monsters[i].IgnoreWeapon();
            }
        }

        /// <summary>Every monster the sword can take down (all but the anchored one) has been knocked off.</summary>
        private bool AllKnockableDown()
        {
            for (int i = 0; i < _monsters.Length; i++)
            {
                Monster m = _monsters[i];
                if (m != null && !m.IsAnchored && m.IsStanding) return false;
            }

            return true;
        }

        private void CheckPlankTilt()
        {
            if (_plank == null || _phase != Phase.Play) return;
            float angle = _plank.Angle;
            if (Mathf.Abs(angle) < _plank.SlideAngle) return;
            // positive angle = counter-clockwise = left end goes down
            float down = angle > 0f ? -1f : 1f;
            for (int i = 0; i < _monsters.Length; i++)
            {
                Monster m = _monsters[i];
                if (m == null || !m.IsStanding || m.IsAnchored) continue;
                if (Mathf.Sign(m.Center.x - PlankCenterX) == down) m.SlideOff(down);
            }
        }

        // ------------------------------------------------------------ buttons

        private void OnSwordButton()
        {
            PlayClick();
            if (_phase == Phase.Tutorial) SelectSword();
        }

        private void SelectSword()
        {
            if (_phase != Phase.Tutorial) return;
            _phase = Phase.Play;
            SetActive(_header, false);
            SetActive(_swordHand, false);
            SetActive(_swordSelected, true);
            if (!_dragging && !_bombShown) SetActive(_dragHint, true);
            // the sword itself only shows while the finger is down (HandleInput)
        }

        private void ShowBombHint()
        {
            _bombShown = true;
            SetActive(_bombButton != null ? _bombButton.gameObject : null, true);
            SetActive(_bombHand, true);
            SetActive(_bombHint, true);
            SetActive(_header, false); // only one hint text on screen at a time
            SetActive(_dragHint, false);
            SetActive(_swordHand, false);
            if (_bombButton != null)
            {
                try
                {
                    Transform t = _bombButton.transform;
                    Vector3 s = t.localScale;
                    t.localScale = s * 0.2f;
                    t.DOScale(s, 0.35f).SetEase(Ease.OutBack).SetLink(t.gameObject);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning("[DefeatGame] bomb pop: " + e.Message);
                }
            }
        }

        private void OnBombButton()
        {
            if (_phase == Phase.End || _phase == Phase.Bombing) return;
            PlayClick();
            EnsureMusic();
            _phase = Phase.Bombing;
            _dragging = false;
            SetActive(_bombHand, false);
            SetActive(_bombHint, false);
            SetActive(_dragHint, false);
            SetActive(_header, false);
            SetActive(_swordHand, false);
            if (_weapon != null) _weapon.Hide();
            if (_sfx != null && _bombStartClip != null) _sfx.PlayOneShot(_bombStartClip);
            if (_bomb != null && _plank != null) _bomb.Drop(_plank.Body.position + Vector2.up * 0.45f);
            else OnBombExploded(_plank != null ? _plank.Body.position : Vector2.zero);
        }

        // ------------------------------------------------------------ events

        public void OnMonsterHit(Monster monster, Vector2 point, bool knocked)
        {
            if (knocked) SpawnFx(_hitPrefab, point);
            // the sword cutting through a monster (knocked off, or the anchored one swaying)
            if (_sfx != null && _slashClip != null && Time.time - _lastSlashSfx >= _slashSfxInterval)
            {
                _lastSlashSfx = Time.time;
                _sfx.PlayOneShot(_slashClip);
            }
        }

        public void OnMonsterDissolved(Monster monster, Vector2 point)
        {
            SpawnFx(_acidSplashPrefab, point);
            if (_sfx != null && _acidClip != null && Time.time - _lastHitSfx > 0.1f)
            {
                _lastHitSfx = Time.time;
                _sfx.PlayOneShot(_acidClip);
            }
        }

        public void OnBombExploded(Vector2 center)
        {
            _explodedTime = Time.time;
            if (_sfx != null && _bombBoomClip != null) _sfx.PlayOneShot(_bombBoomClip);
            if (_plank != null) _plank.Free = true;
            for (int i = 0; i < _monsters.Length; i++)
            {
                if (_monsters[i] != null) _monsters[i].Explode(center, _bombForce, _bombRadius);
            }

            try
            {
                if (_camera != null) _camera.transform.DOShakePosition(0.4f, 0.25f, 20).SetLink(_camera.gameObject);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[DefeatGame] shake: " + e.Message);
            }
        }

        // ------------------------------------------------------------ end

        private void ShowEnd(bool win)
        {
            if (_phase == Phase.End) return;
            _phase = Phase.End;
            _endShownTime = Time.time;
            _dragging = false;
            if (_weapon != null) _weapon.Hide();

            SetActive(_header, false);
            SetActive(_dragHint, false);
            SetActive(_bombHint, false);
            SetActive(_bombHand, false);
            SetActive(_swordHand, false);
            SetActive(_buttons, false);

            _endScene = win ? _winScene : _failScene;
            if (_winStore != null) _winStore.interactable = false;
            if (_failStore != null) _failStore.interactable = false;
            SetActive(_endScene, true);

            // end card: only report the end; the store opens on the next tap
            Luna.Unity.LifeCycle.GameEnded();

            try
            {
                Transform cta = _endScene != null ? _endScene.transform.Find("CTA") : null;
                Pulse(cta, 1.1f);
                Transform title = _endScene != null ? _endScene.transform.Find("Text") : null;
                if (title != null)
                {
                    Vector3 s = title.localScale;
                    title.localScale = s * 0.3f;
                    title.DOScale(s, 0.4f).SetEase(Ease.OutBack).SetLink(title.gameObject);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[DefeatGame] end card cosmetics: " + e.Message);
            }
        }

        private void GoToStore()
        {
            if (_phase == Phase.End && !_storeReady) return;
            Luna.Unity.Playable.InstallFullGame();
        }

        // ------------------------------------------------------------ helpers

        private void PlayClick()
        {
            if (_sfx != null && _clickClip != null) _sfx.PlayOneShot(_clickClip);
        }

        private void EnsureMusic()
        {
            // browsers / ad networks block audio until the first interaction
            if (_music != null && _music.clip != null && !_music.isPlaying) _music.Play();
        }

        private void SpawnFx(ParticleSystem prefab, Vector2 position)
        {
            if (prefab == null) return;
            ParticleSystem fx = Instantiate(prefab, new Vector3(position.x, position.y, -1f), Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 2.5f);
        }

        private static void Pulse(Transform t, float scale = 1.12f)
        {
            if (t == null) return;
            try
            {
                Vector3 s = t.localScale;
                t.DOScale(s * scale, 0.45f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(t.gameObject);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[DefeatGame] pulse: " + e.Message);
            }
        }

        private static void SetActive(GameObject go, bool on)
        {
            if (go != null && go.activeSelf != on) go.SetActive(on);
        }

        /// <summary>
        /// Is the press on a UI button? IsPointerOverGameObject() alone misses touches (they need the fingerId),
        /// so on phones / Luna a tap on the sword button was also treated as a world tap.
        /// </summary>
        private bool IsOverUI()
        {
            EventSystem es = EventSystem.current;
            if (es != null)
            {
                if (es.IsPointerOverGameObject()) return true;
                for (int i = 0; i < Input.touchCount; i++)
                {
                    if (es.IsPointerOverGameObject(Input.GetTouch(i).fingerId)) return true;
                }
            }

            return IsOverButton(_swordButton) || IsOverButton(_bombButton);
        }

        private static bool IsOverButton(Button button)
        {
            if (button == null || !button.gameObject.activeInHierarchy) return false;
            var rt = (RectTransform)button.transform;
            return RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition, null);
        }
    }
}
