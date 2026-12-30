using UnityEngine;

namespace BlockCraft
{
    /// <summary>
    /// Map of the walk-to-the-plot playable: grass plain with the empty plot, terraced hills and trees.
    /// Layout = height map + tree voxels from Data/plot_world.txt, meshed at start (keeps the playable small)
    /// with the reference's voxel ambient occlusion baked into the vertex colours.
    /// Plot-local cells = world units: the plot is x 0..11, z 0..9 and its ground is y = 0.
    /// </summary>
    public class PlotWorld : MonoBehaviour
    {
        [SerializeField] private TextAsset _data;
        [SerializeField] private Material _material;
        [SerializeField] private int _chunk = 24;

        private const int MaxY = 44;

        // ambient occlusion tables of the reference playable
        private static readonly float[] CornerAo = { 0f, 0.165f, 0.383f, 0.642f };
        private static readonly float[] ColumnAo = { 1f, 0.5f, 0.25f, 0.125f, 0.063f, 0.031f, 0.016f, 0.008f };
        private static readonly float[] FaceAo = { 1f, 1f, 0.55f, 1.3f, 0.85f, 0.85f };

        private int _minX, _minZ, _sizeX, _sizeZ;
        private int[] _height; // top surface of the ground per column
        private int[] _voxel;  // trees and bushes, 0 = empty

        private void Awake()
        {
            if (_data == null) return;
            Parse(_data.text);
            BuildMeshes();
        }

        /// <summary>Ground surface under a point (plot ground = 0).</summary>
        public float GroundHeight(float x, float z)
        {
            if (_height == null) return 0f;
            return HeightAt(Mathf.FloorToInt(x), Mathf.FloorToInt(z));
        }

        /// <summary>Is there a trunk / leaf block standing on the ground here?</summary>
        public bool Blocked(float x, float z)
        {
            if (_height == null) return false;
            int cx = Mathf.FloorToInt(x), cz = Mathf.FloorToInt(z);
            int h = HeightAt(cx, cz);
            return IsSolidVoxel(VoxelAt(cx, h, cz)) || IsSolidVoxel(VoxelAt(cx, h + 1, cz));
        }

        // ------------------------------------------------------------------ data

        private void Parse(string text)
        {
            string[] lines = text.Replace("\r", "").Split('\n');
            string[] head = lines[0].Split(' ');
            _minX = int.Parse(head[0]);
            _minZ = int.Parse(head[1]);
            _sizeX = int.Parse(head[2]);
            _sizeZ = int.Parse(head[3]);
            _height = new int[_sizeX * _sizeZ];
            _voxel = new int[_sizeX * _sizeZ * MaxY];
            string map = lines[1];
            for (int i = 0; i < _height.Length; i++) _height[i] = map[i] - 48;

            // "x z (id y count)*" per column
            string[] columns = lines[2].Split(';');
            for (int c = 0; c < columns.Length; c++)
            {
                string[] p = columns[c].Split(' ');
                if (p.Length < 5) continue;
                int col = int.Parse(p[1]) * _sizeX + int.Parse(p[0]);
                for (int k = 2; k + 2 < p.Length; k += 3)
                {
                    int id = int.Parse(p[k]), y0 = int.Parse(p[k + 1]), n = int.Parse(p[k + 2]);
                    for (int y = Mathf.Max(0, y0); y < y0 + n && y < MaxY; y++) _voxel[col * MaxY + y] = id;
                }
            }
        }

        private int HeightAt(int x, int z)
        {
            int cx = Mathf.Clamp(x - _minX, 0, _sizeX - 1), cz = Mathf.Clamp(z - _minZ, 0, _sizeZ - 1);
            return _height[cz * _sizeX + cx];
        }

        private int VoxelAt(int x, int y, int z)
        {
            int cx = x - _minX, cz = z - _minZ;
            if (cx < 0 || cz < 0 || cx >= _sizeX || cz >= _sizeZ || y < 0 || y >= MaxY) return 0;
            return _voxel[(cz * _sizeX + cx) * MaxY + y];
        }

        private static bool IsSolidVoxel(int id)
        {
            return id != 0 && id != VoxelMesher.Shrub;
        }

        public bool Solid(int x, int y, int z)
        {
            return y < HeightAt(x, z) || IsSolidVoxel(VoxelAt(x, y, z));
        }

        // ------------------------------------------------------------------ meshes

