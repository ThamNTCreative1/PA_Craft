using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockCraft
{
    /// <summary>
    /// Block Craft playable.
    /// 1. A tutorial hand + dashed frame show the exact cell of the reference house to build next.
    /// 2. Every tap builds the next batch of blocks of the reference house (bottom-up, layer by layer);
    ///    the hand keeps following the next cell after every tap.
    /// 3. When the configured part of the house (default: half) is done → pause → end card.
    /// 4. No tap for <see cref="_idleCtaTime"/> seconds → end card.
    /// 5. End card only calls LifeCycle.GameEnded(); the store opens on the next tap on the screen.
    /// Critical flow runs from Update (no tweens) — see Luna pitfalls.
    /// </summary>
    public class BlockCraftGame : MonoBehaviour
    {
        private enum State { Play, Pause, End }

        [Header("Luna")] [LunaPlaygroundField("Blocks Per Tap")] [SerializeField]
        private int _blocksPerTap = 1;

        [LunaPlaygroundField("Blocks To CTA (0 = use percent)")] [SerializeField]
        private int _ctaBlockCount = 30;

        [LunaPlaygroundField("Build Percent Before CTA (0-1)")] [SerializeField]
        private float _ctaBuildPercent = 1f;

        [LunaPlaygroundField("Idle Time To CTA (seconds)")] [SerializeField]
        private float _idleCtaTime = 30f;

        [SerializeField] private float _pauseBeforeEndcard = 0.5f;
        [SerializeField] private float _tutorialDelay = 0.6f;

        [Header("Building data (ordered build sequence, building-local cells)")]
        [SerializeField] private int[] _bx;
        [SerializeField] private int[] _by;
        [SerializeField] private int[] _bz;
        [SerializeField] private int[] _bid;
        [SerializeField] private Vector3Int _gridSize = new Vector3Int(11, 17, 11);

        [Header("World")]
        [SerializeField] private Transform _buildingRoot;
        [SerializeField] private MeshFilter _placedMesh;
        [SerializeField] private MeshFilter _ghostMesh;
        [SerializeField] private Transform _selectFrame;
        [SerializeField] private Material _blockMaterial;
        [SerializeField] private int _ghostCount = 12;
        [SerializeField] private float _popDuration = 0.2f;
        [SerializeField] private float _popStagger = 0.018f;
        [SerializeField] private ParticleSystem _firework;
        [SerializeField] private ParticleSystem _placeDust;

        [Header("Camera")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Vector3 _cameraDirection = new Vector3(-0.45f, 0.42f, 0.79f);
        [SerializeField] private float _cameraDistance = 13f;
        [SerializeField] private float _cameraRevealDistance = 40f;
        [SerializeField] private float _cameraSmooth = 3.5f;
        // landscape: camera tilts up by aiming this far above the target, so the build spot sits lower on screen
        [SerializeField] private float _landscapeLookUp = 2.2f;

        [Header("UI")]
        [SerializeField] private RectTransform _canvasRect;
        [SerializeField] private RectTransform _hand;
        [SerializeField] private GameObject _tip;
        [SerializeField] private RectTransform _tipPulse;
        [SerializeField] private float _tipPulseAmount = 0.08f;
        [SerializeField] private float _tipPulseSpeed = 4f;
        [SerializeField] private Image _progressFill;
        [SerializeField] private TMPro.TMP_Text _progressText;
        [SerializeField] private TMPro.TMP_Text _progressTextShadow;
        // true: the yellow bar fills up to the CTA block count (full bar at CTA); the text still shows x/total
        [SerializeField] private bool _barFillsToCta = false;
        [SerializeField] private int[] _slotIds;
        [SerializeField] private GameObject[] _slotSelect;
        [SerializeField] private TMPro.TMP_Text[] _slotCounts;
        [SerializeField] private Button _installButton;
        [SerializeField] private GameObject _hud;
        [SerializeField] private GameObject _endcard;
        // one entry per end card layout (portrait / landscape)
        [SerializeField] private RectTransform[] _endcardButtons;
        [SerializeField] private RectTransform[] _endcardRays;
        [SerializeField] private RectTransform[] _endcardHands;

        [Header("Audio")]
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _sfx;
        [SerializeField] private AudioClip _placeClip;
        [SerializeField] private AudioClip _layerClip;
        [SerializeField] private AudioClip _fireworkClip;
        [SerializeField] private AudioClip _winClip;

        private State _state = State.Play;
        private bool _gameEndedSent;
        private int _total;
        private int _target;          // number of blocks that ends the game play
        private int _queued;          // blocks handed to the pop animation
        private int _placed;          // blocks merged into the building mesh
        private bool[] _occupied;
        private int[] _idGrid;
        private bool _meshDirty;
        private float _lastInputTime;
        private float _stateTime;
        private float _startTime;
        private float _endcardShownTime;

        private Mesh _placedMeshAsset;
        private Mesh _ghostMeshAsset;
        private readonly VoxelMesher.Builder _builder = new VoxelMesher.Builder();
        private readonly List<Pop> _pops = new List<Pop>();
        private readonly List<Transform> _popPool = new List<Transform>();
        private Mesh[] _cubeMeshes; // index = position in _slotIds (+1 fallback)
        private int[] _remainingPerSlot;

        private Vector3 _camTargetPos;
        private Vector3 _camLookAt;
        private Vector3 _camLookCurrent;
        private Vector2 _handPos;
        private bool _handPlaced;
        private Vector3 _handBaseScale = Vector3.one;
        private Vector3 _frameBaseScale = Vector3.one;
        private Vector3 _tipBaseScale = Vector3.one;
        private Vector3[] _endButtonBaseScales;
        private Vector3[] _endHandBaseScales;
        private int _lastLayerSound = -1;

        private class Pop
        {
            public int Index;
            public float Start;
            public Transform Cube;
        }

        private void Awake()
        {
            if (_camera == null) _camera = Camera.main;
            if (_hand != null) _handBaseScale = _hand.localScale;
            if (_selectFrame != null) _frameBaseScale = _selectFrame.localScale;
            if (_tipPulse != null) _tipBaseScale = _tipPulse.localScale;
            _endButtonBaseScales = BaseScales(_endcardButtons);
            _endHandBaseScales = BaseScales(_endcardHands);
        }

        private void Start()
        {
            _total = _bid != null ? _bid.Length : 0;
            _target = _ctaBlockCount > 0
                ? Mathf.Clamp(_ctaBlockCount, 1, _total)
                : Mathf.Clamp(Mathf.CeilToInt(_total * Mathf.Clamp01(_ctaBuildPercent)), 1, _total);
            _blocksPerTap = Mathf.Max(1, _blocksPerTap);
            // Luna does not deserialize Vector3Int fields (it keeps the code default) → derive the grid from the data
            int gx = 1, gy = 1, gz = 1;
            for (int i = 0; i < _total; i++)
            {
                gx = Mathf.Max(gx, _bx[i] + 1);
                gy = Mathf.Max(gy, _by[i] + 1);
                gz = Mathf.Max(gz, _bz[i] + 1);
            }

            _gridSize = new Vector3Int(gx, gy, gz);
            _occupied = new bool[_gridSize.x * _gridSize.y * _gridSize.z];
            _idGrid = new int[_occupied.Length];
            for (int i = 0; i < _total; i++) _idGrid[CellIndex(_bx[i], _by[i], _bz[i])] = _bid[i];

            _placedMeshAsset = new Mesh();
            _placedMeshAsset.name = "PlacedBlocks";
            _ghostMeshAsset = new Mesh();
            _ghostMeshAsset.name = "GhostBlocks";
            if (_placedMesh != null) _placedMesh.sharedMesh = _placedMeshAsset;
            if (_ghostMesh != null) _ghostMesh.sharedMesh = _ghostMeshAsset;

            BuildCubeMeshes();
            _remainingPerSlot = new int[_slotIds != null ? _slotIds.Length : 0];
            for (int i = 0; i < _total; i++)
            {
                int s = SlotOf(_bid[i]);
                if (s >= 0) _remainingPerSlot[s]++;
            }

            if (_installButton != null) _installButton.onClick.AddListener(OnInstallButton);
            if (_endcard != null) _endcard.SetActive(false);
            if (_hud != null) _hud.SetActive(true);
            if (_music != null) _music.Play();

            _startTime = Time.time;
            _lastInputTime = Time.time;
            RebuildPlacedMesh();
            RebuildGhost();
            UpdateUi();
            AimCamera(true);
            UpdateHand(true);
        }

        private void Update()
        {
            float now = Time.time;
            switch (_state)
            {
                case State.Play:
                    if (Input.GetMouseButtonDown(0) && !IsOverInstallButton())
                    {
                        _lastInputTime = now;
                        BuildNextBatch();
                    }

                    if (now - _lastInputTime >= _idleCtaTime)
                    {
                        ShowEndcard();
                    }

                    break;

                case State.Pause:
                    if (now - _stateTime >= _pauseBeforeEndcard)
                    {
                        ShowEndcard();
                    }

                    break;

                case State.End:
                    // tap on the end card → store (ignore the tap that may have triggered the card)
                    if (Input.GetMouseButtonDown(0) && now - _endcardShownTime > 0.25f)
                    {
                        OpenStore();
                    }

                    AnimateEndcard(now);
                    break;
            }

            UpdatePops(now);
            if (_meshDirty)
            {
                _meshDirty = false;
                RebuildPlacedMesh();
                UpdateUi();
                if (_state == State.Play && _placed >= _target && _pops.Count == 0)
                {
                    EnterPause();
                }
            }

            UpdateCamera();
            UpdateHand(false);
            PulseTip();
        }

        // ------------------------------------------------------------------ build

        private void BuildNextBatch()
        {
            if (_queued >= _target) return;

            int end = Mathf.Min(_queued + _blocksPerTap, _target);
            float now = Time.time;
            for (int i = _queued; i < end; i++)
            {
                Pop p = new Pop();
                p.Index = i;
                p.Start = now + (i - _queued) * _popStagger;
                p.Cube = GetPopCube(_bid[i]);
                p.Cube.localPosition = CellCenter(i);
                p.Cube.localScale = Vector3.zero;
                p.Cube.gameObject.SetActive(true);
                _pops.Add(p);
            }

            if (_placeDust != null)
            {
                try
                {
                    _placeDust.transform.position = _buildingRoot.TransformPoint(CellCenter(_queued + (end - _queued) / 2));
                    _placeDust.Play();
                }
                catch (System.Exception) { }
            }

            _queued = end;
            PlaySfx(_placeClip);
            int layer = _by[end - 1];
            if (end < _total && _by[end] != layer && layer != _lastLayerSound)
            {
                _lastLayerSound = layer;
                PlaySfx(_layerClip);
            }

            RebuildGhost();
            AimCamera(false);
        }

        private void UpdatePops(float now)
        {
            for (int i = _pops.Count - 1; i >= 0; i--)
            {
                Pop p = _pops[i];
                float t = (now - p.Start) / _popDuration;
                if (t < 0f) continue;
                if (t >= 1f)
                {
                    p.Cube.gameObject.SetActive(false);
                    _popPool.Add(p.Cube);
                    MarkPlaced(p.Index);
                    _pops.RemoveAt(i);
                    continue;
                }

                // overshoot pop 0 → 1.15 → 1
                float s = t < 0.6f ? Mathf.Lerp(0f, 1.15f, t / 0.6f) : Mathf.Lerp(1.15f, 1f, (t - 0.6f) / 0.4f);
                p.Cube.localScale = new Vector3(s, s, s);
            }
        }

        private void MarkPlaced(int index)
        {
            _occupied[CellIndex(_bx[index], _by[index], _bz[index])] = true;
            _placed++;
            int s = SlotOf(_bid[index]);
            if (s >= 0) _remainingPerSlot[s] = Mathf.Max(0, _remainingPerSlot[s] - 1);
            _meshDirty = true;
        }

        private void EnterPause()
        {
            _state = State.Pause;
            _stateTime = Time.time;
            SetTutorialVisible(false);
            if (_ghostMesh != null) _ghostMesh.gameObject.SetActive(false);
            PlaySfx(_fireworkClip);
            PlaySfx(_winClip);
            if (_firework != null)
            {
                try { _firework.Play(); } catch (System.Exception) { }
            }

            // pull back to show the half-built house
            Vector3 center = _buildingRoot.TransformPoint(new Vector3(_gridSize.x * 0.5f, _by[_target - 1] * 0.5f + 1f, _gridSize.z * 0.5f));
            _camLookAt = center;
            // pull back just enough for what has been built (low wall → close, full house → far)
            float built = Mathf.Clamp01((_by[_target - 1] + 1f) / _gridSize.y);
            _camTargetPos = center + _cameraDirection.normalized * Mathf.Lerp(_cameraDistance + 5f, _cameraRevealDistance, built);
        }

        private void ShowEndcard()
        {
            if (_state == State.End) return;
            _state = State.End;
            _endcardShownTime = Time.time;
            SetTutorialVisible(false);
            if (_hud != null) _hud.SetActive(false);
            if (_endcard != null) _endcard.SetActive(true);
            NotifyGameEnded();
        }

        /// <summary>Top-left INSTALL button: end the game for the network and open the store.</summary>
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

        // ------------------------------------------------------------------ meshes

        private void RebuildPlacedMesh()
        {
            _builder.Clear();
            for (int i = 0; i < _total; i++)
            {
                int x = _bx[i], y = _by[i], z = _bz[i];
                if (!_occupied[CellIndex(x, y, z)]) continue;
                bool selfTransparent = VoxelMesher.IsTransparent(_bid[i]);
                for (int f = 0; f < 6; f++)
                {
                    Vector3Int d = VoxelMesher.Dirs[f];
                    int nx = x + d.x, ny = y + d.y, nz = z + d.z;
                    if (InGrid(nx, ny, nz) && _occupied[CellIndex(nx, ny, nz)])
                    {
                        int nid = IdAt(nx, ny, nz);
                        // hide faces between solid blocks, and between two glass blocks
                        if (!VoxelMesher.IsTransparent(nid) || selfTransparent) continue;
                    }

                    _builder.AddFace(new Vector3(x, y, z), f, _bid[i]);
                }
            }

            _builder.ToMesh("PlacedBlocks", _placedMeshAsset);
        }

        private void RebuildGhost()
        {
            if (_ghostMesh == null) return;
            _builder.Clear();
            int end = Mathf.Min(_queued + Mathf.Max(_blocksPerTap, _ghostCount), _target);
            for (int i = _queued; i < end; i++)
            {
                _builder.AddCube(new Vector3(_bx[i], _by[i], _bz[i]), _bid[i], 0.98f);
            }

            _builder.ToMesh("GhostBlocks", _ghostMeshAsset);
        }

        private void BuildCubeMeshes()
        {
            int n = _slotIds != null ? _slotIds.Length : 0;
            _cubeMeshes = new Mesh[n + 1];
            for (int i = 0; i <= n; i++)
            {
                int id = i < n ? _slotIds[i] : VoxelMesher.Stone;
                _builder.Clear();
                _builder.AddCube(new Vector3(-0.5f, -0.5f, -0.5f), id);
                _cubeMeshes[i] = _builder.ToMesh("Cube_" + id);
            }
        }

        private Transform GetPopCube(int id)
        {
            Transform t;
            if (_popPool.Count > 0)
            {
                t = _popPool[_popPool.Count - 1];
                _popPool.RemoveAt(_popPool.Count - 1);
            }
            else
            {
                GameObject go = new GameObject("PopBlock");
                go.transform.SetParent(_buildingRoot, false);
                go.AddComponent<MeshFilter>();
                MeshRenderer mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = _blockMaterial;
                t = go.transform;
            }

            int s = SlotOf(id);
            t.GetComponent<MeshFilter>().sharedMesh = _cubeMeshes[s >= 0 ? s : _cubeMeshes.Length - 1];
            return t;
        }

        // ------------------------------------------------------------------ camera / tutorial

        private void AimCamera(bool instant)
        {
            if (_camera == null || _buildingRoot == null || _total == 0) return;
            int next = Mathf.Min(_queued, _total - 1);
            int mid = Mathf.Min(_queued + _blocksPerTap / 2, _target - 1, _total - 1);
            Vector3 a = _buildingRoot.TransformPoint(CellCenter(next));
            Vector3 b = _buildingRoot.TransformPoint(CellCenter(Mathf.Max(next, mid)));
            Vector3 focus = Vector3.Lerp(a, b, 0.3f);
            _camLookAt = focus + Vector3.down * 0.3f;
            _camTargetPos = focus + _cameraDirection.normalized * _cameraDistance;
            if (instant)
            {
                _camera.transform.position = _camTargetPos;
                _camLookCurrent = _camLookAt + Vector3.up * LandscapeLookUp();
                _camera.transform.LookAt(_camLookCurrent);
            }
        }

        private void UpdateCamera()
        {
            if (_camera == null) return;
            float k = 1f - Mathf.Exp(-_cameraSmooth * Time.deltaTime);
            Transform ct = _camera.transform;
            ct.position = Vector3.Lerp(ct.position, _camTargetPos, k);
            _camLookCurrent = Vector3.Lerp(_camLookCurrent, _camLookAt + Vector3.up * LandscapeLookUp(), k);
            ct.LookAt(_camLookCurrent);
        }

        private float LandscapeLookUp()
        {
            return Screen.width > Screen.height ? _landscapeLookUp : 0f;
        }

        private void UpdateHand(bool instant)
        {
            if (_state != State.Play || _total == 0) return;
            bool show = Time.time - _startTime >= _tutorialDelay && _queued < _target;
            SetTutorialVisible(show);
            if (!show) return;

            // target cell = the next block to build (middle of the next batch so the hand sits on the run)
            int idx = Mathf.Min(_queued, _target - 1);
            Vector3 cell = CellCenter(idx);
            if (_selectFrame != null)
            {
                _selectFrame.localPosition = cell;
                float pulse = 1f + Mathf.Sin(Time.time * 6f) * 0.04f;
                _selectFrame.localScale = _frameBaseScale * pulse;
            }

            if (_hand == null || _canvasRect == null || _camera == null) return;
            Vector3 vp = _camera.WorldToViewportPoint(_buildingRoot.TransformPoint(cell));
            if (vp.z <= 0f) return;
            Vector2 size = _canvasRect.rect.size;
            Vector2 target = new Vector2(vp.x * size.x, vp.y * size.y);
            if (instant || !_handPlaced)
            {
                _handPos = target;
                _handPlaced = true;
            }
            else
            {
                _handPos = Vector2.Lerp(_handPos, target, 1f - Mathf.Exp(-12f * Time.deltaTime));
            }

            _hand.anchoredPosition = _handPos;
            // tap motion
            float tap = Mathf.Abs(Mathf.Sin(Time.time * 4f));
            _hand.localScale = _handBaseScale * Mathf.Lerp(0.85f, 1f, tap);
        }

        private void PulseTip()
        {
            if (_tipPulse == null || !_tipPulse.gameObject.activeInHierarchy) return;
            float s = 1f + Mathf.Sin((Time.time - _startTime) * _tipPulseSpeed) * _tipPulseAmount;
            _tipPulse.localScale = _tipBaseScale * s;
        }

        private void SetTutorialVisible(bool visible)
        {
            // the hand only demonstrates the very first tap; afterwards the dashed frame + ghost guide the player
            bool handVisible = visible && _queued == 0;
            if (_hand != null && _hand.gameObject.activeSelf != handVisible) _hand.gameObject.SetActive(handVisible);
            if (_selectFrame != null && _selectFrame.gameObject.activeSelf != visible) _selectFrame.gameObject.SetActive(visible);
            if (_tip != null)
            {
                bool tipVisible = visible && _queued == 0;
                if (_tip.activeSelf != tipVisible) _tip.SetActive(tipVisible);
            }
        }

        // ------------------------------------------------------------------ UI

        private void UpdateUi()
        {
            // text = progress of the whole house (x/total); the bar can fill up to the CTA goal instead
            string label = _placed + "/" + _total;
            if (_progressText != null) _progressText.text = label;
            if (_progressTextShadow != null) _progressTextShadow.text = label;
            int barGoal = _barFillsToCta ? _target : _total;
            float progress = barGoal > 0 ? Mathf.Clamp01(_placed / (float)barGoal) : 0f;
            if (_progressFill != null)
            {
                if (_progressFill.type == Image.Type.Filled)
                {
                    _progressFill.fillAmount = progress;
                }
                else
                {
                    // simple/sliced bar: stretch its right edge
                    RectTransform fillRect = _progressFill.rectTransform;
                    fillRect.anchorMax = new Vector2(progress, 1f);
                }
            }

            int nextId = _queued < _total ? _bid[Mathf.Min(_queued, _total - 1)] : -1;
            int selected = SlotOf(nextId);
            for (int i = 0; i < (_slotIds != null ? _slotIds.Length : 0); i++)
            {
                if (_slotSelect != null && i < _slotSelect.Length && _slotSelect[i] != null)
                    _slotSelect[i].SetActive(i == selected);
                if (_slotCounts != null && i < _slotCounts.Length && _slotCounts[i] != null)
                    _slotCounts[i].text = _remainingPerSlot[i].ToString();
            }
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

        private static Vector3[] BaseScales(RectTransform[] items)
        {
            int n = items != null ? items.Length : 0;
            var result = new Vector3[n];
            for (int i = 0; i < n; i++) result[i] = items[i] != null ? items[i].localScale : Vector3.one;
            return result;
        }

        private bool IsOverInstallButton()
        {
            if (_installButton == null || !_installButton.gameObject.activeInHierarchy) return false;
            RectTransform rt = _installButton.transform as RectTransform;
            return RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition, null);
        }

        private void PlaySfx(AudioClip clip)
        {
            if (_sfx != null && clip != null) _sfx.PlayOneShot(clip);
        }

        // ------------------------------------------------------------------ helpers

        private Vector3 CellCenter(int index)
        {
            return new Vector3(_bx[index] + 0.5f, _by[index] + 0.5f, _bz[index] + 0.5f);
        }

        private int CellIndex(int x, int y, int z)
        {
            return (y * _gridSize.z + z) * _gridSize.x + x;
        }

        private bool InGrid(int x, int y, int z)
        {
            return x >= 0 && y >= 0 && z >= 0 && x < _gridSize.x && y < _gridSize.y && z < _gridSize.z;
        }

        private int IdAt(int x, int y, int z)
        {
            return _idGrid[CellIndex(x, y, z)];
        }

        private int SlotOf(int id)
        {
            if (_slotIds == null) return -1;
            for (int i = 0; i < _slotIds.Length; i++)
            {
                if (_slotIds[i] == id) return i;
            }

            return -1;
        }
    }
}
