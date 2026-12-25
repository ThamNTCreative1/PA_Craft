using System.Collections.Generic;
using UnityEngine;

namespace MineOres
{
    /// <summary>
    /// Voxel cave: block data (one char per cell, baked by the scene builder), chunked meshes rebuilt
    /// when a block is mined, a voxel raycast (no colliders) and the glow overlay drawn on every
    /// exposed ore face. Cell (x, y, z) fills the world box [x, x+1] (cave root at the origin).
    /// </summary>
    public class MineCave : MonoBehaviour
    {
        public const int Air = 0;
        public const int Stone = 1;
        public const int Dirt = 2;
        public const int Silver = 3;
        public const int Gold = 4;
        public const int Emerald = 5;
        public const int Ruby = 6;
        public const int Obsidian = 7;

        [SerializeField] private int _sizeX = 44;
        [SerializeField] private int _sizeY = 14;
        [SerializeField] private int _sizeZ = 36;
        [SerializeField] private int _chunkSize = 12;
        // idx = x + sizeX * (z + sizeZ * y), '0' + block id
        [SerializeField] [TextArea(2, 4)] private string _cells;
        [SerializeField] private Material _blockMaterial;
        [SerializeField] private Material _glowMaterial;

        private int[] _grid;
        private int _cx, _cy, _cz;
        private MeshFilter[] _chunks;
        private bool[] _chunkDirty;
        private bool _glowDirty = true;
        private Mesh _glowMesh;
        private readonly Builder _builder = new Builder();

        /// <summary>Exposed ore faces (centre slightly in front of the face), refreshed with the glow mesh.</summary>
        public readonly List<Vector3> OreFacePoints = new List<Vector3>();
        public readonly List<int> OreFaceTypes = new List<int>();

        public int SizeX { get { return _sizeX; } }
        public int SizeY { get { return _sizeY; } }
        public int SizeZ { get { return _sizeZ; } }

        public static bool IsOre(int id)
        {
            return id >= Silver && id <= Ruby;
        }

        public static Color OreColor(int id)
        {
            switch (id)
            {
                case Silver: return new Color(0.92f, 0.97f, 1f);
                case Gold: return new Color(1f, 0.82f, 0.15f);
                case Emerald: return new Color(0.2f, 1f, 0.45f);
                case Ruby: return new Color(1f, 0.18f, 0.22f);
            }

            return Color.white;
        }

        private void Awake()
        {
            int n = _sizeX * _sizeY * _sizeZ;
            _grid = new int[n];
            if (_cells != null)
            {
                int len = Mathf.Min(n, _cells.Length);
                for (int i = 0; i < len; i++) _grid[i] = _cells[i] - '0';
            }

            _cx = (_sizeX + _chunkSize - 1) / _chunkSize;
            _cy = (_sizeY + _chunkSize - 1) / _chunkSize;
            _cz = (_sizeZ + _chunkSize - 1) / _chunkSize;
            _chunks = new MeshFilter[_cx * _cy * _cz];
            _chunkDirty = new bool[_chunks.Length];
            for (int i = 0; i < _chunks.Length; i++)
            {
                var go = new GameObject("Chunk_" + i);
                go.transform.SetParent(transform, false);
                var mf = go.AddComponent<MeshFilter>();
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = _blockMaterial;
                mf.sharedMesh = new Mesh();
                _chunks[i] = mf;
                _chunkDirty[i] = true;
            }

            var glowGo = new GameObject("OreGlow");
            glowGo.transform.SetParent(transform, false);
            var gmf = glowGo.AddComponent<MeshFilter>();
            var gmr = glowGo.AddComponent<MeshRenderer>();
            gmr.sharedMaterial = _glowMaterial;
            _glowMesh = new Mesh();
            gmf.sharedMesh = _glowMesh;
            RebuildDirty();
        }

        private void LateUpdate()
        {
            RebuildDirty();
        }

        // ------------------------------------------------------------------ data

