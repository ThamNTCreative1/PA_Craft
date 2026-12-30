using System.Collections.Generic;
using UnityEngine;

namespace BlockCraft
{
    /// <summary>
    /// Builds cube meshes from block ids using the cropped blocks atlas (32x16 tiles of 32px,
    /// tileY counted from the bottom like the reference playable). Shared by the scene builder
    /// (baked terrain) and the runtime (placed building blocks).
    /// </summary>
    public static class VoxelMesher
    {

        // block ids (same numbering as the reference playable)
        public const int Stone = 1;
        public const int Grass = 2;
        public const int Dirt = 3;
        public const int Cobblestone = 4;
        public const int OakPlank = 5;
        public const int Bedrock = 7;
        public const int Water = 8;
        public const int Trunk = 17;
        public const int Sandstone = 18;
        public const int Sandstone2 = 19;
        public const int Roofing2 = 25;
        public const int AppleLeaf = 23;
        public const int BlueBase = 59;
        public const int Tuft = 88;
        public const int StoneBrick = 98;
        public const int GlassPane = 102;
        public const int BlackClay = 175;
        public const int Daisy = 81;
        public const int Cornflower = 87;
        public const int Sunflower = 75;
        public const int FoliageApple = 814;
        public const int FoliageGreen = 924;
        // Walk Plot (red barn + its map)
        public const int RedWall = 168;
        public const int WhiteClay = 174;
        public const int WhiteDoor = 461;
        public const int Glass = 66;
        public const int Roofing = 24;
        public const int TulipLeaf = 22;
        public const int Shrub = 89;
        public const int AcaciaLeaves = 161;
        public const int PineLeaves = 530;

        public enum Face { Top, Bottom, Side }

        public static Vector2Int Tile(int id, Face face)
        {
            switch (id)
            {
                case Stone: return new Vector2Int(21, 7);
                case Grass:
                    if (face == Face.Top) return new Vector2Int(0, 4);
                    if (face == Face.Bottom) return new Vector2Int(13, 2);
                    return new Vector2Int(27, 3);
                case Dirt:
                    if (face == Face.Top) return new Vector2Int(14, 2);
                    if (face == Face.Bottom) return new Vector2Int(13, 2);
                    return new Vector2Int(12, 2);
                case Cobblestone: return new Vector2Int(25, 7);
                case OakPlank: return new Vector2Int(19, 11);
                case Bedrock: return new Vector2Int(30, 7);
                case Water: return new Vector2Int(2, 11);
                case Sandstone2: return new Vector2Int(20, 7);
                case Roofing2: return new Vector2Int(0, 8);
                case Trunk: return face == Face.Side ? new Vector2Int(1, 8) : new Vector2Int(7, 8);
                case Sandstone: return new Vector2Int(3, 2);
                case AppleLeaf: return new Vector2Int(28, 2);
                case BlueBase: return new Vector2Int(9, 11);
                case Tuft: return new Vector2Int(14, 8);
                case StoneBrick: return new Vector2Int(22, 1);
                case GlassPane: return new Vector2Int(16, 3);
                case BlackClay: return new Vector2Int(9, 1);
                case Daisy: return new Vector2Int(23, 2);
                case Cornflower: return new Vector2Int(22, 2);
                case Sunflower: return new Vector2Int(25, 2);
                case FoliageApple: return new Vector2Int(29, 2);
                case FoliageGreen: return new Vector2Int(7, 3);
                case RedWall: return new Vector2Int(17, 7);
                case WhiteClay: return new Vector2Int(7, 11);
                case WhiteDoor: // side = front panel, top = back panel, bottom = edge (see AddDoor)
                    if (face == Face.Top) return new Vector2Int(19, 2);
                    if (face == Face.Bottom) return new Vector2Int(9, 10);
                    return new Vector2Int(20, 2);
                case Glass: return new Vector2Int(17, 3);
                case Roofing: return new Vector2Int(31, 7);
                case TulipLeaf: return new Vector2Int(1, 3);
                case Shrub: return new Vector2Int(24, 3);
                case AcaciaLeaves: return new Vector2Int(6, 3);
                case PineLeaves: return new Vector2Int(27, 2);
            }

            return new Vector2Int(21, 7);
        }

        /// <summary>Is the block see-through (neighbour faces must still be drawn)?</summary>
        public static bool IsTransparent(int id)
        {
            return id == GlassPane || id == AppleLeaf || id == FoliageApple || id == FoliageGreen
                   || id == Glass || id == WhiteDoor;
        }

