using System.Collections.Generic;
using UnityEngine;

namespace BlastTNTEditor
{
    /// <summary>Editor-time mesh helper: textured boxes (block atlas tiles or skin regions), crossed plant quads.</summary>
    public class BlastMesher
    {
        // atlas layout written by D:/tmp/blast_tools/pack.py: 8 columns of 64px cells, 48px tile + 8px gutter, row 0 at the top
        public const int TntSide = 0, TntTop = 1, TntBottom = 2, GrassTop = 3, GrassSide = 4, Dirt = 5, OakPlanks = 6,
            OakLog = 7, OakLogTop = 8, Cobblestone = 9, StoneBricks = 10, MossyStoneBricks = 11, Stone = 12, Obsidian = 13,
            NetherPortal = 14, OakLeaves = 15, ShortGrass = 16, Poppy = 17, Dandelion = 18, Cornflower = 19, Oxeye = 20,
            DirtPathTop = 21, Gravel = 22, SpruceLog = 23, SprucePlanks = 24, White = 25, Torch = 26, HaySide = 27, HayTop = 28,
            Bricks = 29, SmoothStone = 30, Andesite = 31, SpruceLeaves = 32, DirtPathSide = 33, IronBlock = 34, CoalBlock = 35,
            Slime = 36, Glowstone = 37;

        public readonly List<Vector3> Vertices = new List<Vector3>();
        public readonly List<Vector3> Normals = new List<Vector3>();
        public readonly List<Vector2> Uvs = new List<Vector2>();
        public readonly List<int> Triangles = new List<int>();

        public int VertexCount { get { return Vertices.Count; } }

        public static Rect Tile(int index)
        {
            const float atlas = 512f, cell = 64f, gutter = 8f, tile = 48f;
            int col = index % 8, row = index / 8;
            float x = col * cell + gutter;
            float yTop = row * cell + gutter;
            return Rect.MinMaxRect(x / atlas, 1f - (yTop + tile) / atlas, (x + tile) / atlas, 1f - yTop / atlas);
        }

        /// <summary>Pixel region of a skin (top-left origin) as UV rect.</summary>
        public static Rect Region(float px, float py, float w, float h, float texW, float texH)
        {
            return Rect.MinMaxRect(px / texW, 1f - (py + h) / texH, (px + w) / texW, 1f - py / texH);
        }

        public void Clear()
        {
            Vertices.Clear();
            Normals.Clear();
            Uvs.Clear();
            Triangles.Clear();
        }

        /// <summary>Quad from the viewer's bottom-left, top-left, top-right, bottom-right corners (clockwise = front).</summary>
        public void Quad(Vector3 bl, Vector3 tl, Vector3 tr, Vector3 br, Vector3 normal, Rect uv, bool flipU = false)
        {
            int s = Vertices.Count;
            Vertices.Add(bl);
            Vertices.Add(tl);
            Vertices.Add(tr);
            Vertices.Add(br);
            for (int i = 0; i < 4; i++) Normals.Add(normal);
            float u0 = flipU ? uv.xMax : uv.xMin, u1 = flipU ? uv.xMin : uv.xMax;
            Uvs.Add(new Vector2(u0, uv.yMin));
            Uvs.Add(new Vector2(u0, uv.yMax));
            Uvs.Add(new Vector2(u1, uv.yMax));
            Uvs.Add(new Vector2(u1, uv.yMin));
            Triangles.Add(s);
            Triangles.Add(s + 1);
            Triangles.Add(s + 2);
            Triangles.Add(s);
            Triangles.Add(s + 2);
            Triangles.Add(s + 3);
        }

        // face order: +X, -X, +Y, -Y, +Z, -Z
        public static readonly Vector3[] FaceNormals =
        {
            Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back,
        };

