using UnityEngine;

namespace WallPunch
{
    /// <summary>
    /// Pool of brick chunks knocked out of the wall. Hand-rolled ballistic motion (no Rigidbody):
    /// fly → bounce on the floor / remaining cells → rest. The vacuum pulls resting chunks into the nozzle,
    /// the grinder phase throws stored chunks from the nozzle into the hopper.
    /// </summary>
    public sealed class DebrisField : MonoBehaviour
    {
        [SerializeField] private VoxelWall _wall;
        [SerializeField] private Transform[] _pieces;
        [SerializeField] private MeshFilter[] _filters;
        [Tooltip("Chunk mesh per wall material (same order as VoxelWall.WallTiles)")]
        [SerializeField] private Mesh[] _chunkMeshes;
        [SerializeField] private float _gravity = 14f;
        [SerializeField] private Vector2 _roomX = new Vector2(-2.15f, 2.15f);
        [SerializeField] private float _roomMinZ = 0.15f;

        private const int Free = 0, Flying = 1, Resting = 2, Sucking = 3, Dumping = 4;

        private int[] _state;
        private int[] _tile;
        private Vector3[] _pos;
        private Vector3[] _vel;
        private Vector3[] _spinAxis;
        private float[] _spinSpeed;
        private float[] _t;
        private float[] _size;
        private Vector3[] _from;
        private Vector3[] _to;
        private float[] _restTime;
        private int _stored;
        private float _suckBudget;
        private float _dumpBudget;
        private System.Random _rnd = new System.Random(77);

        /// <summary>Chunks waiting in the vacuum tank (sucked, not dumped yet).</summary>
        public int Stored { get { return _stored; } }

        private void Awake()
        {
            int n = _pieces.Length;
            _state = new int[n];
            _tile = new int[n];
            _pos = new Vector3[n];
            _vel = new Vector3[n];
            _spinAxis = new Vector3[n];
            _spinSpeed = new float[n];
            _t = new float[n];
            _size = new float[n];
            _from = new Vector3[n];
            _to = new Vector3[n];
            _restTime = new float[n];
            for (int i = 0; i < n; i++) _pieces[i].gameObject.SetActive(false);
        }

        private float Rand(float a, float b) { return a + (float)_rnd.NextDouble() * (b - a); }

        private Mesh MeshForTile(int tile)
        {
            for (int i = 0; i < VoxelWall.WallTiles.Length; i++)
                if (VoxelWall.WallTiles[i] == tile) return _chunkMeshes[i];
            return _chunkMeshes[0];
        }

        private int Take()
        {
            for (int i = 0; i < _state.Length; i++)
                if (_state[i] == Free) return i;
            // recycle the oldest resting chunk
            int best = -1;
            float bestTime = float.MaxValue;
            for (int i = 0; i < _state.Length; i++)
            {
                if (_state[i] == Resting && _restTime[i] < bestTime)
                {
                    bestTime = _restTime[i];
                    best = i;
                }
            }

            return best;
        }

        /// <summary>Knock a chunk out of a cell, flying back toward the puncher.</summary>
        public void Spawn(Vector3 pos, int tile, Vector3 away)
        {
            int i = Take();
            if (i < 0) return;
            _state[i] = Flying;
            _tile[i] = tile;
            _pos[i] = pos + new Vector3(Rand(-0.05f, 0.05f), Rand(-0.05f, 0.05f), Rand(-0.05f, 0.05f));
            Vector3 side = Vector3.Cross(away, Vector3.up);
            _vel[i] = away * Rand(1.2f, 3.2f) + side * Rand(-1.6f, 1.6f) + Vector3.up * Rand(0.8f, 3.0f);
            _spinAxis[i] = new Vector3(Rand(-1f, 1f), Rand(-1f, 1f), Rand(-1f, 1f)).normalized;
            _spinSpeed[i] = Rand(300f, 900f);
            _size[i] = Rand(0.75f, 1.15f);
            _filters[i].sharedMesh = MeshForTile(tile);
            Transform tr = _pieces[i];
            tr.gameObject.SetActive(true);
            tr.position = _pos[i];
            tr.rotation = Quaternion.Euler(Rand(0, 360), Rand(0, 360), Rand(0, 360));
            tr.localScale = Vector3.one * _size[i];
        }

        /// <summary>Flying + resting chunks still on the ground.</summary>
        public int Loose()
        {
            int c = 0;
            for (int i = 0; i < _state.Length; i++)
                if (_state[i] == Flying || _state[i] == Resting) c++;
            return c;
        }

        /// <summary>Nearest loose chunk position (for walking toward leftovers); false if none.</summary>
        public bool NearestLoose(Vector3 from, out Vector3 p)
        {
            p = Vector3.zero;
            float best = float.MaxValue;
            bool found = false;
            for (int i = 0; i < _state.Length; i++)
            {
                if (_state[i] != Flying && _state[i] != Resting) continue;
                float d = (_pos[i] - from).sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    p = _pos[i];
                    found = true;
                }
            }

            return found;
        }