        // Tiles packed into blocks_atlas_hd.png (1024x1024): 8 columns of 128px cells, row 0 at the bottom,
        // each cell = the 32px source tile upscaled 3x (96px) + 16px edge-extended gutter, so the atlas
        // can use bilinear + mipmaps without neighbouring tiles bleeding in. Order = source tile coords.
        private static readonly Vector2Int[] PackedTiles =
        {
            new Vector2Int(21, 7), new Vector2Int(0, 4), new Vector2Int(13, 2), new Vector2Int(27, 3),
            new Vector2Int(14, 2), new Vector2Int(12, 2), new Vector2Int(25, 7), new Vector2Int(19, 11),
            new Vector2Int(1, 8), new Vector2Int(7, 8), new Vector2Int(3, 2), new Vector2Int(28, 2),
            new Vector2Int(9, 11), new Vector2Int(14, 8), new Vector2Int(22, 1), new Vector2Int(16, 3),
            new Vector2Int(9, 1), new Vector2Int(23, 2), new Vector2Int(22, 2), new Vector2Int(25, 2),
            new Vector2Int(29, 2), new Vector2Int(7, 3),
            new Vector2Int(30, 7), new Vector2Int(20, 7), new Vector2Int(0, 8), new Vector2Int(2, 11),
            // Walk Plot tiles
            new Vector2Int(1, 3), new Vector2Int(24, 3), new Vector2Int(6, 3), new Vector2Int(26, 2),
            new Vector2Int(27, 2), new Vector2Int(31, 7), new Vector2Int(17, 3), new Vector2Int(17, 7),
            new Vector2Int(7, 11), new Vector2Int(19, 2), new Vector2Int(9, 10), new Vector2Int(20, 2),
        };

        public static Rect TileRect(Vector2Int t)
        {
            int index = 0;
            for (int i = 0; i < PackedTiles.Length; i++)
            {
                if (PackedTiles[i].x == t.x && PackedTiles[i].y == t.y) { index = i; break; }
            }

            const float atlasW = 1024f, atlasH = 1024f, cell = 128f, gutter = 16f, tile = 96f;
            int col = index % 8, row = index / 8;
            return new Rect((col * cell + gutter) / atlasW, (row * cell + gutter) / atlasH, tile / atlasW, tile / atlasH);
        }

