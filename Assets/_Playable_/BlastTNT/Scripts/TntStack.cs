using System.Collections.Generic;
using UnityEngine;

namespace BlastTNT
{
    /// <summary>
    /// TNT blocks stacked on the wooden stand. Grid based (one block deep) so it behaves the same
    /// in the editor and in Luna: a hit block is knocked off, every block that loses its support
    /// falls, and each falling block reports where it lands on the ground (→ explosion).
    /// A block is supported when the block below is supported. Blocks the layout puts over a gap (arches)
    /// also stay while their row is supported on both sides. A block that lost its support always falls.
    /// </summary>
    public class TntStack : MonoBehaviour
    {
        // Layouts, top row first. X = TNT, anything else = empty.
        public static readonly string[][] Layouts =
        {
            new[] { "XXX", "XXX", "XXX", "XXX", "XXX", "XXX", "XXX" },
            new[] { "..X..", ".XXX.", ".XXX.", "XXXXX", "XXXXX" },
            new[] { "XXXX", "XXXX", "X..X", "X..X", "X..X", "XXXX", "XXXX" },
            new[] { "X.X.X", "XXXXX", "XXXXX", "XXXXX", "X.X.X" },
        };

        [SerializeField] private Transform _blockTemplate;
        [SerializeField] private MeshFilter _board;
        [Tooltip("Board mesh per layout width (index = width)")]
        [SerializeField] private Mesh[] _boardMeshes;
        [SerializeField] private Material _tntMaterial;
        [SerializeField] private Material _flashMaterial;
        [SerializeField] private float _groundY = 0f;
        [SerializeField] private float _gravity = 22f;
        [Tooltip("Max distance (cells) from an unsupported block to the pillars that bridge it")]
        [SerializeField] private int _maxBridge = 3;

        [Header("Knock off")]
        [SerializeField] private float _hitSpeed = 5.5f;
        [SerializeField] private float _hitUp = 3.5f;
        [SerializeField] private float _collapseDelayPerRow = 0.06f;
        [SerializeField] private float _minSideSpeed = 2.6f;
        [SerializeField] private float _maxSideSpeed = 6.5f;
        [SerializeField] private float _edgeHitNeighbour = 0.28f;

        [Header("Build animation")]
        [SerializeField] private float _spawnHeight = 7f;
        [SerializeField] private float _spawnDuration = 0.32f;
        [SerializeField] private float _spawnStagger = 0.035f;

        /// <summary>Called with the world position where a falling TNT touches the ground.</summary>
        public System.Action<Vector3> Landed;
        /// <summary>Landing target (world) for a block starting to fall at the given position.</summary>
        public System.Func<Vector3, int, Vector3> PickTarget;

        public int Remaining { get; private set; }
        public int FallingCount { get { return _fallers.Count; } }
        public bool Spawning { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }

        private class Cell
        {
            public int X;
            public int Y;
            public bool Alive;
            public bool Arch;   // built over an empty cell: held up by the blocks on both sides
            public Transform Block;
        }

        private class Faller
        {
            public Transform Block;
            public Vector3 Velocity;
            public Vector3 SpinAxis;
            public float SpinSpeed;
            public float Delay;
            public Vector3 RestPos;
        }

        private readonly List<Cell> _cells = new List<Cell>();
        private readonly List<Faller> _fallers = new List<Faller>();
        private readonly List<Transform> _pool = new List<Transform>();
        private Cell[] _grid;
        private float _spawnElapsed;
        private bool _paused;

        public void SetPaused(bool paused)
        {
            _paused = paused;
        }

        // ------------------------------------------------------------------ build