        public bool InGrid(int x, int y, int z)
        {
            return x >= 0 && y >= 0 && z >= 0 && x < _sizeX && y < _sizeY && z < _sizeZ;
        }

        public int Get(int x, int y, int z)
        {
            // outside the grid counts as solid rock (never drawn, never walked into)
            if (!InGrid(x, y, z)) return Obsidian;
            return _grid[x + _sizeX * (z + _sizeZ * y)];
        }

        public bool IsSolid(int x, int y, int z)
        {
            return Get(x, y, z) != Air;
        }

        public void SetAir(int x, int y, int z)
        {
            if (!InGrid(x, y, z)) return;
            _grid[x + _sizeX * (z + _sizeZ * y)] = Air;
            MarkDirty(x, y, z);
            MarkDirty(x + 1, y, z);
            MarkDirty(x - 1, y, z);
            MarkDirty(x, y + 1, z);
            MarkDirty(x, y - 1, z);
            MarkDirty(x, y, z + 1);
            MarkDirty(x, y, z - 1);
            _glowDirty = true;
        }

        private void MarkDirty(int x, int y, int z)
        {
            if (!InGrid(x, y, z)) return;
            int i = ChunkIndex(x / _chunkSize, y / _chunkSize, z / _chunkSize);
            _chunkDirty[i] = true;
        }

        private int ChunkIndex(int cx, int cy, int cz)
        {
            return cx + _cx * (cz + _cz * cy);
        }

        // ------------------------------------------------------------------ raycast

        /// <summary>Voxel DDA. Returns the first solid cell hit within maxDistance and the face normal.</summary>
        public bool Raycast(Vector3 origin, Vector3 dir, float maxDistance, out int hx, out int hy, out int hz, out Vector3 normal)
        {
            hx = hy = hz = 0;
            normal = Vector3.zero;
            dir = dir.normalized;
            int x = Mathf.FloorToInt(origin.x), y = Mathf.FloorToInt(origin.y), z = Mathf.FloorToInt(origin.z);
            int stepX = dir.x > 0 ? 1 : -1, stepY = dir.y > 0 ? 1 : -1, stepZ = dir.z > 0 ? 1 : -1;
            float tDeltaX = Mathf.Abs(dir.x) > 1e-6f ? Mathf.Abs(1f / dir.x) : float.MaxValue;
            float tDeltaY = Mathf.Abs(dir.y) > 1e-6f ? Mathf.Abs(1f / dir.y) : float.MaxValue;
            float tDeltaZ = Mathf.Abs(dir.z) > 1e-6f ? Mathf.Abs(1f / dir.z) : float.MaxValue;
            float tMaxX = Mathf.Abs(dir.x) > 1e-6f ? ((stepX > 0 ? (x + 1 - origin.x) : (origin.x - x)) * tDeltaX) : float.MaxValue;
            float tMaxY = Mathf.Abs(dir.y) > 1e-6f ? ((stepY > 0 ? (y + 1 - origin.y) : (origin.y - y)) * tDeltaY) : float.MaxValue;
            float tMaxZ = Mathf.Abs(dir.z) > 1e-6f ? ((stepZ > 0 ? (z + 1 - origin.z) : (origin.z - z)) * tDeltaZ) : float.MaxValue;
            float t = 0f;
            for (int guard = 0; guard < 256 && t <= maxDistance; guard++)
            {
                if (tMaxX < tMaxY && tMaxX < tMaxZ)
                {
                    x += stepX;
                    t = tMaxX;
                    tMaxX += tDeltaX;
                    normal = new Vector3(-stepX, 0, 0);
                }
                else if (tMaxY < tMaxZ)
                {
                    y += stepY;
                    t = tMaxY;
                    tMaxY += tDeltaY;
                    normal = new Vector3(0, -stepY, 0);
                }
                else
                {
                    z += stepZ;
                    t = tMaxZ;
                    tMaxZ += tDeltaZ;
                    normal = new Vector3(0, 0, -stepZ);
                }

                if (t > maxDistance) break;
                if (!InGrid(x, y, z)) return false;
                if (Get(x, y, z) != Air)
                {
                    hx = x;
                    hy = y;
                    hz = z;
                    return true;
                }
            }

            return false;
        }

