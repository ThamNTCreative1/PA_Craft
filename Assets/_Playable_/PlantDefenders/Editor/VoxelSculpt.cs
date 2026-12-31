using System.Collections.Generic;
using UnityEngine;

namespace PlantDefendersEditor
{
    /// <summary>Tiny voxel sculpting canvas. x = 0 is the mirror plane (cell x mirrors to -1 - x), +Z is the front.</summary>
    public class VoxelSculpt
    {
        public const float Voxel = 1f / 16f;

        private readonly Dictionary<Vector3Int, Color32> _cells = new Dictionary<Vector3Int, Color32>();

        /// <summary>Hex colour, glow 0..1 is stored in alpha.</summary>
        public static Color32 Hex(int rgb, float glow = 0f)
        {
            return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, (byte)(glow * 255f));
        }

        public bool Has(int x, int y, int z) { return _cells.ContainsKey(new Vector3Int(x, y, z)); }

        public VoxelSculpt Box(int x0, int y0, int z0, int x1, int y1, int z1, Color32 c)
        {
            for (int x = x0; x <= x1; x++)
            for (int y = y0; y <= y1; y++)
            for (int z = z0; z <= z1; z++)
                _cells[new Vector3Int(x, y, z)] = c;
            return this;
        }

        /// <summary>Box plus its mirror image.</summary>
        public VoxelSculpt Pair(int x0, int y0, int z0, int x1, int y1, int z1, Color32 c)
        {
            Box(x0, y0, z0, x1, y1, z1, c);
            return Box(-1 - x1, y0, z0, -1 - x0, y1, z1, c);
        }

        public VoxelSculpt Blob(Vector3 center, Vector3 radii, Color32 c, int minY = -99)
        {
            Vector3Int lo = Vector3Int.FloorToInt(center - radii), hi = Vector3Int.CeilToInt(center + radii);
            for (int x = lo.x; x <= hi.x; x++)
            for (int y = Mathf.Max(minY, lo.y); y <= hi.y; y++)
            for (int z = lo.z; z <= hi.z; z++)
                if (Inside(x, y, z, center, radii)) _cells[new Vector3Int(x, y, z)] = c;
            return this;
        }

        /// <summary>Recolour existing cells inside the ellipsoid.</summary>
        public VoxelSculpt Tint(Vector3 center, Vector3 radii, Color32 c)
        {
            foreach (Vector3Int p in new List<Vector3Int>(_cells.Keys))
                if (Inside(p.x, p.y, p.z, center, radii)) _cells[p] = c;
            return this;
        }

        public VoxelSculpt Carve(Vector3 center, Vector3 radii)
        {
            foreach (Vector3Int p in new List<Vector3Int>(_cells.Keys))
                if (Inside(p.x, p.y, p.z, center, radii)) _cells.Remove(p);
            return this;
        }

        public VoxelSculpt Disc(int y, float cz, float r, Color32 c, float hole = 0f)
        {
            int n = Mathf.CeilToInt(r);
            for (int x = -n; x < n; x++)
            for (int z = Mathf.FloorToInt(cz) - n; z <= Mathf.CeilToInt(cz) + n; z++)
            {
                float d = new Vector2(x + 0.5f, z + 0.5f - cz).magnitude;
                if (d <= r && d >= hole) _cells[new Vector3Int(x, y, z)] = c;
            }
            return this;
        }

        /// <summary>Recolour the front-most cell of each column in the rectangle: faces follow the curved surface.</summary>
        public VoxelSculpt Front(int x0, int y0, int x1, int y1, Color32 c)
        {
            for (int x = x0; x <= x1; x++)
            for (int y = y0; y <= y1; y++)
            for (int z = 16; z >= -16; z--)
                if (Has(x, y, z))
                {
                    _cells[new Vector3Int(x, y, z)] = c;
                    break;
                }
            return this;
        }

        public VoxelSculpt FrontPair(int x0, int y0, int x1, int y1, Color32 c)
        {
            Front(x0, y0, x1, y1, c);
            return Front(-1 - x1, y0, -1 - x0, y1, c);
        }

        private static bool Inside(int x, int y, int z, Vector3 c, Vector3 r)
        {
            float a = (x + 0.5f - c.x) / r.x, b = (y + 0.5f - c.y) / r.y, d = (z + 0.5f - c.z) / r.z;
            return a * a + b * b + d * d <= 1f;
        }

        // ---------------------------------------------------------------- meshing

        private static readonly float[] AoLevels = { 0.62f, 0.76f, 0.89f, 1f };

        /// <summary>Visible faces with baked AO, equal neighbours merged. pivot is in voxels.</summary>
        public Mesh ToMesh(string name, Vector3 pivot)
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var colors = new List<Color32>();
            var tris = new List<int>();

