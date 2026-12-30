using System.Collections.Generic;
using UnityEngine;

namespace CherryGame
{
    /// <summary>
    /// Thế giới voxel nhẹ cho Luna: heightmap bake sẵn + khối cây tĩnh + khối người chơi đặt.
    /// Thay cho Physics/MeshCollider/CharacterController.
    /// </summary>
    public class VoxelWorld : MonoBehaviour
    {
        public static VoxelWorld Instance;

        public int originX;
        public int originZ;
        public int sizeX;
        public int sizeZ;
        [Tooltip("Độ cao mặt đất mỗi cột, đơn vị nửa block (giá trị * 0.5 = y)")]
        [HideInInspector] public int[] heights;
        [Tooltip("1 = không đi vào được (thân cây, nước, ngoài map)")]
        [HideInInspector] public byte[] blocked;
        [Tooltip("Ô voxel của cây (thân + lá), key = VoxelWorld.Key(x,y,z)")]
        [HideInInspector] public int[] staticSolids;

        public const float OutsideHeight = 9999f;

        HashSet<int> solidSet;
        Dictionary<int, float> placed; // key -> độ cao mặt trên tuyệt đối của khối đã đặt

        public int PlacedCount { get { return placed == null ? 0 : placed.Count; } }

        void Awake() { Instance = this; EnsureInit(); }
        void OnDestroy() { if (Instance == this) Instance = null; }

        void EnsureInit()
        {
            if (solidSet != null) return;
            solidSet = new HashSet<int>();
            if (staticSolids != null) for (int i = 0; i < staticSolids.Length; i++) solidSet.Add(staticSolids[i]);
            placed = new Dictionary<int, float>();
        }

        public static int Key(int x, int y, int z)
        {
            if (y < 0) y = 0; else if (y > 255) y = 255;
            return ((x + 512) * 1024 + (z + 512)) * 256 + y;
        }

        int Index(int x, int z)
        {
            int ix = x - originX, iz = z - originZ;
            if (ix < 0 || iz < 0 || ix >= sizeX || iz >= sizeZ) return -1;
            return ix + iz * sizeX;
        }

        public bool InBounds(int x, int z) { return Index(x, z) >= 0; }

        /// <summary>Độ cao bề mặt tại (x,z) – dùng cho camera (nước tính theo mặt nước).</summary>
        public float SurfaceAt(float x, float z)
        {
            int i = Index(Mathf.FloorToInt(x), Mathf.FloorToInt(z));
            return i < 0 ? -OutsideHeight : heights[i] * 0.5f;
        }

        /// <summary>Độ cao mặt đất gốc có thể đứng tại (x,z); OutsideHeight nếu bị chặn.</summary>
        public float WalkableAt(float x, float z)
        {
            int i = Index(Mathf.FloorToInt(x), Mathf.FloorToInt(z));
            if (i < 0 || blocked[i] != 0) return OutsideHeight;
            return heights[i] * 0.5f;
        }

