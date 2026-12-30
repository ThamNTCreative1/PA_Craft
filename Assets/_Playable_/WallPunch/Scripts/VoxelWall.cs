using System.Collections.Generic;
using UnityEngine;

namespace WallPunch
{
    /// <summary>
    /// Breakable voxel wall (the whole front wall of the cell). Cells live in a flat array,
    /// the mesh only holds faces next to empty cells and is rebuilt after every punch.
    /// No physics: aiming uses a grid DDA ray march.
    /// </summary>
    public sealed class VoxelWall : MonoBehaviour
    {
        [SerializeField] private int _nx = 18;
        [SerializeField] private int _ny = 12;
        [SerializeField] private int _nz = 10;
        [SerializeField] private float _cell = 0.25f;
        [SerializeField] private int _seed = 8008;
        [SerializeField] private MeshFilter _meshFilter;

        // material ids (index into WallTiles) and their atlas slot / hit points
        // 0 dirt, 1 sand, 2 concrete, 3 wood, 4 redBrick, 5 cobblestone, 6 crackedStone, 7 concrete2
        public static readonly int[] WallTiles = { 0, 1, 2, 3, 4, 5, 6, 18 };
        private static readonly int[] MaterialHp = { 1, 1, 2, 2, 2, 2, 2, 2 };
        private const int CrackSlotStart = 24;

        private byte[] _mat;   // material id + 1, 0 = empty
        private byte[] _hp;
        private byte[] _maxHp;
        private Mesh _mesh;

        private readonly List<Vector3> _verts = new List<Vector3>(8000);
        private readonly List<Vector3> _normals = new List<Vector3>(8000);
        private readonly List<Vector2> _uvs = new List<Vector2>(8000);
        private readonly List<int> _tris = new List<int>(12000);

        public int Nx { get { return _nx; } }
        public int Ny { get { return _ny; } }
        public int Nz { get { return _nz; } }
        public float Cell { get { return _cell; } }
        public Vector3 Origin { get { return transform.position; } }
        public float FrontZ { get { return transform.position.z; } }
        public float BackZ { get { return transform.position.z + _nz * _cell; } }

        private void Awake()
        {
            Generate();
            Rebuild();
        }

        private void Generate()
        {
            int n = _nx * _ny * _nz;
            _mat = new byte[n];
            _hp = new byte[n];
            _maxHp = new byte[n];
            var rnd = new System.Random(_seed);
            for (int z = 0; z < _nz; z++)
            {
                for (int y = 0; y < _ny; y++)
                {
                    for (int x = 0; x < _nx; x++)
                    {
                        int m = LayerMaterial(z, rnd);
                        int i = Index(x, y, z);
                        _mat[i] = (byte)(m + 1);
                        _maxHp[i] = (byte)MaterialHp[m];
                        _hp[i] = _maxHp[i];
                    }
                }
            }
        }

        /// <summary>Front skin of prison concrete, then layers of dirt / sand / brick / wood / cobble with veins.</summary>
        private static int LayerMaterial(int z, System.Random rnd)
        {
            int r = rnd.Next(100);
            if (z == 0) return r < 85 ? 2 : 7;
            if (z <= 2) return r < 72 ? 0 : (r < 90 ? 1 : 5);
            if (z <= 4) return r < 70 ? 1 : (r < 88 ? 0 : 2);
            if (z <= 6) return r < 72 ? 4 : (r < 88 ? 5 : 2);
            return r < 70 ? 3 : (r < 88 ? 5 : 4);
        }

        public int Index(int x, int y, int z) { return (z * _ny + y) * _nx + x; }

        public bool InBounds(int x, int y, int z)
        {
            return x >= 0 && y >= 0 && z >= 0 && x < _nx && y < _ny && z < _nz;
        }

        public bool Solid(int x, int y, int z)
        {
            return InBounds(x, y, z) && _mat[Index(x, y, z)] != 0;
        }

        /// <summary>Atlas tile index (0..18) of a cell's material; -1 for empty.</summary>
        public int TileOf(int x, int y, int z)
        {
            if (!InBounds(x, y, z)) return -1;
            int m = _mat[Index(x, y, z)];
            return m == 0 ? -1 : WallTiles[m - 1];
        }

        public Vector3 CellCenter(int x, int y, int z)
        {
            return Origin + new Vector3((x + 0.5f) * _cell, (y + 0.5f) * _cell, (z + 0.5f) * _cell);
        }

        public void WorldToCell(Vector3 p, out int x, out int y, out int z)
        {
            Vector3 l = (p - Origin) / _cell;
            x = Mathf.FloorToInt(l.x);
            y = Mathf.FloorToInt(l.y);
            z = Mathf.FloorToInt(l.z);
        }

