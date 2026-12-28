using UnityEngine;

// Lưới ô của khu xây: chơi tự do đặt block vào bất kỳ mặt nào đang nhìn thấy (đất, nhà, thân cây, block đã đặt).
// Không khai báo trường Vector3Int để lưu trong scene: Luna không xuất kiểu này (lên web thành null / 0).
// Nhà và block đã đặt tra bằng lưới; đất và thân cây của map dùng Physics (mapMask).
public class FreeBuilder : MonoBehaviour
{
    const int SX = 48, SY = 24, SZ = 48, OX = 18, OZ = 24;   // ô (x,y,z) -> chỉ số (x+OX, y, z+OZ)

    public Vector3 origin;                  // tâm ô (0,0,0)
    public float cell = 0.75f;
    public int[] builtCells;                // các ô nhà đã xây sẵn: x, y, z, x, y, z...
    public Vector3 houseLow, houseHigh;     // khối tầng trệt: nhân vật không đi vào trong
    public GameObject[] templates;          // 1 block mẫu cho mỗi BlockType (đang tắt)
    public int[] softCells;                 // ô có sẵn nhưng đi xuyên được (hoa, bậc thềm)
    public int doorType = 1, plantType = 2, fenceType = -1;   // ô hotbar nào là cửa / cây / hàng rào (-1 = không có)
    public LayerMask mapMask;
    public float maxDistance = 32f;

    [System.NonSerialized] public Vector3 lookPivot;   // điểm camera đang nhìn (vai nhân vật), CatCamera cập nhật
    readonly byte[] grid = new byte[SX * SY * SZ];   // 0 trống, 1 đặc, 2 đi xuyên được (hoa)
    Transform root;
    readonly System.Collections.Generic.List<Transform> fences = new System.Collections.Generic.List<Transform>();

    public void Init()
    {
        root = new GameObject("PlacedBlocks").transform;
        for (int i = 0; i + 2 < builtCells.Length; i += 3) Set(new Vector3Int(builtCells[i], builtCells[i + 1], builtCells[i + 2]), 1);
        if (softCells != null) for (int i = 0; i + 2 < softCells.Length; i += 3) Set(new Vector3Int(softCells[i], softCells[i + 1], softCells[i + 2]), 2);
    }

    static int Index(int x, int y, int z)
    {
        x += OX; z += OZ;
        return x < 0 || y < 0 || z < 0 || x >= SX || y >= SY || z >= SZ ? -1 : (x * SY + y) * SZ + z;
    }

    byte Get(int x, int y, int z) { int i = Index(x, y, z); return i < 0 ? (byte)0 : grid[i]; }
    void Set(Vector3Int c, byte v) { int i = Index(c.x, c.y, c.z); if (i >= 0) grid[i] = v; }
    public bool Occupied(Vector3Int c) { return Get(c.x, c.y, c.z) != 0; }
    public void Fill(Vector3Int c, BlockType t)
    {
        Set(c, (byte)((int)t == plantType ? 2 : 1));
        if ((int)t == doorType) Set(new Vector3Int(c.x, c.y + 1, c.z), 1);
    }

    public Vector3Int CellAt(Vector3 p)
    {
        Vector3 g = (p - origin) / cell;
        return new Vector3Int(Mathf.FloorToInt(g.x + 0.5f), Mathf.FloorToInt(g.y + 0.5f), Mathf.FloorToInt(g.z + 0.5f));
    }
    public Vector3 Center(Vector3Int c) { return origin + new Vector3(c.x, c.y, c.z) * cell; }
    public bool Solid(Vector3 p) { var c = CellAt(p); return Get(c.x, c.y, c.z) == 1; }

    // Ô sẽ đặt khi chạm theo tia nhìn
    public bool Target(Ray ray, BlockType type, Vector3 heroFeet, out Vector3Int c)
    {
        float d;
        bool ok = CastGrid(ray, out c, out d);
        RaycastHit h;
        if (Physics.Raycast(ray, out h, ok ? d : maxDistance, mapMask)) { c = CellAt(h.point + h.normal * cell * 0.5f); ok = true; }
        if (!ok || c.y < 0 || Index(c.x, c.y + 1, c.z) < 0 || Occupied(c)) return false;
        // cây và cửa phải có chỗ đứng: rơi xuống tới mặt đỡ
        bool plant = (int)type == plantType, door = (int)type == doorType;
        if (plant || door) while (c.y > 0 && Get(c.x, c.y - 1, c.z) == 0) c.y--;
        if (door && Get(c.x, c.y + 1, c.z) != 0) return false;
        // không đặt sát ống kính hoặc chắn giữa camera và nhân vật (block sẽ che kín màn hình)
        Vector3 p = Center(c), cam = ray.origin, line = lookPivot - cam;
        for (int i = 0; i < (door ? 2 : 1); i++)      // cửa cao 2 ô: xét cả ô trên
        {
            Vector3 q = p + Vector3.up * (cell * i);
            if ((q - cam).sqrMagnitude < 2.2f * 2.2f) return false;
            float along = Mathf.Clamp01(Vector3.Dot(q - cam, line) / Mathf.Max(0.01f, line.sqrMagnitude));
            if ((cam + line * along - q).sqrMagnitude < 0.8f * 0.8f) return false;
        }
        // không đặt đè lên nhân vật
        float half = cell * 0.5f, top = door ? cell * 1.5f : half;
        return plant || Mathf.Abs(p.x - heroFeet.x) > half + 0.25f || Mathf.Abs(p.z - heroFeet.z) > half + 0.25f
            || p.y + top < heroFeet.y + 0.05f || p.y - half > heroFeet.y + 1.5f;
    }

