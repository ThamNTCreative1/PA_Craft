using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WallPunch
{
    /// <summary>
    /// Wall Punch playable: tap/hold to walk to the wall and auto punch → 100 bricks → vacuum unlocked →
    /// vacuum every brick → arrow to the grinder (bricks → gold) → shop: upgrade the fists (power) →
    /// smash the wall → end card. Single finger: hold = act, drag = look around.
    /// </summary>
    public sealed class WallPunchGame : MonoBehaviour
    {
        private enum Stage { Punch1, VacuumIntro, Vacuum, ToGrinder, Grinding, ShopIntro, Shop, Punch2, Ended }

        [SerializeField] private WallPunchFlow _flow;
        [SerializeField] private VoxelWall _wall;
        [SerializeField] private DebrisField _debris;
        [SerializeField] private FxPool _fx;

        [Header("Tuning")]
        [SerializeField, LunaPlaygroundField("Bricks to break before the vacuum", 2, "01 Gameplay")]
        private int _target1 = 100;
        [SerializeField, LunaPlaygroundField("Bricks to break after the upgrade", 3, "01 Gameplay")]
        private int _target2 = 240;
        [SerializeField, LunaPlaygroundField("Upgrade price (gold)", 4, "01 Gameplay")]
        private int _upgradePrice = 400;
        [SerializeField] private int _cashPerBrick = 4;
        [SerializeField] private float _reach = 1.7f;
        [SerializeField] private float _walkSpeed = 2.2f;
        [SerializeField] private float _lookSensitivity = 140f;
        [SerializeField] private float _eyeHeight = 1.55f;
        [SerializeField] private Vector2 _roomX = new Vector2(-2.25f, 2.25f);
        [SerializeField] private float _roomMinZ = 0.35f;
        [SerializeField] private float _portraitHFov = 52f;
        [SerializeField] private float _landscapeVFov = 58f;

        [Header("Player")]
        [SerializeField] private Transform _rig;
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _handsRoot;
        [SerializeField] private Transform _handL;
        [SerializeField] private Transform _handR;
        [SerializeField] private MeshFilter _handLFilter;
        [SerializeField] private MeshFilter _handRFilter;
        [SerializeField] private MeshRenderer _handLRenderer;
        [SerializeField] private MeshRenderer _handRRenderer;
        [SerializeField] private Mesh _boxerMeshR;
        [SerializeField] private Mesh _boxerMeshL;
        [SerializeField] private Material _boxerMaterial;
        [SerializeField] private Vector3 _boxerOffset = new Vector3(0.02f, 0.02f, 0.02f);
        [SerializeField] private float _boxerScale = 0.624f;
        [SerializeField] private Transform _vacuum;
        [SerializeField] private Transform _nozzle;
        [SerializeField] private Transform _vacuumSwirl;

        [Header("World")]
        [SerializeField] private Transform _grinder;
        [SerializeField] private Transform _rotorA;
        [SerializeField] private Transform _rotorB;
        [SerializeField] private Transform _hopper;
        [SerializeField] private GameObject _grinderBeam;
        [SerializeField] private Transform _grinderArrow;
        [SerializeField] private GameObject _wallHint;
        [SerializeField] private Renderer _wallHintRenderer;

        [Header("HUD")]
        [SerializeField] private RectTransform _canvasRect;
        [SerializeField] private TMPro.TextMeshProUGUI _moneyText;
        [SerializeField] private RectTransform _moneyIcon;
        [SerializeField] private TMPro.TextMeshProUGUI _missionText;
        [SerializeField] private RectTransform _missionFill;
        [SerializeField] private GameObject _missionGroup;
        [SerializeField] private Image _fistSlot;
        [SerializeField] private Image _vacuumSlot;
        [SerializeField] private Sprite _slotNormal;
        [SerializeField] private Sprite _slotSelected;
        [SerializeField] private RectTransform _shopButton;
        [SerializeField] private RectTransform _ctaButton;
        [SerializeField] private TMPro.TextMeshProUGUI _hintText;
        [SerializeField] private RectTransform _offscreenArrow;
        [SerializeField] private RectTransform _crosshair;

        [Header("Popups")]
        [SerializeField] private GameObject _newTool;
        [SerializeField] private RectTransform _newToolRays;
        [SerializeField] private RectTransform _newToolContent;
        [SerializeField] private GameObject _shop;
        [SerializeField] private Image _shopDim;
        [SerializeField] private RectTransform _shopWindow;
        [SerializeField] private RectTransform _buyButton;
        [SerializeField] private TMPro.TextMeshProUGUI _buyLabel;
        [SerializeField] private GameObject _equipped;
        [SerializeField] private GameObject _powerUp;
        [SerializeField] private GameObject _endCard;
        [SerializeField] private RectTransform _endPanel;
        [SerializeField] private RectTransform _endButton;
        [SerializeField] private TMPro.TextMeshProUGUI _endCash;

        [Header("Tutorial hand")]
        [SerializeField] private RectTransform _hand;

        [Header("Coins")]
        [SerializeField] private RectTransform[] _coins;

        [Header("Audio")]
        [SerializeField] private AudioSource[] _sfx;
        [SerializeField] private AudioSource _vacuumLoop;
        [SerializeField] private AudioSource _grinderLoop;
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioClip _swingClip;
        [SerializeField] private AudioClip _hitLightClip;
        [SerializeField] private AudioClip _hitHeavyClip;
        [SerializeField] private AudioClip _breakDirtClip;
        [SerializeField] private AudioClip _breakStoneClip;
        [SerializeField] private AudioClip _breakBigClip;
        [SerializeField] private AudioClip _dumpClip;
        [SerializeField] private AudioClip _cashClip;
        [SerializeField] private AudioClip _buyClip;
        [SerializeField] private AudioClip _clickClip;
        [SerializeField] private AudioClip _upgradeClip;
        [SerializeField] private AudioClip _unlockClip;

        private Stage _stage = Stage.Punch1;
        private float _stageTime;
        private int _broken1;
        private int _broken2;
        private int _vacuumTotal;
        private int _vacuumed;
        private int _cash;
        private float _cashShown;
        private int _dumped;

        // power
        private int _area = 3;
        private int _depth;
        private int _power = 1;
        private float _punchRate = 4f;

        // player
        private Vector3 _pos;
        private float _yaw;
        private float _pitch;
        private bool _holding;
        private bool _uiGesture;
        private Vector3 _lastMouse;
        private Vector3 _downPos;
        private bool _looking;
        private float _targetYaw;
        private float _targetPitch;
        private float _lastLookTime = -10f;
        private float _actUntil;
        private float _punchCooldown;
        private float _punchT = -1f;
        private bool _punchHitDone;
        private bool _leftNext;
        private int _tx, _ty, _tz;
        private Vector3 _tNormal;
        private float _shake;
        private float _bob;
        private Vector3 _handLBase;
        private Vector3 _handRBase;
        private Quaternion _handLRot;
        private Quaternion _handRRot;
        private float _toolBlend;        // 0 = fists up, 1 = vacuum up
        private float _toolTarget;
        private Vector3 _vacuumBase;
        private float _vacuumKick;
        private bool _firstPunchDone;
        private float _rotorSpin;
        private float _lastAspect = -1f;
        private float _buyTime = -1f;
        private float _powerUpTime = -1f;
        private float _turnBackTime = -1f;
        private float _endShowAt;
        private int _turnSign;          // ToGrinder: +1 swipe right, -1 swipe left, 0 facing the grinder

        private readonly List<Vector4> _brokenList = new List<Vector4>(128);

        // coin fly
        private float[] _coinT;
        private Vector2[] _coinFrom;
        private int _nextCoin;
        private int _sfxIndex;

        private void Awake()
        {
            _pos = _rig.position;
            _yaw = _rig.eulerAngles.y;
            _pitch = 0f;
            _handLBase = _handL.localPosition;
            _handRBase = _handR.localPosition;
            _handLRot = _handL.localRotation;
            _handRRot = _handR.localRotation;
            _vacuumBase = _vacuum.localPosition;
            _coinT = new float[_coins.Length];
            _coinFrom = new Vector2[_coins.Length];
            for (int i = 0; i < _coins.Length; i++)
            {
                _coinT[i] = -1f;
                _coins[i].gameObject.SetActive(false);
            }

            _newTool.SetActive(false);
            _shop.SetActive(false);
            _endCard.SetActive(false);
            _powerUp.SetActive(false);
            _equipped.SetActive(false);
            _vacuumSlot.gameObject.SetActive(false);
            _shopButton.gameObject.SetActive(false);
            _grinderBeam.SetActive(false);
            _grinderArrow.gameObject.SetActive(false);
            _offscreenArrow.gameObject.SetActive(false);
            _vacuum.gameObject.SetActive(false);
            _hand.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            if (_flow == null) return;
            _flow.RoundEnded += OnRoundEnded;
            _flow.PauseChanged += OnPauseChanged;
        }

        private void OnDisable()
        {
            if (_flow == null) return;
            _flow.RoundEnded -= OnRoundEnded;
            _flow.PauseChanged -= OnPauseChanged;
        }

        private void Start()
        {
            SetSlot(true);
            UpdateMission();
            UpdateMoney(true);
            _hintText.text = "TAP & HOLD TO PUNCH";
            _hintText.gameObject.SetActive(true);
            ApplyCamera();
            if (_music != null && !_music.isPlaying) _music.Play();
        }

        // ================================================================== loop

        private void Update()
        {
            if (_flow.Paused) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            _stageTime += dt;
            UpdateFov();

            if (_stage == Stage.Ended)
            {
                AnimateEndCard(dt);
                AnimateCoins(dt);
                return;
            }

            ReadInput(dt);
            SmoothLook(dt);

            switch (_stage)
            {
                case Stage.Punch1:
                case Stage.Punch2:
                    UpdatePunching(dt);
                    break;
                case Stage.VacuumIntro:
                    UpdateVacuumIntro(dt);
                    break;
                case Stage.Vacuum:
                    UpdateVacuum(dt);
                    break;
                case Stage.ToGrinder:
                    UpdateToGrinder(dt);
                    break;
                case Stage.Grinding:
                    UpdateGrinding(dt);
                    break;
                case Stage.ShopIntro:
                    UpdateShopIntro(dt);
                    break;
                case Stage.Shop:
                    UpdateShop(dt);
                    break;
            }

            UpdateGrinderVisuals(dt);
            AnimateHands(dt);
            ApplyCamera();
            AnimateCoins(dt);
            UpdateMoney(false);
            UpdateTutorialHand();
            UpdatePowerUp(dt);
        }

        private void SetStage(Stage s)
        {
            _stage = s;
            _stageTime = 0f;
        }

        // ================================================================== input

        private bool Pressed(RectTransform rt)
        {
            return rt != null && rt.gameObject.activeInHierarchy &&
                   RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition, null);
        }

        private void ReadInput(float dt)
        {
            if (Input.GetMouseButtonDown(0))
            {
                _lastMouse = Input.mousePosition;
                if (Pressed(_ctaButton))
                {
                    _uiGesture = true;
                    _flow.CtaPressed();
                    return;
                }

                if (HandleUiTap())
                {
                    _uiGesture = true;
                    return;
                }

                _uiGesture = false;
                _holding = true;
                _looking = false;
                _downPos = Input.mousePosition;
                _actUntil = Time.time + 0.45f;
            }

            if (!Input.GetMouseButton(0))
            {
                _holding = false;
                _uiGesture = false;
                _looking = false;
                return;
            }

            if (_uiGesture || !_holding) return;
            _actUntil = Time.time + 0.2f;
            Vector3 m = Input.mousePosition;
            Vector3 d = m - _lastMouse;
            _lastMouse = m;
            if (!CanLook()) return;
            float h = Mathf.Max(1f, Screen.height);
            if (!_looking)
            {
                // dead zone: a finger resting to punch / vacuum must not shake the view
                if ((m - _downPos).magnitude < h * 0.015f) return;
                _looking = true;
                _targetYaw = _yaw;
                _targetPitch = _pitch;
                return;
            }

            // FPS touch look: the view follows the finger (drag right → turn right, drag up → look up)
            _targetYaw += d.x / h * _lookSensitivity;
            _targetPitch = Mathf.Clamp(_targetPitch - d.y / h * _lookSensitivity * 0.75f, -30f, 45f);
            _lastLookTime = Time.time;
        }

        /// <summary>Eases the camera toward the swipe target (smooth on uneven touch event rates).</summary>
        private void SmoothLook(float dt)
        {
            if (!UserLooking)
            {
                _targetYaw = _yaw;
                _targetPitch = _pitch;
                return;
            }

            float k = 1f - Mathf.Exp(-18f * dt);
            _yaw = Mathf.LerpAngle(_yaw, _targetYaw, k);
            _pitch = Mathf.Lerp(_pitch, _targetPitch, k);
        }

        /// <summary>The player is swiping (or just did): automatic camera help stays out of the way.</summary>
        private bool UserLooking
        {
            get { return (_looking && _holding) || Time.time - _lastLookTime < 0.35f; }
        }

        private bool CanLook()
        {
            return _stage == Stage.Punch1 || _stage == Stage.Punch2 || _stage == Stage.Vacuum || _stage == Stage.ToGrinder;
        }

        private bool Acting { get { return _holding || Time.time < _actUntil; } }

        /// <summary>Stage buttons (vacuum slot, shop button, buy). True if the tap was used by UI.</summary>
        private bool HandleUiTap()
        {
            if (_stage == Stage.VacuumIntro && _vacuumSlot.gameObject.activeSelf && _stageTime > 0.6f && Pressed((RectTransform)_vacuumSlot.transform))
            {
                Play(_clickClip, 0.8f);
                EquipVacuum();
                return true;
            }

            if (_stage == Stage.ShopIntro && _shopButton.gameObject.activeSelf && Pressed(_shopButton))
            {
                Play(_clickClip, 0.8f);
                OpenShop();
                return true;
            }

            if (_stage == Stage.Shop)
            {
                if (_buyTime < 0f && _stageTime > 0.35f && Pressed(_buyButton)) Buy();
                return true; // the shop is modal
            }

            return Pressed((RectTransform)_fistSlot.transform) || Pressed((RectTransform)_vacuumSlot.transform) || Pressed(_shopButton);
        }

        // ================================================================== punching

        private void UpdatePunching(float dt)
        {
            _punchCooldown -= dt;
            if (_punchT >= 0f) return; // AnimateHands drives the swing and the impact

            if (_stage == Stage.Punch2 && _turnBackTime >= 0f)
            {
                // auto turn back to the wall after the shop
                float k = Mathf.Clamp01((Time.time - _turnBackTime) / 0.6f);
                _yaw = Mathf.LerpAngle(_yaw, 0f, k);
                _pitch = Mathf.Lerp(_pitch, 0f, k);
                if (k >= 1f) _turnBackTime = -1f;
                return;
            }

            if (!Acting) return;
            int x, y, z;
            Vector3 n;
            if (FindTarget(out x, out y, out z, out n))
            {
                if (_punchCooldown <= 0f) StartPunch(x, y, z, n);
                return;
            }

            Walk(Flat(_yaw), dt);
        }

        private static Vector3 Flat(float yaw)
        {
            float r = yaw * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
        }

        private bool FindTarget(out int x, out int y, out int z, out Vector3 n)
        {
            Vector3 eye = _camera.transform.position;
            Vector3 fwd = _camera.transform.forward;
            float dist;
            if (_wall.Raycast(eye, fwd, _reach, out x, out y, out z, out n, out dist)) return true;

            // auto aim: nearest cell in front that is within reach (clears the way to walk)
            Vector3 flat = Flat(_yaw);
            float best = float.MaxValue;
            int bx = -1, by = -1, bz = -1;
            int cx0, cy0, cz0, cx1, cy1, cz1;
            _wall.WorldToCell(eye - new Vector3(_reach, _reach, 0.2f), out cx0, out cy0, out cz0);
            _wall.WorldToCell(eye + new Vector3(_reach, _reach, _reach), out cx1, out cy1, out cz1);
            cx0 = Mathf.Max(0, cx0); cy0 = Mathf.Max(0, cy0); cz0 = Mathf.Max(0, cz0);
            cx1 = Mathf.Min(_wall.Nx - 1, cx1); cy1 = Mathf.Min(_wall.Ny - 1, cy1); cz1 = Mathf.Min(_wall.Nz - 1, cz1);
            for (int zz = cz0; zz <= cz1; zz++)
            {
                for (int yy = Mathf.Max(1, cy0); yy <= cy1; yy++)
                {
                    for (int xx = cx0; xx <= cx1; xx++)
                    {
                        if (!_wall.Solid(xx, yy, zz)) continue;
                        Vector3 c = _wall.CellCenter(xx, yy, zz);
                        Vector3 d = c - eye;
                        float len = d.magnitude;
                        if (len > _reach) continue;
                        Vector3 dn = d / len;
                        Vector3 dFlat = new Vector3(dn.x, 0f, dn.z);
                        float fl = dFlat.magnitude;
                        if (fl < 0.2f) continue;
                        float dot = Vector3.Dot(dFlat / fl, flat);
                        if (dot < 0.55f) continue;
                        float score = len + (1f - Vector3.Dot(dn, fwd)) * 1.6f;
                        if (score < best)
                        {
                            best = score;
                            bx = xx; by = yy; bz = zz;
                        }
                    }
                }
            }

            if (bx < 0)
            {
                n = Vector3.zero;
                return false;
            }

            x = bx; y = by; z = bz;
            Vector3 to = eye - _wall.CellCenter(x, y, z);
            if (Mathf.Abs(to.x) > Mathf.Abs(to.z) && !_wall.Solid(x + (to.x > 0 ? 1 : -1), y, z))
                n = new Vector3(Mathf.Sign(to.x), 0, 0);
            else
                n = new Vector3(0, 0, -1);
            return true;
        }

        private void StartPunch(int x, int y, int z, Vector3 n)
        {
            _tx = x; _ty = y; _tz = z; _tNormal = n;
            _punchT = 0f;
            _punchHitDone = false;
            _leftNext = !_leftNext;
            _punchCooldown = 1f / _punchRate;
            Play(_swingClip, 0.35f);
            if (!_firstPunchDone)
            {
                _firstPunchDone = true;
                _hintText.gameObject.SetActive(false);
                if (_wallHint != null) _wallHint.SetActive(false);
            }
        }

        private void PunchImpact()
        {
            _brokenList.Clear();
            Vector3 hitPos = _wall.CellCenter(_tx, _ty, _tz) + _tNormal * _wall.Cell * 0.5f;
            _wall.Punch(_tx, _ty, _tz, _tNormal, _area, _depth, _power, _brokenList);
            _fx.Impact(hitPos, _tNormal, _stage == Stage.Punch2 ? 1.6f : 1f);
            _shake = _stage == Stage.Punch2 ? 0.12f : 0.06f;
            Vector3 away = (_camera.transform.position - hitPos);
            away.y = 0f;
            away = away.normalized;
            for (int i = 0; i < _brokenList.Count; i++)
            {
                Vector4 b = _brokenList[i];
                _debris.Spawn(_wall.CellCenter((int)b.x, (int)b.y, (int)b.z), (int)b.w, away);
            }

            int count = _brokenList.Count;
            if (count == 0)
            {
                Play(_hitLightClip, 0.6f);
            }
            else
            {
                Play(_stage == Stage.Punch2 && count > 10 ? _breakBigClip : (_tz == 0 ? _breakStoneClip : _breakDirtClip), 0.8f);
                Play(_hitHeavyClip, 0.5f);
            }

            if (_stage == Stage.Punch1)
            {
                _broken1 += count;
                UpdateMission();
                if (_broken1 >= _target1) StartVacuumIntro();
            }
            else if (_stage == Stage.Punch2)
            {
                _broken2 += count;
                _cash += count * _cashPerBrick;
                for (int i = 0; i < Mathf.Min(count, 6); i++) SpawnCoin(hitPos);
                UpdateMission();
                if (_broken2 >= _target2) _flow.EndGame();
            }
        }

        private void Walk(Vector3 dir, float dt)
        {
            float r = 0.28f;
            Vector3 step = dir * _walkSpeed * dt;
            Vector3 p = _pos;
            Vector3 tryX = new Vector3(p.x + step.x, p.y, p.z);
            if (!Blocked(tryX, r)) p = tryX;
            Vector3 tryZ = new Vector3(p.x, p.y, p.z + step.z);
            if (!Blocked(tryZ, r)) p = tryZ;
            if ((p - _pos).sqrMagnitude > 1e-8f) _bob += dt * 9f;
            _pos = p;
        }

        private bool Blocked(Vector3 p, float r)
        {
            if (p.x < _roomX.x + r || p.x > _roomX.y - r || p.z < _roomMinZ || p.z > _wall.BackZ - r) return true;
            return _wall.BoxBlocked(new Vector3(p.x - r, 0.3f, p.z - r), new Vector3(p.x + r, 1.7f, p.z + r));
        }

        // ================================================================== vacuum

        private void StartVacuumIntro()
        {
            SetStage(Stage.VacuumIntro);
            _punchT = -1f;
            _missionGroup.SetActive(false);
            _newTool.SetActive(true);
            _newToolContent.localScale = Vector3.zero;
            Play(_unlockClip, 0.9f);
        }

        private void UpdateVacuumIntro(float dt)
        {
            // popup "NEW TOOL" (pop in, hold, fly to the slot), then the hand points at the slot
            if (_newTool.activeSelf)
            {
                _newToolRays.Rotate(0f, 0f, -40f * dt);
                float t = _stageTime;
                float s = t < 0.3f ? EaseOutBack(t / 0.3f) : 1f;
                _newToolContent.localScale = Vector3.one * s;
                if (t > 1.6f)
                {
                    _newTool.SetActive(false);
                    _vacuumSlot.gameObject.SetActive(true);
                    _vacuumSlot.transform.localScale = Vector3.one;
                    _stageTime = 0f;
                    _hintText.text = "TAP TO USE THE VACUUM";
                    _hintText.gameObject.SetActive(true);
                }

                return;
            }

            // the tutorial hand loops; the slot itself stays still
            _vacuumSlot.transform.localScale = Vector3.one;
        }

        private void EquipVacuum()
        {
            _vacuumSlot.transform.localScale = Vector3.one;
            SetSlot(false);
            _toolTarget = 1f;
            _vacuum.gameObject.SetActive(true);
            _vacuumTotal = _debris.Loose();
            _vacuumed = 0;
            _missionGroup.SetActive(true);
            _hintText.text = "HOLD TO VACUUM";
            SetStage(Stage.Vacuum);
            UpdateMission();
        }

        private void UpdateVacuum(float dt)
        {
            bool on = Acting;
            SetLoop(_vacuumLoop, on);
            _vacuumSwirl.gameObject.SetActive(on);
            int got;
            if (on)
            {
                _hintText.gameObject.SetActive(false);
                _vacuumSwirl.Rotate(0f, 0f, 720f * dt, Space.Self);
                _vacuumKick = Mathf.Sin(Time.time * 40f) * 0.006f;
                bool assist = !UserLooking;
                // look down at the bricks on the floor while vacuuming (only when the player is not swiping)
                if (assist) _pitch = Mathf.MoveTowards(_pitch, 30f, 45f * dt);
                got = _debris.Suck(_camera.transform.position, _camera.transform.forward, _nozzle.position, 2.8f, 45f, dt);

                // leftovers: turn toward the nearest brick (no swipe), walk if it is out of reach
                Vector3 p;
                if (_debris.NearestLoose(_pos, out p))
                {
                    Vector3 d = p - _pos;
                    d.y = 0f;
                    float want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                    if (assist && Mathf.Abs(Mathf.DeltaAngle(_yaw, want)) > 40f) _yaw = Mathf.MoveTowardsAngle(_yaw, want, 110f * dt);
                    if (d.magnitude > 2.0f) Walk(d.normalized, dt);
                }
            }
            else
            {
                got = _debris.Suck(_camera.transform.position, _camera.transform.forward, _nozzle.position, 0f, 0f, dt);
                _vacuumKick = 0f;
            }

            if (got > 0)
            {
                _vacuumed += got;
                UpdateMission();
            }

            if (_debris.Loose() == 0 && _stageTime > 0.5f && _vacuumed > 0 && !AnySucking())
            {
                SetLoop(_vacuumLoop, false);
                _vacuumSwirl.gameObject.SetActive(false);
                StartToGrinder();
            }
        }

        private bool AnySucking()
        {
            return _debris.IsSucking(); // pieces still in flight to the nozzle
        }

        // ================================================================== grinder

        private void StartToGrinder()
        {
            SetStage(Stage.ToGrinder);
            _grinderBeam.SetActive(true);
            _grinderArrow.gameObject.SetActive(true);
            _turnSign = 0;
            _hintText.gameObject.SetActive(true);
            UpdateMission();
            UpdateTurnHint();
        }

        /// <summary>
        /// Grinder not in front: big arrow + swipe hand toward it (right from the wall), hint "SWIPE RIGHT".
        /// Facing it: "HOLD TO WALK" (the 3D arrow above the grinder takes over).
        /// </summary>
        private void UpdateTurnHint()
        {
            Vector3 d = _grinder.position - _pos;
            float delta = Mathf.DeltaAngle(_yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
            int sign;
            if (Mathf.Abs(delta) < 30f) sign = 0;
            else if (delta > 0f || delta < -150f) sign = 1; // behind the player counts as "right"
            else sign = -1;
            if (sign != _turnSign)
            {
                _turnSign = sign;
                _hintText.text = sign == 0 ? "HOLD TO WALK TO THE GRINDER" : (sign > 0 ? "SWIPE RIGHT TO THE GRINDER" : "SWIPE LEFT TO THE GRINDER");
            }

            bool arrow = sign != 0;
            if (_offscreenArrow.gameObject.activeSelf != arrow) _offscreenArrow.gameObject.SetActive(arrow);
            if (!arrow) return;
            // arrow_down sprite points down: +90° points right, -90° left; it slides toward the turn side
            float slide = Mathf.PingPong(Time.time * 1.6f, 1f);
            _offscreenArrow.localRotation = Quaternion.Euler(0f, 0f, sign > 0 ? 90f : -90f);
            _offscreenArrow.anchoredPosition = new Vector2(sign * (170f + 90f * slide), 60f);
            _offscreenArrow.localScale = Vector3.one * 1.4f;
        }

        private void UpdateToGrinder(float dt)
        {
            Vector3 g = _grinder.position;
            Vector3 d = g - _pos;
            d.y = 0f;
            float dist = d.magnitude;
            float want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            if (Acting)
            {
                // a swipe turns the view itself; holding without swiping auto-turns toward the grinder
                if (!UserLooking)
                {
                    _yaw = Mathf.MoveTowardsAngle(_yaw, want, 200f * dt);
                    _pitch = Mathf.MoveTowards(_pitch, 18f, 40f * dt);
                }

                if (Mathf.Abs(Mathf.DeltaAngle(_yaw, want)) < 60f) WalkFree(d / Mathf.Max(0.01f, dist), dt);
            }

            if (dist < 1.3f)
            {
                SetStage(Stage.Grinding);
                _dumped = 0;
                _offscreenArrow.gameObject.SetActive(false);
                _grinderBeam.SetActive(false);
                _grinderArrow.gameObject.SetActive(false);
                _hintText.gameObject.SetActive(false);
                UpdateMission();
                return;
            }

            UpdateTurnHint();
        }

        /// <summary>Walk inside the room (not into the wall), used for the guided trip to the grinder.</summary>
        private void WalkFree(Vector3 dir, float dt)
        {
            Vector3 p = _pos + dir * _walkSpeed * dt;
            p.x = Mathf.Clamp(p.x, _roomX.x + 0.3f, _roomX.y - 0.3f);
            p.z = Mathf.Max(_roomMinZ, p.z);
            _pos = p;
            _bob += dt * 9f;
        }

        private void UpdateGrinding(float dt)
        {
            Vector3 d = _grinder.position - _pos;
            float want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            _yaw = Mathf.MoveTowardsAngle(_yaw, want, 160f * dt);
            _pitch = Mathf.MoveTowards(_pitch, 26f, 50f * dt);
            SetLoop(_grinderLoop, true);
            if (_stageTime < 0.35f) return;
            int landed = _debris.Dump(_nozzle.position, _hopper.position, 28f, dt, 4);
            if (landed > 0)
            {
                _dumped += landed;
                _cash += landed * _cashPerBrick;
                for (int i = 0; i < landed; i++) SpawnCoin(_hopper.position);
                Play(_dumpClip, 0.35f);
                UpdateMission();
            }

            if (_debris.Stored == 0 && !_debris.IsDumping())
            {
                SetLoop(_grinderLoop, false);
                _grinderBeam.SetActive(false);
                _grinderArrow.gameObject.SetActive(false);
                StartShopIntro();
            }
        }

        private void UpdateGrinderVisuals(float dt)
        {
            float target = _stage == Stage.Grinding ? 900f : 120f;
            _rotorSpin = Mathf.MoveTowards(_rotorSpin, target, 1500f * dt);
            _rotorA.Rotate(_rotorSpin * dt, 0f, 0f, Space.Self);
            _rotorB.Rotate(-_rotorSpin * dt, 0f, 0f, Space.Self);
            if (_grinderArrow.gameObject.activeSelf)
            {
                Vector3 p = _grinder.position + Vector3.up * (1.55f + 0.12f * Mathf.Sin(Time.time * 5f));
                _grinderArrow.position = p;
                Vector3 look = _camera.transform.position - p;
                look.y = 0f;
                if (look.sqrMagnitude > 0.001f) _grinderArrow.rotation = Quaternion.LookRotation(-look.normalized, Vector3.up);
            }
        }

        private void UpdateOffscreenArrow(Vector3 world)
        {
            Vector3 v = _camera.WorldToViewportPoint(world);
            bool on = v.z < 0f || v.x < 0.06f || v.x > 0.94f || v.y < 0.1f || v.y > 0.9f;
            _offscreenArrow.gameObject.SetActive(on);
            if (!on) return;
            Vector2 dir = new Vector2(v.x - 0.5f, v.y - 0.5f);
            if (v.z < 0f) dir = -dir;
            if (dir.sqrMagnitude < 1e-6f) dir = Vector2.right;
            dir.Normalize();
            Vector2 size = _canvasRect.rect.size;
            float hx = size.x * 0.5f - 120f, hy = size.y * 0.5f - 220f;
            float k = Mathf.Min(hx / Mathf.Max(0.001f, Mathf.Abs(dir.x)), hy / Mathf.Max(0.001f, Mathf.Abs(dir.y)));
            _offscreenArrow.anchoredPosition = dir * k;
            // arrow_down sprite points down (-Y): rotate so it points along dir
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
            _offscreenArrow.localRotation = Quaternion.Euler(0f, 0f, ang);
            _offscreenArrow.localScale = Vector3.one * (1f + 0.1f * Mathf.Sin(Time.time * 8f));
        }

        // ================================================================== shop

        private void StartShopIntro()
        {
            SetStage(Stage.ShopIntro);
            _missionGroup.SetActive(false);
            _shopButton.gameObject.SetActive(true);
            _hintText.text = "UPGRADE YOUR FISTS!";
            _hintText.gameObject.SetActive(true);
            Play(_unlockClip, 0.6f);
        }

        private void UpdateShopIntro(float dt)
        {
            // one pop-in when it appears, then still (only the tutorial hand loops)
            float s = _stageTime < 0.3f ? EaseOutBack(_stageTime / 0.3f) : 1f;
            _shopButton.localScale = Vector3.one * s;
        }

        private void OpenShop()
        {
            _shopButton.localScale = Vector3.one;
            _hintText.gameObject.SetActive(false);
            _shop.SetActive(true);
            _shopWindow.localScale = Vector3.zero;
            _buyLabel.text = "$" + _upgradePrice;
            _equipped.SetActive(false);
            _buyButton.gameObject.SetActive(true);
            _buyTime = -1f;
            SetStage(Stage.Shop);
        }

        private void UpdateShop(float dt)
        {
            float t = _stageTime;
            _shopWindow.localScale = Vector3.one * (t < 0.3f ? EaseOutBack(t / 0.3f) : 1f);
            _shopDim.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t / 0.2f) * 0.6f);
            if (_buyTime < 0f)
            {
                _buyButton.localScale = Vector3.one; // the tutorial hand loops, not the button
                return;
            }

            float k = Time.time - _buyTime;
            if (k > 1.1f)
            {
                // close the shop, swap to the upgraded fists, back to the wall
                _shop.SetActive(false);
                _shopButton.gameObject.SetActive(false);
                ApplyUpgrade();
                _turnBackTime = Time.time;
                SetStage(Stage.Punch2);
                _missionGroup.SetActive(true);
                UpdateMission();
            }
        }

        private void Buy()
        {
            _buyTime = Time.time;
            _cash = Mathf.Max(0, _cash - _upgradePrice);
            _buyButton.gameObject.SetActive(false);
            _equipped.SetActive(true);
            _equipped.transform.localScale = Vector3.one;
            Play(_buyClip, 0.9f);
            Play(_upgradeClip, 0.8f);
        }

        private void ApplyUpgrade()
        {
            _area = 5;
            _depth = 0;
            _power = 4;
            _punchRate = 3.4f;
            _handRFilter.sharedMesh = _boxerMeshR;
            _handLFilter.sharedMesh = _boxerMeshL;
            _handRRenderer.sharedMaterial = _boxerMaterial;
            _handLRenderer.sharedMaterial = _boxerMaterial;
            _handR.localScale = Vector3.one * _boxerScale;
            _handL.localScale = Vector3.one * _boxerScale;
            _handRBase += _boxerOffset;
            _handLBase += new Vector3(-_boxerOffset.x, _boxerOffset.y, _boxerOffset.z);
            _toolTarget = 0f;
            SetSlot(true);
            _vacuumSlot.gameObject.SetActive(true);
            _powerUp.SetActive(true);
            _powerUpTime = Time.time;
        }

        private void UpdatePowerUp(float dt)
        {
            if (_powerUpTime < 0f) return;
            float k = Time.time - _powerUpTime;
            Transform t = _powerUp.transform;
            t.localScale = Vector3.one * (k < 0.3f ? EaseOutBack(k / 0.3f) : 1f);
            if (k > 1.6f)
            {
                _powerUp.SetActive(false);
                _powerUpTime = -1f;
            }
        }

        // ================================================================== end

        private void OnRoundEnded()
        {
            SetStage(Stage.Ended);
            // EndGame() already ran (GameEnded sent); the card itself shows after the last smash settles
            _endShowAt = _flow.TimedOut ? 0f : 0.6f;
            _powerUp.SetActive(false);
            _powerUpTime = -1f;
            _holding = false;
            SetLoop(_vacuumLoop, false);
            SetLoop(_grinderLoop, false);
            _hintText.gameObject.SetActive(false);
            _hand.gameObject.SetActive(false);
            _shop.SetActive(false);
            _newTool.SetActive(false);
            _offscreenArrow.gameObject.SetActive(false);
            _endCash.text = "$" + _cash;
            _endCard.SetActive(false);
        }

        private void AnimateEndCard(float dt)
        {
            float t = _stageTime - _endShowAt;
            if (t < 0f) return;
            if (!_endCard.activeSelf)
            {
                _endCard.SetActive(true);
                _endPanel.localScale = Vector3.zero;
                Play(_upgradeClip, 0.8f);
            }

            _endPanel.localScale = Vector3.one * (t < 0.35f ? EaseOutBack(t / 0.35f) : 1f);
            _endButton.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(Time.time * 6f));
        }

        private void OnPauseChanged(bool paused)
        {
            for (int i = 0; i < _sfx.Length; i++) _sfx[i].mute = paused;
            _vacuumLoop.mute = paused;
            if (_music != null) _music.mute = paused;
            _grinderLoop.mute = paused;
        }

        // ================================================================== hands / camera

        private void AnimateHands(float dt)
        {
            _toolBlend = Mathf.MoveTowards(_toolBlend, _toolTarget, dt * 3f);
            float fistsDown = Mathf.Clamp01(_toolBlend * 2f);
            float vacUp = Mathf.Clamp01(_toolBlend * 2f - 1f);
            Vector3 sway = new Vector3(Mathf.Sin(_bob * 0.5f) * 0.012f, Mathf.Abs(Mathf.Sin(_bob * 0.5f)) * 0.012f + Mathf.Sin(Time.time * 2f) * 0.004f, 0f);
            Vector3 down = Vector3.down * 0.5f * fistsDown;

            Vector3 lOff = Vector3.zero, rOff = Vector3.zero;
            Quaternion lRot = Quaternion.identity, rRot = Quaternion.identity;
            if (_punchT >= 0f)
            {
                float dur = Mathf.Min(0.26f, 0.85f / _punchRate);
                _punchT += dt / dur;
                float k = _punchT;
                float ext = k < 0.4f ? EaseOut(k / 0.4f) : 1f - EaseInOut((k - 0.4f) / 0.6f);
                if (!_punchHitDone && k >= 0.4f)
                {
                    _punchHitDone = true;
                    PunchImpact();
                }

                Vector3 thrust = new Vector3(0f, 0.09f, 0.34f) * ext;
                if (_leftNext)
                {
                    lOff = thrust + new Vector3(0.1f, 0f, 0f) * ext;
                    lRot = Quaternion.Euler(-8f * ext, 10f * ext, 0f);
                }
                else
                {
                    rOff = thrust + new Vector3(-0.1f, 0f, 0f) * ext;
                    rRot = Quaternion.Euler(-8f * ext, -10f * ext, 0f);
                }

                if (_punchT >= 1f) _punchT = -1f;
            }

            _handL.localPosition = _handLBase + sway + down + lOff;
            _handR.localPosition = _handRBase + new Vector3(-sway.x, sway.y, 0f) + down + rOff;
            _handL.localRotation = _handLRot * lRot;
            _handR.localRotation = _handRRot * rRot;
            bool fistsVisible = fistsDown < 0.99f;
            if (_handL.gameObject.activeSelf != fistsVisible)
            {
                _handL.gameObject.SetActive(fistsVisible);
                _handR.gameObject.SetActive(fistsVisible);
            }

            if (_vacuum.gameObject.activeSelf || vacUp > 0f)
            {
                _vacuum.gameObject.SetActive(vacUp > 0.001f);
                _vacuum.localPosition = _vacuumBase + Vector3.down * 0.45f * (1f - EaseOut(vacUp)) + new Vector3(0f, _vacuumKick, -Mathf.Abs(_vacuumKick)) + sway;
            }
        }

        private void ApplyCamera()
        {
            _rig.position = new Vector3(_pos.x, _eyeHeight + Mathf.Sin(_bob) * 0.025f, _pos.z);
            _rig.rotation = Quaternion.Euler(0f, _yaw, 0f);
            Vector3 shake = Vector3.zero;
            if (_shake > 0f)
            {
                _shake = Mathf.Max(0f, _shake - Time.deltaTime);
                float a = _shake * 0.35f;
                shake = new Vector3(Random.Range(-a, a), Random.Range(-a, a), 0f);
            }

            _camera.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            _camera.transform.localPosition = shake;
        }

        private void UpdateFov()
        {
            if (Screen.height <= 0) return;
            float aspect = Screen.width / (float)Screen.height;
            if (Mathf.Abs(aspect - _lastAspect) < 0.001f) return;
            _lastAspect = aspect;
            if (aspect >= 1f)
            {
                _camera.fieldOfView = _landscapeVFov;
            }
            else
            {
                float v = 2f * Mathf.Atan(Mathf.Tan(_portraitHFov * 0.5f * Mathf.Deg2Rad) / aspect) * Mathf.Rad2Deg;
                _camera.fieldOfView = Mathf.Clamp(v, 60f, 82f);
            }
        }

        // ================================================================== HUD

        private void SetSlot(bool fists)
        {
            _fistSlot.sprite = fists ? _slotSelected : _slotNormal;
            _vacuumSlot.sprite = fists ? _slotNormal : _slotSelected;
        }

        private void UpdateMission()
        {
            string text;
            float progress;
            switch (_stage)
            {
                case Stage.Vacuum:
                    text = "Vacuum bricks " + Mathf.Min(_vacuumed, _vacuumTotal) + "/" + _vacuumTotal;
                    progress = _vacuumTotal > 0 ? _vacuumed / (float)_vacuumTotal : 0f;
                    break;
                case Stage.ToGrinder:
                case Stage.Grinding:
                    text = "Drop the bricks into the grinder " + Mathf.Min(_dumped, _vacuumed) + "/" + _vacuumed;
                    progress = _vacuumed > 0 ? _dumped / (float)_vacuumed : 0f;
                    break;
                case Stage.Punch2:
                    text = "Smash the wall " + Mathf.Min(_broken2, _target2) + "/" + _target2;
                    progress = _broken2 / (float)Mathf.Max(1, _target2);
                    break;
                default:
                    text = "Break bricks " + Mathf.Min(_broken1, _target1) + "/" + _target1;
                    progress = _broken1 / (float)Mathf.Max(1, _target1);
                    break;
            }

            _missionText.text = text;
            _missionFill.localScale = new Vector3(Mathf.Clamp01(progress), 1f, 1f);
        }

        private void UpdateMoney(bool snap)
        {
            float target = _cash;
            if (snap) _cashShown = target;
            else _cashShown = Mathf.MoveTowards(_cashShown, target, Mathf.Max(60f, Mathf.Abs(target - _cashShown) * 6f) * Time.deltaTime);
            _moneyText.text = Mathf.RoundToInt(_cashShown).ToString();
        }

        private void SpawnCoin(Vector3 world)
        {
            int i = _nextCoin;
            _nextCoin = (_nextCoin + 1) % _coins.Length;
            Vector3 v = _camera.WorldToViewportPoint(world);
            Vector2 size = _canvasRect.rect.size;
            _coinFrom[i] = new Vector2((v.x - 0.5f) * size.x, (v.y - 0.5f) * size.y) + new Vector2(Random.Range(-60f, 60f), Random.Range(-40f, 60f));
            _coinT[i] = 0f;
            _coins[i].gameObject.SetActive(true);
            _coins[i].anchoredPosition = _coinFrom[i];
        }

        private void AnimateCoins(float dt)
        {
            Vector2 size = _canvasRect.rect.size;
            // money icon position in canvas-centred coordinates
            Vector2 target = (Vector2)_canvasRect.InverseTransformPoint(_moneyIcon.position);
            for (int i = 0; i < _coins.Length; i++)
            {
                if (_coinT[i] < 0f) continue;
                _coinT[i] += dt / 0.55f;
                float k = _coinT[i];
                if (k >= 1f)
                {
                    _coinT[i] = -1f;
                    _coins[i].gameObject.SetActive(false);
                    if ((i & 3) == 0) Play(_cashClip, 0.4f);
                    _moneyIcon.localScale = Vector3.one * 1.2f;
                    continue;
                }

                float e = EaseIn(k);
                Vector2 p = Vector2.Lerp(_coinFrom[i], target, e) + new Vector2(0f, Mathf.Sin(k * Mathf.PI) * 120f);
                _coins[i].anchoredPosition = p;
                _coins[i].localScale = Vector3.one * Mathf.Lerp(1.1f, 0.7f, k);
            }

            _moneyIcon.localScale = Vector3.MoveTowards(_moneyIcon.localScale, Vector3.one, dt * 2f);
        }

        /// <summary>The tutorial hand: hold hint on the wall, then the vacuum slot, the shop button and BUY.</summary>
        private void UpdateTutorialHand()
        {
            RectTransform target = null;
            bool hold = false;
            bool swipe = false;
            switch (_stage)
            {
                case Stage.Punch1:
                    hold = !_firstPunchDone;
                    break;
                case Stage.VacuumIntro:
                    if (_vacuumSlot.gameObject.activeSelf && !_newTool.activeSelf) target = (RectTransform)_vacuumSlot.transform;
                    break;
                case Stage.Vacuum:
                    hold = _vacuumed == 0 && !Acting;
                    break;
                case Stage.ToGrinder:
                    if (_turnSign != 0) swipe = !UserLooking;
                    else hold = !Acting && _stageTime > 0.2f;
                    break;
                case Stage.ShopIntro:
                    target = _shopButton;
                    break;
                case Stage.Shop:
                    if (_buyTime < 0f && _stageTime > 0.3f) target = _buyButton;
                    break;
            }

            bool show = target != null || hold || swipe;
            if (_hand.gameObject.activeSelf != show) _hand.gameObject.SetActive(show);
            if (!show) return;
            float tap = Mathf.PingPong(Time.time * 2.2f, 1f);
            if (target != null)
            {
                // fingertip (the hand's pivot) on the button's centre; the tap is a scale pulse around the fingertip
                _hand.position = target.TransformPoint(target.rect.center);
                _hand.localScale = Vector3.one * (1f - 0.12f * tap);
            }
            else if (swipe)
            {
                // finger drags across the screen toward the turn side, then restarts
                float k = Mathf.Repeat(Time.time * 0.9f, 1f);
                float x = Mathf.Lerp(-220f, 260f, EaseInOut(Mathf.Clamp01(k / 0.75f))) * _turnSign;
                _hand.anchoredPosition = new Vector2(x, -260f);
                _hand.localScale = Vector3.one * (k < 0.08f || k > 0.85f ? 1f : 0.9f);
            }
            else
            {
                _hand.anchoredPosition = new Vector2(40f, -260f);
                _hand.localScale = Vector3.one * (1f - 0.15f * tap);
            }
        }

        // ================================================================== audio

        private void Play(AudioClip clip, float volume)
        {
            if (clip == null || _sfx.Length == 0) return;
            AudioSource s = _sfx[_sfxIndex];
            _sfxIndex = (_sfxIndex + 1) % _sfx.Length;
            s.PlayOneShot(clip, volume);
        }

        private static void SetLoop(AudioSource s, bool on)
        {
            if (s == null) return;
            if (on && !s.isPlaying) s.Play();
            else if (!on && s.isPlaying) s.Stop();
        }

        // ================================================================== easing

        private static float EaseOut(float t) { t = Mathf.Clamp01(t); return 1f - (1f - t) * (1f - t); }
        private static float EaseIn(float t) { t = Mathf.Clamp01(t); return t * t; }
        private static float EaseInOut(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

        private static float EaseOutBack(float t)
        {
            t = Mathf.Clamp01(t);
            const float c1 = 1.70158f, c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }
    }
}
