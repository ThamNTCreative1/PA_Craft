using System.Collections.Generic;
using UnityEngine;

// Làng Minecraft phá từng block: lưới block (vùng làng) dựng mesh lúc chạy, mỗi cú đập xoá block trong vùng
// trước mặt quái rồi dựng lại các chunk bị ảnh hưởng; block văng ra thành khối lập phương mang đúng texture.
// Địa hình/cảnh xa là mesh tĩnh (con của object này). Atlas 8x8: uv = toạ độ trong ô, uv2 = (ô, độ sáng).
public class VoxelVillage : MonoBehaviour
{
    public Material material;
    public float sea = 2.875f;
    public float wade = 1.775f;

    // lưới block: index = (z * sy + y) * sx + x ; 0 trống, 1..254 kiểu block + 1, 255 ô trang trí
    public int sx, sy, sz;
    public int gx0, gy0, gz0;          // góc lưới (local)
    public byte[] cells;
    public byte[] tiles;               // kiểu * 6 + hướng (+x,-x,+y,-y,+z,-z)
    public byte[] flags;               // 1 = trong suốt (kính...)
    public float[] natTop;             // mặt đất tự nhiên mỗi cột (sx * sz)
    public float[] standTop;           // chỗ chân đứng (nước: đáy lội)
    public float[] groundStatic;       // nền còn lại khi phá hết block trong cột
    public byte[] water;

    // trang trí (bậc thang, cửa, đuốc, hàng rào...): 3 đỉnh / tam giác, theo ô
    public int[] decoCell;
    public Vector3[] decoV;
    public Vector2[] decoUV;
    public Vector2[] decoTS;

    // tương thích MonsterGame
    public Vector2 mapHalfExtents = new Vector2(44f, 33f);
    public float groundHeight = 2.875f;
    public float blockHeight = 1.5f;
    public float breakHeight = 16f;     // phá mọi block cao tới mức này trên mặt đất
    public float edgeNoise = 0.9f;      // mép vết đập lởm chởm

    public int chunkSize = 8;
    public int poolSize = 260;
    public int debrisPerHit = 70;
    public float gravity = 38f;

    public static string LastError;

    byte[] alive;
    int[] decoFirst;
    int[] decoCount;
    int cx, cz;
    Mesh[] chunkMesh;
    bool[] dirty;
    int total, destroyed;

    // debris
    Transform[] dT;
    MeshFilter[] dF;
    Vector3[] dVel, dSpin;
    float[] dLife, dScale;
    bool[] dOn;
    int nextDebris;
    Mesh[] typeCube;
    Dictionary<int, Mesh> tileCube = new Dictionary<int, Mesh>();

