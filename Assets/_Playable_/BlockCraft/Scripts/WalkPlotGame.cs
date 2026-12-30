using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockCraft
{
    /// <summary>
    /// Walk-to-the-plot playable.
    /// 1. Walk: the player drags the stick and walks the farmer to the empty plot (outlined in yellow).
    /// 2. Build: a dashed frame + hand show the next cell; every tap makes the farmer walk to that cell and hammer
    ///    the block in place. Camera looks down from above. The stick can still be used to walk around.
    /// 3. After the first row plus one white and one red block of the second row (29 blocks, each door leaf counts as one) → celebration → end card.
    /// Timer, GameEnded() and the store belong to <see cref="WalkPlotFlow"/>. Critical flow runs from Update (no tweens).
    /// </summary>
    public class WalkPlotGame : MonoBehaviour
    {
        private enum State { Walk, Build, Finish, End }

        [Header("Luna - 01 Gameplay")]
        [LunaPlaygroundField("Blocks To CTA", 2, "01 Gameplay")] [SerializeField]
        private int _blocksToCta = 29;

        [LunaPlaygroundField("Blocks Per Tap", 3, "01 Gameplay")] [SerializeField]
        private int _blocksPerTap = 1;

        [LunaPlaygroundField("Walk Speed", 4, "01 Gameplay")] [SerializeField]
        private float _walkSpeed = 4.2f;

        [LunaPlaygroundField("Auto Walk After (seconds, 0 = never)", 5, "01 Gameplay")] [SerializeField]
        private float _autoWalkDelay = 6f;

        [Header("Luna - 03 Tutorial")]
        [LunaPlaygroundField("Walk Text", 1, "03 Tutorial")] [SerializeField]
        private string _walkText = "WALK TO THE PLOT!";

        [LunaPlaygroundField("Build Text", 2, "03 Tutorial")] [SerializeField]
        private string _buildText = "TAP TO BUILD!";

        [LunaPlaygroundField("Hint Delay (seconds)", 3, "03 Tutorial")] [SerializeField]
        private float _hintDelay = 2f;

        [Header("Flow")]
        [SerializeField] private WalkPlotFlow _flow;
        [SerializeField] private float _finishDuration = 1.8f;
        [SerializeField] private float _arriveDistance = 2f;

        [Header("Building")]
        [Tooltip("x y z id per line, in build order")]
        [SerializeField] private TextAsset _blueprint;
        [SerializeField] private MeshFilter _placedMesh;
        [SerializeField] private Material _blockMaterial;
        [SerializeField] private Transform _selectFrame;
        [SerializeField] private float _frameSize = 1.1f;
        [SerializeField] private float _popDuration = 0.42f;
        [SerializeField] private float _swingDuration = 0.25f;

        [Header("World")]
        [SerializeField] private PlotWorld _world;
        [SerializeField] private Farmer _farmer;
        [SerializeField] private BuildFx _fx;
        [SerializeField] private ParticleSystem _firework;
        [SerializeField] private Vector2 _plotSize = new Vector2(11f, 9f);
        [Tooltip("Distance between the wall and the farmer's feet while building")]
        [SerializeField] private float _standDistance = 0.75f;
        [SerializeField] private float _buildMoveSpeed = 6f;
        [Tooltip("A tap while the farmer is still further away than this makes him pop over there (white puffs)")]
        [SerializeField] private float _teleportDistance = 1.2f;

        [Header("Flying")]
        [SerializeField] private FlyPad _flyPad;
        [SerializeField] private FlyTrail _flyTrail;
        [SerializeField] private float _flySpeed = 9f;
        [SerializeField] private float _flyVerticalSpeed = 5.5f;
        [SerializeField] private float _flyLiftHeight = 2.5f;
        [SerializeField] private float _flyMaxHeight = 14f;
        [Tooltip("Hover height while building, measured down from the block")]
        [SerializeField] private float _flyBelowBlock = 1f;

        [Header("Camera (yaw / pitch in degrees)")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Vector2 _walkAngles = new Vector2(38f, 34f);
        [SerializeField] private float _walkDistance = 12f;
        [Tooltip("Looks this far ahead of the farmer, towards the plot")]
        [SerializeField] private float _walkLead = 3.6f;
        [Tooltip("Landscape is low: a flatter view keeps farmer and plot on screen together")]
        [SerializeField] private float _walkPitchLandscape = 24f;
        [SerializeField] private Vector2 _buildAngles = new Vector2(28f, 56f);
        [SerializeField] private float _buildDistance = 12.5f;
        [Tooltip("0 = camera stays on the plot centre, 1 = on the farmer")]
        [SerializeField] private float _buildFollow = 0.75f;
        [Tooltip("Swings round to the farmer's side for the celebration")]
        [SerializeField] private Vector2 _finishAngles = new Vector2(-35f, 34f);
        [SerializeField] private float _finishDistance = 11f;
        [Tooltip("Extra camera distance per unit of height while flying")]
        [SerializeField] private float _flyZoomOut = 0.35f;
        [SerializeField] private float _landscapeDistanceScale = 0.85f;
        [SerializeField] private float _cameraSmooth = 3f;

        [Header("UI")]
        [SerializeField] private RectTransform _canvasRect;
        [SerializeField] private MoveStick _stick;
        [SerializeField] private RectTransform _hand;
        [SerializeField] private GameObject _tip;
        [SerializeField] private TMPro.TMP_Text _tipText;
        [SerializeField] private float _tipPulseAmount = 0.06f;
        [SerializeField] private TMPro.TMP_Text _bigText;
        [Tooltip("White circles, authored at full size")]
        [SerializeField] private Image[] _puffs;
        [SerializeField] private Image _progressFill;
        [SerializeField] private TMPro.TMP_Text _progressText;
        [SerializeField] private TMPro.TMP_Text _progressTextShadow;
        [SerializeField] private int[] _slotIds;
        [SerializeField] private RectTransform[] _slotIcons;
        [SerializeField] private GameObject[] _slotSelect;
        [SerializeField] private TMPro.TMP_Text[] _slotCounts;
        [SerializeField] private RectTransform _installButton;
        [SerializeField] private GameObject _hud;
        [SerializeField] private GameObject _endcard;
        [SerializeField] private RectTransform[] _endcardButtons;
        [SerializeField] private RectTransform[] _endcardRays;

        [Header("Audio")]
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _sfx;
        [Tooltip("Second voice: high-pitched tick on every block")]
        [SerializeField] private AudioSource _tick;
        [SerializeField] private AudioClip _placeClip;
        [SerializeField] private AudioClip _rowClip;
        [SerializeField] private AudioClip _arriveClip;
        [SerializeField] private AudioClip _fireworkClip;
        [SerializeField] private AudioClip _winClip;
        [SerializeField] private AudioClip[] _stepClips;
        [Tooltip("Chips hitting the ground, small to big")]
        [SerializeField] private AudioClip[] _chipClips;
        [SerializeField] private float _stepVolume = 0.55f;

        private const int MaxQueuedTaps = 3;
        // jelly bounce of a placed block: key times and heights (squash, stretch, then ever smaller wobbles)
        private static readonly float[] PopTimes = { 0f, 0.2f, 0.38f, 0.54f, 0.68f, 0.8f, 0.9f, 1f };
        private static readonly float[] PopHeights = { 0.32f, 1.5f, 0.725f, 1.151f, 0.917f, 1.046f, 0.975f, 1f };

        private State _state = State.Walk;
        private float _stateTime;
        private float _startTime;
        private float _lastInput;

        // blueprint
        private int _total, _target;
        private int[] _bx, _by, _bz, _bid;
        private int _gridX, _gridY, _gridZ;
        private int[] _idGrid;
        private bool[] _filled;
        private bool[] _solid; // placed or still bouncing
        private Vector4 _walls; // minX, minZ, maxX, maxZ of the building on the ground
        private int _doorMin = int.MaxValue, _doorMax; // cells of the door opening along X (one blueprint entry per leaf)
        private int _started;   // blocks handed to the pop animation
        private int _placed;    // blocks merged into the building mesh
        private int[] _left;    // per hotbar slot

        // farmer
        private int _taps;
        private bool _striking;
        private float _hitTime;
        private bool _manual;
        private bool _autoWalk;
        private float _speed;
        private readonly List<Vector2> _path = new List<Vector2>();
        private int _pathTarget = -1;
        private float _nextStep;

        // flying
        private bool _flying, _landing;
        private float _liftTime = 1f, _liftFrom, _liftTo; // take-off progress
        private float _fallSpeed;
        private float _lean, _effort;

        // meshes
        private readonly VoxelMesher.Builder _builder = new VoxelMesher.Builder();
        private Mesh _buildingMesh;
        private readonly List<Pop> _pops = new List<Pop>();
        private readonly List<Transform> _popPool = new List<Transform>();

        // camera
        private float _yaw, _pitch, _distance;
        private Vector3 _focus;

        // ui
        private Material _frameMaterial;
        private float _frameTime;
        private Vector2 _handPos;
        private bool _handPlaced;
        private Vector3 _handScale = Vector3.one, _tipScale = Vector3.one, _bigScale = Vector3.one;
        private float _bigTime = -10f;
        private float[] _slotBump;
        private float[] _puffAge;
        private Vector3[] _puffScales;
        private float _nextChipSound;
        private Vector3[] _buttonScales;

        private class Pop
        {
            public int Index;
            public float Start;
            public Transform T;
        }

        // ================================================================== life cycle

        private void Awake()
        {
            if (_camera == null) _camera = Camera.main;
            _handScale = _hand.localScale;
            _tipScale = _tipText.rectTransform.localScale;
            _bigScale = _bigText.rectTransform.localScale;
            _buttonScales = new Vector3[_endcardButtons.Length];
            for (int i = 0; i < _buttonScales.Length; i++) _buttonScales[i] = _endcardButtons[i].localScale;
            _slotBump = new float[_slotIds.Length];
            for (int i = 0; i < _slotBump.Length; i++) _slotBump[i] = 1f;
            _puffAge = new float[_puffs.Length];
            _puffScales = new Vector3[_puffs.Length];
            for (int i = 0; i < _puffs.Length; i++)
            {
                _puffAge[i] = 1f;
                _puffScales[i] = _puffs[i].rectTransform.localScale;
                _puffs[i].gameObject.SetActive(false);
            }

            _fx.Solid = SolidAt;
            _fx.ChipLanded = OnChipLanded;
        }

        private void OnEnable()
        {
            _flow.RoundEnded += ShowEndcard;
            _flow.PauseChanged += OnPause;
        }

        private void OnDisable()
        {
            _flow.RoundEnded -= ShowEndcard;
            _flow.PauseChanged -= OnPause;
        }

        private void Start()
        {
            LoadBlueprint();
            _target = Mathf.Clamp(_blocksToCta, 1, _total);
            _blocksPerTap = Mathf.Max(1, _blocksPerTap);

            _buildingMesh = new Mesh();
            _placedMesh.sharedMesh = _buildingMesh;
            _frameMaterial = _selectFrame.GetComponent<MeshRenderer>().material;
            _selectFrame.gameObject.SetActive(false);

            _hud.SetActive(true);
            _endcard.SetActive(false);
            _bigText.gameObject.SetActive(false);
            _hand.gameObject.SetActive(false);
            _tipText.text = _walkText;
            UpdateHud();

            Vector3 p = _farmer.transform.position;
            _farmer.GroundY = _farmer.FloorY = _world.GroundHeight(p.x, p.z);
            _farmer.Face(PlotCenter() - p, true);
            _fx.ShowPlot(true);
            if (_music != null) _music.Play();

            _startTime = _lastInput = _stateTime = Time.time;
            UpdateCamera(0f, true);
        }

        private void OnPause(bool paused)
        {
            _music.mute = paused;
            _sfx.mute = paused;
            _tick.mute = paused;
        }

        private void Update()
        {
            if (_flow.Paused) return;
            float now = Time.time;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);

            if (_state == State.End)
            {
                AnimateEndcard(now - _stateTime);
                return;
            }

            Pointers.Poll();
            if (_state != State.Finish) ReadInput(now);
            if (_state == State.End) return; // the corner button ended the round

            _flyPad.Tick(dt);
            UpdateLift(dt);
            if (_state == State.Walk) UpdateWalk(dt, now);
            else if (_state == State.Build) UpdateBuild(dt, now);
            else UpdateFinish(now);
            if (_state == State.End) return;

            UpdateFlight(dt);
            _farmer.Tick(dt);
            _fx.Tick(dt);
            _flyTrail.Tick(dt);
            UpdatePops(now);
            UpdateCamera(dt, false);
            UpdateTutorial(now, dt);
            AnimateHud(now, dt);
        }

        // ================================================================== input

        private void ReadInput(float now)
        {
            for (int i = 0; i < Pointers.Count; i++)
            {
                Pointers.Pointer p = Pointers.At(i);
                if (!p.Pressed) continue;
                if (RectTransformUtility.RectangleContainsScreenPoint(_installButton, p.Position, null))
                {
                    _flow.CtaPressed();
                    return;
                }

                _lastInput = now;
                if (_flyPad.HitsToggle(p.Position)) ToggleFly();
                else if (!_flyPad.TryPress(p) && !_stick.TryPress(p, _state == State.Walk) && _state == State.Build) QueueTap();
            }

            if (_stick.Tick() && _state == State.Build) QueueTap();
            if (_stick.Held || _flyPad.Lift != 0f) _lastInput = now;
        }

        private void QueueTap()
        {
            _manual = false;
            if (_taps < MaxQueuedTaps) _taps++;
        }

        // ================================================================== walk

        private void UpdateWalk(float dt, float now)
        {
            Vector3 p = _farmer.transform.position;
            Vector3 move = StickMove();
            if (move.sqrMagnitude > 0f) _autoWalk = false;
            else if (_autoWalkDelay > 0f && now - _lastInput > _autoWalkDelay) _autoWalk = true;

            if (_autoWalk)
            {
                move = PlotCenter() - p;
                move.y = 0f;
                move = move.normalized;
            }

            if (_flying) FlyFree(move, dt);
            else MoveFree(move, _walkSpeed, dt);
            p = _farmer.transform.position;
            float dx = Mathf.Max(0f, -p.x, p.x - _plotSize.x), dz = Mathf.Max(0f, -p.z, p.z - _plotSize.y);
            if (dx * dx + dz * dz <= _arriveDistance * _arriveDistance) Arrive();
        }

        private void Arrive()
        {
            _state = State.Build;
            _stateTime = Time.time;
            _lastInput = Time.time - _hintDelay + 0.5f; // show the build hint soon after arriving
            _stick.Release();
            _handPlaced = false;
            _fx.ShowPlot(false);
            _tipText.text = _buildText;
            _frameTime = 0f;
            PlaySfx(_arriveClip, 0.6f);
        }

        private Vector3 StickMove()
        {
            Vector2 v = _stick.Value;
            if (v.sqrMagnitude <= 0f) return Vector3.zero;
            float a = _yaw * Mathf.Deg2Rad;
            float s = Mathf.Sin(a), c = Mathf.Cos(a);
            return new Vector3(s * v.y + c * v.x, 0f, c * v.y - s * v.x);
        }

        /// <summary>Free walking: speeds up / slows down smoothly, stays on the map and out of trees and walls.</summary>
        private void MoveFree(Vector3 move, float maxSpeed, float dt)
        {
            float wanted = Mathf.Min(1f, move.magnitude) * maxSpeed;
            _speed += (wanted - _speed) * Mathf.Min(1f, (wanted > _speed ? 9f : 14f) * dt);
            if (wanted <= 0f && _speed < 0.15f) _speed = 0f;
            _farmer.SetWalkSpeed(_speed);
            if (_speed <= 0f || move.sqrMagnitude <= 0f) return;

            Vector3 dir = move.normalized;
            _farmer.Face(dir, false);
            Vector3 p = _farmer.transform.position;
            Vector3 c = PlotCenter();
            float x = Mathf.Clamp(p.x + dir.x * _speed * dt, c.x - 21f, c.x + 14f);
            if (CanStand(x, p.z, p)) p.x = x;
            float z = Mathf.Clamp(p.z + dir.z * _speed * dt, c.z - 18f, c.z + 14f);
            if (CanStand(p.x, z, p)) p.z = z;
            if (_state == State.Build) p = KeepOutsideWalls(p);
            _farmer.transform.position = p;
            FollowGround(dt);
            Footsteps(dir);
        }

        private bool CanStand(float x, float z, Vector3 from)
        {
            return _world.GroundHeight(x, z) - _world.GroundHeight(from.x, from.z) <= 1.01f && !_world.Blocked(x, z);
        }

        private void FollowGround(float dt)
        {
            if (_flying || _landing) return;
            Vector3 p = _farmer.transform.position;
            _farmer.GroundY = Mathf.Lerp(_farmer.GroundY, _world.GroundHeight(p.x, p.z), Mathf.Min(1f, 12f * dt));
        }

        private void Footsteps(Vector3 dir)
        {
            if (_landing || Time.time < _nextStep) return;
            _nextStep = Time.time + 1.1f / Mathf.Clamp(_speed, 2f, 6f);
            if (_stepClips.Length > 0) PlaySfx(_stepClips[Random.Range(0, _stepClips.Length)], _stepVolume);
            Vector3 p = _farmer.transform.position;
            _fx.Kick(new Vector3(p.x, _farmer.GroundY, p.z) - dir * 0.2f, VoxelMesher.Dirt, 2);
        }

        // ================================================================== flying

        private void ToggleFly()
        {
            if (_state != State.Walk && _state != State.Build) return;
            _flying = !_flying;
            _flyPad.SetFlying(_flying);
            _striking = false;
            _taps = 0;
            _path.Clear();
            _pathTarget = -1;
            _speed = 0f;
            Vector3 feet = Feet();
            if (_flying)
            {
                _landing = false;
                _liftTime = 0f;
                _liftFrom = _farmer.GroundY;
                _liftTo = _liftFrom + _flyLiftHeight;
                _farmer.SetWalkSpeed(0f);
                // stay up there until the next tap (or a while without input)
                if (_state == State.Build) _manual = true;
                _flyTrail.Burst(feet, 14, 2.6f, 2.2f);
                _fx.Kick(feet, VoxelMesher.Dirt, 8);
                _tick.pitch = 0.6f;
                _tick.PlayOneShot(_arriveClip, 0.6f);
            }
            else
            {
                _landing = true;
                _fallSpeed = 2f;
                _manual = false;
            }
        }

        private Vector3 Feet()
        {
            Vector3 p = _farmer.transform.position;
            return new Vector3(p.x, _farmer.GroundY + 0.05f, p.z);
        }

        /// <summary>Take-off (eased rise) and touch-down (short fall, gliding out of the building if needed).</summary>
        private void UpdateLift(float dt)
        {
            if (_flying && _liftTime < 1f)
            {
                _liftTime = Mathf.Min(1f, _liftTime + dt / 0.6f);
                _farmer.GroundY = Mathf.Lerp(_liftFrom, _liftTo, _liftTime * _liftTime * (3f - 2f * _liftTime));
            }

            if (!_landing) return;
            Vector3 p = _farmer.transform.position;
            if (_state != State.Walk) p = Vector3.Lerp(p, KeepOutsideWalls(p), 1f - Mathf.Exp(-14f * dt));
            _farmer.transform.position = p;
            _fallSpeed += 26f * dt;
            float floor = _world.GroundHeight(p.x, p.z);
            _farmer.GroundY -= _fallSpeed * dt;
            if (_farmer.GroundY > floor) return;
            _farmer.GroundY = floor;
            _landing = false;
            _flyTrail.Burst(Feet(), 12, 2.4f, 1.6f);
            _fx.Kick(Feet(), VoxelMesher.Dirt, 6);
            _tick.pitch = 0.75f;
            _tick.PlayOneShot(_placeClip, 0.5f);
        }

        /// <summary>Free flight with the stick and the up / down buttons.</summary>
        private void FlyFree(Vector3 move, float dt)
        {
            float wanted = Mathf.Min(1f, move.magnitude) * _flySpeed;
            _speed += (wanted - _speed) * Mathf.Min(1f, (wanted > _speed ? 5f : 8f) * dt);
            Vector3 p = _farmer.transform.position;
            float y = _farmer.GroundY;
            if (move.sqrMagnitude > 0f && _speed > 0.05f)
            {
                Vector3 dir = move.normalized, c = PlotCenter();
                _farmer.Face(dir, false);
                float x = Mathf.Clamp(p.x + dir.x * _speed * dt, c.x - 21f, c.x + 14f);
                if (BodyFits(x, y, p.z)) p.x = x;
                float z = Mathf.Clamp(p.z + dir.z * _speed * dt, c.z - 18f, c.z + 14f);
                if (BodyFits(p.x, y, z)) p.z = z;
                _farmer.transform.position = p;
            }

            float lift = _flyPad.Lift;
            if (lift != 0f)
            {
                _liftTime = 1f;
                float ny = Mathf.Min(_flyMaxHeight, y + lift * _flyVerticalSpeed * dt);
                if (BodyFits(p.x, ny, p.z)) y = ny;
            }

            _farmer.GroundY = Mathf.Max(y, _world.GroundHeight(p.x, p.z) + 0.35f);
        }

        private bool BodyFits(float x, float y, float z)
        {
            for (int ix = -1; ix <= 1; ix += 2)
            for (int iz = -1; iz <= 1; iz += 2)
            for (int iy = 0; iy < 2; iy++)
            {
                if (SolidAt(Mathf.FloorToInt(x + 0.3f * ix), Mathf.FloorToInt(y + 0.2f + 1.5f * iy), Mathf.FloorToInt(z + 0.3f * iz))) return false;
            }

            return true;
        }

        /// <summary>Pose, trail and shadow; runs after the farmer was moved.</summary>
        private void UpdateFlight(float dt)
        {
            Vector3 p = _farmer.transform.position;
            _farmer.FloorY = _world.GroundHeight(p.x, p.z);
            float k = Mathf.Min(1f, 7f * dt);
            _lean += ((_flying ? _stick.Value.x : 0f) - _lean) * k;
            _effort += ((_flying ? Mathf.Clamp01(_speed / _flySpeed) : 0f) - _effort) * k;
            _farmer.SetFlying(_flying, _lean, _effort);
            if (!_flying || _state == State.Finish) return;
            float yaw = _farmer.transform.eulerAngles.y * Mathf.Deg2Rad;
            _flyTrail.Emit(Feet(), new Vector3(-0.35f * Mathf.Sin(yaw), -1f, -0.35f * Mathf.Cos(yaw)).normalized, _effort, dt);
        }

        /// <summary>Feet height at the work spot of a cell: on the ground, or hovering a little below the block.</summary>
        private float WorkHeight(int cell, Vector2 spot)
        {
            float ground = _world.GroundHeight(spot.x, spot.y);
            return _flying ? Mathf.Max(ground + 0.42f, _by[cell] + 0.5f - _flyBelowBlock) : ground;
        }

        // ================================================================== build

        private void UpdateBuild(float dt, float now)
        {
            if (_striking)
            {
                _farmer.SetWalkSpeed(0f);
                if (now >= _hitTime)
                {
                    _striking = false;
                    PlaceNext();
                }

                return;
            }

            if (_started >= _target)
            {
                if (_pops.Count == 0) Finish();
                return;
            }

            if (_landing) return;
            Vector3 stick = StickMove();
            if (stick.sqrMagnitude > 0f || _flyPad.Lift != 0f)
            {
                _manual = true;
                _taps = 0;
                _path.Clear();
                _pathTarget = -1;
                if (_flying) FlyFree(stick, dt);
                else MoveFree(stick, _walkSpeed, dt);
                return;
            }

            if (_manual)
            {
                if (_flying) FlyFree(Vector3.zero, dt);
                else MoveFree(Vector3.zero, _walkSpeed, dt);
                // left alone for a while: back to work, the hint follows
                if (now - _lastInput > _hintDelay + 1f) _manual = false;
                return;
            }

            float left = WalkToCell(dt);
            if (_taps > 0) Strike(now, left);
        }

        /// <summary>Walks around the walls to the cell to build. Returns the distance left.</summary>
        private float WalkToCell(float dt)
        {
            Vector3 p3 = _farmer.transform.position;
            Vector2 p = new Vector2(p3.x, p3.z);
            if (_pathTarget != _started)
            {
                _pathTarget = _started;
                FindPath(p, StandPoint(_started));
            }

            float speed = _buildMoveSpeed;
            float step = speed * dt;
            Vector2 dir = Vector2.zero;
            while (_path.Count > 0 && step > 0f)
            {
                Vector2 d = _path[0] - p;
                float m = d.magnitude;
                if (m > 0.001f) dir = d / m;
                if (m <= step)
                {
                    p = _path[0];
                    step -= m;
                    _path.RemoveAt(0);
                }
                else
                {
                    p += dir * step;
                    step = 0f;
                }
            }

            _farmer.transform.position = new Vector3(p.x, p3.y, p.y);
            FollowGround(dt);
            float height = 0f;
            if (_flying)
            {
                float target = WorkHeight(_started, StandPoint(_started));
                _farmer.GroundY = Mathf.MoveTowards(_farmer.GroundY, target, _buildMoveSpeed * dt);
                height = Mathf.Abs(_farmer.GroundY - target);
            }

            float remaining = height;
            Vector2 at = p;
            for (int i = 0; i < _path.Count; i++)
            {
                remaining += (_path[i] - at).magnitude;
                at = _path[i];
            }

            if (_path.Count > 0)
            {
                _speed = speed;
                _farmer.SetWalkSpeed(_flying ? 0f : speed);
                _farmer.Face(new Vector3(dir.x, 0f, dir.y), false);
                if (!_flying) Footsteps(new Vector3(dir.x, 0f, dir.y));
            }
            else
            {
                _speed = 0f;
                _farmer.SetWalkSpeed(0f);
                _farmer.Face(CellCenter(_started) - _farmer.transform.position, false);
            }

            return remaining;
        }

        /// <summary>Hammer blow: steps (or, from further away, pops) to the cell and swings; the block lands at the blow.</summary>
        private void Strike(float now, float distance)
        {
            _taps--;
            _striking = true;
            Vector2 spot = StandPoint(_started);
            Vector3 feet = new Vector3(spot.x, WorkHeight(_started, spot), spot.y);
            _liftTime = 1f;
            if (distance > _teleportDistance)
            {
                Puff(_farmer.transform.position + Vector3.up * 0.8f);
                _farmer.Teleport(feet, CellCenter(_started));
                Puff(feet + Vector3.up * 0.8f);
            }
            else
            {
                _farmer.transform.position = feet;
                _farmer.GroundY = feet.y;
            }

            _path.Clear();
            _speed = 0f;
            _hitTime = now + _swingDuration * Farmer.HitMoment;
            _farmer.SetWalkSpeed(0f);
            _farmer.Face(CellCenter(_started) - feet, true);
            _farmer.Swing(_swingDuration, _flying ? 0f : 0.3f * _by[_started]);
        }

        private void PlaceNext()
        {
            int end = Mathf.Min(_started + _blocksPerTap, _target);
            int row = _by[_started];
            float now = Time.time;
            for (int i = _started; i < end; i++)
            {
                _solid[Cell(_bx[i], _by[i], _bz[i])] = true;
                if (_bid[i] == VoxelMesher.WhiteDoor) _solid[Cell((_doorMin + _doorMax) / 2, _by[i], _bz[i])] = true;
            }

            for (int i = _started; i < end; i++)
            {
                Pop p = new Pop();
                p.Index = i;
                // doors are thin panels: they just appear (like the reference), only cubes wobble
                p.Start = _bid[i] == VoxelMesher.WhiteDoor ? now - _popDuration : now;
                p.T = GetPopBlock(i);
                p.T.localPosition = new Vector3(_bx[i] + 0.5f, _by[i], _bz[i] + 0.5f);
                p.T.localScale = PopScale(0f);
                p.T.gameObject.SetActive(true);
                _pops.Add(p);
                Vector3 c = CellCenter(i);
                _fx.Flash(c, BlockSize(i));
                _fx.BurstBlock(c, _bid[i], end - _started > 1);
                int slot = SlotOf(_bid[i]);
                if (slot >= 0)
                {
                    _left[slot] = Mathf.Max(0, _left[slot] - 1);
                    _slotBump[slot] = 1.25f;
                }
            }

            _started = end;
            _frameTime = 0f;
            _lastInput = now;
            PlaySfx(_placeClip, 1f);
            _tick.pitch = 2.05f + 0.45f * Random.value;
            _tick.PlayOneShot(_placeClip, 0.2f);
            _farmer.Nod(0.32f);
            UpdateHud();
            if (_started < _total && _by[_started] != row)
            {
                PlaySfx(_rowClip, 0.6f);
                ShowBigText("GREAT!");
            }
        }

        private void UpdatePops(float now)
        {
            bool dirty = false;
            for (int i = _pops.Count - 1; i >= 0; i--)
            {
                Pop p = _pops[i];
                float t = (now - p.Start) / _popDuration;
                if (t >= 1f)
                {
                    p.T.gameObject.SetActive(false);
                    _popPool.Add(p.T);
                    _filled[Cell(_bx[p.Index], _by[p.Index], _bz[p.Index])] = true;
                    _placed++;
                    _pops.RemoveAt(i);
                    dirty = true;
                    continue;
                }

                p.T.localScale = PopScale(t);
            }

            if (dirty) RebuildBuilding();
        }

        /// <summary>Jelly bounce from the bottom of the cell, volume kept (flat = wide, tall = thin).</summary>
        private static Vector3 PopScale(float t)
        {
            int i = 0;
            while (i < PopTimes.Length - 2 && t >= PopTimes[i + 1]) i++;
            float a = Mathf.Clamp01((t - PopTimes[i]) / (PopTimes[i + 1] - PopTimes[i]));
            float e = i == 0 ? 1f - (1f - a) * (1f - a) : a * a * (3f - 2f * a);
            float h = PopHeights[i] + (PopHeights[i + 1] - PopHeights[i]) * e;
            float w = 1f / Mathf.Sqrt(h);
            return new Vector3(w, h, w);
        }

        // ================================================================== build effects

        private bool SolidAt(int x, int y, int z)
        {
            if (_solid != null && x >= 0 && y >= 0 && z >= 0 && x < _gridX && y < _gridY && z < _gridZ && _solid[Cell(x, y, z)]) return true;
            return _world.Solid(x, y, z);
        }

        /// <summary>Crackle of the chips: about every second one, never two in the same instant, louder when big and fast.</summary>
        private void OnChipLanded(float speed, float size)
        {
            float now = Time.time;
            if (_chipClips.Length == 0 || now < _nextChipSound || Random.value > 0.45f) return;
            _nextChipSound = now + 0.035f;
            float big = Mathf.Clamp01((size - 0.07f) / 0.13f);
            int clip = Mathf.Min(_chipClips.Length - 1, (int)(big * _chipClips.Length));
            PlaySfx(_chipClips[clip], 0.2f * Mathf.Clamp01(speed / 7f) * (0.5f + 0.5f * big));
        }

        /// <summary>White circle swelling on screen where the farmer leaves / arrives.</summary>
        private void Puff(Vector3 world)
        {
            Vector3 vp = _camera.WorldToViewportPoint(world);
            if (vp.z <= 0f || vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f) return;
            int oldest = 0;
            for (int i = 1; i < _puffs.Length; i++)
            {
                if (_puffAge[i] > _puffAge[oldest]) oldest = i;
            }

            Vector2 size = _canvasRect.rect.size;
            _puffAge[oldest] = 0f;
            _puffs[oldest].rectTransform.anchoredPosition = new Vector2(vp.x * size.x, vp.y * size.y);
            _puffs[oldest].gameObject.SetActive(true);
            DrawPuff(oldest);
        }

        private void DrawPuff(int i)
        {
            _puffs[i].rectTransform.localScale = _puffScales[i] * Mathf.Lerp(0.4f, 1.2f, _puffAge[i]);
            _puffs[i].color = new Color(1f, 1f, 1f, 0.85f * (1f - _puffAge[i]));
        }

        // ================================================================== finish / end card

        private void Finish()
        {
            _state = State.Finish;
            _stateTime = Time.time;
            _stick.Show(false);
            if (_flying)
            {
                _flying = false;
                _landing = true;
                _fallSpeed = 0f;
            }

            _flyPad.Show(false);
            _taps = 0;
            // face the celebration camera
            float yaw = _finishAngles.x * Mathf.Deg2Rad;
            Vector3 toCamera = new Vector3(-Mathf.Sin(yaw), 0f, -Mathf.Cos(yaw));
            _farmer.SetWalkSpeed(0f);
            _farmer.Face(toCamera, false);
            _farmer.Celebrate();
            ShowBigText("AWESOME!");
            PlaySfx(_fireworkClip, 0.7f);
            PlaySfx(_winClip, 1f);
            if (_firework != null) _firework.Play();
        }

        private void UpdateFinish(float now)
        {
            if (now - _stateTime >= _finishDuration) _flow.EndGame();
        }

        private void ShowEndcard()
        {
            _state = State.End;
            _stateTime = Time.time;
            _hud.SetActive(false);
            _selectFrame.gameObject.SetActive(false);
            _endcard.SetActive(true);
        }

        private void AnimateEndcard(float t)
        {
            for (int i = 0; i < _endcardRays.Length; i++) _endcardRays[i].localEulerAngles = new Vector3(0f, 0f, -t * 25f);
            float pulse = 1f + Mathf.Sin(t * 5f) * 0.06f;
            for (int i = 0; i < _endcardButtons.Length; i++) _endcardButtons[i].localScale = _buttonScales[i] * pulse;
        }

        // ================================================================== camera

        private void UpdateCamera(float dt, bool instant)
        {
            Vector3 p = _farmer.transform.position;
            float air = Mathf.Max(0f, _farmer.GroundY - _farmer.FloorY); // height above the ground
            p.y = _farmer.GroundY;
            Vector3 focus;
            Vector2 angles;
            float distance;
            if (_state == State.Walk)
            {
                Vector3 ahead = PlotCenter() - p;
                ahead.y = 0f;
                focus = p + Vector3.up * 0.9f + ahead.normalized * _walkLead;
                angles = Screen.width > Screen.height ? new Vector2(_walkAngles.x, _walkPitchLandscape) : _walkAngles;
                distance = _walkDistance;
            }
            else if (_state == State.Build)
            {
                Vector3 work = p;
                if (!_manual && _started < _total) work = Vector3.Lerp(p, CellCenter(_started), 0.5f);
                focus = Vector3.Lerp(PlotCenter(), work, _manual ? 1f : _buildFollow);
                focus.y = 0.5f + 0.8f * air;
                angles = _buildAngles;
                distance = _buildDistance;
            }
            else
            {
                focus = Vector3.Lerp(PlotCenter(), p, 0.8f);
                focus.y = 1f;
                angles = _finishAngles;
                distance = _finishDistance;
            }

            distance += _flyZoomOut * air;
            if (Screen.width > Screen.height) distance *= _landscapeDistanceScale;
            float k = instant ? 1f : 1f - Mathf.Exp(-_cameraSmooth * dt);
            // the walk camera sticks to the farmer, only the framing change is eased
            float kf = instant ? 1f : 1f - Mathf.Exp(-(_state == State.Walk ? 9f : _cameraSmooth) * dt);
            _focus = Vector3.Lerp(_focus, focus, kf);
            _yaw = Mathf.Lerp(_yaw, angles.x, k);
            _pitch = Mathf.Lerp(_pitch, angles.y, k);
            _distance = Mathf.Lerp(_distance, distance, k);
            Quaternion r = Quaternion.Euler(_pitch, _yaw, 0f);
            _camera.transform.rotation = r;
            _camera.transform.position = _focus - r * Vector3.forward * _distance;
        }

        // ================================================================== tutorial / HUD

        private void UpdateTutorial(float now, float dt)
        {
            bool idle = now - _lastInput >= _hintDelay || (_state == State.Walk && _lastInput <= _startTime);
            bool frame = _state == State.Build && _started < _target;
            if (_selectFrame.gameObject.activeSelf != frame) _selectFrame.gameObject.SetActive(frame);
            if (frame)
            {
                _frameTime += dt;
                _selectFrame.position = CellCenter(_started);
                _selectFrame.localScale = BlockSize(_started) * _frameSize * (1f + 0.025f * (1f + Mathf.Sin(now * 5f)));
                // drawn from corner to corner in half a second, held for another half, again
                _frameMaterial.SetFloat("_Reveal", Mathf.Clamp01((_frameTime % 1f) / 0.5f));
                _frameMaterial.color = new Color(1f, 1f, 1f, 0.7f + 0.2f * Mathf.Sin(now * 5f));
            }

            bool tip = (_state == State.Walk) || (_state == State.Build && _started == 0);
            if (_tip.activeSelf != tip) _tip.SetActive(tip);
            if (tip) _tipText.rectTransform.localScale = _tipScale * (1f + Mathf.Sin((now - _startTime) * 4f) * _tipPulseAmount);

            bool hand = (_state == State.Walk || frame) && idle && !_stick.Held && !_manual && !_landing;
            if (_hand.gameObject.activeSelf != hand) _hand.gameObject.SetActive(hand);
            if (!hand)
            {
                if (_state == State.Walk && !_stick.Held) _stick.Demo(Vector2.zero);
                _handPlaced = false;
                return;
            }

            if (_state == State.Walk)
            {
                // press on the stick, drag it up (towards the plot), let go
                float t = ((now - _startTime) % 1.7f) / 1.7f;
                float push = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.15f) / 0.4f));
                if (t > 0.88f) push = Mathf.SmoothStep(1f, 0f, (t - 0.88f) / 0.12f);
                Vector2 offset = new Vector2(0f, push * _stick.Radius * 0.9f);
                _stick.Demo(offset);
                _hand.anchoredPosition = _stick.Home + offset;
                _hand.localScale = _handScale * (t < 0.1f || t > 0.88f ? 1f : 0.88f);
                return;
            }

            Vector3 vp = _camera.WorldToViewportPoint(CellCenter(_started));
            Vector2 size = _canvasRect.rect.size;
            Vector2 target = new Vector2(vp.x * size.x, vp.y * size.y);
            _handPos = _handPlaced ? Vector2.Lerp(_handPos, target, 1f - Mathf.Exp(-12f * dt)) : target;
            _handPlaced = true;
            _hand.anchoredPosition = _handPos;
            _hand.localScale = _handScale * Mathf.Lerp(0.85f, 1f, Mathf.Abs(Mathf.Sin(now * 4f)));
        }

        private void ShowBigText(string text)
        {
            _bigText.text = text;
            _bigTime = Time.time;
            _bigText.gameObject.SetActive(true);
        }

        private void AnimateHud(float now, float dt)
        {
            for (int i = 0; i < _slotIcons.Length; i++)
            {
                if (_slotBump[i] <= 1f) continue;
                _slotBump[i] = Mathf.Max(1f, _slotBump[i] - dt * 0.83f);
                _slotIcons[i].localScale = Vector3.one * _slotBump[i];
            }

            for (int i = 0; i < _puffs.Length; i++)
            {
                if (_puffAge[i] >= 1f) continue;
                _puffAge[i] = Mathf.Min(1f, _puffAge[i] + dt / 0.22f);
                DrawPuff(i);
                if (_puffAge[i] >= 1f) _puffs[i].gameObject.SetActive(false);
            }

            if (!_bigText.gameObject.activeSelf) return;
            float t = now - _bigTime;
            if (t > 1.1f)
            {
                _bigText.gameObject.SetActive(false);
                return;
            }

            float s = t < 0.15f ? Mathf.Lerp(0.2f, 1.2f, t / 0.15f) : Mathf.Lerp(1.2f, 1f, Mathf.Clamp01((t - 0.15f) / 0.15f));
            _bigText.rectTransform.localScale = _bigScale * s;
            Color c = _bigText.color;
            _bigText.color = new Color(c.r, c.g, c.b, Mathf.Clamp01((1.1f - t) / 0.3f));
        }

        private void UpdateHud()
        {
            string label = _started + "/" + _total;
            _progressText.text = label;
            _progressTextShadow.text = label;
            _progressFill.fillAmount = _total > 0 ? Mathf.Clamp01(_started / (float)_total) : 0f;
            int selected = _started < _total ? SlotOf(_bid[_started]) : -1;
            for (int i = 0; i < _slotIds.Length; i++)
            {
                _slotSelect[i].SetActive(i == selected);
                _slotCounts[i].text = _left[i].ToString();
            }
        }

        // ================================================================== blueprint / meshes

        private void LoadBlueprint()
        {
            string[] lines = _blueprint.text.Replace("\r", "").Split('\n');
            int n = 0;
            for (int i = 0; i < lines.Length; i++) if (lines[i].Length > 0) n++;
            _total = n;
            _bx = new int[n];
            _by = new int[n];
            _bz = new int[n];
            _bid = new int[n];
            _left = new int[_slotIds.Length];
            _walls = new Vector4(999f, 999f, -999f, -999f);
            for (int i = 0; i < n; i++)
            {
                string[] p = lines[i].Split(' ');
                _bx[i] = int.Parse(p[0]);
                _by[i] = int.Parse(p[1]);
                _bz[i] = int.Parse(p[2]);
                _bid[i] = int.Parse(p[3]);
                _gridX = Mathf.Max(_gridX, _bx[i] + 1);
                _gridY = Mathf.Max(_gridY, _by[i] + 1);
                _gridZ = Mathf.Max(_gridZ, _bz[i] + 1);
                int slot = SlotOf(_bid[i]);
                if (slot >= 0) _left[slot]++;
                if (_bid[i] == VoxelMesher.WhiteDoor)
                {
                    _doorMin = Mathf.Min(_doorMin, _bx[i]);
                    _doorMax = Mathf.Max(_doorMax, _bx[i]);
                }

                if (_by[i] != 0) continue;
                _walls = new Vector4(Mathf.Min(_walls.x, _bx[i]), Mathf.Min(_walls.y, _bz[i]),
                    Mathf.Max(_walls.z, _bx[i] + 1), Mathf.Max(_walls.w, _bz[i] + 1));
            }

            _idGrid = new int[_gridX * _gridY * _gridZ];
            _filled = new bool[_idGrid.Length];
            _solid = new bool[_idGrid.Length];
            for (int i = 0; i < n; i++) _idGrid[Cell(_bx[i], _by[i], _bz[i])] = _bid[i];
        }

        private void RebuildBuilding()
        {
            _builder.Clear();
            for (int i = 0; i < _started; i++)
            {
                int x = _bx[i], y = _by[i], z = _bz[i];
                if (!_filled[Cell(x, y, z)]) continue;
                if (_bid[i] == VoxelMesher.WhiteDoor)
                {
                    _builder.AddDoorLeaf(new Vector3(_doorMin, y, z), _bid[i], DoorLeaf(i), DoorLeafWidth());
                    continue;
                }

                bool clear = VoxelMesher.IsTransparent(_bid[i]);
                for (int f = 0; f < 6; f++)
                {
                    Vector3Int d = VoxelMesher.Dirs[f];
                    int nx = x + d.x, ny = y + d.y, nz = z + d.z;
                    if (nx >= 0 && ny >= 0 && nz >= 0 && nx < _gridX && ny < _gridY && nz < _gridZ)
                    {
                        int c = Cell(nx, ny, nz);
                        if (_filled[c] && (clear || !VoxelMesher.IsTransparent(_idGrid[c]))) continue;
                    }

                    _builder.AddFace(new Vector3(x, y, z), f, _bid[i]);
                }
            }

            _builder.ToMesh("Building", _buildingMesh);
        }

        private Transform GetPopBlock(int index)
        {
            int id = _bid[index];
            Transform t;
            if (_popPool.Count > 0)
            {
                t = _popPool[_popPool.Count - 1];
                _popPool.RemoveAt(_popPool.Count - 1);
            }
            else
            {
                var go = new GameObject("PopBlock");
                go.transform.SetParent(_placedMesh.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = new Mesh();
                go.AddComponent<MeshRenderer>().sharedMaterial = _blockMaterial;
                t = go.transform;
            }

            // pivot = bottom centre of the cell
            _builder.Clear();
            Vector3 origin = new Vector3(-0.5f, 0f, -0.5f);
            if (id == VoxelMesher.WhiteDoor) _builder.AddDoorLeaf(origin + Vector3.right * (_doorMin - _bx[index]), id, DoorLeaf(index), DoorLeafWidth());
            else _builder.AddCube(origin, id);
            _builder.ToMesh("PopBlock", t.GetComponent<MeshFilter>().sharedMesh);
            return t;
        }

        // ================================================================== geometry helpers

        private Vector3 PlotCenter()
        {
            return new Vector3(_plotSize.x * 0.5f, 0f, _plotSize.y * 0.5f);
        }

        /// <summary>Centre of a blueprint entry: a cell, or a whole door leaf.</summary>
        private Vector3 CellCenter(int i)
        {
            if (_bid[i] == VoxelMesher.WhiteDoor)
                return new Vector3(_doorMin + (DoorLeaf(i) + 0.5f) * DoorLeafWidth(), _by[i] + 1f, _bz[i] + 0.5f);
            return new Vector3(_bx[i] + 0.5f, _by[i] + 0.5f, _bz[i] + 0.5f);
        }

        private Vector3 BlockSize(int i)
        {
            return _bid[i] == VoxelMesher.WhiteDoor ? new Vector3(DoorLeafWidth(), 2f, 1f) : Vector3.one;
        }

        private int DoorLeaf(int i)
        {
            return _bx[i] == _doorMin ? 0 : 1;
        }

        private float DoorLeafWidth()
        {
            return (_doorMax - _doorMin + 1) * 0.5f;
        }

        /// <summary>Where the farmer stands to build a cell: outside the wall it belongs to.</summary>
        private Vector2 StandPoint(int i)
        {
            float x = _bx[i] + 0.5f, z = _bz[i] + 0.5f;
            float l = x - _walls.x, r = _walls.z - x, n = z - _walls.y, f = _walls.w - z;
            float m = Mathf.Min(Mathf.Min(l, r), Mathf.Min(n, f));
            if (n <= m + 0.01f) z = _walls.y - _standDistance;
            else if (f <= m + 0.01f) z = _walls.w + _standDistance;
            if (l <= m + 0.01f) x = _walls.x - _standDistance;
            else if (r <= m + 0.01f) x = _walls.z + _standDistance;
            return new Vector2(x, z);
        }

        private Vector3 KeepOutsideWalls(Vector3 p)
        {
            const float gap = 0.45f;
            float l = p.x - (_walls.x - gap), r = _walls.z + gap - p.x, n = p.z - (_walls.y - gap), f = _walls.w + gap - p.z;
            if (l <= 0f || r <= 0f || n <= 0f || f <= 0f) return p;
            float m = Mathf.Min(Mathf.Min(l, r), Mathf.Min(n, f));
            if (m == l) p.x -= l;
            else if (m == r) p.x += r;
            else if (m == n) p.z -= n;
            else p.z += f;
            return p;
        }

        /// <summary>Straight line when the walls are not in the way, otherwise around the shortest side.</summary>
        private void FindPath(Vector2 from, Vector2 to)
        {
            _path.Clear();
            if (!CrossesWalls(from, to))
            {
                _path.Add(to);
                return;
            }

            float s = _standDistance;
            Vector2[] corner =
            {
                new Vector2(_walls.x - s, _walls.y - s), new Vector2(_walls.x - s, _walls.w + s),
                new Vector2(_walls.z + s, _walls.w + s), new Vector2(_walls.z + s, _walls.y - s),
            };
            float best = float.MaxValue;
            int bestStart = 0, bestDir = 1, bestCount = 0;
            for (int start = 0; start < 4; start++)
            {
                if (CrossesWalls(from, corner[start])) continue;
                for (int dir = -1; dir <= 1; dir += 2)
                {
                    float length = (corner[start] - from).magnitude;
                    int c = start;
                    for (int count = 1; count <= 3; count++)
                    {
                        if (!CrossesWalls(corner[c], to))
                        {
                            float whole = length + (to - corner[c]).magnitude;
                            if (whole < best)
                            {
                                best = whole;
                                bestStart = start;
                                bestDir = dir;
                                bestCount = count;
                            }

                            break;
                        }

                        int next = (c + dir + 4) % 4;
                        length += (corner[next] - corner[c]).magnitude;
                        c = next;
                    }
                }
            }

            for (int i = 0, c = bestStart; i < bestCount; i++, c = (c + bestDir + 4) % 4) _path.Add(corner[c]);
            _path.Add(to);
        }

        private bool CrossesWalls(Vector2 a, Vector2 b)
        {
            const float gap = 0.3f;
            float t0 = 0f, t1 = 1f;
            Vector2 d = b - a;
            return Clip(-d.x, a.x - (_walls.x - gap), ref t0, ref t1) && Clip(d.x, _walls.z + gap - a.x, ref t0, ref t1)
                   && Clip(-d.y, a.y - (_walls.y - gap), ref t0, ref t1) && Clip(d.y, _walls.w + gap - a.y, ref t0, ref t1)
                   && t1 - t0 > 0.0001f;
        }

        private static bool Clip(float p, float q, ref float t0, ref float t1)
        {
            if (Mathf.Abs(p) < 0.00001f) return q > 0f;
            float r = q / p;
            if (p < 0f)
            {
                if (r > t1) return false;
                if (r > t0) t0 = r;
            }
            else
            {
                if (r < t0) return false;
                if (r < t1) t1 = r;
            }

            return true;
        }

        private int Cell(int x, int y, int z)
        {
            return (y * _gridZ + z) * _gridX + x;
        }

        private int SlotOf(int id)
        {
            for (int i = 0; i < _slotIds.Length; i++)
            {
                if (_slotIds[i] == id) return i;
            }

            return -1;
        }

        private void PlaySfx(AudioClip clip, float volume)
        {
            if (clip != null) _sfx.PlayOneShot(clip, volume);
        }
    }
}