    // Đi từng ô dọc theo tia; trả về ô trống ngay trước ô đặc đầu tiên
    bool CastGrid(Ray ray, out Vector3Int before, out float dist)
    {
        Vector3 o = (ray.origin - origin) / cell + Vector3.one * 0.5f, v = ray.direction;
        int x = Mathf.FloorToInt(o.x), y = Mathf.FloorToInt(o.y), z = Mathf.FloorToInt(o.z);
        int sx = v.x > 0f ? 1 : -1, sy = v.y > 0f ? 1 : -1, sz = v.z > 0f ? 1 : -1;
        float dx = Mathf.Abs(v.x) < 1e-5f ? 1e9f : 1f / Mathf.Abs(v.x), dy = Mathf.Abs(v.y) < 1e-5f ? 1e9f : 1f / Mathf.Abs(v.y), dz = Mathf.Abs(v.z) < 1e-5f ? 1e9f : 1f / Mathf.Abs(v.z);
        float tx = dx * (sx > 0 ? x + 1 - o.x : o.x - x), ty = dy * (sy > 0 ? y + 1 - o.y : o.y - y), tz = dz * (sz > 0 ? z + 1 - o.z : o.z - z);
        before = new Vector3Int(x, y, z); dist = 0f;
        float max = maxDistance / cell, t = 0f;
        while (t < max)
        {
            int px = x, py = y, pz = z;
            if (tx <= ty && tx <= tz) { x += sx; t = tx; tx += dx; }
            else if (ty <= tz) { y += sy; t = ty; ty += dy; }
            else { z += sz; t = tz; tz += dz; }
            if (Get(x, y, z) != 0) { before = new Vector3Int(px, py, pz); dist = t * cell; return true; }
        }
        return false;
    }

    public void Place(Vector3Int c, BlockType type)
    {
        Fill(c, type);
        var go = Instantiate(templates[(int)type], Center(c), Quaternion.identity, root);
        go.SetActive(true);
        go.AddComponent<PopIn>().duration = 0.2f;
        if ((int)type == fenceType) fences.Add(go.transform);
        ConnectFences();
    }

    // Hàng rào người chơi đặt: con 0 = cột, 1..4 = thanh nối sang +x, -x, +z, -z khi ô bên cạnh có block
    void ConnectFences()
    {
        for (int i = 0; i < fences.Count; i++)
        {
            var c = CellAt(fences[i].position);
            Link(fences[i], 1, Get(c.x + 1, c.y, c.z)); Link(fences[i], 2, Get(c.x - 1, c.y, c.z));
            Link(fences[i], 3, Get(c.x, c.y, c.z + 1)); Link(fences[i], 4, Get(c.x, c.y, c.z - 1));
        }
    }

    static void Link(Transform fence, int child, byte neighbour)
    {
        var g = fence.GetChild(child).gameObject;
        if (g.activeSelf != (neighbour == 1)) g.SetActive(neighbour == 1);
    }

    // ------------------------------------------------------------------ cho nhân vật

    const float Body = 0.24f;

    // Mặt đứng được cao nhất ngay dưới chân
    public float FloorY(Vector3 feet, float ground)
    {
        float best = ground;
        for (int i = 0; i < 4; i++)
        {
            var c = CellAt(new Vector3(feet.x + (i % 2 == 0 ? -Body : Body), feet.y + 0.1f, feet.z + (i < 2 ? -Body : Body)));
            for (int y = Mathf.Min(c.y, SY - 1); y >= 0; y--)
                if (Get(c.x, y, c.z) == 1) { float top = origin.y + (y + 0.5f) * cell; if (top <= feet.y + 0.1f) { best = Mathf.Max(best, top); break; } }
        }
        return best;
    }

    public bool Blocked(Vector3 feet)
    {
        for (int i = 0; i < 4; i++)
        {
            float x = feet.x + (i % 2 == 0 ? -Body : Body), z = feet.z + (i < 2 ? -Body : Body);
            var a = CellAt(new Vector3(x, feet.y + 0.12f, z)); var b = CellAt(new Vector3(x, feet.y + 1.4f, z));
            for (int y = a.y; y <= b.y; y++)
            {
                if (Get(a.x, y, a.z) == 1) return true;
                if (a.x >= houseLow.x && a.x <= houseHigh.x && y >= houseLow.y && y <= houseHigh.y && a.z >= houseLow.z && a.z <= houseHigh.z) return true;
            }
        }
        // thân cây, hoặc ra khỏi mép đất (nước)
        if (Physics.CheckBox(feet + Vector3.up * 0.9f, new Vector3(Body, 0.5f, Body), Quaternion.identity, mapMask)) return true;
        return !Physics.Raycast(new Vector3(feet.x, origin.y, feet.z), Vector3.down, cell, mapMask);
    }
}
