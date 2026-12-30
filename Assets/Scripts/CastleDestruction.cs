using UnityEngine;

// Phá map theo khối lưới nhỏ: mỗi cú đập phá các khối trong vùng tròn phía trước quái,
// khối sụp xuống + mảnh vụn văng ra (pool, không cấp phát khi chơi).
public class CastleDestruction : MonoBehaviour
{
    public CastleRegion[] regions;   // các khối phá được
    public Material debrisMaterial;
    public float groundHeight = 1f; // mặt sân (local) để mảnh vụn rơi xuống
    public Vector2 mapHalfExtents = new Vector2(19.5f, 17f); // ngoài vùng này mảnh rơi xuống thấp
    public float outsideGroundY = 0.95f;
    public float blockHeight = 1.5f; // cao hơn mặt sân mức này mới tính là nhà chắn đường

    // heightmap bake sẵn (local): [0..n) mặt nền, [n..2n) mặt công trình; cellOwner = khối sở hữu ô
    public float[] heights;
    public int[] cellOwner;
    public int gridW, gridH;
    public Vector2 gridMin;
    bool[] broken;
    int brokenCount;

    public int poolSize = 260;
    public int debrisPerHit = 120;
    public float gravity = 45f;
    public float collapseTime = 0.45f;

    Transform[] dT;
    MeshFilter[] dF;
    Vector3[] dVel;
    Vector3[] dSpin;
    float[] dLife;
    float[] dScale;
    bool[] dOn;
    int nextDebris;

    float[] collapseT;
    Vector3[] baseScale;
    int[] hitList;

    public bool IsBroken(int index) { return broken != null && broken[index]; }
    public int Count { get { return regions.Length; } }
    public float BrokenFraction { get { return regions.Length == 0 ? 1f : (float)brokenCount / regions.Length; } }

    int CellIndex(Vector3 world)
    {
        float s = transform.lossyScale.x;
        Vector3 l = (world - transform.position) / s;
        int gx = Mathf.FloorToInt(l.x - gridMin.x);
        int gz = Mathf.FloorToInt(l.z - gridMin.y);
        if (gx < 0 || gz < 0 || gx >= gridW || gz >= gridH) return -1;
        return gz * gridW + gx;
    }

    // Khối nhà còn nguyên chắn tại vị trí (cao hơn mặt sân rõ rệt). -1 nếu trống.
    public int RegionAt(Vector3 world)
    {
        if (heights == null || heights.Length == 0) return -1;
        int cell = CellIndex(world);
        if (cell < 0) return -1;
        int owner = cellOwner[cell];
        if (owner < 0 || IsBroken(owner)) return -1;
        float h = heights[gridW * gridH + cell];
        return h > groundHeight + blockHeight ? owner : -1;
    }

    // Độ cao mặt trên cùng (world) tại vị trí, bỏ qua khối đã vỡ
    public float HeightAt(Vector3 world)
    {
        float s = transform.lossyScale.x;
        if (heights == null || heights.Length == 0) return transform.position.y + groundHeight * s;
        int cell = CellIndex(world);
        if (cell < 0) return outsideGroundY;
        float h = heights[cell];
        int owner = cellOwner[cell];
        if (owner >= 0)
        {
            // còn nguyên: mặt công trình; đã vỡ: mặt đổ nát (lún nhẹ)
            float b = IsBroken(owner) ? regions[owner].floorHeight : heights[gridW * gridH + cell];
            if (b > h) h = b;
        }
        if (h < groundHeight) h = groundHeight;
        return transform.position.y + h * s;
    }

    public static string LastError; // lỗi runtime gần nhất (MonsterGame hiện lên màn hình để chẩn đoán build)

    void Awake()
    {
        try
        {
            CreatePool();
        }
        catch (System.Exception e)
        {
            LastError = "Castle.Awake: " + e.Message;
            Debug.LogError(LastError);
            dT = null;
            dOn = null;
        }
        InitState();
    }

    void CreatePool()
    {
        dT = new Transform[poolSize];
        dF = new MeshFilter[poolSize];
        dVel = new Vector3[poolSize];
        dSpin = new Vector3[poolSize];
        dLife = new float[poolSize];
        dScale = new float[poolSize];
        dOn = new bool[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            GameObject g = new GameObject("Debris");
            g.transform.SetParent(transform, false);
            dF[i] = g.AddComponent<MeshFilter>();
            MeshRenderer r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = debrisMaterial;
            dT[i] = g.transform;
            g.SetActive(false);
        }
    }

    // Khởi tạo trạng thái phá (gọi lại được nếu Awake trên Luna bị gián đoạn)
    void InitState()
    {
        if (broken != null) return;
        broken = new bool[regions.Length];
        collapseT = new float[regions.Length];
        baseScale = new Vector3[regions.Length];
        hitList = new int[regions.Length];
        for (int i = 0; i < regions.Length; i++)
        {
            collapseT[i] = -1f;
            baseScale[i] = regions[i].transform.localScale;
        }
    }

