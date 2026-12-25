using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MineOres
{
    /// <summary>
    /// Mine Ores playable (first person, in a voxel cave).
    /// 1. Touch and hold a block to mine it (hand + "TOUCH AND HOLD" tutorial on the first ore).
    ///    Drag to look around, joystick (bottom-left) to walk.
    /// 2. Exposed ore faces glow and sparkle. Breaking an ore: colour flash, particles, icon flies to the
    ///    hotbar, sounds; the first ore of every colour pops a "NEW ORE!" banner.
    /// 3. When all 4 colours (white silver, yellow gold, green emerald, red ruby) reach the goal → BOMB button.
    ///    Tap → the bomb flies into the wall, beeps and blows up a big hole; every ore in it is collected.
    /// 4. After the blast, or when the timer (120 s) runs out → end card + LifeCycle.GameEnded().
    ///    The next tap on the screen opens the store.
    /// Critical flow runs from Update (no tweens) — see Luna pitfalls.
    /// </summary>
    public class MineOresGame : MonoBehaviour
    {
        private enum State { Play, Blast, Pause, End }

        [LunaPlaygroundField("Game Time (seconds)")] [SerializeField]
        private float _gameTime = 120f;

        [LunaPlaygroundField("Ores Per Colour Before Bomb")] [SerializeField]
        private int _orePerColor = 3;

        [LunaPlaygroundField("Mining Speed")] [SerializeField]
        private float _mineSpeed = 1f;

        [SerializeField] private float _pauseBeforeEndcard = 2.2f;
        [SerializeField] private float _reach = 7f;
        [SerializeField] private float _stoneTime = 0.45f;
        [SerializeField] private float _dirtTime = 0.3f;
        [SerializeField] private float _oreTime = 0.55f;
        [SerializeField] private float _swingPeriod = 0.24f;
        [SerializeField] private float _blastRadius = 4.3f;

        [Header("World")]
        [SerializeField] private MineCave _cave;
        [SerializeField] private Camera _camera;
        // draws only the pickaxe (own layer) on top of the world so it never clips into walls
        [SerializeField] private Camera _viewModelCamera;
        [SerializeField] private Vector3 _spawn = new Vector3(8.5f, 3f, 18.5f);
        [SerializeField] private float _spawnYaw = 90f;
        [SerializeField] private float _spawnPitch = 8f;
        [SerializeField] private Vector2 _tutorialCellXZ;
        [SerializeField] private int _tutorialCellY;
        [SerializeField] private float _moveSpeed = 4f;
        [SerializeField] private float _lookSpeed = 140f;
        [SerializeField] private float _portraitFov = 72f;
        [SerializeField] private float _landscapeFov = 58f;
        [SerializeField] private Transform _pickaxe;
        [SerializeField] private Vector3 _pickaxeViewport = new Vector3(0.84f, 0.1f, 0.75f);
        [SerializeField] private Transform _selectFrame;
        [SerializeField] private MeshFilter _crack;
        [SerializeField] private Material _glowMaterial;
        [SerializeField] private Material _sparkleMaterial;
        [SerializeField] private int _sparkleCount = 22;
        [SerializeField] private float _sparkleRange = 14f;
        [SerializeField] private Transform _breakFlash;
        [SerializeField] private Transform _bombObject;
        // index = block id (0 unused)
        [SerializeField] private ParticleSystem[] _breakFx;
        [SerializeField] private ParticleSystem[] _explosionFx;

        [Header("UI")]
        [SerializeField] private RectTransform _canvasRect;
        [SerializeField] private GameObject _hud;
        [SerializeField] private RectTransform _hand;
        // centre crosshair: tapping/holding anywhere mines the block under it
        [SerializeField] private Image _crosshair;
        [SerializeField] private RectTransform _tutorialLabel;
        [SerializeField] private RectTransform _mineBar;
        [SerializeField] private Image _mineBarFill;
        [SerializeField] private TMPro.TMP_Text _objectiveText;
        [SerializeField] private TMPro.TMP_Text _timerText;
        [SerializeField] private RectTransform[] _slots;
        [SerializeField] private Image[] _slotIcons;
        [SerializeField] private TMPro.TMP_Text[] _slotCounts;
        [SerializeField] private GameObject[] _slotChecks;
        [SerializeField] private Image[] _slotGlows;
        [SerializeField] private RectTransform _joystickBase;
        [SerializeField] private RectTransform _joystickKnob;
        [SerializeField] private float _joystickRadius = 110f;
        [SerializeField] private RectTransform _flyRoot;
        [SerializeField] private Image _flyIconTemplate;
        [SerializeField] private TMPro.TMP_Text _floatTextTemplate;
        [SerializeField] private Sprite[] _oreSprites; // silver, gold, emerald, ruby
        [SerializeField] private string[] _oreNames = { "SILVER", "GOLD", "EMERALD", "RUBY" };
        [SerializeField] private RectTransform _newOrePopup;
        [SerializeField] private RectTransform _newOreRays;
        [SerializeField] private Image _newOreIcon;
        [SerializeField] private TMPro.TMP_Text _newOreName;
        [SerializeField] private Image _screenFlash;
        [SerializeField] private RectTransform _bombButton;
        [SerializeField] private RectTransform _bombRays;
        [SerializeField] private RectTransform _bombHand;
        [SerializeField] private Button _installButton;
        [SerializeField] private GameObject _endcard;
        [SerializeField] private RectTransform[] _endcardButtons;
        [SerializeField] private RectTransform[] _endcardRays;
        [SerializeField] private RectTransform[] _endcardHands;
        // 4 per end card layout (silver, gold, emerald, ruby)
        [SerializeField] private TMPro.TMP_Text[] _endcardCounts;

        [Header("Audio")]
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _sfx;
        [SerializeField] private AudioClip _swingClip;
        [SerializeField] private AudioClip _hitStoneClip;
        [SerializeField] private AudioClip _hitDirtClip;
        [SerializeField] private AudioClip _hitMetalClip;
        [SerializeField] private AudioClip _hitGemClip;
        [SerializeField] private AudioClip _cantMineClip;
        [SerializeField] private AudioClip _collectClip;
        [SerializeField] private AudioClip _newOreClip;
        [SerializeField] private AudioClip _bombReadyClip;
        [SerializeField] private AudioClip _beepClip;
        [SerializeField] private AudioClip _explodeClip;
        [SerializeField] private AudioClip _winClip;

        private const float PlayerRadius = 0.28f;
        private const float PlayerHeight = 1.7f;
        private const float EyeHeight = 1.55f;

        private State _state = State.Play;
        private bool _gameEndedSent;
        private float _timeLeft;
        private float _stateTime;
        private float _startTime;
        private float _endcardShownTime;
        private float _lastInputTime;

        // player
        private Vector3 _feet;
        private float _eyeY;
        private float _velY;
        private bool _grounded;
        private float _yaw, _pitch;
        private float _shake;
        private float _walkBob;

        // input
        private bool _usedTouch;
        private int _joyFinger = -100;
        private int _lookFinger = -100;
        private Vector2 _lookStart, _lookLast, _lookPos;
        private bool _lookDragged;
        private Vector2 _joyVector;
        private Vector2 _joyCenter;
        private bool _movedOnce;

        // mining
        private bool _mining;
        private int _tx = -1, _ty = -1, _tz = -1;
        private float _progress;
        private float _swingTime;
        private float _nextHit;
        private int _crackStage = -1;
        private Mesh _crackMesh;
        private readonly MineCave.Builder _builder = new MineCave.Builder();
        private bool _tutorialDone;
        private Vector3 _pickaxeBaseEuler;

        // ores
        private readonly int[] _counts = new int[4];
        private readonly int[] _pending = new int[4];
        private readonly bool[] _found = new bool[4];
        private bool _bombReady;
        private float _bombReadyTime;
        private readonly List<FlyIcon> _flying = new List<FlyIcon>();
        private readonly List<Image> _flyPool = new List<Image>();
        private readonly List<FloatText> _floats = new List<FloatText>();
        private readonly List<TMPro.TMP_Text> _floatPool = new List<TMPro.TMP_Text>();
        private readonly float[] _slotPunch = new float[4];
        private Vector3[] _slotBaseScales;
        private readonly Queue<int> _popupQueue = new Queue<int>();
        private int _popupOre = -1;
        private float _popupStart;
        private float _flashStart = -10f;
        private Color _flashColor;
        private float _flashStrength;
        private Material _breakFlashMat;
        private float _breakFlashStart = -10f;
        private Color _breakFlashColor;

        // sparkles
        private Transform[] _sparkles;
        private Mesh[] _sparkleMeshes;
        private float[] _sparkleStart;
        private float[] _sparkleLife;

        // bomb
        private Vector3 _bombFrom, _bombTo;
        private int _beeps;

        // base values (authored in the scene)
        private Vector3 _handBaseScale = Vector3.one;
        private Vector3 _popupBaseScale = Vector3.one;
        private Vector3 _bombBaseScale = Vector3.one;
        private Vector3 _bombHandBaseScale = Vector3.one;
        private Vector3 _frameBaseScale = Vector3.one;
        private Vector3[] _endButtonBaseScales;
        private Vector3[] _endHandBaseScales;

        private class FlyIcon
        {
            public Image Img;
            public int Ore;
            public Vector2 From;
            public float Start;
            public float Duration;
        }

        private class FloatText
        {
            public TMPro.TMP_Text Text;
            public Vector3 World;
            public float Start;
        }

        // ================================================================== lifecycle

        private void Awake()
        {
            if (_camera == null) _camera = Camera.main;
            if (_hand != null) _handBaseScale = _hand.localScale;
            if (_newOrePopup != null) _popupBaseScale = _newOrePopup.localScale;
            if (_bombButton != null) _bombBaseScale = _bombButton.localScale;
            if (_bombHand != null) _bombHandBaseScale = _bombHand.localScale;
            if (_selectFrame != null) _frameBaseScale = _selectFrame.localScale;
            if (_pickaxe != null) _pickaxeBaseEuler = _pickaxe.localEulerAngles;
            _endButtonBaseScales = BaseScales(_endcardButtons);
            _endHandBaseScales = BaseScales(_endcardHands);
            _slotBaseScales = BaseScales(_slots);
        }

        private void Start()
        {
            _timeLeft = _gameTime;
            _orePerColor = Mathf.Max(1, _orePerColor);
            _mineSpeed = Mathf.Max(0.1f, _mineSpeed);
            _feet = _spawn;
            _eyeY = _feet.y + EyeHeight;
            _yaw = _spawnYaw;
            _pitch = _spawnPitch;
            AimAtTutorialOre();
            _startTime = Time.time;
            _lastInputTime = Time.time;

            _crackMesh = new Mesh();
            if (_crack != null)
            {
                _crack.sharedMesh = _crackMesh;
                _crack.gameObject.SetActive(false);
            }

            if (_breakFlash != null)
            {
                var r = _breakFlash.GetComponent<Renderer>();
                if (r != null)
                {
                    _breakFlashMat = new Material(r.sharedMaterial);
                    r.sharedMaterial = _breakFlashMat;
                }

                _breakFlash.gameObject.SetActive(false);
            }

            if (_bombObject != null) _bombObject.gameObject.SetActive(false);
            if (_installButton != null) _installButton.onClick.AddListener(OnInstallButton);
            if (_endcard != null) _endcard.SetActive(false);
            if (_hud != null) _hud.SetActive(true);
            if (_newOrePopup != null) _newOrePopup.gameObject.SetActive(false);
            if (_bombButton != null) _bombButton.gameObject.SetActive(false);
            if (_mineBar != null) _mineBar.gameObject.SetActive(false);
            if (_flyIconTemplate != null) _flyIconTemplate.gameObject.SetActive(false);
            if (_floatTextTemplate != null) _floatTextTemplate.gameObject.SetActive(false);
            if (_screenFlash != null) _screenFlash.gameObject.SetActive(false);
            if (_music != null) _music.Play();

            CreateSparkles();
            UpdateSlots();
            UpdateCamera();
        }

        private void Update()
        {
            float now = Time.time;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            switch (_state)
            {
                case State.Play:
                    _timeLeft -= dt;
                    HandleInput(dt);
                    UpdateMining(dt);
                    if (_timeLeft <= 0f)
                    {
                        _timeLeft = 0f;
                        ShowEndcard();
                    }

                    break;

                case State.Blast:
                    UpdateBomb(now);
                    break;

                case State.Pause:
                    if (now - _stateTime >= _pauseBeforeEndcard && _flying.Count == 0) ShowEndcard();
                    else if (now - _stateTime >= _pauseBeforeEndcard + 1.5f) ShowEndcard();
                    break;

                case State.End:
                    if (Input.GetMouseButtonDown(0) && now - _endcardShownTime > 0.3f) OpenStore();
                    AnimateEndcard(now);
                    break;
            }

            if (_state != State.Play) StopMiningVisuals();
            MovePlayer(dt);
            UpdateCamera();
            UpdatePickaxe(now);
            UpdateGlow(now);
            UpdateSparkles(now);
            UpdateBreakFlash(now);
            UpdateFlying(now);
            UpdateFloats(now);
            UpdatePopup(now);
            UpdateScreenFlash(now);
            UpdateSlotPunch(dt);
            UpdateTutorial(now);
            UpdateCrosshair(now);
            UpdateBombButton(now);
            UpdateTimer();
        }

        // ================================================================== input

        private void HandleInput(float dt)
        {
            if (Input.touchCount > 0)
            {
                _usedTouch = true;
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch t = Input.GetTouch(i);
                    int phase = t.phase == TouchPhase.Began ? 0 : (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled ? 2 : 1);
                    Pointer(t.fingerId, t.position, phase);
                }
            }
            else if (!_usedTouch)
            {
                Vector2 pos = Input.mousePosition;
                if (Input.GetMouseButtonDown(0)) Pointer(-1, pos, 0);
                else if (Input.GetMouseButton(0)) Pointer(-1, pos, 1);
                else if (Input.GetMouseButtonUp(0)) Pointer(-1, pos, 2);
            }
            else
            {
                // all touches gone
                ReleaseJoystick();
                _lookFinger = -100;
            }
        }

        private void Pointer(int id, Vector2 pos, int phase)
        {
            if (phase == 0)
            {
                _lastInputTime = Time.time;
                if (IsOver(_installButton != null ? (RectTransform)_installButton.transform : null, pos)) return;
                if (_bombReady && _bombButton != null && _bombButton.gameObject.activeInHierarchy && IsOver(_bombButton, pos, 1.4f))
                {
                    ThrowBomb();
                    return;
                }

                if (_joyFinger == -100 && InJoystickZone(pos))
                {
                    _joyFinger = id;
                    _joyCenter = ScreenOf(_joystickBase);
                    UpdateJoystick(pos);
                    return;
                }

                if (_lookFinger == -100)
                {
                    _lookFinger = id;
                    _lookStart = pos;
                    _lookLast = pos;
                    _lookPos = pos;
                    _lookDragged = false;
                }

                return;
            }

            if (id == _joyFinger)
            {
                if (phase == 2)
                {
                    ReleaseJoystick();
                }
                else
                {
                    UpdateJoystick(pos);
                }

                _lastInputTime = Time.time;
                return;
            }

            if (id == _lookFinger)
            {
                _lastInputTime = Time.time;
                if (phase == 2)
                {
                    _lookFinger = -100;
                    return;
                }

                _lookPos = pos;
                if (!_lookDragged && (pos - _lookStart).magnitude > Screen.height * 0.025f)
                {
                    _lookDragged = true;
                    _lookLast = pos;
                }

                if (_lookDragged)
                {
                    Vector2 d = pos - _lookLast;
                    _lookLast = pos;
                    float k = _lookSpeed / Mathf.Max(1f, Screen.height);
                    _yaw += d.x * k;
                    _pitch = Mathf.Clamp(_pitch - d.y * k, -70f, 70f);
                }
            }
        }

        private void ReleaseJoystick()
        {
            _joyFinger = -100;
            _joyVector = Vector2.zero;
            if (_joystickKnob != null) _joystickKnob.anchoredPosition = Vector2.zero;
        }

        private bool InJoystickZone(Vector2 pos)
        {
            if (_joystickBase == null || !_joystickBase.gameObject.activeInHierarchy) return false;
            Vector2 c = ScreenOf(_joystickBase);
            float r = _joystickRadius * CanvasToScreen() * 1.7f;
            return (pos - c).magnitude <= r;
        }

        private void UpdateJoystick(Vector2 pos)
        {
            float r = _joystickRadius * CanvasToScreen();
            Vector2 d = pos - _joyCenter;
            if (d.magnitude > r) d = d.normalized * r;
            _joyVector = r > 0f ? d / r : Vector2.zero;
            if (_joystickKnob != null) _joystickKnob.anchoredPosition = _joyVector * _joystickRadius;
            if (_joyVector.magnitude > 0.2f) _movedOnce = true;
        }

        // ================================================================== player

        private void MovePlayer(float dt)
        {
            if (_cave == null) return;
            Vector3 fwd = Quaternion.Euler(0f, _yaw, 0f) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0f, _yaw, 0f) * Vector3.right;
            Vector2 joy = _state == State.Play ? _joyVector : Vector2.zero;
            Vector3 move = (fwd * joy.y + right * joy.x) * _moveSpeed * dt;
            if (move.sqrMagnitude > 0f) _walkBob += move.magnitude * 3f;

            TryMoveAxis(new Vector3(move.x, 0f, 0f));
            TryMoveAxis(new Vector3(0f, 0f, move.z));

            // gravity (sub-stepped so a fast fall never tunnels)
            _velY = Mathf.Max(_velY - 22f * dt, -14f);
            float dy = _velY * dt;
            _grounded = false;
            int steps = Mathf.CeilToInt(Mathf.Abs(dy) / 0.2f);
            for (int i = 0; i < steps; i++)
            {
                Vector3 p = _feet + new Vector3(0f, dy / steps, 0f);
                if (Collides(p))
                {
                    if (dy < 0f)
                    {
                        _grounded = true;
                        float snap = Mathf.Floor(p.y) + 1f;
                        Vector3 s = new Vector3(_feet.x, snap, _feet.z);
                        if (!Collides(s) && snap <= _feet.y + 0.01f) _feet = s;
                    }

                    _velY = 0f;
                    break;
                }

                _feet = p;
            }

            _eyeY = Mathf.Lerp(_eyeY, _feet.y + EyeHeight, 1f - Mathf.Exp(-14f * dt));
        }

        private void TryMoveAxis(Vector3 delta)
        {
            if (delta.sqrMagnitude <= 0f) return;
            Vector3 p = _feet + delta;
            if (!Collides(p))
            {
                _feet = p;
                return;
            }

            // auto step up one block (like the reference)
            Vector3 up = p + new Vector3(0f, 1.02f, 0f);
            if (_grounded && !Collides(up) && !Collides(_feet + new Vector3(0f, 1.02f, 0f))) _feet = up;
        }

        private bool Collides(Vector3 feet)
        {
            int x0 = Mathf.FloorToInt(feet.x - PlayerRadius), x1 = Mathf.FloorToInt(feet.x + PlayerRadius);
            int y0 = Mathf.FloorToInt(feet.y + 0.001f), y1 = Mathf.FloorToInt(feet.y + PlayerHeight);
            int z0 = Mathf.FloorToInt(feet.z - PlayerRadius), z1 = Mathf.FloorToInt(feet.z + PlayerRadius);
            for (int y = y0; y <= y1; y++)
            for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++)
            {
                if (_cave.IsSolid(x, y, z)) return true;
            }

            return false;
        }

        private void UpdateCamera()
        {
            if (_camera == null) return;
            _camera.fieldOfView = Screen.width > Screen.height ? _landscapeFov : _portraitFov;
            if (_viewModelCamera != null) _viewModelCamera.fieldOfView = _camera.fieldOfView;
            Vector3 pos = new Vector3(_feet.x, _eyeY, _feet.z);
            if (_shake > 0f)
            {
                pos += new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * _shake * 0.12f;
                _shake = Mathf.Max(0f, _shake - Time.deltaTime * 2.5f);
            }

            _camera.transform.position = pos;
            _camera.transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        private void UpdatePickaxe(float now)
        {
            if (_pickaxe == null || _camera == null) return;
            // keep the pickaxe in the bottom-right corner of any screen shape
            Vector3 world = _camera.ViewportToWorldPoint(_pickaxeViewport);
            Vector3 local = _camera.transform.InverseTransformPoint(world);
            float bob = Mathf.Sin(_walkBob) * 0.02f;
            float swing = 0f;
            if (_mining)
            {
                float ph = (_swingTime % _swingPeriod) / _swingPeriod;
                swing = ph < 0.45f ? Mathf.Sin(ph / 0.45f * Mathf.PI * 0.5f) : Mathf.Cos((ph - 0.45f) / 0.55f * Mathf.PI * 0.5f);
            }

            _pickaxe.localPosition = local + new Vector3(-swing * 0.06f, bob - swing * 0.05f, swing * 0.08f);
            _pickaxe.localEulerAngles = _pickaxeBaseEuler + new Vector3(swing * 55f, -swing * 10f, 0f);
        }

        // ================================================================== mining

        private void UpdateMining(float dt)
        {
            bool holding = _lookFinger != -100;
            if (!holding || _camera == null)
            {
                StopMiningVisuals();
                return;
            }

            int x, y, z;
            Vector3 n;
            if (!CrosshairTarget(out x, out y, out z, out n))
            {
                StopMiningVisuals();
                return;
            }

            if (x != _tx || y != _ty || z != _tz)
            {
                _tx = x;
                _ty = y;
                _tz = z;
                _progress = 0f;
                _crackStage = -1;
                _nextHit = _swingTime + _swingPeriod * 0.45f;
            }

            _mining = true;
            _swingTime += dt;
            int id = _cave.Get(x, y, z);
            Vector3 center = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f);
            if (_selectFrame != null)
            {
                if (!_selectFrame.gameObject.activeSelf) _selectFrame.gameObject.SetActive(true);
                _selectFrame.position = center;
                _selectFrame.localScale = _frameBaseScale;
            }

            if (_swingTime >= _nextHit)
            {
                _nextHit += _swingPeriod;
                OnPickaxeHit(id, center, n);
            }

            if (id == MineCave.Obsidian)
            {
                ShowMineBar(center, 0f);
                return;
            }

            _progress += dt * _mineSpeed / HardnessOf(id);
            int stage = Mathf.Clamp((int)(_progress * 5f), 0, 4);
            if (stage != _crackStage)
            {
                _crackStage = stage;
                _builder.Clear();
                _builder.AddCube(new Vector3(x, y, z), 9 + stage, 1.012f);
                _builder.ToMesh(_crackMesh);
                if (_crack != null && !_crack.gameObject.activeSelf) _crack.gameObject.SetActive(true);
            }

            ShowMineBar(center, _progress);
            if (_progress >= 1f) BreakBlock(x, y, z, id);
        }

        /// <summary>Block under the centre crosshair (within reach).</summary>
        private bool CrosshairTarget(out int x, out int y, out int z, out Vector3 n)
        {
            x = y = z = 0;
            n = Vector3.zero;
            if (_camera == null || _cave == null) return false;
            Transform ct = _camera.transform;
            return _cave.Raycast(ct.position, ct.forward, _reach, out x, out y, out z, out n);
        }

        /// <summary>Start looking straight at the tutorial ore so it sits under the crosshair.</summary>
        private void AimAtTutorialOre()
        {
            if (_tutorialCellY <= 0) return;
            Vector3 eye = _feet + Vector3.up * EyeHeight;
            Vector3 cell = new Vector3(_tutorialCellXZ.x + 0.5f, _tutorialCellY + 0.5f, _tutorialCellXZ.y + 0.5f);
            Vector3 d = (cell - eye).normalized;
            _yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            _pitch = -Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f)) * Mathf.Rad2Deg;
        }

        /// <summary>Crosshair grows a bit when it points at a glowing ore in reach (colour stays as authored).</summary>
        private void UpdateCrosshair(float now)
        {
            if (_crosshair == null) return;
            int x, y, z;
            Vector3 n;
            float s = 1f;
            if (_state == State.Play && CrosshairTarget(out x, out y, out z, out n) && MineCave.IsOre(_cave.Get(x, y, z)))
            {
                s = 1.15f + Mathf.Sin(now * 8f) * 0.06f;
            }

            _crosshair.rectTransform.localScale = new Vector3(s, s, 1f);
        }

        private float HardnessOf(int id)
        {
            if (id == MineCave.Dirt) return _dirtTime;
            if (MineCave.IsOre(id)) return _oreTime;
            return _stoneTime;
        }

        private void OnPickaxeHit(int id, Vector3 center, Vector3 normal)
        {
            if (id == MineCave.Obsidian)
            {
                PlaySfx(_cantMineClip);
                _shake = Mathf.Max(_shake, 0.25f);
                return;
            }

            AudioClip clip = _hitStoneClip;
            if (id == MineCave.Dirt) clip = _hitDirtClip;
            else if (id == MineCave.Silver || id == MineCave.Gold) clip = _hitMetalClip;
            else if (id == MineCave.Emerald || id == MineCave.Ruby) clip = _hitGemClip;
            PlaySfx(clip);
            EmitAt(id, center + normal * 0.5f, 4);
        }

        private void StopMiningVisuals()
        {
            _mining = false;
            _tx = _ty = _tz = -1;
            _progress = 0f;
            if (_crack != null && _crack.gameObject.activeSelf) _crack.gameObject.SetActive(false);
            if (_selectFrame != null && _selectFrame.gameObject.activeSelf && (_tutorialDone || _state != State.Play)) _selectFrame.gameObject.SetActive(false);
            if (_mineBar != null && _mineBar.gameObject.activeSelf && (_tutorialDone || _state != State.Play)) _mineBar.gameObject.SetActive(false);
        }

        private void BreakBlock(int x, int y, int z, int id)
        {
            Vector3 center = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f);
            _cave.SetAir(x, y, z);
            EmitAt(id, center, 18);
            _tx = _ty = _tz = -1;
            _progress = 0f;
            _crackStage = -1;
            if (_crack != null) _crack.gameObject.SetActive(false);
            _shake = Mathf.Max(_shake, 0.12f);

            if (MineCave.IsOre(id))
            {
                int ore = id - MineCave.Silver;
                CollectOre(ore, center, 0f, true);
                if (!_tutorialDone) _tutorialDone = true;
            }
        }

        /// <summary>Ore broken at a world position: flash, "+1", icon flying to the hotbar.</summary>
        private void CollectOre(int ore, Vector3 world, float delay, bool bigFx)
        {
            Color c = MineCave.OreColor(ore + MineCave.Silver);
            _pending[ore]++;
            if (bigFx)
            {
                _breakFlashStart = Time.time;
                _breakFlashColor = c;
                if (_breakFlash != null)
                {
                    _breakFlash.position = world;
                    _breakFlash.gameObject.SetActive(true);
                }

                Flash(c, 0.3f);
                SpawnFloatText("+1", world + Vector3.up * 0.4f, c);
                _shake = Mathf.Max(_shake, 0.3f);
            }

            if (!_found[ore])
            {
                _found[ore] = true;
                _popupQueue.Enqueue(ore);
                if (_slotIcons != null && ore < _slotIcons.Length && _slotIcons[ore] != null) _slotIcons[ore].color = Color.white;
            }

            SpawnFlyIcon(ore, world, delay);
        }

        // ================================================================== bomb

        private void UpdateBombButton(float now)
        {
            if (_bombButton == null) return;
            bool show = _bombReady && _state == State.Play;
            if (_bombButton.gameObject.activeSelf != show) _bombButton.gameObject.SetActive(show);
            if (!show) return;
            float t = now - _bombReadyTime;
            float pop = t < 0.25f ? Mathf.Lerp(0f, 1.2f, t / 0.25f) : (t < 0.4f ? Mathf.Lerp(1.2f, 1f, (t - 0.25f) / 0.15f) : 1f + Mathf.Sin(t * 6f) * 0.07f);
            _bombButton.localScale = _bombBaseScale * pop;
            if (_bombRays != null) _bombRays.localEulerAngles = new Vector3(0f, 0f, -t * 60f);
            if (_bombHand != null) _bombHand.localScale = _bombHandBaseScale * Mathf.Lerp(0.85f, 1f, Mathf.Abs(Mathf.Sin(t * 4f)));
        }

        private void ThrowBomb()
        {
            if (_state != State.Play) return;
            _state = State.Blast;
            _stateTime = Time.time;
            _beeps = 0;
            ReleaseJoystick();
            _lookFinger = -100;
            SetHandVisible(false);
            Transform ct = _camera.transform;
            int x, y, z;
            Vector3 n;
            if (_cave.Raycast(ct.position, ct.forward, 12f, out x, out y, out z, out n))
                _bombTo = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) + n * 0.6f;
            else
                _bombTo = ct.position + ct.forward * 6f;
            _bombFrom = ct.position + ct.forward * 0.8f - ct.up * 0.5f + ct.right * 0.3f;
            if (_objectiveText != null) _objectiveText.text = "BOOM!";
            if (_bombObject != null)
            {
                _bombObject.position = _bombFrom;
                _bombObject.gameObject.SetActive(true);
            }

            PlaySfx(_swingClip);
        }

        private void UpdateBomb(float now)
        {
            float t = now - _stateTime;
            const float flight = 0.5f, fuse = 1.3f;
            if (_bombObject != null && _bombObject.gameObject.activeSelf)
            {
                Vector3 p;
                float s = 1f;
                if (t < flight)
                {
                    float k = t / flight;
                    p = Vector3.Lerp(_bombFrom, _bombTo, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 1.2f;
                }
                else
                {
                    p = _bombTo;
                    // swelling + blinking pulse while the fuse burns
                    float f = (t - flight) / fuse;
                    s = 1f + f * 0.4f + Mathf.Abs(Mathf.Sin(t * (8f + f * 20f))) * 0.18f;
                }

                _bombObject.position = p;
                _bombObject.rotation = _camera.transform.rotation;
                _bombObject.localScale = Vector3.one * 0.9f * s;
            }

            if (t >= flight)
            {
                int beepsDue = 1 + (int)((t - flight) / 0.4f);
                if (beepsDue > _beeps && _beeps < 3)
                {
                    _beeps++;
                    PlaySfx(_beepClip);
                }
            }

            if (t >= flight + fuse) Explode();
        }

        private void Explode()
        {
            if (_bombObject != null) _bombObject.gameObject.SetActive(false);
            PlaySfx(_explodeClip);
            Flash(new Color(1f, 0.95f, 0.8f), 0.85f);
            _shake = 1.4f;
            if (_explosionFx != null)
            {
                for (int i = 0; i < _explosionFx.Length; i++)
                {
                    if (_explosionFx[i] == null) continue;
                    try
                    {
                        _explosionFx[i].transform.position = _bombTo;
                        _explosionFx[i].Play();
                    }
                    catch (System.Exception) { }
                }
            }

            int r = Mathf.CeilToInt(_blastRadius);
            int cx = Mathf.FloorToInt(_bombTo.x), cy = Mathf.FloorToInt(_bombTo.y), cz = Mathf.FloorToInt(_bombTo.z);
            int ores = 0;
            for (int y = cy - r; y <= cy + r; y++)
            for (int z = cz - r; z <= cz + r; z++)
            for (int x = cx - r; x <= cx + r; x++)
            {
                // never dig below the player's feet (the player would drop into the hole)
                if (!_cave.InGrid(x, y, z) || y < 1 || y < Mathf.FloorToInt(_feet.y + 0.01f)) continue;
                Vector3 c = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f);
                if ((c - _bombTo).magnitude > _blastRadius) continue;
                int id = _cave.Get(x, y, z);
                if (id == MineCave.Air || id == MineCave.Obsidian) continue;
                _cave.SetAir(x, y, z);
                if (MineCave.IsOre(id))
                {
                    // every ore is counted; only the first ones get a flying icon (keeps it readable)
                    int ore = id - MineCave.Silver;
                    if (ores < 18) CollectOre(ore, c, 0.15f + ores * 0.06f, false);
                    else _counts[ore]++;
                    ores++;
                }
            }

            if (ores > 0) SpawnFloatText("+" + ores + " ORES!", _bombTo + Vector3.up, new Color(1f, 0.9f, 0.3f));
            UpdateSlots();
            _state = State.Pause;
            _stateTime = Time.time;
        }

        // ================================================================== end

        private void ShowEndcard()
        {
            if (_state == State.End) return;
            _state = State.End;
            _endcardShownTime = Time.time;
            SetHandVisible(false);
            if (_hud != null) _hud.SetActive(false);
            if (_pickaxe != null) _pickaxe.gameObject.SetActive(false);
            if (_endcard != null) _endcard.SetActive(true);
            if (_endcardCounts != null)
            {
                for (int i = 0; i < _endcardCounts.Length; i++)
                {
                    if (_endcardCounts[i] != null) _endcardCounts[i].text = "x" + (_counts[i % 4] + _pending[i % 4]);
                }
            }

            PlaySfx(_winClip);
            NotifyGameEnded();
        }

        private void OnInstallButton()
        {
            NotifyGameEnded();
            OpenStore();
        }

        private void NotifyGameEnded()
        {
            if (_gameEndedSent) return;
            _gameEndedSent = true;
            Luna.Unity.LifeCycle.GameEnded();
        }

        private void OpenStore()
        {
            Luna.Unity.Playable.InstallFullGame();
        }

        private void AnimateEndcard(float now)
        {
            float t = now - _endcardShownTime;
            if (_endcardRays != null)
            {
                for (int i = 0; i < _endcardRays.Length; i++)
                    if (_endcardRays[i] != null) _endcardRays[i].localEulerAngles = new Vector3(0f, 0f, -t * 25f);
            }

            float pulse = 1f + Mathf.Sin(t * 5f) * 0.06f;
            float tap = Mathf.Lerp(0.85f, 1f, Mathf.Abs(Mathf.Sin(t * 4f)));
            if (_endcardButtons != null)
            {
                for (int i = 0; i < _endcardButtons.Length; i++)
                    if (_endcardButtons[i] != null) _endcardButtons[i].localScale = _endButtonBaseScales[i] * pulse;
            }

            if (_endcardHands != null)
            {
                for (int i = 0; i < _endcardHands.Length; i++)
                    if (_endcardHands[i] != null) _endcardHands[i].localScale = _endHandBaseScales[i] * tap;
            }
        }

        // ================================================================== tutorial

        private void UpdateTutorial(float now)
        {
            if (_state != State.Play || _hand == null)
            {
                SetHandVisible(false);
                if (_tutorialLabel != null && _tutorialLabel.gameObject.activeSelf) _tutorialLabel.gameObject.SetActive(false);
                return;
            }

            bool labelOn = false;
            Vector2 center = _canvasRect != null ? _canvasRect.rect.size * 0.5f : Vector2.zero;
            if (!_tutorialDone)
            {
                // step 1: the glowing ore sits under the crosshair → touch and hold anywhere to mine it
                Vector3 cell = new Vector3(_tutorialCellXZ.x + 0.5f, _tutorialCellY + 0.5f, _tutorialCellXZ.y + 0.5f);
                Vector2 p;
                bool visible = CanvasPos(cell, out p);
                int cx, cy, cz;
                Vector3 cn;
                bool aimed = CrosshairTarget(out cx, out cy, out cz, out cn) && cx == (int)_tutorialCellXZ.x && cy == _tutorialCellY && cz == (int)_tutorialCellXZ.y;
                if (_lookFinger == -100 && now - _startTime > 0.4f)
                {
                    SetHandVisible(true);
                    if (aimed) PressHand(center, now - _startTime);
                    else if (visible) DragHand(center, p, now - _startTime);
                    else SetHandVisible(false);
                    if (_selectFrame != null && aimed)
                    {
                        if (!_selectFrame.gameObject.activeSelf) _selectFrame.gameObject.SetActive(true);
                        _selectFrame.position = cell;
                        _selectFrame.localScale = _frameBaseScale * (1f + Mathf.Sin(now * 6f) * 0.04f);
                    }

                    if (aimed)
                    {
                        float ph = (now - _startTime) % 1.6f;
                        ShowMineBar(cell, ph < 0.2f ? 0f : Mathf.Clamp01((ph - 0.2f) / 1.1f));
                    }
                    else if (_mineBar != null && _mineBar.gameObject.activeSelf) _mineBar.gameObject.SetActive(false);
                }
                else
                {
                    SetHandVisible(false);
                    if (!_mining)
                    {
                        if (_mineBar != null && _mineBar.gameObject.activeSelf) _mineBar.gameObject.SetActive(false);
                        if (_selectFrame != null && _selectFrame.gameObject.activeSelf) _selectFrame.gameObject.SetActive(false);
                    }
                }

                labelOn = aimed && !_mining;
                if (_tutorialLabel != null && labelOn)
                {
                    Vector2 lp;
                    if (CanvasPos(cell + Vector3.up * 0.75f, out lp)) _tutorialLabel.anchoredPosition = lp;
                }
            }
            else if (!_bombReady && now - _lastInputTime > 3f && _lookFinger == -100)
            {
                // idle hint: ore of a needed colour under the crosshair → press; on screen → drag towards it; else joystick
                int cx, cy, cz;
                Vector3 cn;
                Vector3 target;
                Vector2 p;
                float t = now - _lastInputTime;
                if (CrosshairTarget(out cx, out cy, out cz, out cn) && IsNeededOre(_cave.Get(cx, cy, cz)))
                {
                    SetHandVisible(true);
                    PressHand(center, t);
                }
                else if (FindHintOre(out target) && CanvasPos(target, out p))
                {
                    SetHandVisible(true);
                    DragHand(center, p, t);
                }
                else if (_joystickBase != null)
                {
                    SetHandVisible(true);
                    float a = t * 3f;
                    _hand.anchoredPosition = CanvasOf(_joystickBase) + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * _joystickRadius * 0.6f;
                    _hand.localScale = _handBaseScale;
                }
            }
            else
            {
                SetHandVisible(false);
            }

            if (_tutorialLabel != null && _tutorialLabel.gameObject.activeSelf != labelOn) _tutorialLabel.gameObject.SetActive(labelOn);
        }

        private bool IsNeededOre(int id)
        {
            if (!MineCave.IsOre(id)) return false;
            int ore = id - MineCave.Silver;
            return _counts[ore] + _pending[ore] < _orePerColor;
        }

        /// <summary>Hand pressing and holding at a canvas point.</summary>
        private void PressHand(Vector2 at, float t)
        {
            float ph = t % 1.6f;
            float press = ph < 0.2f ? ph / 0.2f : (ph < 1.3f ? 1f : 1f - (ph - 1.3f) / 0.3f);
            // finger tip just below-right of the crosshair so the crosshair stays visible
            _hand.anchoredPosition = at + new Vector2(18f, -18f);
            _hand.localScale = _handBaseScale * Mathf.Lerp(1f, 0.82f, press);
        }

        /// <summary>Hand swiping from the crosshair towards a target (drag right = turn right).</summary>
        private void DragHand(Vector2 from, Vector2 to, float t)
        {
            float ph = (t % 1.4f) / 1.4f;
            float k = ph < 0.15f ? 0f : (ph > 0.85f ? 1f : (ph - 0.15f) / 0.7f);
            Vector2 dir = to - from;
            if (dir.magnitude > 260f) dir = dir.normalized * 260f;
            _hand.anchoredPosition = from + dir * Mathf.SmoothStep(0f, 1f, k);
            _hand.localScale = _handBaseScale * (ph < 0.15f || ph > 0.85f ? 1f : 0.85f);
        }

        private bool FindHintOre(out Vector3 target)
        {
            target = Vector3.zero;
            float best = float.MaxValue;
            Vector3 eye = _camera.transform.position;
            var pts = _cave.OreFacePoints;
            var types = _cave.OreFaceTypes;
            for (int i = 0; i < pts.Count; i++)
            {
                int ore = types[i] - MineCave.Silver;
                if (_counts[ore] + _pending[ore] >= _orePerColor) continue;
                float d = (pts[i] - eye).magnitude;
                if (d > _reach || d >= best) continue;
                Vector3 vp = _camera.WorldToViewportPoint(pts[i]);
                if (vp.z <= 0f || vp.x < 0.08f || vp.x > 0.92f || vp.y < 0.15f || vp.y > 0.85f) continue;
                best = d;
                target = pts[i];
            }

            return best < float.MaxValue;
        }

        private void SetHandVisible(bool visible)
        {
            if (_hand != null && _hand.gameObject.activeSelf != visible) _hand.gameObject.SetActive(visible);
        }

        private void ShowMineBar(Vector3 cell, float progress)
        {
            if (_mineBar == null) return;
            Vector2 p;
            if (!CanvasPos(cell + Vector3.up * 0.6f, out p))
            {
                if (_mineBar.gameObject.activeSelf) _mineBar.gameObject.SetActive(false);
                return;
            }

            if (!_mineBar.gameObject.activeSelf) _mineBar.gameObject.SetActive(true);
            _mineBar.anchoredPosition = p;
            if (_mineBarFill != null) _mineBarFill.fillAmount = Mathf.Clamp01(progress);
        }

        // ================================================================== FX

        private void EmitAt(int id, Vector3 pos, int count)
        {
            if (_breakFx == null || id < 0 || id >= _breakFx.Length || _breakFx[id] == null) return;
            try
            {
                _breakFx[id].transform.position = pos;
                _breakFx[id].Emit(count);
            }
            catch (System.Exception) { }
        }

        private void Flash(Color c, float strength)
        {
            _flashStart = Time.time;
            _flashColor = c;
            _flashStrength = strength;
        }

        private void UpdateScreenFlash(float now)
        {
            if (_screenFlash == null) return;
            float t = (now - _flashStart) / 0.4f;
            bool on = t < 1f;
            if (_screenFlash.gameObject.activeSelf != on) _screenFlash.gameObject.SetActive(on);
            if (!on) return;
            Color c = _flashColor;
            c.a = _flashStrength * (1f - t) * (1f - t);
            _screenFlash.color = c;
        }

        private void UpdateBreakFlash(float now)
        {
            if (_breakFlash == null || !_breakFlash.gameObject.activeSelf) return;
            float t = (now - _breakFlashStart) / 0.45f;
            if (t >= 1f)
            {
                _breakFlash.gameObject.SetActive(false);
                return;
            }

            _breakFlash.rotation = _camera.transform.rotation * Quaternion.Euler(0f, 0f, t * 90f);
            _breakFlash.localScale = Vector3.one * Mathf.Lerp(0.6f, 3.2f, Mathf.Sqrt(t));
            if (_breakFlashMat != null)
            {
                Color c = _breakFlashColor * 0.5f;
                c.a = (1f - t) * 0.9f;
                _breakFlashMat.SetColor("_TintColor", c);
            }
        }

        private void UpdateGlow(float now)
        {
            if (_glowMaterial == null) return;
            // shimmering highlight on every exposed ore face
            float k = 0.5f + 0.5f * Mathf.Sin(now * 3.2f);
            float v = Mathf.Lerp(0.1f, 0.34f, k);
            _glowMaterial.SetColor("_TintColor", new Color(v, v, v, 0.5f));
        }

        private void CreateSparkles()
        {
            if (_sparkleMaterial == null || _sparkleCount <= 0) return;
            _sparkles = new Transform[_sparkleCount];
            _sparkleMeshes = new Mesh[_sparkleCount];
            _sparkleStart = new float[_sparkleCount];
            _sparkleLife = new float[_sparkleCount];
            for (int i = 0; i < _sparkleCount; i++)
            {
                var go = new GameObject("Sparkle_" + i);
                go.transform.SetParent(transform, false);
                var mf = go.AddComponent<MeshFilter>();
                go.AddComponent<MeshRenderer>().sharedMaterial = _sparkleMaterial;
                var m = new Mesh();
                m.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(0.5f, -0.5f, 0f) };
                m.uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) };
                m.colors = new[] { Color.white, Color.white, Color.white, Color.white };
                m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
                m.RecalculateBounds();
                mf.sharedMesh = m;
                _sparkles[i] = go.transform;
                _sparkleMeshes[i] = m;
                _sparkleStart[i] = Time.time + Random.Range(0f, 1.2f);
                _sparkleLife[i] = 0f;
                go.SetActive(false);
            }
        }

        private void UpdateSparkles(float now)
        {
            if (_sparkles == null || _camera == null) return;
            var pts = _cave.OreFacePoints;
            var types = _cave.OreFaceTypes;
            Vector3 eye = _camera.transform.position;
            Quaternion rot = _camera.transform.rotation;
            for (int i = 0; i < _sparkles.Length; i++)
            {
                Transform s = _sparkles[i];
                float t = _sparkleLife[i] > 0f ? (now - _sparkleStart[i]) / _sparkleLife[i] : 2f;
                if (t >= 1f || t < 0f)
                {
                    if (t >= 1f) RespawnSparkle(i, now, pts, types, eye);
                    continue;
                }

                float a = Mathf.Sin(t * Mathf.PI);
                s.rotation = rot * Quaternion.Euler(0f, 0f, t * 120f + i * 37f);
                s.localScale = Vector3.one * (0.75f * a + 0.05f);
            }
        }

        private void RespawnSparkle(int i, float now, List<Vector3> pts, List<int> types, Vector3 eye)
        {
            Transform s = _sparkles[i];
            _sparkleLife[i] = 0f;
            if (pts.Count == 0)
            {
                s.gameObject.SetActive(false);
                return;
            }

            // a few tries to find an exposed ore face near the player
            for (int k = 0; k < 6; k++)
            {
                int j = Random.Range(0, pts.Count);
                if ((pts[j] - eye).sqrMagnitude > _sparkleRange * _sparkleRange) continue;
                Vector3 jitter = new Vector3(Random.Range(-0.35f, 0.35f), Random.Range(-0.35f, 0.35f), Random.Range(-0.35f, 0.35f));
                s.position = pts[j] + jitter * 0.9f;
                Color c = Color.Lerp(MineCave.OreColor(types[j]), Color.white, 0.35f);
                _sparkleMeshes[i].colors = new[] { c, c, c, c };
                _sparkleStart[i] = now + Random.Range(0f, 0.4f);
                _sparkleLife[i] = Random.Range(0.55f, 0.95f);
                s.localScale = Vector3.zero;
                s.gameObject.SetActive(true);
                return;
            }

            s.gameObject.SetActive(false);
            _sparkleStart[i] = now;
            _sparkleLife[i] = 0.3f;
        }

        // ================================================================== flying icons / texts

        private void SpawnFlyIcon(int ore, Vector3 world, float delay)
        {
            if (_flyIconTemplate == null || _flyRoot == null)
            {
                ArriveOre(ore);
                return;
            }

            Image img;
            if (_flyPool.Count > 0)
            {
                img = _flyPool[_flyPool.Count - 1];
                _flyPool.RemoveAt(_flyPool.Count - 1);
            }
            else
            {
                img = Instantiate(_flyIconTemplate, _flyRoot);
            }

            Vector2 from;
            if (!CanvasPos(world, out from)) from = _canvasRect.rect.size * 0.5f;
            img.sprite = _oreSprites != null && ore < _oreSprites.Length ? _oreSprites[ore] : null;
            img.rectTransform.anchoredPosition = from;
            img.rectTransform.localScale = Vector3.zero;
            img.gameObject.SetActive(true);
            var f = new FlyIcon();
            f.Img = img;
            f.Ore = ore;
            f.From = from;
            f.Start = Time.time + delay;
            f.Duration = 0.75f;
            _flying.Add(f);
        }

        private void UpdateFlying(float now)
        {
            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                FlyIcon f = _flying[i];
                float t = (now - f.Start) / f.Duration;
                if (t < 0f) continue;
                Vector2 to = _slots != null && f.Ore < _slots.Length ? CanvasOf(_slots[f.Ore]) : f.From;
                if (t >= 1f)
                {
                    f.Img.gameObject.SetActive(false);
                    _flyPool.Add(f.Img);
                    _flying.RemoveAt(i);
                    ArriveOre(f.Ore);
                    continue;
                }

                // pop in place, then arc into the hotbar slot
                float popT = 0.22f;
                Vector2 pos;
                float scale;
                if (t < popT)
                {
                    float k = t / popT;
                    pos = f.From + new Vector2(0f, 40f * k);
                    scale = Mathf.Lerp(0f, 1.6f, k);
                }
                else
                {
                    float k = (t - popT) / (1f - popT);
                    k = k * k;
                    Vector2 a = f.From + new Vector2(0f, 40f);
                    Vector2 ctrl = new Vector2(Mathf.Lerp(a.x, to.x, 0.2f), Mathf.Max(a.y, to.y) + 220f);
                    pos = (1 - k) * (1 - k) * a + 2 * (1 - k) * k * ctrl + k * k * to;
                    scale = Mathf.Lerp(1.6f, 0.9f, k);
                }

                f.Img.rectTransform.anchoredPosition = pos;
                f.Img.rectTransform.localScale = new Vector3(scale, scale, 1f);
                f.Img.rectTransform.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * 12f) * 12f);
            }
        }

        private void ArriveOre(int ore)
        {
            _pending[ore] = Mathf.Max(0, _pending[ore] - 1);
            _counts[ore]++;
            _slotPunch[ore] = 1f;
            PlaySfx(_collectClip);
            UpdateSlots();
            CheckBombReady();
        }

        private void CheckBombReady()
        {
            if (_bombReady || _state != State.Play) return;
            for (int i = 0; i < 4; i++)
            {
                if (_counts[i] < _orePerColor) return;
            }

            _bombReady = true;
            _bombReadyTime = Time.time;
            PlaySfx(_bombReadyClip);
            Flash(new Color(1f, 0.85f, 0.3f), 0.35f);
            if (_objectiveText != null) _objectiveText.text = "TAP THE BOMB!";
        }

        private void SpawnFloatText(string text, Vector3 world, Color c)
        {
            if (_floatTextTemplate == null) return;
            TMPro.TMP_Text t;
            if (_floatPool.Count > 0)
            {
                t = _floatPool[_floatPool.Count - 1];
                _floatPool.RemoveAt(_floatPool.Count - 1);
            }
            else
            {
                t = Instantiate(_floatTextTemplate, _flyRoot);
            }

            t.text = text;
            t.color = c;
            t.gameObject.SetActive(true);
            var f = new FloatText();
            f.Text = t;
            f.World = world;
            f.Start = Time.time;
            _floats.Add(f);
            UpdateFloats(Time.time);
        }

        private void UpdateFloats(float now)
        {
            for (int i = _floats.Count - 1; i >= 0; i--)
            {
                FloatText f = _floats[i];
                float t = (now - f.Start) / 1.1f;
                Vector2 p;
                if (t >= 1f || !CanvasPos(f.World, out p))
                {
                    f.Text.gameObject.SetActive(false);
                    _floatPool.Add(f.Text);
                    _floats.RemoveAt(i);
                    continue;
                }

                f.Text.rectTransform.anchoredPosition = p + new Vector2(0f, 160f * t);
                float s = t < 0.15f ? Mathf.Lerp(0.3f, 1.3f, t / 0.15f) : Mathf.Lerp(1.3f, 1f, Mathf.Clamp01((t - 0.15f) / 0.2f));
                f.Text.rectTransform.localScale = new Vector3(s, s, 1f);
                Color c = f.Text.color;
                c.a = t < 0.7f ? 1f : 1f - (t - 0.7f) / 0.3f;
                f.Text.color = c;
            }
        }

        // ================================================================== new ore popup

        private void UpdatePopup(float now)
        {
            if (_newOrePopup == null) return;
            const float duration = 1.6f;
            if (_popupOre < 0 && _popupQueue.Count > 0)
            {
                _popupOre = _popupQueue.Dequeue();
                _popupStart = now;
                if (_newOreIcon != null && _oreSprites != null && _popupOre < _oreSprites.Length) _newOreIcon.sprite = _oreSprites[_popupOre];
                if (_newOreName != null)
                {
                    _newOreName.text = (_oreNames != null && _popupOre < _oreNames.Length ? _oreNames[_popupOre] : "ORE") + "!";
                    _newOreName.color = MineCave.OreColor(_popupOre + MineCave.Silver);
                }

                _newOrePopup.gameObject.SetActive(true);
                PlaySfx(_newOreClip);
                Flash(MineCave.OreColor(_popupOre + MineCave.Silver), 0.45f);
            }

            if (_popupOre < 0) return;
            float t = now - _popupStart;
            if (t >= duration)
            {
                _popupOre = -1;
                _newOrePopup.gameObject.SetActive(false);
                return;
            }

            float s;
            if (t < 0.2f) s = Mathf.Lerp(0f, 1.2f, t / 0.2f);
            else if (t < 0.32f) s = Mathf.Lerp(1.2f, 1f, (t - 0.2f) / 0.12f);
            else if (t < duration - 0.2f) s = 1f + Mathf.Sin((t - 0.32f) * 8f) * 0.03f;
            else s = Mathf.Lerp(1f, 0f, (t - (duration - 0.2f)) / 0.2f);
            _newOrePopup.localScale = _popupBaseScale * s;
            if (_newOreRays != null) _newOreRays.localEulerAngles = new Vector3(0f, 0f, -t * 70f);
        }

        // ================================================================== HUD

        private void UpdateSlots()
        {
            for (int i = 0; i < 4; i++)
            {
                if (_slotCounts != null && i < _slotCounts.Length && _slotCounts[i] != null)
                    _slotCounts[i].text = Mathf.Min(_counts[i], 999) + "/" + _orePerColor;
                bool done = _counts[i] >= _orePerColor;
                if (_slotChecks != null && i < _slotChecks.Length && _slotChecks[i] != null && _slotChecks[i].activeSelf != done)
                    _slotChecks[i].SetActive(done);
                if (_slotIcons != null && i < _slotIcons.Length && _slotIcons[i] != null)
                    _slotIcons[i].color = _found[i] ? Color.white : new Color(0.15f, 0.15f, 0.18f, 0.85f);
            }
        }

        private void UpdateSlotPunch(float dt)
        {
            if (_slots == null) return;
            for (int i = 0; i < _slots.Length && i < 4; i++)
            {
                if (_slots[i] == null) continue;
                _slotPunch[i] = Mathf.Max(0f, _slotPunch[i] - dt * 3.5f);
                float p = _slotPunch[i];
                _slots[i].localScale = _slotBaseScales[i] * (1f + Mathf.Sin(p * Mathf.PI) * 0.25f);
                if (_slotGlows != null && i < _slotGlows.Length && _slotGlows[i] != null)
                {
                    Color c = MineCave.OreColor(i + MineCave.Silver);
                    c.a = p;
                    _slotGlows[i].color = c;
                }
            }
        }

        private void UpdateTimer()
        {
            if (_timerText == null) return;
            int s = Mathf.CeilToInt(Mathf.Max(0f, _timeLeft));
            int m = s / 60;
            int r = s % 60;
            _timerText.text = m + ":" + (r < 10 ? "0" : "") + r;
            _timerText.color = s <= 10 ? new Color(1f, 0.35f, 0.3f) : Color.white;
        }

        // ================================================================== helpers

        /// <summary>World point → canvas position for elements anchored bottom-left (false if behind / off screen).</summary>
        private bool CanvasPos(Vector3 world, out Vector2 pos)
        {
            pos = Vector2.zero;
            if (_camera == null || _canvasRect == null) return false;
            Vector3 vp = _camera.WorldToViewportPoint(world);
            if (vp.z <= 0.05f) return false;
            Vector2 size = _canvasRect.rect.size;
            pos = new Vector2(vp.x * size.x, vp.y * size.y);
            return vp.x > -0.1f && vp.x < 1.1f && vp.y > -0.1f && vp.y < 1.1f;
        }

        /// <summary>A UI element's centre in bottom-left canvas coordinates (overlay canvas: position = screen pixels).</summary>
        private Vector2 CanvasOf(RectTransform rt)
        {
            if (rt == null || _canvasRect == null) return Vector2.zero;
            Vector2 sp = ScreenOf(rt);
            Vector2 size = _canvasRect.rect.size;
            return new Vector2(sp.x / Mathf.Max(1f, Screen.width) * size.x, sp.y / Mathf.Max(1f, Screen.height) * size.y);
        }

        private static Vector2 ScreenOf(RectTransform rt)
        {
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            return (corners[0] + corners[2]) * 0.5f;
        }

        private float CanvasToScreen()
        {
            if (_canvasRect == null || _canvasRect.rect.height <= 0f) return 1f;
            return Screen.height / _canvasRect.rect.height;
        }

        private static bool IsOver(RectTransform rt, Vector2 screen, float grow = 1f)
        {
            if (rt == null || !rt.gameObject.activeInHierarchy) return false;
            if (grow <= 1f) return RectTransformUtility.RectangleContainsScreenPoint(rt, screen, null);
            Vector3[] c = new Vector3[4];
            rt.GetWorldCorners(c);
            Vector2 center = (c[0] + c[2]) * 0.5f;
            Vector2 half = new Vector2(Mathf.Abs(c[2].x - c[0].x), Mathf.Abs(c[2].y - c[0].y)) * 0.5f * grow;
            return Mathf.Abs(screen.x - center.x) <= half.x && Mathf.Abs(screen.y - center.y) <= half.y;
        }

        private static Vector3[] BaseScales(RectTransform[] items)
        {
            int n = items != null ? items.Length : 0;
            var result = new Vector3[n];
            for (int i = 0; i < n; i++) result[i] = items[i] != null ? items[i].localScale : Vector3.one;
            return result;
        }

        private void PlaySfx(AudioClip clip)
        {
            if (_sfx != null && clip != null) _sfx.PlayOneShot(clip);
        }
    }
}