    // bảng mặt: hướng d -> 4 góc (đơn vị block, gốc ở góc min), pháp tuyến cùng chiều cross(v1-v0, v2-v0)
    static readonly int[] DX = { 1, -1, 0, 0, 0, 0 };
    static readonly int[] DY = { 0, 0, 1, -1, 0, 0 };
    static readonly int[] DZ = { 0, 0, 0, 0, 1, -1 };
    static readonly float[] SHADE = { 0.82f, 0.82f, 1f, 0.55f, 0.7f, 0.7f };
    static readonly Vector3[][] FACE = {
        new[] { new Vector3(1, 0, 0), new Vector3(1, 1, 0), new Vector3(1, 1, 1), new Vector3(1, 0, 1) },
        new[] { new Vector3(0, 0, 1), new Vector3(0, 1, 1), new Vector3(0, 1, 0), new Vector3(0, 0, 0) },
        new[] { new Vector3(0, 1, 0), new Vector3(0, 1, 1), new Vector3(1, 1, 1), new Vector3(1, 1, 0) },
        new[] { new Vector3(0, 0, 1), new Vector3(0, 0, 0), new Vector3(1, 0, 0), new Vector3(1, 0, 1) },
        new[] { new Vector3(1, 0, 1), new Vector3(1, 1, 1), new Vector3(0, 1, 1), new Vector3(0, 0, 1) },
        new[] { new Vector3(0, 0, 0), new Vector3(0, 1, 0), new Vector3(1, 1, 0), new Vector3(1, 0, 0) },
    };
    static readonly int[] SEE_THROUGH = { 2, 3, 6, 10, 12, 34, 37, 39, 45, 47, 53, 0, 7, 8, 14, 16, 17, 19, 20, 21, 22, 25, 28, 29, 31, 42, 48, 49, 56 };
    static readonly Vector2[] FUV = { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) };

    public int Count { get { return total; } }
    public float BrokenFraction { get { return total == 0 ? 1f : (float)destroyed / total; } }

    void Awake()
    {
        try { Init(); }
        catch (System.Exception e) { LastError = "Voxel.Awake: " + e.Message; Debug.LogError(LastError); }
    }

    bool inited, dataReady;
    void Init()
    {
        if (inited) return;
        InitData();
        if (!Application.isPlaying) return; // trong editor chỉ cần dữ liệu để truy vấn
        inited = true;
        BuildRender();
    }

    void InitData()
    {
        if (dataReady) return;
        dataReady = true;
        total = 0; destroyed = 0;
        int n = cells.Length;
        alive = new byte[n];
        for (int i = 0; i < n; i++)
        {
            alive[i] = cells[i];
            if (cells[i] != 0) total++;
        }
        decoFirst = new int[n];
        decoCount = new int[n];
        for (int i = 0; i < n; i++) decoFirst[i] = -1;
        for (int t = 0; t < decoCell.Length; t++)
        {
            int c = decoCell[t];
            if (decoFirst[c] < 0) decoFirst[c] = t;
            decoCount[c]++;
        }
    }

    void BuildRender()
    {
        cx = (sx + chunkSize - 1) / chunkSize;
        cz = (sz + chunkSize - 1) / chunkSize;
        chunkMesh = new Mesh[cx * cz];
        dirty = new bool[cx * cz];
        for (int k = 0; k < cx * cz; k++)
        {
            GameObject g = new GameObject("VoxelChunk_" + k);
            g.transform.SetParent(transform, false);
            Mesh m = new Mesh();
            m.name = g.name;
            m.MarkDynamic();
            chunkMesh[k] = m;
            g.AddComponent<MeshFilter>().sharedMesh = m;
            g.AddComponent<MeshRenderer>().sharedMaterial = material;
            dirty[k] = true;
        }
        RebuildDirty();
        BuildDebris();
    }

    int Idx(int x, int y, int z) { return (z * sy + y) * sx + x; }

    bool StaticSolid(int x, int y, int z)
    {
        if (y < 0) return true;
        if (x < 0 || z < 0 || x >= sx || z >= sz || y >= sy) return false;
        if (cells[Idx(x, y, z)] != 0) return false; // ô từng có block (đã phá hoặc còn)
        int c = z * sx + x;
        if (water[c] != 0) return false;
        return y + gy0 + 1 <= natTop[c] + 0.01f;
    }

    // ---------------------------------------------------------------- dựng mesh chunk
    List<Vector3> vb = new List<Vector3>();
    List<Vector2> ub = new List<Vector2>();
    List<Vector2> tb = new List<Vector2>();
    List<int> ib = new List<int>();

    void BuildChunk(int k)
    {
        vb.Clear(); ub.Clear(); tb.Clear(); ib.Clear();
        int ccx = k % cx, ccz = k / cx;
        int x0 = ccx * chunkSize, z0 = ccz * chunkSize;
        int x1 = Mathf.Min(x0 + chunkSize, sx), z1 = Mathf.Min(z0 + chunkSize, sz);
        for (int z = z0; z < z1; z++)
            for (int y = 0; y < sy; y++)
                for (int x = x0; x < x1; x++)
                {
                    int ci = Idx(x, y, z);
                    byte v = alive[ci];
                    if (v == 0) continue;
                    if (v == 255)
                    {
                        int f = decoFirst[ci];
                        if (f < 0) continue;
                        int cnt = decoCount[ci];
                        for (int t = f; t < f + cnt; t++)
                        {
                            int b = vb.Count;
                            for (int q = 0; q < 3; q++)
                            {
                                vb.Add(decoV[t * 3 + q]); ub.Add(decoUV[t * 3 + q]); tb.Add(decoTS[t * 3 + q]);
                            }
                            ib.Add(b); ib.Add(b + 1); ib.Add(b + 2);
                        }
                        continue;
                    }
                    int type = v - 1;
                    bool transp = flags[type] != 0;
                    Vector3 o = new Vector3(gx0 + x, gy0 + y, gz0 + z);
                    for (int d = 0; d < 6; d++)
                    {
                        int nx = x + DX[d], ny = y + DY[d], nz = z + DZ[d];
                        if (nx >= 0 && ny >= 0 && nz >= 0 && nx < sx && ny < sy && nz < sz)
                        {
                            byte nv = alive[Idx(nx, ny, nz)];
                            if (nv != 0 && nv != 255)
                            {
                                int nt = nv - 1;
                                if (flags[nt] == 0) continue;           // hàng xóm đặc
                                if (transp && nt == type) continue;     // kính cạnh kính
                            }
                        }
                        if (StaticSolid(nx, ny, nz)) continue;
                        int b = vb.Count;
                        float tile = tiles[type * 6 + d];
                        Vector2 ts = new Vector2(tile, SHADE[d]);
                        for (int q = 0; q < 4; q++)
                        {
                            vb.Add(o + FACE[d][q]); ub.Add(FUV[q]); tb.Add(ts);
                        }
                        ib.Add(b); ib.Add(b + 1); ib.Add(b + 2); ib.Add(b); ib.Add(b + 2); ib.Add(b + 3);
                    }
                }
        Mesh m = chunkMesh[k];
        m.Clear();
        m.vertices = vb.ToArray();
        m.uv = ub.ToArray();
        m.uv2 = tb.ToArray();
        m.triangles = ib.ToArray();
        m.RecalculateBounds();
    }

    void RebuildDirty()
    {
        for (int k = 0; k < dirty.Length; k++)
        {
            if (!dirty[k]) continue;
            dirty[k] = false;
            BuildChunk(k);
        }
    }

    void MarkDirty(int x, int z)
    {
        int a = x / chunkSize, b = z / chunkSize;
        dirty[b * cx + a] = true;
        // block ở mép chunk làm lộ mặt của chunk bên cạnh
        if (x % chunkSize == 0 && a > 0) dirty[b * cx + a - 1] = true;
        if (x % chunkSize == chunkSize - 1 && a < cx - 1) dirty[b * cx + a + 1] = true;
        if (z % chunkSize == 0 && b > 0) dirty[(b - 1) * cx + a] = true;
        if (z % chunkSize == chunkSize - 1 && b < cz - 1) dirty[(b + 1) * cx + a] = true;
    }

    // ---------------------------------------------------------------- truy vấn
    bool LocalCol(Vector3 world, out int x, out int z, out Vector3 l)
    {
        float s = transform.lossyScale.x;
        l = (world - transform.position) / s;
        x = Mathf.FloorToInt(l.x) - gx0;
        z = Mathf.FloorToInt(l.z) - gz0;
        return x >= 0 && z >= 0 && x < sx && z < sz;
    }

    // đỉnh chồng block liền mạch từ mặt đất (chỗ chân đứng)
    float StackTop(int x, int z)
    {
        int c = z * sx + x;
        float h = groundStatic[c];
        if (water[c] != 0 && h < standTop[c]) h = standTop[c];
        for (int y = 0; y < sy; y++)
        {
            float yb = y + gy0;
            if (yb + 0.01f < h - 1f) continue;
            if (yb > h + 0.01f) break;
            byte v = alive[Idx(x, y, z)];
            bool solid = (v != 0) || StaticSolid(x, y, z);
            if (solid) h = Mathf.Max(h, yb + 1f);
        }
        return h;
    }

    int TopAlive(int x, int z)
    {
        for (int y = sy - 1; y >= 0; y--) if (alive[Idx(x, y, z)] != 0) return y;
        return -1;
    }

    public float StandHeightAt(Vector3 world)
    {
        if (!inited) Init();
        int x, z; Vector3 l;
        float s = transform.lossyScale.x;
        if (!LocalCol(world, out x, out z, out l)) return transform.position.y + sea * s;
        return transform.position.y + StackTop(x, z) * s;
    }

    // mặt trên cùng (kể cả mái): dùng cho dò click + mảnh vụn rơi
    public float HeightAt(Vector3 world)
    {
        if (!inited) Init();
        int x, z; Vector3 l;
        float s = transform.lossyScale.x;
        if (!LocalCol(world, out x, out z, out l)) return transform.position.y + sea * s;
        float h = StackTop(x, z);
        int t = TopAlive(x, z);
        if (t >= 0 && t + gy0 + 1 > h) h = t + gy0 + 1;
        return transform.position.y + h * s;
    }

    // còn công trình chắn đường tại vị trí (cao hơn mặt đất rõ rệt) -> chỉ số cột, -1 nếu trống
    public int RegionAt(Vector3 world)
    {
        if (!inited) Init();
        int x, z; Vector3 l;
        if (!LocalCol(world, out x, out z, out l)) return -1;
        int c = z * sx + x;
        int t = TopAlive(x, z);
        if (t < 0) return -1;
        return t + gy0 + 1 > standTop[c] + blockHeight ? c : -1;
    }

    // vị trí (world) cột công trình gần nhất
    public Vector3 NearestStructure(Vector3 world) { return NearestStructure(world, blockHeight); }

    // cột công trình gần nhất cao hơn mặt đất ít nhất minHeight
    public Vector3 NearestStructure(Vector3 world, float minHeight)
    {
        if (!inited) Init();
        int bx, bz; Vector3 l;
        LocalCol(world, out bx, out bz, out l);
        float best = float.MaxValue; Vector3 res = transform.position;
        float s = transform.lossyScale.x;
        for (int z = 0; z < sz; z++)
            for (int x = 0; x < sx; x++)
            {
                int c = z * sx + x;
                int t = TopAlive(x, z);
                if (t < 0 || t + gy0 + 1 <= standTop[c] + minHeight) continue;
                float d = (x - bx) * (x - bx) + (z - bz) * (z - bz);
                if (d < best) { best = d; res = transform.position + new Vector3(gx0 + x + 0.5f, standTop[c], gz0 + z + 0.5f) * s; }
            }
        return res;
    }

    // ---------------------------------------------------------------- phá
    static float Hash(int x, int y, int z)
    {
        int h = x * 374761393 + y * 668265263 + z * 2147483647;
        h = (h ^ (h >> 13)) * 1274126177;
        return ((h ^ (h >> 16)) & 1023) / 1023f;
    }

    public int BreakArea(Vector3 center, float radius, Vector3 from, Vector3 forward)
    {
        if (!inited) Init();
        float s = transform.lossyScale.x;
        Vector3 lc = (center - transform.position) / s;
        Vector3 lf = (from - transform.position) / s;
        float r = radius / s;
        forward.y = 0f;
        int xa = Mathf.FloorToInt(lc.x - r - 1) - gx0, xb = Mathf.FloorToInt(lc.x + r + 1) - gx0;
        int za = Mathf.FloorToInt(lc.z - r - 1) - gz0, zb = Mathf.FloorToInt(lc.z + r + 1) - gz0;
        if (xa < 0) xa = 0; if (za < 0) za = 0; if (xb >= sx) xb = sx - 1; if (zb >= sz) zb = sz - 1;
        int count = 0;
        hitBuf.Clear();
        for (int z = za; z <= zb; z++)
            for (int x = xa; x <= xb; x++)
            {
                float px = gx0 + x + 0.5f, pz = gz0 + z + 0.5f;
                float dx = px - lc.x, dz = pz - lc.z;
                float ddx = px - lf.x, ddz = pz - lf.z;
                if (ddx * forward.x + ddz * forward.z < -1.5f) continue; // không phá sau lưng
                float maxH = standTop[z * sx + x] + breakHeight;
                for (int y = 0; y < sy; y++)
                {
                    int ci = Idx(x, y, z);
                    if (alive[ci] == 0) continue;
                    if (y + gy0 > maxH) continue;
                    if (y + gy0 + 1 <= natTop[z * sx + x] - 0.01f) continue; // giữ móng dưới mặt đất
                    float rr = r + (Hash(x, y, z) - 0.5f) * 2f * edgeNoise;
                    if (dx * dx + dz * dz > rr * rr) continue;
                    hitBuf.Add(ci);
                }
            }
        for (int i = 0; i < hitBuf.Count; i++) count += Remove(hitBuf[i]);
        SpawnDebris(hitBuf, lf, debrisPerHit);
        RebuildDirty();
        return count;
    }

    List<int> hitBuf = new List<int>();

    public void BreakAll(Vector3 from)
    {
        if (!inited) Init();
        float s = transform.lossyScale.x;
        Vector3 lf = (from - transform.position) / s;
        hitBuf.Clear();
        List<int> near = new List<int>();
        for (int i = 0; i < alive.Length; i++)
        {
            if (alive[i] == 0) continue;
            int x = i % sx, z = i / (sx * sy), y = (i / sx) % sy;
            if (y + gy0 + 1 <= natTop[z * sx + x] - 0.01f) continue; // giữ móng dưới mặt đất
            hitBuf.Add(i);
            float dx = gx0 + x - lf.x, dz = gz0 + z - lf.z;
            if (dx * dx + dz * dz < 30f * 30f) near.Add(i);
        }
        for (int i = 0; i < hitBuf.Count; i++) Remove(hitBuf[i]);
        SpawnDebris(near, lf, poolSize);
        RebuildDirty();
    }

    int Remove(int ci)
    {
        if (alive[ci] == 0) return 0;
        alive[ci] = 0;
        destroyed++;
        int x = ci % sx, z = ci / (sx * sy);
        MarkDirty(x, z);
        return 1;
    }

    // ---------------------------------------------------------------- mảnh vụn: block lập phương bay ra
    Mesh CubeMesh(int t0, int t1, int t2, int t3, int t4, int t5)
    {
        int[] tl = { t0, t1, t2, t3, t4, t5 };
        Vector3[] v = new Vector3[24]; Vector2[] u = new Vector2[24]; Vector2[] ts = new Vector2[24]; int[] tri = new int[36];
        for (int d = 0; d < 6; d++)
        {
            for (int q = 0; q < 4; q++)
            {
                v[d * 4 + q] = FACE[d][q] - new Vector3(0.5f, 0.5f, 0.5f);
                u[d * 4 + q] = FUV[q];
                ts[d * 4 + q] = new Vector2(tl[d], SHADE[d]);
            }
            int b = d * 4;
            tri[d * 6] = b; tri[d * 6 + 1] = b + 1; tri[d * 6 + 2] = b + 2; tri[d * 6 + 3] = b; tri[d * 6 + 4] = b + 2; tri[d * 6 + 5] = b + 3;
        }
        Mesh m = new Mesh();
        m.vertices = v; m.uv = u; m.uv2 = ts; m.triangles = tri; m.RecalculateBounds();
        return m;
    }

    void BuildDebris()
    {
        int types = flags.Length;
        typeCube = new Mesh[types];
        for (int t = 0; t < types; t++)
            typeCube[t] = CubeMesh(tiles[t * 6], tiles[t * 6 + 1], tiles[t * 6 + 2], tiles[t * 6 + 3], tiles[t * 6 + 4], tiles[t * 6 + 5]);
        dT = new Transform[poolSize]; dF = new MeshFilter[poolSize];
        dVel = new Vector3[poolSize]; dSpin = new Vector3[poolSize];
        dLife = new float[poolSize]; dScale = new float[poolSize]; dOn = new bool[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            GameObject g = new GameObject("Debris");
            g.transform.SetParent(transform, false);
            dF[i] = g.AddComponent<MeshFilter>();
            g.AddComponent<MeshRenderer>().sharedMaterial = material;
            dT[i] = g.transform;
            g.SetActive(false);
        }
    }

    Mesh DebrisMeshFor(int ci)
    {
        byte v = cells[ci];
        if (v != 255) return typeCube[v - 1];
        int f = decoFirst[ci];
        int tile = f >= 0 ? (int)decoTS[f * 3].x : 13;
        if (System.Array.IndexOf(SEE_THROUGH, tile) >= 0) tile = 13; // đuốc/cửa/kính/thang -> mảnh gỗ
        Mesh m;
        if (!tileCube.TryGetValue(tile, out m)) { m = CubeMesh(tile, tile, tile, tile, tile, tile); tileCube[tile] = m; }
        return m;
    }

    void SpawnDebris(List<int> list, Vector3 lfrom, int maxCount)
    {
        if (dT == null || list.Count == 0) return;
        float s = transform.lossyScale.x;
        int n = list.Count < maxCount ? list.Count : maxCount;
        for (int k = 0; k < n; k++)
        {
            int ci = list.Count <= maxCount ? list[k] : list[Random.Range(0, list.Count)];
            int x = ci % sx, y = (ci / sx) % sy, z = ci / (sx * sy);
            Vector3 lp = new Vector3(gx0 + x + 0.5f, gy0 + y + 0.5f, gz0 + z + 0.5f);
            int i = nextDebris;
            nextDebris = (nextDebris + 1) % poolSize;
            Vector3 dir = lp - lfrom; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            dir.Normalize();
            dir = Quaternion.Euler(0f, Random.Range(-55f, 55f), 0f) * dir;
            dVel[i] = (dir * Random.Range(5f, 16f) + Vector3.up * Random.Range(6f, 17f)) * s;
            dSpin[i] = new Vector3(Random.Range(-420f, 420f), Random.Range(-420f, 420f), Random.Range(-420f, 420f));
            dLife[i] = Random.Range(-0.4f, 0f);
            dScale[i] = (Random.value < 0.75f ? Random.Range(0.8f, 1f) : Random.Range(0.35f, 0.55f)) * s; // block nguyên + mảnh nhỏ
            dT[i].position = transform.position + lp * s;
            dT[i].rotation = Quaternion.Euler(Random.Range(0f, 30f), Random.Range(0f, 360f), Random.Range(0f, 30f));
            dT[i].localScale = Vector3.one * dScale[i] / s;
            dF[i].sharedMesh = DebrisMeshFor(ci);
            dOn[i] = true;
            dT[i].gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (dOn == null) return;
        try
        {
            float dt = Time.deltaTime;
            float s = transform.lossyScale.x;
            float inv = 1f / s;
            for (int i = 0; i < poolSize; i++)
            {
                if (!dOn[i]) continue;
                dLife[i] += dt;
                Vector3 v = dVel[i];
                v.y -= gravity * s * dt;
                Vector3 p = dT[i].position + v * dt;
                float half = dScale[i] * 0.5f;
                float floorY = HeightAt(p);
                if (p.y < floorY + half)
                {
                    p.y = floorY + half;
                    if (v.y < 0f) v.y = -v.y * 0.25f;
                    v.x *= 0.55f; v.z *= 0.55f;
                    dSpin[i] *= 0.4f;
                }
                dVel[i] = v;
                dT[i].position = p;
                dT[i].Rotate(dSpin[i] * dt, Space.World);
                if (dLife[i] > 2.4f)
                {
                    float k = 1f - (dLife[i] - 2.4f) / 0.5f;
                    if (k <= 0f)
                    {
                        dOn[i] = false;
                        dT[i].gameObject.SetActive(false);
                        continue;
                    }
                    dT[i].localScale = Vector3.one * dScale[i] * k * inv;
                }
            }
        }
        catch (System.Exception e)
        {
            if (LastError == null) Debug.LogError("Voxel.Update: " + e.Message);
            LastError = "Voxel.Update: " + e.Message;
        }
    }
}