    // Phá các khối còn nguyên trong bán kính quanh center, chỉ phía trước (forward) của người đập.
    // Trả về số khối bị phá.
    public int BreakArea(Vector3 center, float radius, Vector3 from, Vector3 forward)
    {
        InitState();
        float s = transform.lossyScale.x;
        float r2 = radius * radius;
        forward.y = 0f;
        int count = 0;
        for (int i = 0; i < regions.Length; i++)
        {
            if (broken[i]) continue;
            Vector3 p = regions[i].transform.position;
            Vector3 d = p - center;
            d.y = 0f;
            if (d.sqrMagnitude > r2) continue;
            Vector3 fromTo = p - from;
            fromTo.y = 0f;
            if (Vector3.Dot(fromTo, forward) < -1.5f * s) continue; // không phá phía sau lưng
            hitList[count] = i;
            count++;
        }
        if (count == 0) return 0;
        int per = debrisPerHit / count;
        if (per < 4) per = 4;
        for (int k = 0; k < count; k++) BreakRegion(hitList[k], from, per);
        return count;
    }

    // Phá nốt mọi khối còn lại (kết thúc)
    public void BreakAll(Vector3 from)
    {
        InitState();
        int left = 0;
        for (int i = 0; i < regions.Length; i++) if (!broken[i]) left++;
        if (left == 0) return;
        int per = debrisPerHit / left;
        if (per < 3) per = 3;
        for (int i = 0; i < regions.Length; i++) if (!broken[i]) BreakRegion(i, from, per);
    }

    public void BreakRegion(int index, Vector3 hitFrom, int debrisCount)
    {
        if (index < 0 || index >= regions.Length || broken[index]) return;
        CastleRegion reg = regions[index];
        collapseT[index] = 0f;
        broken[index] = true;
        brokenCount++;
        if (reg.rubble != null) reg.rubble.SetActive(true);

        float s = transform.lossyScale.x;
        Vector3 c = reg.transform.position;
        Vector3 half = reg.size * 0.5f * s;
        float h = reg.height * s;
        int meshCount = reg.debrisMeshes.Length;

        if (dT == null) return; // pool chưa tạo được -> vẫn sụp khối, chỉ bỏ mảnh vụn
        for (int n = 0; n < debrisCount; n++)
        {
            int i = nextDebris;
            nextDebris = (nextDebris + 1) % poolSize;
            Vector3 p = c + new Vector3(Random.Range(-half.x, half.x) * 0.8f, Random.Range(0.25f, 1f) * h, Random.Range(-half.z, half.z) * 0.8f);
            Vector3 dir = p - hitFrom;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            dir.Normalize();
            dir = Quaternion.Euler(0f, Random.Range(-70f, 70f), 0f) * dir;
            dVel[i] = (dir * Random.Range(6f, 20f) + Vector3.up * Random.Range(8f, 20f)) * s;
            dSpin[i] = new Vector3(Random.Range(-540f, 540f), Random.Range(-540f, 540f), Random.Range(-540f, 540f));
            dLife[i] = 0f;
            dScale[i] = Random.Range(0.3f, 0.75f) * s; // mảnh vụn nhỏ hơn 1 block
            dT[i].position = p;
            dT[i].rotation = Quaternion.Euler(Random.Range(0f, 360f), Random.Range(0f, 360f), 0f);
            dT[i].localScale = Vector3.one * dScale[i] / transform.lossyScale.x;
            dF[i].sharedMesh = reg.debrisMeshes[Random.Range(0, meshCount)];
            dOn[i] = true;
            dT[i].gameObject.SetActive(true);
        }
    }

    void Update()
    {
        try
        {
            Tick();
        }
        catch (System.Exception e)
        {
            if (LastError == null) Debug.LogError("Castle.Update: " + e.Message);
            LastError = "Castle.Update: " + e.Message;
        }
    }

    void Tick()
    {
        float dt = Time.deltaTime;
        if (collapseT == null) InitState();

        for (int r = 0; r < collapseT.Length; r++)
        {
            if (collapseT[r] < 0f) continue;
            collapseT[r] += dt;
            float k = collapseT[r] / collapseTime;
            Transform t = regions[r].transform;
            if (k >= 1f)
            {
                collapseT[r] = -1f;
                t.gameObject.SetActive(false);
                continue;
            }
            float shake = (1f - k) * 0.06f;
            t.localScale = new Vector3(baseScale[r].x * (1f + Random.Range(-shake, shake)), baseScale[r].y * (1f - k * k), baseScale[r].z * (1f + Random.Range(-shake, shake)));
        }

        if (dOn == null) return;
        float inv = 1f / transform.lossyScale.x;
        for (int i = 0; i < poolSize; i++)
        {
            if (!dOn[i]) continue;
            dLife[i] += dt;
            Vector3 v = dVel[i];
            v.y -= gravity * transform.lossyScale.y * dt;
            Vector3 p = dT[i].position + v * dt;
            float half = dScale[i] * 0.5f;
            float floorY = HeightAt(p); // rơi lên mặt thật (mái nhà / đổ nát / ngoài map)
            if (p.y < floorY + half)
            {
                p.y = floorY + half;
                if (v.y < 0f) v.y = -v.y * 0.3f;
                v.x *= 0.6f;
                v.z *= 0.6f;
                dSpin[i] *= 0.5f;
            }
            dVel[i] = v;
            dT[i].position = p;
            dT[i].Rotate(dSpin[i] * dt, Space.World);
            if (dLife[i] > 2.2f)
            {
                float k = 1f - (dLife[i] - 2.2f) / 0.5f;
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
}