        // ------------------------------------------------------------------ meshing

        private void RebuildDirty()
        {
            if (_chunks == null) return;
            for (int cy = 0; cy < _cy; cy++)
            for (int cz = 0; cz < _cz; cz++)
            for (int cx = 0; cx < _cx; cx++)
            {
                int i = ChunkIndex(cx, cy, cz);
                if (!_chunkDirty[i]) continue;
                _chunkDirty[i] = false;
                BuildChunk(cx, cy, cz, _chunks[i].sharedMesh);
            }

            if (_glowDirty)
            {
                _glowDirty = false;
                BuildGlow();
            }
        }

        private void BuildChunk(int cx, int cy, int cz, Mesh mesh)
        {
            _builder.Clear();
            int x0 = cx * _chunkSize, y0 = cy * _chunkSize, z0 = cz * _chunkSize;
            int x1 = Mathf.Min(x0 + _chunkSize, _sizeX), y1 = Mathf.Min(y0 + _chunkSize, _sizeY), z1 = Mathf.Min(z0 + _chunkSize, _sizeZ);
            for (int y = y0; y < y1; y++)
            for (int z = z0; z < z1; z++)
            for (int x = x0; x < x1; x++)
            {
                int id = _grid[x + _sizeX * (z + _sizeZ * y)];
                if (id == Air) continue;
                for (int f = 0; f < 6; f++)
                {
                    Vector3 d = Dirs[f];
                    int nx = x + (int)d.x, ny = y + (int)d.y, nz = z + (int)d.z;
                    if (!InGrid(nx, ny, nz) || _grid[nx + _sizeX * (nz + _sizeZ * ny)] != Air) continue;
                    _builder.AddFace(new Vector3(x, y, z), f, TileOf(id, f), 1f, 0f);
                }
            }

            _builder.ToMesh(mesh);
        }

        private void BuildGlow()
        {
            _builder.Clear();
            OreFacePoints.Clear();
            OreFaceTypes.Clear();
            for (int y = 0; y < _sizeY; y++)
            for (int z = 0; z < _sizeZ; z++)
            for (int x = 0; x < _sizeX; x++)
            {
                int id = _grid[x + _sizeX * (z + _sizeZ * y)];
                if (!IsOre(id)) continue;
                for (int f = 0; f < 6; f++)
                {
                    Vector3 d = Dirs[f];
                    int nx = x + (int)d.x, ny = y + (int)d.y, nz = z + (int)d.z;
                    if (!InGrid(nx, ny, nz) || _grid[nx + _sizeX * (nz + _sizeZ * ny)] != Air) continue;
                    _builder.AddGlowFace(new Vector3(x, y, z), f, OreColor(id));
                    OreFacePoints.Add(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) + d * 0.56f);
                    OreFaceTypes.Add(id);
                }
            }

            _builder.ToMesh(_glowMesh);
        }

        // atlas tile index (see mine_atlas.png: 8 x 2 cells, row 0 at the bottom)
        public static int TileOf(int id, int face)
        {
            switch (id)
            {
                case Stone: return 0;
                case Dirt: return face == 2 ? 1 : (face == 3 ? 3 : 2);
                case Silver: return 4;
                case Gold: return 5;
                case Emerald: return 6;
                case Ruby: return 7;
                case Obsidian: return 8;
            }

            return 0;
        }

        public static Rect TileRect(int tile)
        {
            const float w = 1024f, h = 256f, cell = 128f, gutter = 16f, size = 96f;
            int col = tile % 8, row = tile / 8;
            return new Rect((col * cell + gutter) / w, (row * cell + gutter) / h, size / w, size / h);
        }