        /// <summary>Is any solid cell overlapping the box [min,max] (world)?</summary>
        public bool BoxBlocked(Vector3 min, Vector3 max)
        {
            int x0, y0, z0, x1, y1, z1;
            WorldToCell(min, out x0, out y0, out z0);
            WorldToCell(max, out x1, out y1, out z1);
            for (int z = Mathf.Max(0, z0); z <= Mathf.Min(_nz - 1, z1); z++)
                for (int y = Mathf.Max(0, y0); y <= Mathf.Min(_ny - 1, y1); y++)
                    for (int x = Mathf.Max(0, x0); x <= Mathf.Min(_nx - 1, x1); x++)
                        if (_mat[Index(x, y, z)] != 0) return true;
            return false;
        }

        /// <summary>Height of the highest solid cell top under p (0 = room floor).</summary>
        public float GroundAt(Vector3 p)
        {
            int x, y, z;
            WorldToCell(p, out x, out y, out z);
            if (x < 0 || z < 0 || x >= _nx || z >= _nz) return 0f;
            for (int yy = Mathf.Min(y, _ny - 1); yy >= 0; yy--)
            {
                if (_mat[Index(x, yy, z)] != 0) return Origin.y + (yy + 1) * _cell;
            }

            return 0f;
        }

        /// <summary>Grid ray march (Amanatides–Woo). normal = face entered (world axis).</summary>
        public bool Raycast(Vector3 from, Vector3 dir, float maxDist, out int hx, out int hy, out int hz, out Vector3 normal, out float dist)
        {
            hx = hy = hz = 0;
            normal = Vector3.zero;
            dist = 0f;
            Vector3 l = (from - Origin) / _cell;
            float maxT = maxDist / _cell;
            // advance to the grid box if the start is outside
            float tEnter = 0f;
            if (!BoxEntry(l, dir, out tEnter, out normal)) return false;
            if (tEnter > maxT) return false;
            Vector3 p = l + dir * (tEnter + 1e-4f);
            int x = Mathf.Clamp(Mathf.FloorToInt(p.x), 0, _nx - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt(p.y), 0, _ny - 1);
            int z = Mathf.Clamp(Mathf.FloorToInt(p.z), 0, _nz - 1);
            int sx = dir.x > 0 ? 1 : -1, sy = dir.y > 0 ? 1 : -1, sz = dir.z > 0 ? 1 : -1;
            float dx = Mathf.Abs(dir.x) > 1e-6f ? Mathf.Abs(1f / dir.x) : float.MaxValue;
            float dy = Mathf.Abs(dir.y) > 1e-6f ? Mathf.Abs(1f / dir.y) : float.MaxValue;
            float dz = Mathf.Abs(dir.z) > 1e-6f ? Mathf.Abs(1f / dir.z) : float.MaxValue;
            float tx = Mathf.Abs(dir.x) > 1e-6f ? ((sx > 0 ? x + 1 - p.x : p.x - x) * dx) + tEnter : float.MaxValue;
            float ty = Mathf.Abs(dir.y) > 1e-6f ? ((sy > 0 ? y + 1 - p.y : p.y - y) * dy) + tEnter : float.MaxValue;
            float tz = Mathf.Abs(dir.z) > 1e-6f ? ((sz > 0 ? z + 1 - p.z : p.z - z) * dz) + tEnter : float.MaxValue;
            float t = tEnter;
            for (int guard = 0; guard < 256; guard++)
            {
                if (t > maxT) return false;
                if (_mat[Index(x, y, z)] != 0)
                {
                    hx = x; hy = y; hz = z;
                    dist = t * _cell;
                    return true;
                }

                if (tx < ty && tx < tz)
                {
                    x += sx; t = tx; tx += dx; normal = new Vector3(-sx, 0, 0);
                }
                else if (ty < tz)
                {
                    y += sy; t = ty; ty += dy; normal = new Vector3(0, -sy, 0);
                }
                else
                {
                    z += sz; t = tz; tz += dz; normal = new Vector3(0, 0, -sz);
                }

                if (x < 0 || y < 0 || z < 0 || x >= _nx || y >= _ny || z >= _nz) return false;
            }

            return false;
        }