        /// <summary>Start pulling loose chunks inside the cone; returns how many reached the nozzle this frame.</summary>
        public int Suck(Vector3 eye, Vector3 forward, Vector3 nozzle, float range, float perSecond, float dt)
        {
            _suckBudget = Mathf.Min(_suckBudget + perSecond * dt, 8f);
            Vector3 flatFwd = new Vector3(forward.x, 0f, forward.z).normalized;
            for (int i = 0; i < _state.Length && _suckBudget >= 1f; i++)
            {
                if (_state[i] != Resting && _state[i] != Flying) continue;
                Vector3 d = _pos[i] - eye;
                d.y = 0f;
                float dist = d.magnitude;
                if (dist > range) continue;
                // pull what is in front first; bricks behind only once they are close
                if (dist > 1.2f && Vector3.Dot(d / dist, flatFwd) < -0.2f) continue;
                _suckBudget -= 1f;
                _state[i] = Sucking;
                _t[i] = 0f;
                _from[i] = _pos[i];
            }

            int arrived = 0;
            for (int i = 0; i < _state.Length; i++)
            {
                if (_state[i] != Sucking) continue;
                _t[i] += dt * 2.6f;
                float k = _t[i] * _t[i];
                Vector3 p = Vector3.Lerp(_from[i], nozzle, k);
                p += Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.25f;
                _pos[i] = p;
                Transform tr = _pieces[i];
                tr.position = p;
                tr.localScale = Vector3.one * _size[i] * Mathf.Lerp(1f, 0.25f, k);
                tr.Rotate(_spinAxis[i], 900f * dt, Space.World);
                if (_t[i] >= 1f)
                {
                    _state[i] = Free;
                    tr.gameObject.SetActive(false);
                    _stored++;
                    arrived++;
                }
            }

            return arrived;
        }

        /// <summary>Throw stored chunks from the nozzle into the hopper; returns how many landed this frame.</summary>
        public int Dump(Vector3 nozzle, Vector3 hopper, float perSecond, float dt, int tile)
        {
            _dumpBudget = Mathf.Min(_dumpBudget + perSecond * dt, 4f);
            while (_dumpBudget >= 1f && _stored > 0)
            {
                _dumpBudget -= 1f;
                int i = Take();
                if (i < 0) break;
                _stored--;
                _state[i] = Dumping;
                _t[i] = 0f;
                _from[i] = nozzle;
                _to[i] = hopper + new Vector3(Rand(-0.25f, 0.25f), 0f, Rand(-0.25f, 0.25f));
                _size[i] = Rand(0.5f, 0.7f);
                _filters[i].sharedMesh = MeshForTile(tile);
                _pieces[i].gameObject.SetActive(true);
                _pieces[i].position = nozzle;
                _pieces[i].localScale = Vector3.one * 0.3f;
            }

            int landed = 0;
            for (int i = 0; i < _state.Length; i++)
            {
                if (_state[i] != Dumping) continue;
                _t[i] += dt * 2.4f;
                float k = Mathf.Clamp01(_t[i]);
                Vector3 p = Vector3.Lerp(_from[i], _to[i], k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.45f;
                Transform tr = _pieces[i];
                tr.position = p;
                tr.localScale = Vector3.one * _size[i] * Mathf.Lerp(0.3f, 1f, Mathf.Min(1f, k * 3f));
                tr.Rotate(Vector3.right, 600f * dt, Space.World);
                if (_t[i] >= 1f)
                {
                    _state[i] = Free;
                    tr.gameObject.SetActive(false);
                    landed++;
                }
            }

            return landed;
        }

        public bool IsSucking()
        {
            for (int i = 0; i < _state.Length; i++)
                if (_state[i] == Sucking) return true;
            return false;
        }

        public bool IsDumping()
        {
            for (int i = 0; i < _state.Length; i++)
                if (_state[i] == Dumping) return true;
            return false;
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            for (int i = 0; i < _state.Length; i++)
            {
                if (_state[i] != Flying) continue;
                Vector3 v = _vel[i];
                v.y -= _gravity * dt;
                Vector3 p = _pos[i] + v * dt;
                float half = 0.06f * _size[i];
                // room walls
                if (p.x < _roomX.x + half) { p.x = _roomX.x + half; v.x = Mathf.Abs(v.x) * 0.4f; }
                if (p.x > _roomX.y - half) { p.x = _roomX.y - half; v.x = -Mathf.Abs(v.x) * 0.4f; }
                if (p.z < _roomMinZ + half) { p.z = _roomMinZ + half; v.z = Mathf.Abs(v.z) * 0.4f; }
                // remaining wall cells: bounce back out of a solid cell
                int cx, cy, cz;
                _wall.WorldToCell(p, out cx, out cy, out cz);
                if (_wall.Solid(cx, cy, cz))
                {
                    p = _pos[i];
                    v = new Vector3(v.x * 0.3f, Mathf.Min(v.y, 0f), -Mathf.Abs(v.z) * 0.3f);
                }

                float ground = _wall.GroundAt(p) + half;
                if (p.y < ground)
                {
                    p.y = ground;
                    if (Mathf.Abs(v.y) < 1.2f)
                    {
                        v = Vector3.zero;
                        _state[i] = Resting;
                        _restTime[i] = Time.time;
                    }
                    else
                    {
                        v.y = -v.y * 0.32f;
                        v.x *= 0.55f;
                        v.z *= 0.55f;
                        _spinSpeed[i] *= 0.5f;
                    }
                }

                _vel[i] = v;
                _pos[i] = p;
                Transform tr = _pieces[i];
                tr.position = p;
                tr.Rotate(_spinAxis[i], _spinSpeed[i] * dt, Space.World);
            }
        }
    }
}
