using UnityEngine;

namespace BlockCraft
{
    /// <summary>
    /// Generates the voxel map around the building at runtime (grass plain, terraced hills,
    /// apple trees, grass tufts and flowers – like the reference map). Generated instead of baked
    /// so the playable stays small. Uses its own deterministic noise / RNG so the Luna build and
    /// the editor produce the same map.
    /// </summary>
    public class VoxelWorld : MonoBehaviour
    {
        [SerializeField] private Material _material;
        [SerializeField] private Vector3Int _buildingSize = new Vector3Int(11, 17, 11);
        [SerializeField] private Vector3 _cameraDirection = new Vector3(-0.45f, 0.42f, 0.79f);
        [SerializeField] private int _min = -34;
        [SerializeField] private int _max = 46;
        [SerializeField] private float _flatRadius = 15f;
        [SerializeField] private int _maxHeight = 11;
        [SerializeField] private int _treeCount = 34;
        [SerializeField] private int _plantCount = 900;
        [SerializeField] private int _seed = 1234;

        private const int MaxY = 24;
        private int _size;
        private int[] _height;
        private int[] _voxels; // trees: (x, y, z) inside the map, 0 = empty
        private double _rng;

        private void Awake()
        {
            Generate();
        }

        public void Generate()
        {
            _size = _max - _min;
            _rng = Mathf.Max(1, _seed % 2147483646);
            _height = new int[_size * _size];
            for (int x = 0; x < _size; x++)
            for (int z = 0; z < _size; z++)
                _height[x * _size + z] = Height(x + _min, z + _min);

            _voxels = new int[_size * _size * MaxY];
            BuildTerrain();
            BuildTrees();
            BuildPlants();
        }

        // ------------------------------------------------------------------ height

        private int Height(int x, int z)
        {
            Vector2 c = new Vector2(_buildingSize.x * 0.5f, _buildingSize.z * 0.5f);
            Vector2 delta = new Vector2(x + 0.5f, z + 0.5f) - c;
            float d = delta.magnitude;
            if (d < _flatRadius) return 0;
            float n = Noise(x * 0.09f + 13.1f, z * 0.09f + 7.7f);
            float h = (d - _flatRadius) / 2.6f * (0.45f + n);
            Vector2 camDir = new Vector2(_cameraDirection.x, _cameraDirection.z).normalized;
            float facing = Vector2.Dot(delta / d, camDir);
            if (facing > 0.35f) h *= Mathf.Lerp(0.45f, 0.12f, (facing - 0.35f) / 0.65f); // keep the camera side open
            return Mathf.Clamp(Mathf.FloorToInt(h), 0, _maxHeight);
        }

        private int H(int x, int z)
        {
            return _height[x * _size + z];
        }

        // ------------------------------------------------------------------ meshes

        private void BuildTerrain()
        {
            var b = new VoxelMesher.Builder();
            const int chunk = 20;
            int ci = 0;
            for (int cx = 0; cx < _size; cx += chunk)
            for (int cz = 0; cz < _size; cz += chunk)
            {
                b.Clear();
                for (int x = cx; x < Mathf.Min(cx + chunk, _size); x++)
                for (int z = cz; z < Mathf.Min(cz + chunk, _size); z++)
                {
                    int top = H(x, z);
                    int wx = x + _min, wz = z + _min;
                    b.AddFace(new Vector3(wx, top - 1, wz), 2, VoxelMesher.Grass);
                    for (int f = 0; f < 6; f++)
                    {
                        if (f == 2 || f == 3) continue;
                        Vector3Int d = VoxelMesher.Dirs[f];
                        int nx = x + d.x, nz = z + d.z;
                        int nh = (nx < 0 || nz < 0 || nx >= _size || nz >= _size) ? -3 : H(nx, nz);
                        for (int y = nh; y < top; y++)
                        {
                            int id = y == top - 1 ? VoxelMesher.Grass : (y >= top - 4 ? VoxelMesher.Dirt : VoxelMesher.Stone);
                            b.AddFace(new Vector3(wx, y, wz), f, id);
                        }
                    }
                }

                AddMesh("Terrain_" + ci, b);
                ci++;
            }
        }