        // face order: +X, -X, +Y, -Y, +Z, -Z
        public static readonly Vector3Int[] Dirs =
        {
            new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 1, 0), new Vector3Int(0, -1, 0),
            new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1),
        };

        // baked sun shading per face (reference playable: half-lambert, sun from the front right); only used
        // by shaders that read vertex colours (BlockCraft/Voxel)
        public static readonly float[] FaceShade = { 0.854f, 0.719f, 0.887f, 0.685f, 0.719f, 0.854f };

        // corners of each face (counter-clockwise seen from outside), unit cube 0..1
        public static readonly Vector3[][] FaceCorners =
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
            public readonly List<Vector3> Vertices = new List<Vector3>();
            public readonly List<Vector2> Uvs = new List<Vector2>();
            public readonly List<Vector3> Normals = new List<Vector3>();
            public readonly List<Color> Colors = new List<Color>();
            public readonly List<int> Triangles = new List<int>();

            public void Clear()
            {
                Vertices.Clear();
                Uvs.Clear();
                Normals.Clear();
                Colors.Clear();
                Triangles.Clear();
            }

            /// <summary>Add one face of the cube at <paramref name="origin"/> (min corner).</summary>
            public void AddFace(Vector3 origin, int faceIndex, int id, float size = 1f)
            {
                Face f = faceIndex == 2 ? Face.Top : (faceIndex == 3 ? Face.Bottom : Face.Side);
                Vector3 centerOffset = Vector3.one * (1f - size) * 0.5f;
                float s = FaceShade[faceIndex];
                AddQuad(origin + centerOffset, new Vector3(size, size, size), faceIndex, TileRect(Tile(id, f)), new Color(s, s, s, 1f));
            }

            /// <summary>One side of the box (origin = min corner, size = extents) with a uv rect and a tint.</summary>
            public void AddQuad(Vector3 origin, Vector3 size, int faceIndex, Rect r, Color tint)
            {
                int start = Vertices.Count;
                Vector3[] c = FaceCorners[faceIndex];
                for (int i = 0; i < 4; i++)
                {
                    Vertices.Add(origin + new Vector3(c[i].x * size.x, c[i].y * size.y, c[i].z * size.z));
                    Normals.Add(Dirs[faceIndex]);
                    Colors.Add(tint);
                }

                Uvs.Add(new Vector2(r.xMin, r.yMin));
                Uvs.Add(new Vector2(r.xMin, r.yMax));
                Uvs.Add(new Vector2(r.xMax, r.yMax));
                Uvs.Add(new Vector2(r.xMax, r.yMin));
                Triangles.Add(start);
                Triangles.Add(start + 1);
                Triangles.Add(start + 2);
                Triangles.Add(start);
                Triangles.Add(start + 2);
                Triangles.Add(start + 3);
            }

            public void AddCube(Vector3 origin, int id, float size = 1f)
            {
                for (int f = 0; f < 6; f++) AddFace(origin, f, id, size);
            }

            /// <summary>
            /// One leaf of a double door (0 = left, 1 = right, seen from the front). <paramref name="corner"/> is the lower
            /// left front corner of the whole opening. The leaves mirror each other, handles meeting in the middle; they are
            /// two cells high and stand on the front (-Z) side.
            /// </summary>
            public void AddDoorLeaf(Vector3 corner, int id, int leaf, float leafWidth)
            {
                // tiles: side = handle on the right, top = handle on the left (as seen by whoever faces them)
                Rect handleRight = TileRect(Tile(id, Face.Side)), handleLeft = TileRect(Tile(id, Face.Top)), edge = TileRect(Tile(id, Face.Bottom));
                Vector3 min = corner + new Vector3(leaf * leafWidth, 0f, 0.06f);
                Vector3 size = new Vector3(leafWidth, 2f, 0.08f);
                AddQuad(min, size, 5, leaf == 0 ? handleRight : handleLeft, Shade(5));
                // from behind left and right swap, the handles stay in the middle
                AddQuad(min, size, 4, leaf == 0 ? handleLeft : handleRight, Shade(4));
                for (int f = 0; f < 4; f++) AddQuad(min, size, f, edge, Shade(f));
            }

            private static Color Shade(int face)
            {
                float s = FaceShade[face];
                return new Color(s, s, s, 1f);
            }

            /// <summary>Two crossed quads (grass tufts / flowers), visible from both sides.</summary>
            public void AddCross(Vector3 origin, int id)
            {
                Rect r = TileRect(Tile(id, Face.Side));
                Vector3[][] quads =
                {
                    new[] { new Vector3(0.1f, 0, 0.1f), new Vector3(0.1f, 1, 0.1f), new Vector3(0.9f, 1, 0.9f), new Vector3(0.9f, 0, 0.9f) },
                    new[] { new Vector3(0.9f, 0, 0.1f), new Vector3(0.9f, 1, 0.1f), new Vector3(0.1f, 1, 0.9f), new Vector3(0.1f, 0, 0.9f) },
                };
                for (int q = 0; q < quads.Length; q++)
                {
                    for (int side = 0; side < 2; side++)
                    {
                        int start = Vertices.Count;
                        for (int i = 0; i < 4; i++)
                        {
                            Vertices.Add(origin + quads[q][i]);
                            Normals.Add(Vector3.up);
                            Colors.Add(new Color(0.85f, 0.85f, 0.85f, 1f));
                        }

                        Uvs.Add(new Vector2(r.xMin, r.yMin));
                        Uvs.Add(new Vector2(r.xMin, r.yMax));
                        Uvs.Add(new Vector2(r.xMax, r.yMax));
                        Uvs.Add(new Vector2(r.xMax, r.yMin));
                        if (side == 0)
                        {
                            Triangles.Add(start); Triangles.Add(start + 1); Triangles.Add(start + 2);
                            Triangles.Add(start); Triangles.Add(start + 2); Triangles.Add(start + 3);
                        }
                        else
                        {
                            Triangles.Add(start); Triangles.Add(start + 2); Triangles.Add(start + 1);
                            Triangles.Add(start); Triangles.Add(start + 3); Triangles.Add(start + 2);
                        }
                    }
                }
            }

            public Mesh ToMesh(string name, Mesh reuse = null)
            {
                Mesh m = reuse != null ? reuse : new Mesh();
                m.Clear();
                m.name = name;
                // plain array setters: safest API surface for the Luna runtime
                m.vertices = Vertices.ToArray();
                m.normals = Normals.ToArray();
                m.uv = Uvs.ToArray();
                m.colors = Colors.ToArray();
                m.triangles = Triangles.ToArray();
                m.RecalculateBounds();
                return m;
            }
        }
    }
}
