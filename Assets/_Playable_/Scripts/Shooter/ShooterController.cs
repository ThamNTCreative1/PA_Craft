using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Playable.Shooter
{
    /// <summary>
    /// Luồng playable bắn boss Verity:
    /// countdown 3-2-1 -> cầm súng bắn boss -> tutorial "Switch weapons when needed" trên hotbar ->
    /// boss lao tới (dừng cách 1 khoảng), viền đỏ cảnh báo -> boss đánh -> tag FAIL -> CTA.
    /// Máu boss không bao giờ về 0 (xem BossController.MinHealthRatio).
    /// </summary>
    public class ShooterController : MonoBehaviour
    {
        private enum State
        {
            Countdown,
            Fighting,
            Tutorial,
            BossAttack,
            Ended
        }

        private enum TutorialState
        {
            Pending,
            Showing,
            Done
        }

        private class VfxPool
        {
            public GameObject Prefab;
            public readonly Stack<GameObject> Items = new Stack<GameObject>();
        }

        private struct ActiveVfx
        {
            public VfxPool Pool;
            public GameObject Instance;
            public float ReleaseTime;
        }

        [Header("Luna - Guns")]
        [LunaPlaygroundSection("Guns", 1)]
        [LunaPlaygroundField("Gun Slot 1", 1, "Guns")] [SerializeField]
        private GunType _gunSlot1 = GunType.DeagleGolden;

        [LunaPlaygroundField("Gun Slot 2", 2, "Guns")] [SerializeField]
        private GunType _gunSlot2 = GunType.Minigun;

        [LunaPlaygroundField("Gun Slot 3", 3, "Guns")] [SerializeField]
        private GunType _gunSlot3 = GunType.AK47;

        [LunaPlaygroundField("Gun Slot 4", 4, "Guns")] [SerializeField]
        private GunType _gunSlot4 = GunType.M870;

        [LunaPlaygroundField("Gun Slot 5", 5, "Guns")] [SerializeField]
        private GunType _gunSlot5 = GunType.AWP;

        [LunaPlaygroundField("Start Gun Slot (1-5)", 6, "Guns", false, "Slot of the gun held at start")] [SerializeField]
        private int _startSlot = 1;

        [LunaPlaygroundField("Tutorial Gun Slot (1-5)", 7, "Guns", false, "Slot the switch-weapon tutorial points to")] [SerializeField]
        private int _tutorialSlot = 2;

        [Header("Luna - Boss")]
        [LunaPlaygroundSection("Boss", 2)]
        [LunaPlaygroundField("Boss Max HP", 1, "Boss")] [SerializeField]
        private float _bossMaxHealth = 1500f;

        [LunaPlaygroundField("Boss Min HP Percent", 2, "Boss", false, "Boss HP never drops below this % (boss always wins)")] [SerializeField]
        private float _bossMinHealthPercent = 20f;

        [LunaPlaygroundField("Boss Approach Time", 3, "Boss", false, "Seconds for the boss to reach the player (higher = slower)")] [SerializeField]
        private float _approachDuration = 18f;


        [Header("Guns")]
        [SerializeField] private List<GunData> _guns = new List<GunData>();
        [SerializeField] private List<WeaponHotbarSlot> _slots = new List<WeaponHotbarSlot>();

        [Tooltip("Chỉ bắn khi đang giữ nút này")] [SerializeField]
        private FireButton _fireButton;

        [Header("Player / Camera")]
        [SerializeField] private Transform _player;
        [SerializeField] private CameraController _cameraController;
        [SerializeField] private Transform _gunHolder;

        [Tooltip("Camera bắn tia từ tâm màn hình. Bỏ trống sẽ lấy camera cha của Gun Holder")] [SerializeField]
        private Camera _camera;

        [Header("Crosshair")]
        [SerializeField] private Image _crosshair;
        [SerializeField] private Color _crosshairNormalColor = Color.white;
        [SerializeField] private Color _crosshairOnTargetColor = new Color(1f, 0.2f, 0.2f, 1f);
        [SerializeField] private LayerMask _shotMask = ~0;
        [SerializeField] private float _maxShotDistance = 120f;

        [Tooltip("Model player bị tắt renderer khi vào góc nhìn thứ nhất")] [SerializeField]
        private List<Transform> _hideInFirstPerson = new List<Transform>();

        [Header("Boss")]
        [SerializeField] private BossController _boss;
        [SerializeField] private BossHealthBar _healthBar;

        [Tooltip("Boss dừng lại cách player khoảng này (không áp sát quá)")] [SerializeField]
        private float _bossStopDistance = 4.5f;

        [Tooltip("Boss vào trong khoảng này thì bật viền đỏ cảnh báo")] [SerializeField]
        private float _warningDistance = 10f;

        [SerializeField] private DangerFrame _dangerFrame;
        [SerializeField] private float _attackHitDelay = 0.8f;
        [SerializeField] private float _failDelay = 1f;
        [SerializeField] private float _hitShakeStrength = 0.08f;

        [Header("Countdown")]
        [SerializeField] private TMP_Text _countdownText;
        [SerializeField] private int _countdownFrom = 3;
        [SerializeField] private float _countdownStep = 0.8f;
        [SerializeField] private AudioClip _countdownSound;

        [Header("Tutorial")]
        [SerializeField] private GameObject _blur;
        [SerializeField] private TMP_Text _hintText;
        [SerializeField] private TutorialPointer _tutorialPointer;
        [SerializeField] private Vector2 _handOffset;
        [SerializeField] private string _tutorialHint = "Switch weapons when needed";

        [Tooltip("Bấm bắn lần đầu xong bao nhiêu giây thì hiện tutorial đổi súng")] [SerializeField]
        private float _tutorialDelay = 3f;

        [Tooltip("Vào trận mà chưa giữ nút bắn thì tay chỉ vào nút bắn (không pause, không blur)")]
        [SerializeField]
        private bool _showFireHint = true;

        [Tooltip("Text \"Tap to fire\" đặt ngay trên nút bắn, hiện cùng tay hướng dẫn")] [SerializeField]
        private GameObject _fireHintText;

        [Tooltip("Bật: boss đứng yên chờ tới khi player bấm bắn lần đầu mới lao tới")] [SerializeField]
        private bool _waitFirstFireBeforeApproach = true;

        [Header("VFX / SFX")]
        [SerializeField] private GameObject _muzzleFlashPrefab;
        [SerializeField] private GameObject _hitVfxPrefab;
        [SerializeField] private float _hitVfxScale = 0.4f;
        [SerializeField] private float _muzzleVfxScale = 0.3f;
        [SerializeField] private float _vfxLifeTime = 0.6f;
        [SerializeField] private AudioSource _sfxSource;

        [Header("Reload")]
        [Tooltip("Text số đạn \"5 / 7\" cạnh nút bắn")] [SerializeField]
        private TMP_Text _ammoText;

        [Tooltip("Vòng tiến trình lắp đạn quanh nút bắn (Image Filled Radial360)")] [SerializeField]
        private Image _reloadRing;

        [SerializeField] private string _reloadingText = "RELOADING";
        [SerializeField] private Color _ammoNormalColor = Color.white;
        [SerializeField] private Color _ammoLowColor = new Color(1f, 0.35f, 0.3f, 1f);
        [SerializeField] private Color _reloadingColor = new Color(1f, 0.85f, 0.2f, 1f);
        [SerializeField] private AudioClip _reloadMagOutSound;
        [SerializeField] private AudioClip _reloadMagInSound;
        [SerializeField] private AudioClip _reloadEndSound;

        [Tooltip("Tiếng bắn dùng chung cho mọi súng. Bỏ trống thì dùng Shot Sound riêng của từng khẩu")]
        [SerializeField]
        private AudioClip _sharedShotSound;

        [Tooltip("Số tiếng súng được vang cùng lúc. Tiếng súng dài 2-4s, súng bắn nhanh mà PlayOneShot chồng " +
                 "không giới hạn sẽ vượt 32 voice của Unity -> tiếng mới bị câm. Xoay vòng N AudioSource, " +
                 "phát mới thì cắt tiếng cũ nhất")]
        [SerializeField]
        private int _shotVoiceCount = 6;
        [SerializeField] private AudioClip _switchSound;
        [SerializeField] private AudioClip _bossHitSound;

        [Tooltip("Tiếng quái gào lúc cào trúng player")] [SerializeField]
        private AudioClip _bossRoarSound;

        [SerializeField] [Range(0f, 1f)] private float _bossRoarVolume = 1f;
        [SerializeField] private AudioClip _loseSound;
        [SerializeField] [Range(0f, 1f)] private float _loseSoundVolume = 1f;

        // Pool VFX tìm bằng so sánh tuần tự (==), không dùng Dictionary key GameObject (lỗi trên Luna).
        private readonly List<VfxPool> _vfxPools = new List<VfxPool>();
        private readonly List<ActiveVfx> _activeVfx = new List<ActiveVfx>();

        private GunData[] _slotGuns;
        private int _currentSlot = -1;
        private State _state = State.Countdown;
        private TutorialState _tutorialState = TutorialState.Pending;
        private float _fightTime;
        private bool _isReloading;
        private float _reloadElapsed;
        private bool _reloadMagInPlayed;
        private bool _reloadMagOutPlayed;
        private bool _reloadEndPlayed;
        private Sequence _reloadTween;
        private bool _fireHintShown;
        private bool _hasFired;
        private bool _firePressedThisFrame;
        private float _nextFireTime;
        private bool _aimInstant = true;
        private readonly RaycastHit[] _shotHits = new RaycastHit[16];

        private AudioSource[] _shotSources;
        private int _nextShotSource;

        // Animator view model: 1 layer, không IK, không blend tree, không tham số/Any State.
        // Code gọi Play() thẳng vào state; mỗi state tự về Idle khi hết clip (exit time).
        private const string DrawState = "Draw";
        private const string ShootState = "Shoot";
        private const string ReloadState = "Reload";

        private void Awake()
        {
            CreateShotSources();

            foreach (GunData gun in _guns)
            {
                if (gun == null)
                {
                    continue;
                }


                if (gun.ViewModel != null)
                {
                    gun.BaseLocalPosition = gun.ViewModel.transform.localPosition;
                    gun.BaseLocalRotation = gun.ViewModel.transform.localRotation;
                    gun.HasBasePose = true;
                    gun.ViewModel.SetActive(false);
                }
            }
        }

        private void Start()
        {
            SetupFirstPerson();
            SetupSlots();
            SetupBoss();

            if (_blur != null) _blur.SetActive(false);
            if (_hintText != null) _hintText.gameObject.SetActive(false);
            if (_tutorialPointer != null) _tutorialPointer.Stop();
            ShowFireHintText(false);

            if (_camera == null && _gunHolder != null) _camera = _gunHolder.GetComponentInParent<Camera>();
            if (_camera == null) _camera = Camera.main;
            if (_fireButton != null) _fireButton.OnLookDelta += HandleFireButtonDrag;

            SelectSlot(Mathf.Clamp(_startSlot - 1, 0, _slots.Count - 1), false);
            StartCoroutine(CountdownRoutine());
        }

        private void Update()
        {
            UpdateAim();
            ReleaseExpiredVfx();

            // Đọc (và xả) cờ nhấn mỗi frame, kể cả lúc countdown/tutorial, để lần nhấn cũ không bị dồn lại
            // rồi tự bắn khi vào trận.
            _firePressedThisFrame = _fireButton != null && (_fireButton.ConsumePress() || _fireButton.IsHeld);

            if (_state != State.Fighting)
            {
                return;
            }

            UpdateFireHint();

            // Chỉ tính thời gian đang giữ nút bắn -> tutorial đổi súng hiện sau khi player đã bắn thật.
            // Đếm từ lúc player bấm bắn lần đầu (xong tutorial nút bắn), không cần giữ nút.
            if (_hasFired)
            {
                _fightTime += Time.deltaTime;
            }

            if (_tutorialState == TutorialState.Pending && _fightTime >= _tutorialDelay)
            {
                ShowTutorial();
                return;
            }

            UpdateWarning();
            UpdateReload();
            UpdateFire();
        }

        #region Setup

        private void SetupFirstPerson()
        {
            if (_cameraController != null)
            {
                _cameraController.SetViewMode(CameraController.ViewMode.FirstPerson);
            }

            foreach (Transform root in _hideInFirstPerson)
            {
                if (root == null)
                {
                    continue;
                }

                foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
                {
                    r.enabled = false;
                }
            }
        }

        private GunData FindGun(GunType type)
        {
            for (int i = 0; i < _guns.Count; i++)
            {
                if (_guns[i] != null && _guns[i].Type == type) return _guns[i];
            }

            return null;
        }

        private void SetupSlots()
        {
            GunType[] lunaGuns = { _gunSlot1, _gunSlot2, _gunSlot3, _gunSlot4, _gunSlot5 };
            _slotGuns = new GunData[_slots.Count];

            for (int i = 0; i < _slots.Count; i++)
            {
                GunData gun = i < lunaGuns.Length ? FindGun(lunaGuns[i]) : null;

                _slotGuns[i] = gun;

                if (_slots[i] != null)
                {
                    _slots[i].Init(gun != null ? gun.Icon : null, OnSlotClicked);
                }
            }
        }

        private void SetupBoss()
        {
            if (_boss == null)
            {
                return;
            }

            _boss.SetMinHealthRatio(_bossMinHealthPercent / 100f);
            _boss.OnHealthChanged += HandleBossHealthChanged;
            _boss.OnArrived += HandleBossArrived;
            _boss.SetMaxHealth(_bossMaxHealth);

            if (_healthBar != null)
            {
                _healthBar.SetHealth(_boss.Health, _boss.MaxHealth, true);
            }
        }

        private void OnDestroy()
        {
            if (_fireButton != null) _fireButton.OnLookDelta -= HandleFireButtonDrag;

            if (_boss != null)
            {
                _boss.OnHealthChanged -= HandleBossHealthChanged;
                _boss.OnArrived -= HandleBossArrived;
            }
        }

        #endregion

        #region Countdown

        private IEnumerator CountdownRoutine()
        {
            _state = State.Countdown;

            if (_countdownText != null)
            {
                _countdownText.gameObject.SetActive(true);

                for (int i = _countdownFrom; i >= 1; i--)
                {
                    _countdownText.text = i.ToString();
                    Transform t = _countdownText.transform;
                    t.DOKill();
                    t.localScale = Vector3.one * 1.8f;
                    t.DOScale(1f, _countdownStep * 0.5f).SetEase(Ease.OutBack);
                    _countdownText.alpha = 1f;
                    _countdownText.DOFade(0.2f, _countdownStep * 0.4f).SetDelay(_countdownStep * 0.6f);

                    PlaySfx(_countdownSound, 0.8f);
                    yield return new WaitForSeconds(_countdownStep);
                }

                _countdownText.gameObject.SetActive(false);
            }

            StartFight();
        }

        private void StartFight()
        {
            _state = State.Fighting;
            _fightTime = 0f;
            _nextFireTime = 0f;

            bool showHint = _showFireHint && _fireButton != null;

            if (!showHint || !_waitFirstFireBeforeApproach)
            {
                BeginBossApproach();
            }

            if (showHint)
            {
                if (_tutorialPointer != null) ShowHandAt((RectTransform)_fireButton.transform);
                ShowFireHintText(true);
                _fireHintShown = true;
            }
        }

        private bool _approachStarted;

        private void BeginBossApproach()
        {
            if (_approachStarted || _boss == null || _player == null)
            {
                return;
            }

            _approachStarted = true;
            _boss.BeginApproach(_player, _bossStopDistance, _approachDuration);
        }

        private void ShowFireHintText(bool show)
        {
            if (_fireHintText == null)
            {
                return;
            }

            Transform t = _fireHintText.transform;
            t.DOKill();
            _fireHintText.SetActive(show);

            if (show)
            {
                t.localScale = Vector3.one;
                t.DOScale(1.12f, 0.45f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            }
        }

        private void UpdateFireHint()
        {
            if (_hasFired || !_firePressedThisFrame)
            {
                return;
            }

            _hasFired = true;
            BeginBossApproach();

            if (_fireHintShown)
            {
                if (_tutorialPointer != null) _tutorialPointer.Stop();
                ShowFireHintText(false);
            }
        }

        private void ShowHandAt(RectTransform target)
        {
            var pointerRect = (RectTransform)_tutorialPointer.transform;
            pointerRect.position = target.position;
            pointerRect.anchoredPosition += _handOffset;
            _tutorialPointer.Show();
        }

        #endregion

        #region Aim / Fire

        /// <summary>
        /// Chỉ khoá camera vào boss lúc countdown (để mở màn thấy boss) và lúc boss đánh (jumpscare).
        /// Lúc đánh nhau player tự vuốt màn hình / kéo trên nút bắn để ngắm.
        /// </summary>
        private void UpdateAim()
        {
            if (_cameraController == null || _boss == null)
            {
                return;
            }

            if (_state == State.Countdown || _state == State.BossAttack)
            {
                _cameraController.LookAtPoint(_boss.AimPosition, _aimInstant);
                _aimInstant = false;
            }

            UpdateCrosshair();
        }

        private void HandleFireButtonDrag(Vector2 delta)
        {
            if (_cameraController != null && (_state == State.Fighting))
            {
                _cameraController.AddLookInput(delta);
            }
        }

        private void UpdateCrosshair()
        {
            if (_crosshair == null)
            {
                return;
            }

            bool onTarget = TryShootRay(out RaycastHit hit) && IsBossHit(hit);
            _crosshair.color = onTarget ? _crosshairOnTargetColor : _crosshairNormalColor;
        }

        /// <summary>Tia từ tâm màn hình (đúng chỗ tâm ngắm), bỏ qua collider của chính player.</summary>
        private bool TryShootRay(out RaycastHit closest)
        {
            closest = default;

            if (_camera == null)
            {
                return false;
            }

            Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            int count = Physics.RaycastNonAlloc(ray, _shotHits, _maxShotDistance, _shotMask,
                QueryTriggerInteraction.Collide);

            float best = float.MaxValue;
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = _shotHits[i];

                if (_player != null && hit.collider.transform.IsChildOf(_player))
                {
                    continue;
                }

                // Trigger khác (vùng sự kiện...) không chặn đạn, chỉ hitbox của boss mới tính.
                if (hit.collider.isTrigger && !IsBossHit(hit))
                {
                    continue;
                }

                if (hit.distance < best)
                {
                    best = hit.distance;
                    closest = hit;
                    found = true;
                }
            }

            return found;
        }

        private bool IsBossHit(RaycastHit hit)
        {
            return _boss != null && hit.collider != null && hit.collider.transform.IsChildOf(_boss.transform);
        }

        private void UpdateFire()
        {
            GunData gun = GetCurrentGun();

            if (gun == null || _isReloading || Time.time < _nextFireTime)
            {
                return;
            }

            if (GetAmmo(gun) <= 0)
            {
                StartReload();
                return;
            }

            if (!_firePressedThisFrame)
            {
                return;
            }

            Fire(gun);
            gun.Ammo = GetAmmo(gun) - 1;
            RefreshAmmoUI();

            // Hết băng thì tự lắp ngay, không đợi player bấm tiếp.
            if (gun.Ammo <= 0)
            {
                StartReload();
            }
        }

        private void Fire(GunData gun)
        {
            _nextFireTime = Time.time + Mathf.Max(0.03f, gun.FireInterval);

            PlayShot(_sharedShotSound != null ? _sharedShotSound : gun.ShotSound, gun.ShotVolume);
            if (gun.Animator != null)
            {
                // Clip "shoot" gốc, chạy lại từ đầu mỗi phát (AWP/M870 tự sang "Bolt" khi hết clip).
                gun.Animator.speed = 1f;
                gun.Animator.Play(ShootState, 0, 0f);
            }
            else
            {
                PlayRecoil(gun);
            }

            if (gun.Muzzle != null)
            {
                SpawnVfx(_muzzleFlashPrefab, gun.Muzzle.position, gun.Muzzle.rotation, gun.Muzzle, _muzzleVfxScale);
            }

            if (_boss == null)
            {
                return;
            }

            // Đạn đi đúng theo tâm ngắm: chỉ trúng boss khi tâm đang chĩa vào boss.
            if (!TryShootRay(out RaycastHit hit))
            {
                return;
            }

            Vector3 toCamera = _camera != null ? _camera.transform.position - hit.point : -Vector3.forward;
            SpawnVfx(_hitVfxPrefab, hit.point, Quaternion.LookRotation(toCamera), null, _hitVfxScale);

            if (IsBossHit(hit))
            {
                _boss.TakeDamage(gun.Damage);
            }
        }

        /// <summary>
        /// Giật kiểu FPS: lùi + nảy + hất nòng thật nhanh, rồi hồi về tư thế cầm chậm và mượt.
        /// Xoay quanh trục X của camera (cha của view model) nên hất nòng luôn đúng hướng lên,
        /// không phụ thuộc model đang xoay 180°.
        /// </summary>
        private void PlayRecoil(GunData gun)
        {
            GameObject model = gun.ViewModel;

            if (model == null || !gun.HasBasePose)
            {
                return;
            }

            Vector3 basePos = gun.BaseLocalPosition;
            Quaternion baseRot = gun.BaseLocalRotation;

            Transform t = model.transform;
            t.DOKill();
            t.localPosition = basePos;
            t.localRotation = baseRot;

            float kick = Mathf.Max(0.01f, gun.RecoilKickDuration);
            // Hồi xong trước phát tiếp theo để súng bắn nhanh không bị giật cục.
            float recover = Mathf.Clamp(gun.RecoilRecoverDuration, 0.03f,
                Mathf.Max(0.03f, gun.FireInterval - kick));

            Vector3 kickPos = basePos + new Vector3(0f, gun.RecoilKickUp, -gun.RecoilDistance);
            float roll = Random.Range(-gun.RecoilRoll, gun.RecoilRoll);
            Quaternion kickRot = Quaternion.AngleAxis(-gun.RecoilAngle, Vector3.right)
                                 * Quaternion.AngleAxis(roll, Vector3.forward)
                                 * baseRot;

            DOTween.Sequence()
                .SetTarget(t)
                .Append(t.DOLocalMove(kickPos, kick).SetEase(Ease.OutQuad))
                .Join(t.DOLocalRotateQuaternion(kickRot, kick).SetEase(Ease.OutQuad))
                .Append(t.DOLocalMove(basePos, recover).SetEase(Ease.OutCubic))
                .Join(t.DOLocalRotateQuaternion(baseRot, recover).SetEase(Ease.OutCubic));
        }

        #endregion

        #region Weapon switch

        private void OnSlotClicked(WeaponHotbarSlot slot)
        {
            int index = _slots.IndexOf(slot);

            if (index < 0 || _state == State.Ended || _state == State.BossAttack)
            {
                return;
            }

            if (_state == State.Tutorial)
            {
                // Đang tutorial thì chỉ nhận đúng ô tay đang chỉ.
                if (index != GetTutorialSlotIndex())
                {
                    return;
                }

                SelectSlot(index, true);
                HideTutorial();
                return;
            }

            SelectSlot(index, true);
        }

        private void SelectSlot(int index, bool playFeedback)
        {
            if (index < 0 || index >= _slots.Count || index == _currentSlot || _slotGuns[index] == null)
            {
                return;
            }

            CancelReload();

            GunData previous = GetCurrentGun();

            if (previous != null && previous.ViewModel != null)
            {
                previous.ViewModel.transform.DOKill();
                previous.ViewModel.SetActive(false);
            }

            _currentSlot = index;

            for (int i = 0; i < _slots.Count; i++)
            {
                if (_slots[i] != null)
                {
                    _slots[i].SetSelected(i == index);
                }
            }

            GunData gun = _slotGuns[index];

            if (gun.ViewModel != null)
            {
                gun.ViewModel.SetActive(true);
                ResetViewModelPose(gun);

                if (gun.Animator != null)
                {
                    // Anim gốc: clip "draw" (tay rút súng ra). Chạy cả lúc vào game.
                    Animator anim = gun.Animator;
                    anim.speed = 1f;
                    anim.Play(DrawState, 0, 0f);
                }
                else if (playFeedback)
                {
                    // Không có anim: tween từ dưới đưa lên đúng tư thế đã chỉnh trong scene.
                    Transform t = gun.ViewModel.transform;
                    Vector3 basePos = gun.BaseLocalPosition;
                    t.localPosition = basePos + new Vector3(0f, -0.25f, 0f);
                    t.DOLocalMove(basePos, 0.2f).SetEase(Ease.OutQuad);
                }
            }

            if (playFeedback)
            {
                PlaySfx(_switchSound, 0.8f);
                _nextFireTime = Time.time + (gun.Animator != null ? Mathf.Max(0.2f, gun.DrawDuration * 0.8f) : 0.2f);
            }

            RefreshAmmoUI();
        }

        #region Reload

        private int GetAmmo(GunData gun)
        {
            if (gun == null)
            {
                return 0;
            }

            if (!gun.AmmoInitialized)
            {
                gun.AmmoInitialized = true;
                gun.Ammo = Mathf.Max(1, gun.MagazineSize);
            }

            return gun.Ammo;
        }

        private void StartReload()
        {
            GunData gun = GetCurrentGun();

            if (_isReloading || gun == null)
            {
                return;
            }

            _isReloading = true;
            _reloadElapsed = 0f;
            _reloadMagInPlayed = false;
            _reloadMagOutPlayed = false;
            _reloadEndPlayed = false;
            bool useAnim = gun.Animator != null && gun.HasReloadClip;

            if (useAnim)
            {
                // Clip lắp đạn gốc (reload_empty / reload_tactical / over_heat tuỳ khẩu).
                gun.Animator.Play(ReloadState, 0, 0f);
                gun.Animator.speed = Mathf.Max(0.1f, gun.ReloadSpeed);
            }
            else
            {
                PlayReloadAnimation(gun);
            }

            RefreshAmmoUI();
        }

        private void UpdateReload()
        {
            if (!_isReloading)
            {
                return;
            }

            GunData gun = GetCurrentGun();

            if (gun == null)
            {
                CancelReload();
                return;
            }

            float duration = GetReloadTime(gun);
            _reloadElapsed += Time.deltaTime;

            UpdateReloadSounds(gun, duration);

            if (_reloadRing != null)
            {
                _reloadRing.fillAmount = Mathf.Clamp01(_reloadElapsed / duration);
            }

            if (_reloadElapsed < duration)
            {
                return;
            }

            // Giữ Animator.speed = Reload Speed tới hết clip (logic xong ở ~95% clip); trả về 1 khi bắn/đổi súng.
            _isReloading = false;
            gun.Ammo = Mathf.Max(1, gun.MagazineSize);
            gun.AmmoInitialized = true;

            if (!_reloadEndPlayed)
            {
                _reloadEndPlayed = true;
                PlaySfx(_reloadEndSound, 0.9f);
            }

            _nextFireTime = Time.time + 0.05f;
            RefreshAmmoUI();
        }

        private void CancelReload()
        {
            if (!_isReloading)
            {
                return;
            }

            _isReloading = false;
            _reloadTween?.Kill();
            _reloadTween = null;

            GunData gun = GetCurrentGun();

            if (gun != null && gun.Animator != null)
            {
                gun.Animator.speed = 1f;
            }

            if (gun != null && gun.ViewModel != null)
            {
                gun.ViewModel.transform.DOKill();
                ResetViewModelPose(gun);
            }

            RefreshAmmoUI();
        }

        /// <summary>
        /// Phát tiếng tháo băng / lắp băng / kéo khoá đúng mốc của clip gốc (đã nhân Reload Speed).
        /// Không dựa vào AnimationEvent vì đa số clip gốc thiếu event âm thanh (game gốc phát theo profile).
        /// Khẩu không có anim: dùng tỉ lệ cố định trên thời gian lắp.
        /// </summary>
        private void UpdateReloadSounds(GunData gun, float duration)
        {
            if (!gun.ReloadSounds)
            {
                _reloadMagOutPlayed = _reloadMagInPlayed = _reloadEndPlayed = true;
                return;
            }

            bool useAnim = gun.Animator != null && gun.HasReloadClip;
            float speed = useAnim ? Mathf.Max(0.1f, gun.ReloadSpeed) : 1f;
            float magOut = useAnim ? gun.ReloadMagOutTime / speed : duration * 0.05f;
            float magIn = useAnim ? gun.ReloadMagInTime / speed : duration * 0.55f;
            float end = useAnim ? gun.ReloadEndTime / speed : duration * 0.95f;

            if (!_reloadMagOutPlayed && _reloadElapsed >= magOut)
            {
                _reloadMagOutPlayed = true;
                PlaySfx(_reloadMagOutSound, 0.9f);
            }

            if (!_reloadMagInPlayed && _reloadElapsed >= magIn)
            {
                _reloadMagInPlayed = true;
                PlaySfx(_reloadMagInSound, 0.9f);
            }

            if (!_reloadEndPlayed && _reloadElapsed >= end)
            {
                _reloadEndPlayed = true;
                PlaySfx(_reloadEndSound, 0.9f);
            }
        }

        /// <summary>Thời gian lắp đạn thực tế = độ dài anim / Reload Speed.</summary>
        private static float GetReloadTime(GunData gun)
        {
            return Mathf.Max(0.2f, gun.ReloadDuration / Mathf.Max(0.1f, gun.ReloadSpeed));
        }

        /// <summary>Hạ súng xuống + nghiêng ra (tháo/lắp băng) rồi đưa lên lại, khớp đúng Reload Duration.</summary>
        private void PlayReloadAnimation(GunData gun)
        {
            GameObject model = gun.ViewModel;

            if (model == null || !gun.HasBasePose)
            {
                return;
            }

            Vector3 basePos = gun.BaseLocalPosition;
            Quaternion baseRot = gun.BaseLocalRotation;

            // Không reset về tư thế gốc: bắt đầu từ pose hiện tại (đang giật phát cuối) cho mượt.
            Transform t = model.transform;
            t.DOKill();
            _reloadTween?.Kill();

            float duration = GetReloadTime(gun);
            float down = duration * 0.25f;
            float up = duration * 0.25f;
            float hold = duration - down - up;

            Vector3 lowPos = basePos + new Vector3(-0.03f, -0.1f, 0.02f);
            Quaternion lowRot = Quaternion.AngleAxis(20f, Vector3.right)
                                * Quaternion.AngleAxis(35f, Vector3.forward)
                                * baseRot;
            // Lúc lắp băng (giữa pha giữ) giật nhẹ 1 cái cho có cảm giác "cạch".
            Vector3 magInPos = lowPos + new Vector3(0f, 0.025f, 0f);

            _reloadTween = DOTween.Sequence()
                .SetTarget(t)
                .Append(t.DOLocalMove(lowPos, down).SetEase(Ease.OutQuad))
                .Join(t.DOLocalRotateQuaternion(lowRot, down).SetEase(Ease.OutQuad))
                .AppendInterval(hold * 0.45f)
                .Append(t.DOLocalMove(magInPos, hold * 0.1f).SetEase(Ease.OutQuad))
                .Append(t.DOLocalMove(lowPos, hold * 0.15f).SetEase(Ease.InQuad))
                .AppendInterval(hold * 0.3f)
                .Append(t.DOLocalMove(basePos, up).SetEase(Ease.OutBack))
                .Join(t.DOLocalRotateQuaternion(baseRot, up).SetEase(Ease.OutCubic));
        }

        private void RefreshAmmoUI()
        {
            GunData gun = GetCurrentGun();

            if (_reloadRing != null)
            {
                _reloadRing.gameObject.SetActive(_isReloading);

                if (!_isReloading)
                {
                    _reloadRing.fillAmount = 0f;
                }
            }

            if (_ammoText == null)
            {
                return;
            }

            if (gun == null)
            {
                _ammoText.text = string.Empty;
                return;
            }

            if (_isReloading)
            {
                _ammoText.text = _reloadingText;
                _ammoText.color = _reloadingColor;
                return;
            }

            int ammo = GetAmmo(gun);
            int mag = Mathf.Max(1, gun.MagazineSize);
            _ammoText.text = ammo + " / " + mag;
            _ammoText.color = ammo <= Mathf.Max(1, Mathf.CeilToInt(mag * 0.25f)) ? _ammoLowColor : _ammoNormalColor;
        }

        #endregion

        private void ResetViewModelPose(GunData gun)
        {
            if (gun == null || gun.ViewModel == null || !gun.HasBasePose)
            {
                return;
            }

            gun.ViewModel.transform.localPosition = gun.BaseLocalPosition;
            gun.ViewModel.transform.localRotation = gun.BaseLocalRotation;
        }

        private GunData GetCurrentGun()
        {
            return _currentSlot >= 0 && _currentSlot < _slotGuns.Length ? _slotGuns[_currentSlot] : null;
        }

        #endregion

        #region Tutorial

        private int GetTutorialSlotIndex()
        {
            int index = Mathf.Clamp(_tutorialSlot - 1, 0, _slots.Count - 1);

            // Tutorial chỉ vào ô đang cầm thì vô nghĩa -> đổi sang ô kế tiếp.
            if (index == _currentSlot)
            {
                index = (index + 1) % Mathf.Max(1, Mathf.Min(_slots.Count, 5));
            }

            return index;
        }

        private void ShowTutorial()
        {
            _tutorialState = TutorialState.Showing;
            _state = State.Tutorial;

            if (_boss != null) _boss.SetPaused(true);
            if (_blur != null) _blur.SetActive(true);

            WeaponHotbarSlot slot = _slots[GetTutorialSlotIndex()];
            slot.SetHighlighted(true);

            if (_hintText != null)
            {
                _hintText.text = _tutorialHint;
                _hintText.gameObject.SetActive(true);
            }

            if (_tutorialPointer != null)
            {
                ShowHandAt(slot.ButtonRect);
            }
        }

        private void HideTutorial()
        {
            _tutorialState = TutorialState.Done;
            _state = State.Fighting;

            foreach (WeaponHotbarSlot slot in _slots)
            {
                if (slot != null) slot.SetHighlighted(false);
            }

            if (_blur != null) _blur.SetActive(false);
            if (_hintText != null) _hintText.gameObject.SetActive(false);
            if (_tutorialPointer != null) _tutorialPointer.Stop();
            if (_boss != null) _boss.SetPaused(false);
        }

        #endregion

        #region Boss

        private void UpdateWarning()
        {
            if (_dangerFrame == null || _boss == null || _player == null)
            {
                return;
            }

            Vector3 delta = _boss.transform.position - _player.position;
            delta.y = 0f;

            if (delta.sqrMagnitude <= _warningDistance * _warningDistance)
            {
                _dangerFrame.Show();
            }
        }

        private void HandleBossHealthChanged(float health, float max)
        {
            if (_healthBar != null)
            {
                _healthBar.SetHealth(health, max);
            }
        }

        private void HandleBossArrived()
        {
            if (_state == State.Ended || _state == State.BossAttack)
            {
                return;
            }

            StartCoroutine(BossAttackRoutine());
        }

        private IEnumerator BossAttackRoutine()
        {
            // Đang tutorial mà boss tới nơi (approach time quá ngắn) thì tắt tutorial trước.
            if (_state == State.Tutorial)
            {
                HideTutorial();
            }

            _state = State.BossAttack;

            if (_dangerFrame != null) _dangerFrame.Show();
            if (_boss != null) _boss.Attack();

            yield return new WaitForSeconds(_attackHitDelay);

            PlaySfx(_bossHitSound, 1f);
            PlaySfx(_bossRoarSound, _bossRoarVolume);

            if (_dangerFrame != null) _dangerFrame.Flash();

            if (_gunHolder != null && _hitShakeStrength > 0f)
            {
                _gunHolder.DOKill(true);
                _gunHolder.DOShakePosition(0.4f, _hitShakeStrength, 20);
            }

            yield return new WaitForSeconds(_failDelay);

            _state = State.Ended;

            if (_loseSound != null)
            {
                if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();
                PlaySfx(_loseSound, _loseSoundVolume);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ShowFailPanel();
            }
        }

        #endregion

        #region VFX / SFX

        private void CreateShotSources()
        {
            int count = Mathf.Max(1, _shotVoiceCount);
            _shotSources = new AudioSource[count];

            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("ShotVoice_" + i);
                go.transform.SetParent(transform, false);
                AudioSource source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;

                // Luna không hỗ trợ AudioSource.priority / outputAudioMixerGroup - không dùng.
                // Giới hạn số voice đã đủ để tiếng súng không chiếm chỗ của roar/lose.
                if (_sfxSource != null)
                {
                    source.volume = _sfxSource.volume;
                }

                _shotSources[i] = source;
            }
        }

        private void PlayShot(AudioClip clip, float volume)
        {
            if (clip == null || _shotSources == null || _shotSources.Length == 0)
            {
                return;
            }

            AudioSource source = _shotSources[_nextShotSource];
            _nextShotSource = (_nextShotSource + 1) % _shotSources.Length;

            source.Stop();
            source.clip = clip;
            source.volume = volume * (_sfxSource != null ? _sfxSource.volume : 1f);
            source.Play();
        }

        private void PlaySfx(AudioClip clip, float volume)
        {
            if (clip != null && _sfxSource != null)
            {
                _sfxSource.PlayOneShot(clip, volume);
            }
        }

        private void SpawnVfx(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent, float scale)
        {
            if (prefab == null)
            {
                return;
            }

            VfxPool pool = null;

            for (int i = 0; i < _vfxPools.Count; i++)
            {
                if (_vfxPools[i].Prefab == prefab)
                {
                    pool = _vfxPools[i];
                    break;
                }
            }

            if (pool == null)
            {
                pool = new VfxPool { Prefab = prefab };
                _vfxPools.Add(pool);
            }

            GameObject instance = null;

            while (pool.Items.Count > 0 && instance == null)
            {
                instance = pool.Items.Pop();
            }

            if (instance == null)
            {
                instance = Instantiate(prefab);
            }

            Transform t = instance.transform;
            t.SetParent(parent, false);
            t.SetPositionAndRotation(position, rotation);
            // Scale theo world: muzzle nằm dưới view model đã scale nên bù lại lossyScale của parent.
            float parentScale = parent != null ? parent.lossyScale.x : 1f;
            t.localScale = prefab.transform.localScale * (scale / Mathf.Max(0.0001f, parentScale));
            instance.SetActive(true);

            foreach (ParticleSystem ps in instance.GetComponentsInChildren<ParticleSystem>())
            {
                ps.Clear();
                ps.Play();
            }

            _activeVfx.Add(new ActiveVfx
            {
                Pool = pool,
                Instance = instance,
                ReleaseTime = Time.time + _vfxLifeTime
            });
        }

        private void ReleaseExpiredVfx()
        {
            float now = Time.time;

            for (int i = _activeVfx.Count - 1; i >= 0; i--)
            {
                ActiveVfx entry = _activeVfx[i];

                if (now < entry.ReleaseTime)
                {
                    continue;
                }

                _activeVfx.RemoveAt(i);

                if (entry.Instance == null)
                {
                    continue;
                }

                entry.Instance.SetActive(false);
                entry.Pool.Items.Push(entry.Instance);
            }
        }

        #endregion
    }
}