        private void BuildTrees()
        {
            Vector2 c = new Vector2(_buildingSize.x * 0.5f, _buildingSize.z * 0.5f);
            Vector2 camDir = new Vector2(_cameraDirection.x, _cameraDirection.z).normalized;
            int[] tx = new int[_treeCount];
            int[] tz = new int[_treeCount];
            int count = 0;
            int guard = 0;
            while (count < _treeCount && guard++ < 4000)
            {
                int x = Range(_min + 3, _max - 3);
                int z = Range(_min + 3, _max - 3);
                Vector2 delta = new Vector2(x + 0.5f, z + 0.5f) - c;
                float d = delta.magnitude;
                if (d < 12.5f || d > 38f) continue;
                if (Vector2.Dot(delta / d, camDir) > 0.55f && d < 30f) continue;
                bool near = false;
                for (int i = 0; i < count; i++)
                {
                    int dx = tx[i] - x, dz = tz[i] - z;
                    if (dx * dx + dz * dz < 30) { near = true; break; }
                }

                if (near) continue;
                tx[count] = x;
                tz[count] = z;
                count++;

                int baseY = H(x - _min, z - _min);
                int trunkH = Range(4, 7);
                for (int y = 0; y < trunkH; y++) SetVoxel(x, baseY + y, z, VoxelMesher.Trunk);
                int topY = baseY + trunkH;
                for (int y = topY - 2; y <= topY + 1; y++)
                {
                    int r = y >= topY ? 1 : 2;
                    for (int dx = -r; dx <= r; dx++)
                    for (int dz = -r; dz <= r; dz++)
                    {
                        if (Mathf.Abs(dx) == r && Mathf.Abs(dz) == r && Next01() < 0.6f) continue;
                        if (GetVoxel(x + dx, y, z + dz) != 0) continue;
                        SetVoxel(x + dx, y, z + dz, Next01() < 0.35f ? VoxelMesher.FoliageApple : VoxelMesher.AppleLeaf);
                    }
                }
            }

            var b = new VoxelMesher.Builder();
            int part = 0;
            for (int x = 0; x < _size; x++)
            for (int z = 0; z < _size; z++)
            for (int y = 0; y < MaxY; y++)
            {
                int id = _voxels[(x * _size + z) * MaxY + y];
                if (id == 0) continue;
                int wx = x + _min, wz = z + _min;
                for (int f = 0; f < 6; f++)
                {
                    Vector3Int d = VoxelMesher.Dirs[f];
                    if (GetVoxel(wx + d.x, y + d.y, wz + d.z) != 0) continue;
                    b.AddFace(new Vector3(wx, y, wz), f, id);
                }

                if (b.Vertices.Count > 60000)
                {
                    AddMesh("Trees_" + part++, b);
                    b.Clear();
                }
            }

            AddMesh("Trees_" + part, b);
        }

        private void BuildPlants()
        {
            var b = new VoxelMesher.Builder();
            int[] flowers = { VoxelMesher.Daisy, VoxelMesher.Cornflower, VoxelMesher.Sunflower };
            for (int i = 0; i < _plantCount; i++)
            {
                int x = Range(_min, _max);
                int z = Range(_min, _max);
                bool isFlower = Next01() < 0.12f;
                int flower = flowers[Range(0, flowers.Length)];
                if (x >= -1 && x <= _buildingSize.x && z >= -1 && z <= _buildingSize.z) continue;
                int top = H(x - _min, z - _min);
                if (GetVoxel(x, top, z) != 0) continue;
                b.AddCross(new Vector3(x, top, z), isFlower ? flower : VoxelMesher.Tuft);
            }

            AddMesh("Plants", b);
        }

        private void AddMesh(string name, VoxelMesher.Builder b)
        {
            if (b.Vertices.Count == 0) return;
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = b.ToMesh(name);
            go.AddComponent<MeshRenderer>().sharedMaterial = _material;
        }

        // ------------------------------------------------------------------ voxel helpers

        private int GetVoxel(int wx, int y, int wz)
        {
            int x = wx - _min, z = wz - _min;
            if (x < 0 || z < 0 || x >= _size || z >= _size || y < 0 || y >= MaxY) return 0;
            return _voxels[(x * _size + z) * MaxY + y];
        }

        private void SetVoxel(int wx, int y, int wz, int id)
        {
            int x = wx - _min, z = wz - _min;
            if (x < 0 || z < 0 || x >= _size || z >= _size || y < 0 || y >= MaxY) return;
            _voxels[(x * _size + z) * MaxY + y] = id;
        }

        // ------------------------------------------------------------------ deterministic random / noise

        private float Next01()
        {
            // Park-Miller LCG in double math (exact below 2^53 → identical in C# and Luna/JS)
            _rng = (_rng * 16807.0) % 2147483647.0;
            return (float)(_rng / 2147483647.0);
        }

        private int Range(int min, int max)
        {
            return min + Mathf.Min(max - min - 1, (int)(Next01() * (max - min)));
        }

        private static float Hash(int x, int y)
        {
            float v = Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.5453f;
            return v - Mathf.Floor(v);
        }

        /// <summary>Smooth value noise in 0..1.</summary>
        private static float Noise(float x, float y)
        {
            int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
            float fx = x - ix, fy = y - iy;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Mathf.Lerp(Hash(ix, iy), Hash(ix + 1, iy), fx);
            float b = Mathf.Lerp(Hash(ix, iy + 1), Hash(ix + 1, iy + 1), fx);
            return Mathf.Lerp(a, b, fy);
        }
    }
}