        // face order: +X, -X, +Y, -Y, +Z, -Z
        public static readonly Vector3[] Dirs =
        {
            new Vector3(1, 0, 0), new Vector3(-1, 0, 0),
            new Vector3(0, 1, 0), new Vector3(0, -1, 0),
            new Vector3(0, 0, 1), new Vector3(0, 0, -1),
        };

        private static readonly Vector3[][] FaceCorners =
        {
            new[] { new Vector3(1, 0, 0), new Vector3(1, 1, 0), new Vector3(1, 1, 1), new Vector3(1, 0, 1) },
            new[] { new Vector3(0, 0, 1), new Vector3(0, 1, 1), new Vector3(0, 1, 0), new Vector3(0, 0, 0) },
            new[] { new Vector3(0, 1, 0), new Vector3(0, 1, 1), new Vector3(1, 1, 1), new Vector3(1, 1, 0) },
            new[] { new Vector3(0, 0, 1), new Vector3(0, 0, 0), new Vector3(1, 0, 0), new Vector3(1, 0, 1) },
            new[] { new Vector3(1, 0, 1), new Vector3(1, 1, 1), new Vector3(0, 1, 1), new Vector3(0, 0, 1) },
            new[] { new Vector3(0, 0, 0), new Vector3(0, 1, 0), new Vector3(1, 1, 0), new Vector3(1, 0, 0) },
        };

        public class Builder
        {
            private readonly List<Vector3> _v = new List<Vector3>();
            private readonly List<Vector3> _n = new List<Vector3>();
            private readonly List<Vector2> _uv = new List<Vector2>();
            private readonly List<Color> _c = new List<Color>();
            private readonly List<int> _t = new List<int>();

            public void Clear()
            {
                _v.Clear();
                _n.Clear();
                _uv.Clear();
                _c.Clear();
                _t.Clear();
            }

            /// <summary>One cube face; <paramref name="grow"/> pushes the face outwards (overlays).</summary>
            public void AddFace(Vector3 origin, int face, int tile, float size, float grow)
            {
                Rect r = TileRect(tile);
                AddQuad(origin, face, size, grow, new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMax), Color.white);
            }

            public void AddGlowFace(Vector3 origin, int face, Color color)
            {
                AddQuad(origin, face, 1f, 0.012f, Vector2.zero, Vector2.one, color);
            }

            public void AddCube(Vector3 origin, int tile, float size)
            {
                for (int f = 0; f < 6; f++) AddFace(origin, f, tile, size, 0f);
            }

            private void AddQuad(Vector3 origin, int face, float size, float grow, Vector2 uvMin, Vector2 uvMax, Color color)
            {
                int start = _v.Count;
                Vector3[] c = FaceCorners[face];
                Vector3 centerOffset = Vector3.one * (1f - size) * 0.5f + Dirs[face] * grow;
                for (int i = 0; i < 4; i++)
                {
                    _v.Add(origin + centerOffset + c[i] * size);
                    _n.Add(Dirs[face]);
                    _c.Add(color);
                }

                _uv.Add(new Vector2(uvMin.x, uvMin.y));
                _uv.Add(new Vector2(uvMin.x, uvMax.y));
                _uv.Add(new Vector2(uvMax.x, uvMax.y));
                _uv.Add(new Vector2(uvMax.x, uvMin.y));
                _t.Add(start);
                _t.Add(start + 1);
                _t.Add(start + 2);
                _t.Add(start);
                _t.Add(start + 2);
                _t.Add(start + 3);
            }

            public Mesh ToMesh(Mesh m)
            {
                if (m == null) m = new Mesh();
                m.Clear();
                // plain array setters: safest API surface for the Luna runtime
                m.vertices = _v.ToArray();
                m.normals = _n.ToArray();
                m.uv = _uv.ToArray();
                m.colors = _c.ToArray();
                m.triangles = _t.ToArray();
                m.RecalculateBounds();
                return m;
            }
        }
    }
}