        public void Build(int layoutIndex)
        {
            ClearAll();
            string[] rows = Layouts[Mathf.Clamp(layoutIndex, 0, Layouts.Length - 1)];
            Height = rows.Length;
            Width = 0;
            for (int i = 0; i < rows.Length; i++) Width = Mathf.Max(Width, rows[i].Length);
            _grid = new Cell[Width * Height];

            for (int r = 0; r < rows.Length; r++)
            {
                int y = rows.Length - 1 - r;
                for (int x = 0; x < rows[r].Length; x++)
                {
                    if (rows[r][x] != 'X') continue;
                    Cell c = new Cell();
                    c.X = x;
                    c.Y = y;
                    c.Alive = true;
                    _grid[y * Width + x] = c;
                }
            }

            for (int i = 0; i < _grid.Length; i++)
            {
                Cell c = _grid[i];
                if (c != null) c.Arch = c.Y > 0 && _grid[(c.Y - 1) * Width + c.X] == null;
            }

            // build bottom-up so the spawn animation stacks the tower
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Cell c = _grid[y * Width + x];
                    if (c == null) continue;
                    c.Block = TakeBlock();
                    c.Block.localPosition = CellLocal(c.X, c.Y) + Vector3.up * _spawnHeight;
                    c.Block.localRotation = Quaternion.identity;
                    c.Block.localScale = Vector3.one;
                    c.Block.gameObject.SetActive(true);
                    _cells.Add(c);
                }
            }

            Remaining = _cells.Count;
            if (_board != null && _boardMeshes != null && Width < _boardMeshes.Length && _boardMeshes[Width] != null)
                _board.sharedMesh = _boardMeshes[Width];