            for (int axis = 0; axis < 3; axis++)
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3Int n = Vector3Int.zero, u = Vector3Int.zero, v = Vector3Int.zero;
                n[axis] = sign;
                u[(axis + 1) % 3] = 1;
                v[(axis + 2) % 3] = 1;

                // faces with four equal AO corners may merge, the others stay single
                var flat = new Dictionary<Vector3Int, Color32>();
                foreach (var cell in _cells)
                {
                    Vector3Int p = cell.Key;
                    if (_cells.ContainsKey(p + n)) continue;
                    int a00 = Ao(p + n, -u, -v), a10 = Ao(p + n, u, -v), a11 = Ao(p + n, u, v), a01 = Ao(p + n, -u, v);
                    if (a00 == a10 && a10 == a11 && a11 == a01) flat[p] = Shade(cell.Value, a00);
                    else
                        Emit(p, 1, 1, sign, axis, u, v, Shade(cell.Value, a00), Shade(cell.Value, a10), Shade(cell.Value, a11),
                            Shade(cell.Value, a01), a00 + a11 < a10 + a01, pivot, verts, normals, colors, tris);
                }

                var order = new List<Vector3Int>(flat.Keys);
                int ua = (axis + 1) % 3, va = (axis + 2) % 3;
                order.Sort((a, b) => a[axis] != b[axis] ? a[axis].CompareTo(b[axis])
                    : a[va] != b[va] ? a[va].CompareTo(b[va]) : a[ua].CompareTo(b[ua]));
                foreach (Vector3Int p in order)
                {
                    Color32 c;
                    if (!flat.TryGetValue(p, out c)) continue;
                    int w = 1, h = 1;
                    while (Same(flat, p + u * w, c)) w++;
                    bool grow = true;
                    while (grow)
                    {
                        for (int i = 0; i < w && grow; i++) grow = Same(flat, p + u * i + v * h, c);
                        if (grow) h++;
                    }

                    for (int i = 0; i < w; i++)
                    for (int j = 0; j < h; j++)
                        flat.Remove(p + u * i + v * j);
                    Emit(p, w, h, sign, axis, u, v, c, c, c, c, false, pivot, verts, normals, colors, tris);
                }
            }

            var m = new Mesh { name = name };
            m.SetVertices(verts);
            m.SetNormals(normals);
            m.SetColors(colors);
            m.SetTriangles(tris, 0);
            m.RecalculateBounds();
            return m;
        }

        private static bool Same(Dictionary<Vector3Int, Color32> flat, Vector3Int p, Color32 c)
        {
            Color32 o;
            return flat.TryGetValue(p, out o) && o.r == c.r && o.g == c.g && o.b == c.b && o.a == c.a;
        }

        private int Ao(Vector3Int p, Vector3Int a, Vector3Int b)
        {
            bool s1 = _cells.ContainsKey(p + a), s2 = _cells.ContainsKey(p + b), k = _cells.ContainsKey(p + a + b);
            return s1 && s2 ? 0 : 3 - (s1 ? 1 : 0) - (s2 ? 1 : 0) - (k ? 1 : 0);
        }

        private static Color32 Shade(Color32 c, int ao)
        {
            float k = Mathf.Lerp(AoLevels[ao], 1f, c.a / 255f);
            return new Color32((byte)(c.r * k), (byte)(c.g * k), (byte)(c.b * k), c.a);
        }

        private static void Emit(Vector3Int p, int w, int h, int sign, int axis, Vector3Int u, Vector3Int v,
            Color32 c00, Color32 c10, Color32 c11, Color32 c01, bool flip, Vector3 pivot,
            List<Vector3> verts, List<Vector3> normals, List<Color32> colors, List<int> tris)
        {
            int s = verts.Count;
            Vector3 o = p;
            if (sign > 0) o[axis] += 1f;
            o -= pivot;
            Vector3 du = (Vector3)u * w, dv = (Vector3)v * h;
            verts.Add(o * Voxel);
            verts.Add((o + du) * Voxel);
            verts.Add((o + du + dv) * Voxel);
            verts.Add((o + dv) * Voxel);
            Vector3 n = Vector3.zero;
            n[axis] = sign;
            for (int i = 0; i < 4; i++) normals.Add(n);
            colors.Add(c00);
            colors.Add(c10);
            colors.Add(c11);
            colors.Add(c01);
            int[] t = flip ? new[] { 1, 2, 3, 1, 3, 0 } : new[] { 0, 1, 2, 0, 2, 3 };
            for (int i = 0; i < 6; i++) tris.Add(s + t[sign > 0 ? i : 5 - i]);
        }
    }
}
