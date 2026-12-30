using System.Collections.Generic;
using UnityEngine;

namespace MissingBlock
{
    /// Helpers for building Minecraft-style box meshes that use terrain_atlas.png
    /// (Mineways layout: 28 columns, 18px pitch, 16px tile with 1px border).
    public static class VoxelUtil
    {
        public const int Pitch = 18, Cols = 28, AtlasSize = 512, TilePx = 16;

        // Tile indices in terrain_atlas.png
        public const int GrassTop = 0, Stone = 1, Dirt = 2, GrassSide = 3, Planks = 4,
            LogSide = 20, LogTop = 21, IronBlock = 22, GoldBlock = 23, DiamondBlock = 24,
            ChestTop = 25, ChestSide = 26, ChestFront = 27, Leaves = 52;

        /// UV rect of a tile. fx/fy are 0..1 sub-ranges measured from the tile's left/bottom.
        public static Rect TileUV(int tile, float fx0 = 0, float fx1 = 1, float fy0 = 0, float fy1 = 1)
        {
            int tx = tile % Cols, ty = tile / Cols;
            float px0 = tx * Pitch + 1, pyTop = ty * Pitch + 1;
            float u0 = (px0 + fx0 * TilePx) / AtlasSize;
            float u1 = (px0 + fx1 * TilePx) / AtlasSize;
            float vBottom = 1f - (pyTop + TilePx) / AtlasSize;
            float v0 = vBottom + fy0 * TilePx / AtlasSize;
            float v1 = vBottom + fy1 * TilePx / AtlasSize;
            const float e = 0.15f / AtlasSize; // inset to avoid bleeding from neighbour tiles
            return Rect.MinMaxRect(u0 + e, v0 + e, u1 - e, v1 - e);
        }

        public enum Face { Top, Bottom, Front, Back, Right, Left } // Front = -Z, Back = +Z

        public class MeshBuilder
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<Vector3> n = new List<Vector3>();
            readonly List<int> t = new List<int>();

            public void AddQuad(Vector3 bl, Vector3 tl, Vector3 tr, Vector3 br, Rect r, Vector3 normal)
            {
                int i = v.Count;
                v.Add(bl); v.Add(tl); v.Add(tr); v.Add(br);
                uv.Add(new Vector2(r.xMin, r.yMin)); uv.Add(new Vector2(r.xMin, r.yMax));
                uv.Add(new Vector2(r.xMax, r.yMax)); uv.Add(new Vector2(r.xMax, r.yMin));
                for (int k = 0; k < 4; k++) n.Add(normal);
                t.Add(i); t.Add(i + 1); t.Add(i + 2); t.Add(i); t.Add(i + 2); t.Add(i + 3);
            }

            public void AddFace(Vector3 a, Vector3 b, Face f, Rect r)
            {
                float x0 = a.x, y0 = a.y, z0 = a.z, x1 = b.x, y1 = b.y, z1 = b.z;
                switch (f)
                {
                    case Face.Top: AddQuad(new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0), r, Vector3.up); break;
                    case Face.Bottom: AddQuad(new Vector3(x0, y0, z1), new Vector3(x0, y0, z0), new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), r, Vector3.down); break;
                    case Face.Front: AddQuad(new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y0, z0), r, Vector3.back); break;
                    case Face.Back: AddQuad(new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y0, z1), r, Vector3.forward); break;
                    case Face.Right: AddQuad(new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x1, y0, z1), r, Vector3.right); break;
                    case Face.Left: AddQuad(new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x0, y0, z0), r, Vector3.left); break;
                }
            }

            /// Box with one tile per face (top, bottom, sides, front).
            public void AddBlock(Vector3 min, Vector3 max, int top, int bottom, int side, int front)
            {
                AddFace(min, max, Face.Top, TileUV(top));
                AddFace(min, max, Face.Bottom, TileUV(bottom));
                AddFace(min, max, Face.Front, TileUV(front));
                AddFace(min, max, Face.Back, TileUV(side));
                AddFace(min, max, Face.Right, TileUV(side));
                AddFace(min, max, Face.Left, TileUV(side));
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(v); m.SetUVs(0, uv); m.SetNormals(n); m.SetTriangles(t, 0);
                m.RecalculateBounds();
                return m;
            }
        }

        static readonly Vector3Int[] Dirs = { Vector3Int.up, Vector3Int.down, new Vector3Int(0, 0, -1), new Vector3Int(0, 0, 1), Vector3Int.right, Vector3Int.left };
        static readonly Face[] DirFaces = { Face.Top, Face.Bottom, Face.Front, Face.Back, Face.Right, Face.Left };

        /// Unit-cube voxels; faces touching another voxel in `solid` are culled.
        public static void AddVoxels(MeshBuilder mb, IEnumerable<Vector3Int> cells, HashSet<Vector3Int> solid, int top, int side, int bottom, Vector3 offset)
        {
            foreach (var c in cells)
            {
                Vector3 a = c + offset, b = a + Vector3.one;
                for (int i = 0; i < 6; i++)
                {
                    if (solid.Contains(c + Dirs[i])) continue;
                    int tile = i == 0 ? top : i == 1 ? bottom : side;
                    mb.AddFace(a, b, DirFaces[i], TileUV(tile));
                }
            }
        }
    }
}