        /// <summary>One face of the box [a, b]. Side textures stay upright, the front (+Z) reads left→right from +X.</summary>
        public void BoxFace(Vector3 a, Vector3 b, int face, Rect uv, bool flipU = false)
        {
            float x0 = a.x, y0 = a.y, z0 = a.z, x1 = b.x, y1 = b.y, z1 = b.z;
            switch (face)
            {
                case 0: Quad(new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x1, y0, z1), Vector3.right, uv, flipU); break;
                case 1: Quad(new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x0, y0, z0), Vector3.left, uv, flipU); break;
                case 2: Quad(new Vector3(x1, y1, z1), new Vector3(x1, y1, z0), new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), Vector3.up, uv, flipU); break;
                case 3: Quad(new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), new Vector3(x0, y0, z1), new Vector3(x0, y0, z0), Vector3.down, uv, flipU); break;
                case 4: Quad(new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y0, z1), Vector3.forward, uv, flipU); break;
                default: Quad(new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y0, z0), Vector3.back, uv, flipU); break;
            }
        }

        /// <summary>Block-textured box (top / bottom / side tiles). faceMask bit i = draw face i.</summary>
        public void Block(Vector3 a, Vector3 b, int top, int bottom, int side, int faceMask = 63)
        {
            for (int f = 0; f < 6; f++)
            {
                if ((faceMask & (1 << f)) == 0) continue;
                int t = f == 2 ? top : (f == 3 ? bottom : side);
                BoxFace(a, b, f, Tile(t));
            }
        }

        /// <summary>Block box that repeats the tile once per unit along X (planks boards).</summary>
        public void TiledAlongX(Vector3 a, Vector3 b, int top, int bottom, int side)
        {
            float x = a.x;
            while (x < b.x - 0.001f)
            {
                float w = Mathf.Min(1f, b.x - x);
                int mask = 2 | 4 | 8 | 16 | 32 | (x <= a.x + 0.001f ? 1 << 1 : 0) | (x + w >= b.x - 0.001f ? 1 : 0);
                for (int f = 0; f < 6; f++)
                {
                    if ((mask & (1 << f)) == 0) continue;
                    int t = f == 2 ? top : (f == 3 ? bottom : side);
                    Rect r = Tile(t);
                    if (f != 0 && f != 1) r.xMax = r.xMin + r.width * w;
                    BoxFace(new Vector3(x, a.y, a.z), new Vector3(x + w, b.y, b.z), f, r);
                }

                x += w;
            }
        }

        /// <summary>Minecraft entity box: size in pixels, skin region origin (u, v), texture size.</summary>
        public void SkinBox(Vector3 min, Vector3 sizePx, float pixel, float u, float v, float texW, float texH, bool mirror = false)
        {
            float w = sizePx.x, h = sizePx.y, d = sizePx.z;
            Vector3 a = min;
            Vector3 b = min + sizePx * pixel;
            Rect top = Region(u + d, v, w, d, texW, texH);
            Rect bottom = Region(u + d + w, v, w, d, texW, texH);
            Rect right = Region(u, v + d, d, h, texW, texH);
            Rect front = Region(u + d, v + d, w, h, texW, texH);
            Rect left = Region(u + d + w, v + d, d, h, texW, texH);
            Rect back = Region(u + d + w + d, v + d, w, h, texW, texH);
            if (mirror)
            {
                // left limbs reuse the right limb texture mirrored
                BoxFace(a, b, 0, left, true);
                BoxFace(a, b, 1, right, true);
            }
            else
            {
                BoxFace(a, b, 0, right);
                BoxFace(a, b, 1, left);
            }

            BoxFace(a, b, 2, top, mirror);
            BoxFace(a, b, 3, bottom, mirror);
            BoxFace(a, b, 4, front, mirror);
            BoxFace(a, b, 5, back, mirror);
        }

        /// <summary>Two crossed double-sided quads (grass, flowers, torch).</summary>
        public void Cross(Vector3 origin, int tile, float scale = 1f)
        {
            Rect r = Tile(tile);
            float lo = 0.5f - 0.42f * scale, hi = 0.5f + 0.42f * scale;
            Vector3[][] quads =
            {
                new[] { new Vector3(lo, 0, lo), new Vector3(lo, scale, lo), new Vector3(hi, scale, hi), new Vector3(hi, 0, hi) },
                new[] { new Vector3(hi, 0, lo), new Vector3(hi, scale, lo), new Vector3(lo, scale, hi), new Vector3(lo, 0, hi) },
            };
            for (int q = 0; q < 2; q++)
            {
                Vector3[] c = quads[q];
                Quad(origin + c[0], origin + c[1], origin + c[2], origin + c[3], Vector3.up, r);
                Quad(origin + c[3], origin + c[2], origin + c[1], origin + c[0], Vector3.up, r, true);
            }
        }

        public Mesh ToMesh(string name)
        {
            Mesh m = new Mesh();
            m.name = name;
            m.vertices = Vertices.ToArray();
            m.normals = Normals.ToArray();
            m.uv = Uvs.ToArray();
            m.triangles = Triangles.ToArray();
            m.RecalculateBounds();
            return m;
        }
    }

    /// <summary>Sparse voxel world with hidden-face removal, baked into meshes of at most ~60k vertices.</summary>
    public class VoxelWorld
    {
        private readonly Dictionary<long, int> _blocks = new Dictionary<long, int>();
        private readonly List<KeyValuePair<Vector3, int>> _plants = new List<KeyValuePair<Vector3, int>>();

        private static long Key(int x, int y, int z)
        {
            return ((long)(x + 4096) << 32) | ((long)(y + 512) << 20) | (long)(z + 4096);
        }

        public void Set(int x, int y, int z, int id)
        {
            _blocks[Key(x, y, z)] = id;
        }

        public void Remove(int x, int y, int z)
        {
            _blocks.Remove(Key(x, y, z));
        }

        public int Get(int x, int y, int z)
        {
            int id;
            return _blocks.TryGetValue(Key(x, y, z), out id) ? id : -1;
        }

        public void Fill(int x0, int y0, int z0, int x1, int y1, int z1, int id)
        {
            for (int x = Mathf.Min(x0, x1); x <= Mathf.Max(x0, x1); x++)
            for (int y = Mathf.Min(y0, y1); y <= Mathf.Max(y0, y1); y++)
            for (int z = Mathf.Min(z0, z1); z <= Mathf.Max(z0, z1); z++)
                Set(x, y, z, id);
        }

        public void Plant(int x, int y, int z, int tile)
        {
            _plants.Add(new KeyValuePair<Vector3, int>(new Vector3(x, y, z), tile));
        }

        private static bool Transparent(int id)
        {
            return id == BlastMesher.OakLeaves || id == BlastMesher.SpruceLeaves || id == BlastMesher.NetherPortal;
        }

        private static void Tiles(int id, out int top, out int bottom, out int side)
        {
            top = bottom = side = id;
            switch (id)
            {
                case BlastMesher.GrassTop: top = BlastMesher.GrassTop; bottom = BlastMesher.Dirt; side = BlastMesher.GrassSide; break;
                case BlastMesher.OakLog: top = bottom = BlastMesher.OakLogTop; side = BlastMesher.OakLog; break;
                case BlastMesher.SpruceLog: top = bottom = BlastMesher.OakLogTop; side = BlastMesher.SpruceLog; break;
                case BlastMesher.HaySide: top = bottom = BlastMesher.HayTop; side = BlastMesher.HaySide; break;
                case BlastMesher.TntSide: top = BlastMesher.TntTop; bottom = BlastMesher.TntBottom; side = BlastMesher.TntSide; break;
                case BlastMesher.DirtPathTop: top = BlastMesher.DirtPathTop; bottom = BlastMesher.Dirt; side = BlastMesher.DirtPathSide; break;
            }
        }

        /// <summary>Bake to meshes. keepFace(face, block) can drop faces the fixed camera never sees.</summary>
        public List<Mesh> Bake(string name, System.Func<int, Vector3Int, bool> keepFace = null)
        {
            var meshes = new List<Mesh>();
            var b = new BlastMesher();
            Vector3Int[] dirs =
            {
                new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0), new Vector3Int(0, 1, 0),
                new Vector3Int(0, -1, 0), new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1),
            };
            foreach (var kv in _blocks)
            {
                long k = kv.Key;
                int x = (int)(k >> 32) - 4096;
                int y = (int)((k >> 20) & 0xFFF) - 512;
                int z = (int)(k & 0xFFFFF) - 4096;
                int id = kv.Value;
                int top, bottom, side;
                Tiles(id, out top, out bottom, out side);
                for (int f = 0; f < 6; f++)
                {
                    Vector3Int d = dirs[f];
                    int n = Get(x + d.x, y + d.y, z + d.z);
                    if (n >= 0 && (!Transparent(n) || n == id)) continue;
                    if (keepFace != null && !keepFace(f, new Vector3Int(x, y, z))) continue;
                    int t = f == 2 ? top : (f == 3 ? bottom : side);
                    b.BoxFace(new Vector3(x, y, z), new Vector3(x + 1, y + 1, z + 1), f, BlastMesher.Tile(t));
                }

                if (b.VertexCount > 60000)
                {
                    meshes.Add(b.ToMesh(name + "_" + meshes.Count));
                    b.Clear();
                }
            }

            foreach (var p in _plants)
            {
                b.Cross(p.Key, p.Value);
                if (b.VertexCount > 60000)
                {
                    meshes.Add(b.ToMesh(name + "_" + meshes.Count));
                    b.Clear();
                }
            }

            if (b.VertexCount > 0) meshes.Add(b.ToMesh(name + "_" + meshes.Count));
            return meshes;
        }
    }
}