        private bool BoxEntry(Vector3 l, Vector3 dir, out float t, out Vector3 normal)
        {
            normal = new Vector3(0, 0, -1);
            t = 0f;
            if (l.x >= 0 && l.y >= 0 && l.z >= 0 && l.x < _nx && l.y < _ny && l.z < _nz) return true;
            float tmin = -1e9f, tmax = 1e9f;
            Vector3 size = new Vector3(_nx, _ny, _nz);
            for (int a = 0; a < 3; a++)
            {
                float o = a == 0 ? l.x : (a == 1 ? l.y : l.z);
                float d = a == 0 ? dir.x : (a == 1 ? dir.y : dir.z);
                float s = a == 0 ? size.x : (a == 1 ? size.y : size.z);
                if (Mathf.Abs(d) < 1e-6f)
                {
                    if (o < 0 || o > s) return false;
                    continue;
                }

                float t1 = (0 - o) / d, t2 = (s - o) / d;
                float n1 = -Mathf.Sign(d);
                if (t1 > t2) { float tmp = t1; t1 = t2; t2 = tmp; }
                if (t1 > tmin)
                {
                    tmin = t1;
                    normal = a == 0 ? new Vector3(n1, 0, 0) : (a == 1 ? new Vector3(0, n1, 0) : new Vector3(0, 0, n1));
                }

                if (t2 < tmax) tmax = t2;
            }

            if (tmax < tmin || tmax < 0) return false;
            t = Mathf.Max(0f, tmin);
            return true;
        }

        /// <summary>
        /// Punch a box of cells: <paramref name="area"/>×<paramref name="area"/> on the face plane around the hit cell,
        /// <paramref name="depth"/>+1 cells deep. Broken cells are appended to <paramref name="broken"/> (x,y,z,tile packed as Vector4).
        /// Returns the number of cells damaged.
        /// </summary>
        public int Punch(int hx, int hy, int hz, Vector3 normal, int area, int depth, int power, List<Vector4> broken)
        {
            int half = (area - 1) / 2;
            int damaged = 0;
            // inward direction = -normal (axis aligned)
            int ix = -Mathf.RoundToInt(normal.x), iy = -Mathf.RoundToInt(normal.y), iz = -Mathf.RoundToInt(normal.z);
            if (ix == 0 && iy == 0 && iz == 0) iz = 1;
            for (int d = 0; d <= depth; d++)
            {
                for (int a = -half; a <= half; a++)
                {
                    for (int b = -half; b <= half; b++)
                    {
                        int x = hx + ix * d, y = hy + iy * d, z = hz + iz * d;
                        if (ix != 0) { y += a; z += b; }
                        else if (iy != 0) { x += a; z += b; }
                        else { x += a; y += b; }
                        // round the square's corners for the big areas
                        if (area >= 5 && Mathf.Abs(a) == half && Mathf.Abs(b) == half) continue;
                        if (!InBounds(x, y, z)) continue;
                        int i = Index(x, y, z);
                        if (_mat[i] == 0) continue;
                        damaged++;
                        int hp = _hp[i] - power;
                        if (hp <= 0)
                        {
                            broken.Add(new Vector4(x, y, z, WallTiles[_mat[i] - 1]));
                            _mat[i] = 0;
                            _hp[i] = 0;
                        }
                        else
                        {
                            _hp[i] = (byte)hp;
                        }
                    }
                }
            }

            if (damaged > 0) Rebuild();
            return damaged;
        }

        // ------------------------------------------------------------------ mesh

        // corners of each face (counter-clockwise seen from outside), unit cube 0..1. face order: +X -X +Y -Y +Z -Z
        private static readonly Vector3[] FaceNormals =
        {
            new Vector3(1, 0, 0), new Vector3(-1, 0, 0), new Vector3(0, 1, 0),
            new Vector3(0, -1, 0), new Vector3(0, 0, 1), new Vector3(0, 0, -1),
        };

        private static readonly Vector3[] FaceCorners =
        {
            new Vector3(1, 0, 0), new Vector3(1, 1, 0), new Vector3(1, 1, 1), new Vector3(1, 0, 1),
            new Vector3(0, 0, 1), new Vector3(0, 1, 1), new Vector3(0, 1, 0), new Vector3(0, 0, 0),
            new Vector3(0, 1, 0), new Vector3(0, 1, 1), new Vector3(1, 1, 1), new Vector3(1, 1, 0),
            new Vector3(0, 0, 1), new Vector3(0, 0, 0), new Vector3(1, 0, 0), new Vector3(1, 0, 1),
            new Vector3(1, 0, 1), new Vector3(1, 1, 1), new Vector3(0, 1, 1), new Vector3(0, 0, 1),
            new Vector3(0, 0, 0), new Vector3(0, 1, 0), new Vector3(1, 1, 0), new Vector3(1, 0, 0),
        };

        private static readonly int[] DX = { 1, -1, 0, 0, 0, 0 };
        private static readonly int[] DY = { 0, 0, 1, -1, 0, 0 };
        private static readonly int[] DZ = { 0, 0, 0, 0, 1, -1 };