        private void BuildMeshes()
        {
            var b = new VoxelMesher.Builder();
            int index = 0;
            for (int x0 = 0; x0 < _sizeX; x0 += _chunk)
            for (int z0 = 0; z0 < _sizeZ; z0 += _chunk)
            {
                b.Clear();
                for (int cx = x0; cx < Mathf.Min(x0 + _chunk, _sizeX); cx++)
                for (int cz = z0; cz < Mathf.Min(z0 + _chunk, _sizeZ); cz++)
                {
                    AddColumn(b, cx + _minX, cz + _minZ);
                }

                if (b.Vertices.Count == 0) continue;
                var go = new GameObject("Map_" + index++);
                go.transform.SetParent(transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = b.ToMesh(go.name);
                go.AddComponent<MeshRenderer>().sharedMaterial = _material;
            }
        }

        private void AddColumn(VoxelMesher.Builder b, int x, int z)
        {
            int top = HeightAt(x, z);
            AddShaded(b, x, top - 1, z, 2, VoxelMesher.Grass);
            for (int f = 0; f < 6; f++)
            {
                if (f == 2 || f == 3) continue;
                Vector3Int d = VoxelMesher.Dirs[f];
                for (int y = HeightAt(x + d.x, z + d.z); y < top; y++)
                {
                    if (y == top - 1) AddShaded(b, x, y, z, f, VoxelMesher.Grass);
                    else b.AddFace(new Vector3(x, y, z), f, y >= top - 4 ? VoxelMesher.Dirt : VoxelMesher.Bedrock);
                }
            }

            for (int y = top; y < MaxY; y++)
            {
                int id = VoxelAt(x, y, z);
                if (id == 0) continue;
                if (id == VoxelMesher.Shrub)
                {
                    AddShrub(b, new Vector3(x, y, z));
                    continue;
                }

                for (int f = 0; f < 6; f++)
                {
                    Vector3Int d = VoxelMesher.Dirs[f];
                    if (Solid(x + d.x, y + d.y, z + d.z)) continue;
                    if (id == VoxelMesher.Trunk) AddShaded(b, x, y, z, f, id);
                    else b.AddFace(new Vector3(x, y, z), f, id);
                }
            }
        }

        /// <summary>Grass tuft as an upright "+" of quads: the camera looks diagonally over the map, so (unlike the
        /// diagonal cross) no quad is seen edge-on, which would smear into bright vertical lines.</summary>
        private static void AddShrub(VoxelMesher.Builder b, Vector3 cell)
        {
            Rect uv = VoxelMesher.TileRect(VoxelMesher.Tile(VoxelMesher.Shrub, VoxelMesher.Face.Side));
            Color tint = new Color(0.85f, 0.85f, 0.85f, 1f);
            b.AddQuad(cell + new Vector3(0.5f, 0f, 0f), new Vector3(0f, 1f, 1f), 0, uv, tint);
            b.AddQuad(cell + new Vector3(0.5f, 0f, 0f), new Vector3(0f, 1f, 1f), 1, uv, tint);
            b.AddQuad(cell + new Vector3(0f, 0f, 0.5f), new Vector3(1f, 1f, 0f), 4, uv, tint);
            b.AddQuad(cell + new Vector3(0f, 0f, 0.5f), new Vector3(1f, 1f, 0f), 5, uv, tint);
        }

        private void AddShaded(VoxelMesher.Builder b, int x, int y, int z, int face, int id)
        {
            int start = b.Vertices.Count;
            b.AddFace(new Vector3(x, y, z), face, id);
            float under = 0f; // soft shade below overhangs (tree crowns)
            if (Solid(x, y + 2, z)) under += 0.1f;
            if (Solid(x, y + 4, z)) under += 0.05f;
            if (Solid(x + 2, y + 1, z)) under += 0.04f;
            if (Solid(x - 2, y + 1, z)) under += 0.04f;
            if (Solid(x, y + 1, z + 2)) under += 0.04f;
            if (Solid(x, y + 1, z - 2)) under += 0.04f;
            under = Mathf.Min(under, 0.15f);

            Vector3Int n = VoxelMesher.Dirs[face];
            for (int i = 0; i < 4; i++)
            {
                Vector3 c = VoxelMesher.FaceCorners[face][i];
                int sx = c.x > 0.5f ? 1 : -1, sy = c.y > 0.5f ? 1 : -1, sz = c.z > 0.5f ? 1 : -1;
                // the two neighbours along the face and the diagonal one, all one step along the normal
                Vector3Int a, e;
                if (n.x != 0) { a = new Vector3Int(n.x, sy, 0); e = new Vector3Int(n.x, 0, sz); }
                else if (n.y != 0) { a = new Vector3Int(sx, n.y, 0); e = new Vector3Int(0, n.y, sz); }
                else { a = new Vector3Int(sx, 0, n.z); e = new Vector3Int(0, sy, n.z); }
                Vector3Int g = new Vector3Int(a.x + e.x - n.x, a.y + e.y - n.y, a.z + e.z - n.z);
                bool sa = Solid(x + a.x, y + a.y, z + a.z), se = Solid(x + e.x, y + e.y, z + e.z), sg = Solid(x + g.x, y + g.y, z + g.z);
                int count = sa && se ? 3 : (sa ? 1 : 0) + (se ? 1 : 0) + (sg ? 1 : 0);
                float column = Column(x + n.x, y + n.y, z + n.z) + Column(x + a.x, y + a.y, z + a.z)
                               + Column(x + e.x, y + e.y, z + e.z) + Column(x + g.x, y + g.y, z + g.z);
                float shadow = Mathf.Min(1f, CornerAo[count] + column * 0.25f + under) * FaceAo[face];
                float k = 1f - 0.5f * shadow;
                Color t = b.Colors[start + i];
                b.Colors[start + i] = new Color(t.r * k, t.g * k, t.b * k, 1f);
            }
        }

        private float Column(int x, int y, int z)
        {
            for (int i = 0; i < 8; i++)
            {
                if (Solid(x, y + i, z)) return ColumnAo[i];
            }

            return 0f;
        }
    }
}