            Spawning = true;
            _spawnElapsed = 0f;
        }

        private void ClearAll()
        {
            for (int i = 0; i < _cells.Count; i++)
            {
                if (_cells[i].Block != null) ReturnBlock(_cells[i].Block);
            }

            for (int i = 0; i < _fallers.Count; i++) ReturnBlock(_fallers[i].Block);
            _cells.Clear();
            _fallers.Clear();
            Remaining = 0;
        }

        private Transform TakeBlock()
        {
            Transform t;
            if (_pool.Count > 0)
            {
                t = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
            }
            else
            {
                t = Instantiate(_blockTemplate, transform);
                t.name = "TNT";
            }

            SetFlash(t, false);
            return t;
        }

        private void ReturnBlock(Transform t)
        {
            t.gameObject.SetActive(false);
            t.SetParent(transform, false);
            _pool.Add(t);
        }

        public Vector3 CellLocal(int x, int y)
        {
            return new Vector3(x - (Width - 1) * 0.5f, y + 0.5f, 0f);
        }

        // ------------------------------------------------------------------ queries

        /// <summary>Nearest alive block hit by the ray (stack is axis aligned, unscaled).</summary>
        public bool Raycast(Ray ray, out int cellIndex, out Vector3 hitPoint)
        {
            cellIndex = -1;
            hitPoint = Vector3.zero;
            if (Spawning) return false;
            Vector3 o = transform.InverseTransformPoint(ray.origin);
            Vector3 d = transform.InverseTransformDirection(ray.direction);
            float best = float.MaxValue;
            for (int i = 0; i < _cells.Count; i++)
            {
                Cell c = _cells[i];
                if (!c.Alive) continue;
                Vector3 center = CellLocal(c.X, c.Y);
                float t;
                if (RayBox(o, d, center - new Vector3(0.5f, 0.5f, 0.5f), center + new Vector3(0.5f, 0.5f, 0.5f), out t) && t < best)
                {
                    best = t;
                    cellIndex = i;
                }
            }

            if (cellIndex < 0) return false;
            hitPoint = transform.TransformPoint(o + d * best);
            return true;
        }

        public bool IsAlive(int cellIndex)
        {
            return cellIndex >= 0 && cellIndex < _cells.Count && _cells[cellIndex].Alive;
        }

        /// <summary>World position of the best block to hint (lowest row, nearest the middle).</summary>
        public bool HintCell(out Vector3 world)
        {
            world = Vector3.zero;
            Cell best = null;
            float bestScore = float.MaxValue;
            for (int i = 0; i < _cells.Count; i++)
            {
                Cell c = _cells[i];
                if (!c.Alive) continue;
                // prefer blocks that carry many others (low row) and sit near the middle
                float score = c.Y * 10f + Mathf.Abs(c.X - (Width - 1) * 0.5f) - CountAbove(c) * 0.5f;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = c;
                }
            }

            if (best == null) return false;
            world = transform.TransformPoint(CellLocal(best.X, best.Y));
            return true;
        }

        private int CountAbove(Cell c)
        {
            int n = 0;
            for (int y = c.Y + 1; y < Height; y++)
            {
                Cell a = _grid[y * Width + c.X];
                if (a != null && a.Alive) n++;
            }

            return n;
        }

        // ------------------------------------------------------------------ hits

        /// <summary>Ball hit: knock the block (and its neighbour on an edge hit), then collapse.</summary>
        public void Hit(int cellIndex, Vector3 ballDirection, Vector3 hitPoint)
        {
            if (!IsAlive(cellIndex)) return;
            Cell c = _cells[cellIndex];
            Vector3 local = transform.InverseTransformPoint(hitPoint) - CellLocal(c.X, c.Y);
            Knock(c, ballDirection, 0f, true);

            if (Mathf.Abs(local.x) > _edgeHitNeighbour)
            {
                int nx = c.X + (local.x > 0f ? 1 : -1);
                Cell n = CellAt(nx, c.Y);
                if (n != null && n.Alive) Knock(n, ballDirection, 0.05f, false);
            }

            Collapse(c.Y);
        }

        private Cell CellAt(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return null;
            return _grid[y * Width + x];
        }

        private void Knock(Cell c, Vector3 ballDirection, float delay, bool direct)
        {
            c.Alive = false;
            Remaining--;
            Faller f = new Faller();
            f.Block = c.Block;
            c.Block = null;
            f.Delay = delay;
            f.RestPos = f.Block.position;
            Vector3 aim = LaunchVelocity(f.RestPos, direct ? _hitUp : 1.5f, _cells.IndexOf(c));
            Vector3 push = new Vector3(ballDirection.x, 0f, ballDirection.z).normalized * _hitSpeed;
            // the directly hit block keeps some of the ball's push, the aim keeps it heading for a monster
            f.Velocity = direct ? Vector3.Lerp(push + Vector3.up * _hitUp, aim, 0.6f) : aim;
            f.SpinAxis = Random.onUnitSphere;
            f.SpinSpeed = Random.Range(240f, 520f);
            _fallers.Add(f);
        }

        /// <summary>Every block without support (rows above <paramref name="fromRow"/>) starts falling.</summary>
        private void Collapse(int fromRow)
        {
            bool[] stable = new bool[Width * Height];
            for (int y = 0; y < Height; y++)
            {
                // below-supported cells of this row
                for (int x = 0; x < Width; x++)
                {
                    Cell c = _grid[y * Width + x];
                    if (c == null || !c.Alive) continue;
                    stable[y * Width + x] = y == 0 || stable[(y - 1) * Width + x];
                }

                // arches: a designed arch cell stays while its row run is supported on both sides
                int start = 0;
                while (start < Width)
                {
                    if (!IsAliveAt(start, y))
                    {
                        start++;
                        continue;
                    }

                    int end = start;
                    while (end + 1 < Width && IsAliveAt(end + 1, y)) end++;
                    for (int x = start; x <= end; x++)
                    {
                        if (stable[y * Width + x] || !_grid[y * Width + x].Arch) continue;
                        // bridge: needs a supported cell on both sides within the same run (no cantilevers)
                        bool left = false, right = false;
                        for (int k = start; k <= end; k++)
                        {
                            if (k == x || Mathf.Abs(k - x) > _maxBridge) continue;
                            if (!(y == 0 || stable[(y - 1) * Width + k])) continue;
                            if (k < x) left = true;
                            else right = true;
                        }

                        if (left && right) stable[y * Width + x] = true;
                    }

                    start = end + 1;
                }
            }

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Cell c = _grid[y * Width + x];
                    if (c == null || !c.Alive || stable[y * Width + x]) continue;
                    Knock(c, Vector3.forward, 0.08f + Mathf.Max(0, y - fromRow) * _collapseDelayPerRow, false);
                }
            }
        }

        private bool IsAliveAt(int x, int y)
        {
            Cell c = _grid[y * Width + x];
            return c != null && c.Alive;
        }

        /// <summary>Velocity that drops the block on a target (monster) or off the back of the stand.</summary>
        private Vector3 LaunchVelocity(Vector3 from, float up, int seed)
        {
            Vector3 target = PickTarget != null ? PickTarget(from, seed) : from + new Vector3(Random.Range(-3f, 3f), 0f, Random.Range(2f, 4f));
            float h = from.y - (_groundY + 0.5f);
            // time to fall from h with initial up speed: h + up t - g t^2 / 2 = 0
            float t = (up + Mathf.Sqrt(up * up + 2f * _gravity * Mathf.Max(0.01f, h))) / _gravity;
            Vector3 flat = new Vector3(target.x - from.x, 0f, target.z - from.z);
            Vector3 v = flat / Mathf.Max(0.05f, t);
            float speed = v.magnitude;
            if (speed < _minSideSpeed)
            {
                // too close: always clear the board edge
                Vector3 dir = speed > 0.01f ? v / speed : new Vector3(Random.Range(-0.6f, 0.6f), 0f, 1f).normalized;
                v = dir * _minSideSpeed;
            }
            else if (speed > _maxSideSpeed)
            {
                v = v / speed * _maxSideSpeed;
            }

            v.y = up;
            return v;
        }

        // ------------------------------------------------------------------ update

        private void Update()
        {
            if (_paused) return;
            float dt = Time.deltaTime;
            if (Spawning) UpdateSpawn(dt);
            UpdateFallers(dt);
        }

        private void UpdateSpawn(float dt)
        {
            _spawnElapsed += dt;
            bool done = true;
            for (int i = 0; i < _cells.Count; i++)
            {
                Cell c = _cells[i];
                if (c.Block == null) continue;
                float t = (_spawnElapsed - i * _spawnStagger) / _spawnDuration;
                Vector3 rest = CellLocal(c.X, c.Y);
                if (t < 1f) done = false;
                t = Mathf.Clamp01(t);
                // fall in with a small bounce
                float e = t < 0.75f ? (t / 0.75f) * (t / 0.75f) : 1f - Mathf.Sin((t - 0.75f) / 0.25f * Mathf.PI) * 0.06f;
                c.Block.localPosition = rest + Vector3.up * (_spawnHeight * (1f - e));
            }

            if (done) Spawning = false;
        }

        private void UpdateFallers(float dt)
        {
            for (int i = _fallers.Count - 1; i >= 0; i--)
            {
                Faller f = _fallers[i];
                if (f.Delay > 0f)
                {
                    f.Delay -= dt;
                    // wobble in place before dropping
                    f.Block.position = f.RestPos + new Vector3(Mathf.Sin(Time.time * 60f) * 0.03f, 0f, 0f);
                    continue;
                }

                f.Velocity.y -= _gravity * dt;
                Vector3 p = f.Block.position + f.Velocity * dt;
                f.Block.position = p;
                f.Block.rotation = Quaternion.AngleAxis(f.SpinSpeed * dt, f.SpinAxis) * f.Block.rotation;
                // Minecraft primed TNT blinks white
                SetFlash(f.Block, Mathf.Repeat(Time.time * 8f, 1f) > 0.5f);
                if (p.y <= _groundY + 0.5f)
                {
                    Vector3 ground = new Vector3(p.x, _groundY, p.z);
                    ReturnBlock(f.Block);
                    _fallers.RemoveAt(i);
                    if (Landed != null) Landed(ground);
                }
            }
        }

        private void SetFlash(Transform block, bool flash)
        {
            MeshRenderer r = block.GetComponent<MeshRenderer>();
            if (r == null) return;
            Material m = flash && _flashMaterial != null ? _flashMaterial : _tntMaterial;
            if (r.sharedMaterial != m) r.sharedMaterial = m;
        }

        private static bool RayBox(Vector3 o, Vector3 d, Vector3 min, Vector3 max, out float tHit)
        {
            float tmin = 0f, tmax = float.MaxValue;
            tHit = 0f;
            for (int a = 0; a < 3; a++)
            {
                float oa = a == 0 ? o.x : (a == 1 ? o.y : o.z);
                float da = a == 0 ? d.x : (a == 1 ? d.y : d.z);
                float mn = a == 0 ? min.x : (a == 1 ? min.y : min.z);
                float mx = a == 0 ? max.x : (a == 1 ? max.y : max.z);
                if (Mathf.Abs(da) < 1e-6f)
                {
                    if (oa < mn || oa > mx) return false;
                    continue;
                }

                float t1 = (mn - oa) / da, t2 = (mx - oa) / da;
                if (t1 > t2)
                {
                    float tmp = t1;
                    t1 = t2;
                    t2 = tmp;
                }

                tmin = Mathf.Max(tmin, t1);
                tmax = Mathf.Min(tmax, t2);
                if (tmin > tmax) return false;
            }

            tHit = tmin;
            return true;
        }
    }
}