        /// <summary>UV rect of an atlas slot (512² atlas, 8×8 slots of 64px, slot 0 = top-left).</summary>
        public static Rect SlotRect(int slot)
        {
            const float inset = 0.5f / 512f;
            int col = slot % 8, row = slot / 8;
            float u0 = col / 8f, v0 = 1f - (row + 1) / 8f;
            return new Rect(u0 + inset, v0 + inset, 1f / 8f - 2f * inset, 1f / 8f - 2f * inset);
        }

        private int SlotFor(int i)
        {
            int m = _mat[i] - 1;
            int lost = _maxHp[i] - _hp[i];
            if (lost <= 0) return WallTiles[m];
            int level = Mathf.Clamp(Mathf.CeilToInt(3f * lost / _maxHp[i]), 1, 3);
            return CrackSlotStart + m * 3 + level - 1;
        }

        public void Rebuild()
        {
            _verts.Clear();
            _normals.Clear();
            _uvs.Clear();
            _tris.Clear();
            for (int z = 0; z < _nz; z++)
            {
                for (int y = 0; y < _ny; y++)
                {
                    for (int x = 0; x < _nx; x++)
                    {
                        int i = Index(x, y, z);
                        if (_mat[i] == 0) continue;
                        Rect r = SlotRect(SlotFor(i));
                        for (int f = 0; f < 6; f++)
                        {
                            int nx = x + DX[f], ny = y + DY[f], nz = z + DZ[f];
                            if (!InBounds(nx, ny, nz))
                            {
                                // only the front (-Z) boundary is visible; the rest is embedded in the room shell
                                if (f != 5) continue;
                            }
                            else if (_mat[Index(nx, ny, nz)] != 0)
                            {
                                continue;
                            }

                            AddFace(x, y, z, f, r);
                        }
                    }
                }
            }

            if (_mesh == null)
            {
                _mesh = new Mesh();
                _mesh.name = "VoxelWall";
                _mesh.MarkDynamic();
                if (_meshFilter != null) _meshFilter.sharedMesh = _mesh;
            }

            _mesh.Clear();
            _mesh.vertices = _verts.ToArray();
            _mesh.normals = _normals.ToArray();
            _mesh.uv = _uvs.ToArray();
            _mesh.triangles = _tris.ToArray();
            _mesh.RecalculateBounds();
        }

        private void AddFace(int x, int y, int z, int f, Rect r)
        {
            int start = _verts.Count;
            Vector3 o = new Vector3(x, y, z);
            for (int k = 0; k < 4; k++)
            {
                _verts.Add((o + FaceCorners[f * 4 + k]) * _cell);
                _normals.Add(FaceNormals[f]);
            }

            _uvs.Add(new Vector2(r.xMin, r.yMin));
            _uvs.Add(new Vector2(r.xMin, r.yMax));
            _uvs.Add(new Vector2(r.xMax, r.yMax));
            _uvs.Add(new Vector2(r.xMax, r.yMin));
            _tris.Add(start);
            _tris.Add(start + 1);
            _tris.Add(start + 2);
            _tris.Add(start);
            _tris.Add(start + 2);
            _tris.Add(start + 3);
        }

        /// <summary>A unit-ish cube mesh textured with one atlas tile (debris chunks).</summary>
        public static Mesh MakeChunkMesh(int tile, float size)
        {
            var verts = new Vector3[24];
            var normals = new Vector3[24];
            var uvs = new Vector2[24];
            var tris = new int[36];
            Rect r = SlotRect(tile);
            for (int f = 0; f < 6; f++)
            {
                for (int k = 0; k < 4; k++)
                {
                    verts[f * 4 + k] = (FaceCorners[f * 4 + k] - new Vector3(0.5f, 0.5f, 0.5f)) * size;
                    normals[f * 4 + k] = FaceNormals[f];
                }

                uvs[f * 4] = new Vector2(r.xMin, r.yMin);
                uvs[f * 4 + 1] = new Vector2(r.xMin, r.yMax);
                uvs[f * 4 + 2] = new Vector2(r.xMax, r.yMax);
                uvs[f * 4 + 3] = new Vector2(r.xMax, r.yMin);
                int s = f * 4;
                tris[f * 6] = s;
                tris[f * 6 + 1] = s + 1;
                tris[f * 6 + 2] = s + 2;
                tris[f * 6 + 3] = s;
                tris[f * 6 + 4] = s + 2;
                tris[f * 6 + 5] = s + 3;
            }

            var m = new Mesh();
            m.name = "Chunk_" + tile;
            m.vertices = verts;
            m.normals = normals;
            m.uv = uvs;
            m.triangles = tris;
            m.RecalculateBounds();
            return m;
        }
    }
}