        public float MaxWalkable(Vector3 p, float r)
        {
            float a = WalkableAt(p.x - r, p.z - r), b = WalkableAt(p.x + r, p.z - r);
            float c = WalkableAt(p.x - r, p.z + r), d = WalkableAt(p.x + r, p.z + r);
            return Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d));
        }

        /// <summary>Mặt đỡ cao nhất trong cột (kể cả khối đã đặt) mà chân có thể bước lên; OutsideHeight nếu có tường chắn.</summary>
        public float ColumnSupport(float x, float z, float feetY, float step, float body)
        {
            EnsureInit();
            int cx = Mathf.FloorToInt(x), cz = Mathf.FloorToInt(z);
            int i = Index(cx, cz);
            if (i < 0 || blocked[i] != 0) return OutsideHeight;
            float top = heights[i] * 0.5f;
            if (placed.Count == 0) return top;
            int y0 = Mathf.Max(0, Mathf.FloorToInt(top));
            int y1 = Mathf.FloorToInt(feetY + body);
            for (int y = y0; y <= y1; y++)
            {
                float h;
                if (!placed.TryGetValue(Key(cx, y, cz), out h)) continue;
                float t = h;
                if (t <= feetY + step) { if (t > top) top = t; }
                else if (y < feetY + body) return OutsideHeight;
            }
            return top;
        }

        public float MaxSupport(Vector3 p, float r, float step, float body)
        {
            float a = ColumnSupport(p.x - r, p.z - r, p.y, step, body);
            float b = ColumnSupport(p.x + r, p.z - r, p.y, step, body);
            float c = ColumnSupport(p.x - r, p.z + r, p.y, step, body);
            float d = ColumnSupport(p.x + r, p.z + r, p.y, step, body);
            return Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d));
        }

        /// <summary>Ô (x,y,z) có đặc không (đất, nước, cây, khối đã đặt).</summary>
        public bool IsSolid(int x, int y, int z)
        {
            EnsureInit();
            int i = Index(x, z);
            if (i < 0) return false;
            if (y < 0) return true;
            if (y + 0.001f < heights[i] * 0.5f) return true;
            int k = Key(x, y, z);
            return placed.ContainsKey(k) || solidSet.Contains(k);
        }

        /// <summary>Ghi nhận khối đã đặt ở ô (x,y,z) với mặt trên tại độ cao topY.</summary>
        public void AddPlaced(int x, int y, int z, float topY)
        {
            EnsureInit();
            placed[Key(x, y, z)] = topY;
        }

        public bool TryGetPlacedTop(int x, int y, int z, out float topY)
        {
            EnsureInit();
            return placed.TryGetValue(Key(x, y, z), out topY);
        }

        /// <summary>Raycast voxel (DDA). Trả về ô trúng và pháp tuyến mặt trúng.</summary>
        public bool Raycast(Vector3 origin, Vector3 dir, float maxDist,
            out int hx, out int hy, out int hz, out int nx, out int ny, out int nz)
        {
            hx = hy = hz = nx = ny = nz = 0;
            if (dir.sqrMagnitude < 1e-8f) return false;
            dir.Normalize();
            int x = Mathf.FloorToInt(origin.x), y = Mathf.FloorToInt(origin.y), z = Mathf.FloorToInt(origin.z);
            int sx = dir.x > 0 ? 1 : -1, sy = dir.y > 0 ? 1 : -1, sz = dir.z > 0 ? 1 : -1;
            float big = 1e30f;
            float dx = dir.x != 0f ? Mathf.Abs(1f / dir.x) : big;
            float dy = dir.y != 0f ? Mathf.Abs(1f / dir.y) : big;
            float dz = dir.z != 0f ? Mathf.Abs(1f / dir.z) : big;
            float tx = dir.x != 0f ? (dir.x > 0 ? (x + 1 - origin.x) : (origin.x - x)) * dx : big;
            float ty = dir.y != 0f ? (dir.y > 0 ? (y + 1 - origin.y) : (origin.y - y)) * dy : big;
            float tz = dir.z != 0f ? (dir.z > 0 ? (z + 1 - origin.z) : (origin.z - z)) * dz : big;
            float t = 0f;
            int fx = 0, fy = 0, fz = 0;
            for (int i = 0; i < 512 && t <= maxDist; i++)
            {
                if (IsSolid(x, y, z))
                {
                    hx = x; hy = y; hz = z; nx = fx; ny = fy; nz = fz;
                    return true;
                }
                if (tx < ty && tx < tz) { x += sx; t = tx; tx += dx; fx = -sx; fy = 0; fz = 0; }
                else if (ty < tz) { y += sy; t = ty; ty += dy; fx = 0; fy = -sy; fz = 0; }
                else { z += sz; t = tz; tz += dz; fx = 0; fy = 0; fz = -sz; }
            }
            return false;
        }
    }
}
