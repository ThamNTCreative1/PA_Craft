using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace PotionPlayable
{
    /// <summary>
    /// Flow: "TRY THE POTION" tutorial -> drag potion onto the pink monster (power up)
    /// -> "DESTROY THE ROOM": drag the monster around, kill every marked character
    /// -> end card "CREATE YOUR OWN CHAOS" (GameEnded only) -> next tap anywhere opens the store.
    /// </summary>
    public class PotionGame : MonoBehaviour
    {
        public enum Phase
        {
            Tutorial,
            Destroy,
            End
        }

        public static PotionGame Instance;

        [Header("Luna")] [LunaPlaygroundField("End Time (seconds)")] [SerializeField]
        private float _endTime = 40f;

        [LunaPlaygroundAsset("Background Music")] [SerializeField]
        private AudioClip _bgm;

        [Header("Gameplay")] [SerializeField] private RagdollCharacter _player;
        [SerializeField] private RagdollCharacter[] _enemies;
        [SerializeField] private PotionItem _potion;
        [SerializeField] private CameraFollow2D _cameraFollow;
        [SerializeField] private float _endCardDelay = 1.2f;

        [Header("UI")] [SerializeField] private GameObject _tut;
        [SerializeField] private RectTransform _tutHand;
        [SerializeField] private Vector2 _tutHandMove = new Vector2(250f, 200f);
        [SerializeField] private GameObject _tut2;
        [SerializeField] private TutorialDragHand _dragHand;
        [SerializeField] private GameObject _endUI;
        [SerializeField] private Graphic _endTitle;
        [SerializeField] private RectTransform _cta;
        [SerializeField] private Button _endCard;
        [SerializeField] private Button _footer;

        [Header("FX")] [SerializeField] private ParticleSystem _bloodPrefab;
        [SerializeField] private ParticleSystem _powerFxPrefab;

        [Header("Audio")] [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _sfx;
        [SerializeField] private AudioClip _deathClip;
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private AudioClip _potionClip;
        [SerializeField] private AudioClip _powerClip;
        [SerializeField] private float _powerClipDelay = 0.15f;

        private Phase _phase = Phase.Tutorial;
        private int _killed;
        private float _lastHitSfxTime;

        private float _startTime;
        private float _allDeadTime = -1f;
        private float _endShownTime;
        private bool _endCardReady;
        private CanvasGroup _endGroup;

        private RagdollCharacter _currentTarget;

        public Phase CurrentPhase => _phase;

        /// <summary>The enemy to go for now: the closest alive one to the player, kept until it dies.</summary>
        public RagdollCharacter CurrentTarget
        {
            get
            {
                if (_currentTarget != null && !_currentTarget.IsDead) return _currentTarget;
                _currentTarget = null;
                if (_player == null || _player.Head == null) return null;

                float best = float.MaxValue;
                Vector2 from = _player.Head.position;
                for (int i = 0; i < _enemies.Length; i++)
                {
                    RagdollCharacter e = _enemies[i];
                    if (e == null || e.IsDead || e.Head == null) continue;
                    float d = ((Vector2)e.Head.position - from).sqrMagnitude;
                    if (d < best)
                    {
                        best = d;
                        _currentTarget = e;
                    }
                }

                return _currentTarget;
            }
        }
        public RagdollCharacter Player => _player;
        public PotionItem Potion => _potion;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (_endCard != null)
            {
                _endCard.onClick.AddListener(GoToStore);
                _endCard.gameObject.SetActive(false);
            }

            if (_footer != null) _footer.onClick.AddListener(GoToStore);
            if (_endUI != null) _endUI.SetActive(false);
            if (_tut2 != null) _tut2.SetActive(false);
            if (_tut != null) _tut.SetActive(true);

            if (_tutHand != null)
            {
                Vector2 start = _tutHand.anchoredPosition;
                _tutHand.DOAnchorPos(start + _tutHandMove, 1.2f)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Restart)
                    .SetLink(_tutHand.gameObject);
            }

            if (_music != null)
            {
                if (_bgm != null) _music.clip = _bgm;
                if (_music.clip != null) _music.Play();
            }

            _startTime = Time.time;
        }

        /// <summary>
        /// The end flow is driven here (no tweens / delayed calls) so it works the same in the Luna build:
        /// timeout, "all enemies dead" check, end card fade-in and enabling the full-screen store button.
        /// </summary>
        private void Update()
        {
            if (_phase != Phase.End)
            {
                if (Time.time - _startTime >= _endTime) ShowEndCard();
                else if (_phase == Phase.Destroy && AllEnemiesDead())
                {
                    if (_allDeadTime < 0f) _allDeadTime = Time.time;
                    else if (Time.time - _allDeadTime >= _endCardDelay) ShowEndCard();
                }

                return;
            }

            float t = Time.time - _endShownTime;
            if (_endGroup != null && _endGroup.alpha < 1f) _endGroup.alpha = Mathf.Clamp01(t / 0.3f);
            if (!_endCardReady && t >= 0.3f)
            {
                _endCardReady = true;
                if (_endCard != null) _endCard.gameObject.SetActive(true);
            }
        }

        private bool AllEnemiesDead()
        {
            for (int i = 0; i < _enemies.Length; i++)
            {
                if (_enemies[i] != null && !_enemies[i].IsDead) return false;
            }

            return true;
        }

        // ------------------------------------------------------------ events

        /// <summary>Like the reference: the first touch hides the whole tutorial (overlay, hand, title).</summary>
        public void OnTouch()
        {
            if (_phase == Phase.Tutorial && _tut != null) _tut.SetActive(false);
            if (_phase == Phase.Destroy && _dragHand != null) _dragHand.Hide();

            // browsers / ad networks block audio until the first interaction: make sure the music is running
            if (_music != null && _music.clip != null && !_music.isPlaying) _music.Play();
        }

        public void OnPotionDelivered()
        {
            if (_phase != Phase.Tutorial) return;
            _phase = Phase.Destroy;

            if (_tut != null) _tut.SetActive(false);

            if (_sfx != null)
            {
                if (_potionClip != null) _sfx.PlayOneShot(_potionClip);
                if (_powerClip != null)
                {
                    DOVirtual.DelayedCall(_powerClipDelay, () => _sfx.PlayOneShot(_powerClip)).SetLink(gameObject);
                }
            }

            if (_player != null)
            {
                _player.ShowHint(false);
                _player.PowerUp();
                SpawnFx(_powerFxPrefab, _player.Head != null ? _player.Head.position : _player.transform.position);
            }

            if (_tut2 != null)
            {
                _tut2.SetActive(true);
                Transform t = _tut2.transform;
                Vector3 baseScale = t.localScale;
                t.DOScale(baseScale * 1.05f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine)
                    .SetLink(_tut2);
            }

            // per-enemy head arrows are replaced by the single TargetIndicator (current target only)
            if (_dragHand != null) _dragHand.Show();

            if (_cameraFollow != null) _cameraFollow.SetFollowing(true);
        }

        public void OnEnemyHit(Vector2 point, float speed)
        {
            if (speed > 3f) SpawnFx(_bloodPrefab, point);
            if (_sfx != null && _hitClip != null && Time.time - _lastHitSfxTime > 0.15f)
            {
                _lastHitSfxTime = Time.time;
                _sfx.PlayOneShot(_hitClip);
            }
        }

        public void OnEnemyKilled(RagdollCharacter enemy, Vector2 point)
        {
            _killed++;
            SpawnFx(_bloodPrefab, point);
            SpawnFx(_bloodPrefab, point);
            if (_sfx != null && _deathClip != null) _sfx.PlayOneShot(_deathClip);
            // the end card itself is triggered from Update (AllEnemiesDead), not from here
        }

        // ------------------------------------------------------------ end

        private void ShowEndCard()
        {
            if (_phase == Phase.End) return;
            _phase = Phase.End;
            _endShownTime = Time.time;

            // 1) essential: show the end card (plain SetActive / alpha, no tween dependency)
            if (_tut != null) _tut.SetActive(false);
            if (_tut2 != null) _tut2.SetActive(false);
            if (_endUI != null)
            {
                _endUI.SetActive(true);
                _endGroup = _endUI.GetComponent<CanvasGroup>();
                if (_endGroup != null) _endGroup.alpha = 0f; // faded in by Update
            }

            // 2) only end the game here; the store opens on the NEXT tap (full-screen end card button, enabled by Update)
            Luna.Unity.LifeCycle.GameEnded();

            // 3) cosmetics - must never block the end card
            try
            {
                if (_potion != null) _potion.Release();
                for (int i = 0; i < _enemies.Length; i++)
                {
                    if (_enemies[i] != null) _enemies[i].ShowHint(false);
                }

                if (_endTitle != null)
                {
                    Color from = _endTitle.color;
                    _endTitle.DOColor(new Color(0.85f, 0.45f, 1f, from.a), 0.5f).SetLoops(-1, LoopType.Yoyo)
                        .SetLink(_endTitle.gameObject);
                }

                if (_cta != null)
                {
                    Vector3 baseScale = _cta.localScale;
                    _cta.DOScale(baseScale * 1.1f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine)
                        .SetLink(_cta.gameObject);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[PotionGame] end card cosmetics failed: " + e.Message);
            }
        }

        private void GoToStore()
        {
            Luna.Unity.Playable.InstallFullGame();
        }

        private void SpawnFx(ParticleSystem prefab, Vector2 position)
        {
            if (prefab == null) return;
            ParticleSystem fx = Instantiate(prefab, new Vector3(position.x, position.y, -1f), Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 3f);
        }
    }
}
