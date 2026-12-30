using System.Collections.Generic;
using System.IO;
using CherryGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Cắt map Minecraft (FBX) còn 1 vùng nhỏ, voxel hoá lại địa hình thành mesh nhẹ (chỉ bề mặt + vách),
/// hạ đồi phía nam nền gỗ (phẳng gần, dốc dần ra xa), dựng lại cây anh đào theo địa hình mới
/// và gỡ FBX gốc (6.8MB) khỏi scene. Menu: Tools/Cherry Map/Crop & Reshape Map
/// </summary>
public static class MapCropper
{
    public static RectInt Crop = new RectInt(-62, -30, 80, 80);
    public static int BaseLevel = 34;      // mặt đất quanh nền gỗ
    public static float FlatRadius = 10f;  // bán kính vùng phẳng quanh nền
    public static float RiseEvery = 2.5f;  // cứ bao nhiêu block thì đồi cao thêm 1

    const string OutDir = "Assets/Game/Art/Meshes/Terrain";
    const string MatDir = "Assets/Outsources/MapMaterials";
    const string MapRootName = "CherryBlossomMap";
    const string MapName = "minecraft-map-crop-extended";
    const int Chunk = 32;

    static readonly Vector3Int[] N = { Vector3Int.up, Vector3Int.down, Vector3Int.right, Vector3Int.left, new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1) };
    static readonly Vector3Int[] U = { new Vector3Int(0, 0, 1), new Vector3Int(1, 0, 0), new Vector3Int(0, 1, 0), new Vector3Int(0, 0, 1), new Vector3Int(1, 0, 0), new Vector3Int(0, 1, 0) };
    static readonly Vector3Int[] V = { new Vector3Int(1, 0, 0), new Vector3Int(0, 0, 1), new Vector3Int(0, 0, 1), new Vector3Int(0, 1, 0), new Vector3Int(0, 1, 0), new Vector3Int(1, 0, 0) };

    class Tri { public Vector3 a, b, c; public Vector3 na, nb, nc; public Vector2 ua, ub, uc; }

    static long Key(int x, int y, int z, int d)
    {
        return ((long)(x + 1024) << 25) | ((long)(y + 1024) << 14) | ((long)(z + 1024) << 3) | (long)d;
    }
    static int DirOf(Vector3 n)
    {
        float ax = Mathf.Abs(n.x), ay = Mathf.Abs(n.y), az = Mathf.Abs(n.z);
        if (ay >= ax && ay >= az) return n.y > 0 ? 0 : 1;
        if (ax >= az) return n.x > 0 ? 2 : 3;
        return n.z > 0 ? 4 : 5;
    }

    const string MainScenePath = "Assets/Scenes/CherryBlossomMap.unity";
    const string BackupScenePath = "Assets/Scenes/CherryBlossomMap_FullMap_Backup.unity";

    /// <summary>Khôi phục mesh gốc của FBX trong scene (mesh tách/cắt tạm có thể đã bị xoá).</summary>
    static void RepairSourceMap()
    {
        var map = GameObject.Find(MapRootName).transform.Find(MapName);
        if (map == null) return;
        string fbx = AssetDatabase.GetAssetPath(PrefabUtility.GetCorrespondingObjectFromSource(map.gameObject));
        var meshes = new Dictionary<string, Mesh>();
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(fbx)) { var m = o as Mesh; if (m) meshes[m.name] = m; }
        string[] keepHidden = { "map_Material_12_n14", "map_Material_13_n15", "map_Material_24_n31", "map_Material_25_n32" };
        var kids = new List<Transform>(); foreach (Transform c in map) kids.Add(c);
        foreach (var c in kids)
        {
            var mf = c.GetComponent<MeshFilter>();
            Mesh orig;
            bool isOriginal = meshes.TryGetValue(c.name, out orig);
            if (!isOriginal) { Object.DestroyImmediate(c.gameObject); continue; } // mảnh tách tạm
            if (mf && mf.sharedMesh != orig) mf.sharedMesh = orig;              // khôi phục cỏ đã cắt
            if (System.Array.IndexOf(keepHidden, c.name) < 0) c.gameObject.SetActive(true);
        }
    }

    /// <summary>Mở lại scene backup (còn FBX đầy đủ), lưu đè lên scene chính rồi cắt lại với thông số hiện tại.</summary>
    [MenuItem("Tools/Cherry Map/Re-crop From Backup")]
    public static void RecropFromBackup()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(BackupScenePath) == null) { Debug.LogError("[MapCropper] Không có backup."); return; }
        var sc = EditorSceneManager.OpenScene(BackupScenePath, OpenSceneMode.Single);
        EditorSceneManager.SaveScene(sc, MainScenePath);
        RepairSourceMap();
        Run();
    }

    [MenuItem("Tools/Cherry Map/Crop & Reshape Map (80x80)")]
    public static void Run()
    {
        var mapRoot = GameObject.Find(MapRootName);
        var map = mapRoot ? mapRoot.transform.Find(MapName) : null;
        if (map == null) { Debug.LogError("[MapCropper] Không thấy FBX map trong scene (có thể đã cắt rồi). Mở scene backup để cắt lại."); return; }

        // backup scene đầy đủ
        var scene = mapRoot.scene;
        EditorSceneManager.SaveScene(scene);
        string backup = Path.GetDirectoryName(scene.path).Replace('\\', '/') + "/CherryBlossomMap_FullMap_Backup.unity";
        if (scene.path == backup) { Debug.LogError("[MapCropper] Đang mở scene backup – dùng Tools/Cherry Map/Re-crop From Backup."); return; }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(backup) == null) AssetDatabase.CopyAsset(scene.path, backup);

        // ---------- 1. đọc dữ liệu gốc
        var faceUV = new Dictionary<long, Vector2[]>();
        var water = new List<Tri>(); var plants = new List<Tri>();
        foreach (Transform c in map)
        {
            if (!c.gameObject.activeSelf) continue;
            var r = c.GetComponent<MeshRenderer>(); var mf = c.GetComponent<MeshFilter>();
            if (!r || !mf || !mf.sharedMesh || !r.sharedMaterial) continue;
            string mat = r.sharedMaterial.name;
            var m = mf.sharedMesh; var v = m.vertices; var nr = m.normals; var uv = m.uv; var tri = m.triangles;
            for (int i = 0; i < tri.Length; i += 3)
            {
                int i0 = tri[i], i1 = tri[i + 1], i2 = tri[i + 2];
                Vector3 a = c.TransformPoint(v[i0]), b = c.TransformPoint(v[i1]), d = c.TransformPoint(v[i2]);
                if (mat == "Map_Opaque")
                {
                    Vector3 n = c.TransformDirection(nr[i0]).normalized;
                    int dir = DirOf(n);
                    Vector3 cen = (a + b + d) / 3f - (Vector3)N[dir] * 0.5f;
                    int cx = Mathf.FloorToInt(cen.x), cy = Mathf.FloorToInt(cen.y), cz = Mathf.FloorToInt(cen.z);
                    long k = Key(cx, cy, cz, dir);
                    Vector2[] arr; if (!faceUV.TryGetValue(k, out arr)) { arr = new Vector2[8]; for (int q = 0; q < 8; q++) arr[q] = new Vector2(-1, -1); faceUV[k] = arr; }
                    StoreCorner(arr, a - new Vector3(cx, cy, cz), uv[i0]);
                    StoreCorner(arr, b - new Vector3(cx, cy, cz), uv[i1]);
                    StoreCorner(arr, d - new Vector3(cx, cy, cz), uv[i2]);
                }
                else if (mat == "Map_Water" || mat == "Map_Cutout")
                {
                    var t = new Tri { a = a, b = b, c = d, na = c.TransformDirection(nr[i0]), nb = c.TransformDirection(nr[i1]), nc = c.TransformDirection(nr[i2]), ua = uv[i0], ub = uv[i1], uc = uv[i2] };
                    var cen = (a + b + d) / 3f;
                    if (!Crop.Contains(new Vector2Int(Mathf.FloorToInt(cen.x), Mathf.FloorToInt(cen.z)))) continue;
                    if (mat == "Map_Water") water.Add(t); else plants.Add(t);
                }
            }
        }

        // ---------- 2. heightmap gốc & mới
        int W = Crop.width, D = Crop.height;
        var H = new int[W, D]; var Hn = new int[W, D]; var waterTop = new float[W, D];
        for (int x = 0; x < W; x++) for (int z = 0; z < D; z++) { H[x, z] = int.MinValue; waterTop[x, z] = float.MinValue; }
        foreach (var kv in faceUV)
        {
            int d = (int)(kv.Key & 7); if (d != 0) continue;
            int z = (int)((kv.Key >> 3) & 2047) - 1024, y = (int)((kv.Key >> 14) & 2047) - 1024, x = (int)((kv.Key >> 25) & 2047) - 1024;
            int lx = x - Crop.x, lz = z - Crop.y;
            if (lx < 0 || lz < 0 || lx >= W || lz >= D) continue;
            if (y + 1 > H[lx, lz]) H[lx, lz] = y + 1;
        }
        foreach (var t in water)
        {
            var cen = (t.a + t.b + t.c) / 3f;
            if (Vector3.Cross(t.b - t.a, t.c - t.a).normalized.y < 0.9f && (t.na.y < 0.9f)) continue;
            int lx = Mathf.FloorToInt(cen.x) - Crop.x, lz = Mathf.FloorToInt(cen.z) - Crop.y;
            if (lx >= 0 && lz >= 0 && lx < W && lz < D && cen.y > waterTop[lx, lz]) waterTop[lx, lz] = cen.y;
        }
        // cột có mặt trên thấp bất thường so với xung quanh (chỉ thấy sàn hang vì mặt cỏ bị thân cây che) -> coi như thiếu
        for (int x = 0; x < W; x++)
            for (int z = 0; z < D; z++)
            {
                if (H[x, z] == int.MinValue) continue;
                int minN = int.MaxValue, cnt = 0;
                for (int d = 2; d < 6; d++)
                {
                    int nx = x + N[d].x, nz = z + N[d].z;
                    if (nx < 0 || nz < 0 || nx >= W || nz >= D || H[nx, nz] == int.MinValue) continue;
                    minN = Mathf.Min(minN, H[nx, nz]); cnt++;
                }
                if (cnt >= 3 && H[x, z] < minN - 2) H[x, z] = int.MinValue;
            }
        // cột dưới thân cây gốc không có mặt trên (bị khúc gỗ che) -> lấy theo cột lân cận
        for (int pass = 0; pass < 8; pass++)
        {
            bool changed = false;
            for (int x = 0; x < W; x++)
                for (int z = 0; z < D; z++)
                {
                    if (H[x, z] != int.MinValue) continue;
                    int best = int.MinValue;
                    for (int d = 2; d < 6; d++)
                    {
                        int nx = x + N[d].x, nz = z + N[d].z;
                        if (nx < 0 || nz < 0 || nx >= W || nz >= D) continue;
                        if (H[nx, nz] != int.MinValue && (best == int.MinValue || H[nx, nz] < best)) best = H[nx, nz];
                    }
                    if (best != int.MinValue) { H[x, z] = best; changed = true; }
                }
            if (!changed) break;
        }
        int minH = int.MaxValue;
        var pmin = GameplaySetup.PlatformMin; var psz = GameplaySetup.PlatformSize;
        for (int x = 0; x < W; x++)
            for (int z = 0; z < D; z++)
            {
                if (H[x, z] == int.MinValue) H[x, z] = BaseLevel - 6;
                int wx = x + Crop.x, wz = z + Crop.y;
                int h = H[x, z];
                if (wz < pmin.z && h > BaseLevel)
                {
                    float dx = Mathf.Max(0, Mathf.Max(pmin.x - (wx + 0.5f), (wx + 0.5f) - (pmin.x + psz.x)));
                    float dz = Mathf.Max(0, pmin.z - (wz + 0.5f));
                    float dist = Mathf.Sqrt(dx * dx + dz * dz);
                    int allowed = BaseLevel + Mathf.Max(0, Mathf.FloorToInt((dist - FlatRadius) / RiseEvery));
                    h = Mathf.Min(h, allowed);
                }
                Hn[x, z] = h;
                minH = Mathf.Min(minH, h);
            }
        // vách cắt chỉ sâu vài block dưới mặt đất để mesh nhẹ
        int bottomY = Mathf.Max(minH - 2, BaseLevel - 7);
        for (int x = 0; x < W; x++) for (int z = 0; z < D; z++) if (Hn[x, z] <= bottomY) Hn[x, z] = bottomY + 1;

        // ---------- 3. mẫu UV mặc định (cỏ cạnh / đất / đá) cho các mặt mới lộ ra
        var templates = BuildTemplates(faceUV, H, W, D);

        // ---------- 4. dựng cây anh đào lại theo địa hình mới (cần FBX nên làm trước khi gỡ)
        CherryTreeBuilder.Crop = Crop;
        CherryTreeBuilder.HeightDelta = (x, z) =>
        {
            int lx = x - Crop.x, lz = z - Crop.y;
            if (lx < 0 || lz < 0 || lx >= W || lz >= D) return 0;
            return Hn[lx, lz] - H[lx, lz];
        };
        try { CherryTreeBuilder.Rebuild(); }
        finally { CherryTreeBuilder.Crop = null; CherryTreeBuilder.HeightDelta = null; }

        // ---------- 5. mesh địa hình
        if (Directory.Exists(OutDir)) AssetDatabase.DeleteAsset(OutDir);
        Directory.CreateDirectory(OutDir); AssetDatabase.Refresh();
        var old = mapRoot.transform.Find("Terrain"); if (old) Object.DestroyImmediate(old.gameObject);
        var terrain = new GameObject("Terrain"); terrain.transform.SetParent(mapRoot.transform, false); terrain.isStatic = true;
        var matOpaque = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/Map_Opaque.mat");
        var matWater = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/Map_Water.mat");
        var matCutout = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/Map_Cutout.mat");

        int totalVerts = 0;
        for (int cx = 0; cx < W; cx += Chunk)
            for (int cz = 0; cz < D; cz += Chunk)
            {
                var mb = new MB();
                for (int x = cx; x < Mathf.Min(W, cx + Chunk); x++)
                    for (int z = cz; z < Mathf.Min(D, cz + Chunk); z++)
                        EmitColumn(mb, x, z, H, Hn, W, D, bottomY, faceUV, templates);
                totalVerts += Emit(terrain.transform, mb, "Ground_" + cx / Chunk + "_" + cz / Chunk, matOpaque, true);

                // nước + cây cỏ trong chunk
                var wb = new MB(); var pb = new MB();
                foreach (var t in water)
                {
                    if (!InChunk(t, cx, cz)) continue;
                    var wc = (t.a + t.b + t.c) / 3f;
                    int wlx = Mathf.FloorToInt(wc.x) - Crop.x, wlz = Mathf.FloorToInt(wc.z) - Crop.y;
                    if (wc.y < H[wlx, wlz] - 0.5f) continue; // nước trong hang ngầm
                    wb.AddTri(t, 0f);
                }
                foreach (var t in plants)
                {
                    if (!InChunk(t, cx, cz)) continue;
                    var cen = (t.a + t.b + t.c) / 3f;
                    if (cen.x >= pmin.x - 0.1f && cen.x <= pmin.x + psz.x + 0.1f && cen.z >= pmin.z - 0.1f && cen.z <= pmin.z + psz.y + 0.1f && cen.y < pmin.y + 2f) continue; // cỏ dưới nền gỗ
                    int lx = Mathf.FloorToInt(cen.x) - Crop.x, lz = Mathf.FloorToInt(cen.z) - Crop.y;
                    int delta = Hn[lx, lz] - H[lx, lz];
                    wbOrPlant(pb, t, delta);
                }
                // vách nước ở mép cắt
                for (int x = cx; x < Mathf.Min(W, cx + Chunk); x++)
                    for (int z = cz; z < Mathf.Min(D, cz + Chunk); z++)
                        WaterSkirt(wb, x, z, Hn, waterTop, W, D, templates);
                totalVerts += Emit(terrain.transform, wb, "Water_" + cx / Chunk + "_" + cz / Chunk, matWater, false);
                totalVerts += Emit(terrain.transform, pb, "Plants_" + cx / Chunk + "_" + cz / Chunk, matCutout, false);
            }

        // ---------- 6. VoxelWorld cho gameplay
        var world = mapRoot.GetComponent<VoxelWorld>(); if (!world) world = mapRoot.AddComponent<VoxelWorld>();
        world.originX = Crop.x; world.originZ = Crop.y; world.sizeX = W; world.sizeZ = D;
        world.heights = new int[W * D]; world.blocked = new byte[W * D];
        for (int x = 0; x < W; x++)
            for (int z = 0; z < D; z++)
            {
                int i = x + z * W;
                if (waterTop[x, z] > Hn[x, z] + 0.2f) { world.heights[i] = Mathf.RoundToInt(waterTop[x, z] * 2f); world.blocked[i] = 1; }
                else world.heights[i] = Hn[x, z] * 2;
            }
        // nền gỗ
        for (int x = 0; x < psz.x; x++)
            for (int z = 0; z < psz.y; z++)
            {
                int lx = pmin.x + x - Crop.x, lz = pmin.z + z - Crop.y;
                if (lx < 0 || lz < 0 || lx >= W || lz >= D) continue;
                bool edge = x == 0 || z == 0 || x == psz.x - 1 || z == psz.y - 1;
                int i = lx + lz * W;
                world.heights[i] = edge ? (pmin.y + 1) * 2 : pmin.y * 2 + 1; world.blocked[i] = 0;
            }
        GameplaySetup.BakeTrees(mapRoot.transform, world);
        EditorUtility.SetDirty(world);

        // ---------- 7. gỡ FBX gốc + mesh tạm
        Object.DestroyImmediate(map.gameObject);
        if (AssetDatabase.IsValidFolder("Assets/Game/Art/Meshes/MapSplit")) AssetDatabase.DeleteAsset("Assets/Game/Art/Meshes/MapSplit");
        foreach (var f in Directory.GetFiles("Assets/Game/Art/Meshes", "Trimmed_*.asset")) AssetDatabase.DeleteAsset(f.Replace('\\', '/'));

        // đặt lại nhân vật đúng mặt đất
        var player = GameObject.Find("Player");
        if (player)
        {
            var p = player.transform.position; p.y = world.WalkableAt(p.x, p.z); player.transform.position = p;
        }
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[MapCropper] Xong: vùng " + W + "x" + D + ", tổng " + totalVerts + " đỉnh địa hình. Backup: " + backup);
    }

    // ===================================================================== helpers
    static void StoreCorner(Vector2[] arr, Vector3 local, Vector2 uv)
    {
        int ox = Mathf.Clamp(Mathf.RoundToInt(local.x), 0, 1), oy = Mathf.Clamp(Mathf.RoundToInt(local.y), 0, 1), oz = Mathf.Clamp(Mathf.RoundToInt(local.z), 0, 1);
        arr[ox * 4 + oy * 2 + oz] = uv;
    }

    static bool Complete(Vector2[] arr, int dir)
    {
        var o = Base(dir);
        Vector3Int[] cs = { o, o + U[dir], o + U[dir] + V[dir], o + V[dir] };
        foreach (var c in cs) if (arr[c.x * 4 + c.y * 2 + c.z].x < 0) return false;
        return true;
    }

    static Vector3Int Base(int dir) { var n = N[dir]; return new Vector3Int(Mathf.Max(n.x, 0), Mathf.Max(n.y, 0), Mathf.Max(n.z, 0)); }

    /// <summary>templates[dir, cat]: cat 0 = lớp mặt (cỏ cạnh), 1 = đất, 2 = đá sâu</summary>
    static Vector2[,][] BuildTemplates(Dictionary<long, Vector2[]> faceUV, int[,] H, int W, int D)
    {
        var counts = new Dictionary<string, int>[6, 3]; var samples = new Dictionary<string, Vector2[]>[6, 3];
        for (int d = 0; d < 6; d++) for (int c = 0; c < 3; c++) { counts[d, c] = new Dictionary<string, int>(); samples[d, c] = new Dictionary<string, Vector2[]>(); }
        foreach (var kv in faceUV)
        {
            int d = (int)(kv.Key & 7);
            if (!Complete(kv.Value, d)) continue;
            int z = (int)((kv.Key >> 3) & 2047) - 1024, y = (int)((kv.Key >> 14) & 2047) - 1024, x = (int)((kv.Key >> 25) & 2047) - 1024;
            int lx = x - Crop.x, lz = z - Crop.y;
            if (lx < 0 || lz < 0 || lx >= W || lz >= D) continue;
            int depth = H[lx, lz] - 1 - y; int cat = depth <= 0 ? 0 : depth <= 3 ? 1 : 2;
            if (d == 0) cat = 0;
            var r = UVRect(kv.Value); string sig = r.xMin.ToString("F4") + "," + r.yMin.ToString("F4");
            int n; counts[d, cat].TryGetValue(sig, out n); counts[d, cat][sig] = n + 1;
            if (!samples[d, cat].ContainsKey(sig)) samples[d, cat][sig] = kv.Value;
        }
        var result = new Vector2[6, 3][];
        for (int d = 0; d < 6; d++)
            for (int c = 0; c < 3; c++)
            {
                string best = null; int bn = -1;
                foreach (var kv in counts[d, c]) if (kv.Value > bn) { bn = kv.Value; best = kv.Key; }
                result[d, c] = best != null ? samples[d, c][best] : null;
            }
        // lấp chỗ trống bằng loại gần nhất
        for (int d = 0; d < 6; d++) for (int c = 0; c < 3; c++)
                if (result[d, c] == null) for (int c2 = 0; c2 < 3 && result[d, c] == null; c2++) if (result[d, c2] != null) result[d, c] = result[d, c2];
        return result;
    }

    static Rect UVRect(Vector2[] arr)
    {
        float x0 = 9, y0 = 9, x1 = -9, y1 = -9;
        foreach (var u in arr) { if (u.x < 0) continue; x0 = Mathf.Min(x0, u.x); y0 = Mathf.Min(y0, u.y); x1 = Mathf.Max(x1, u.x); y1 = Mathf.Max(y1, u.y); }
        return Rect.MinMaxRect(x0, y0, x1, y1);
    }

    class MB
    {
        public List<Vector3> v = new List<Vector3>(); public List<Vector3> n = new List<Vector3>(); public List<Vector2> uv = new List<Vector2>(); public List<int> t = new List<int>();
        public void Face(Vector3Int cell, int dir, Vector2[] uvs, float yScaleTop = 1f)
        {
            var o = Base(dir);
            Vector3Int[] cs = { o, o + U[dir], o + U[dir] + V[dir], o + V[dir] };
            int s = v.Count;
            foreach (var c in cs)
            {
                var p = new Vector3(cell.x + c.x, cell.y + c.y, cell.z + c.z);
                v.Add(p); n.Add(N[dir]); uv.Add(uvs[c.x * 4 + c.y * 2 + c.z]);
            }
            t.Add(s); t.Add(s + 1); t.Add(s + 2); t.Add(s); t.Add(s + 2); t.Add(s + 3);
        }
        public void Quad(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 nrm, Vector2 u0, Vector2 u1, Vector2 u2, Vector2 u3)
        {
            int s = v.Count;
            v.Add(p0); v.Add(p1); v.Add(p2); v.Add(p3);
            for (int i = 0; i < 4; i++) n.Add(nrm);
            uv.Add(u0); uv.Add(u1); uv.Add(u2); uv.Add(u3);
            t.Add(s); t.Add(s + 1); t.Add(s + 2); t.Add(s); t.Add(s + 2); t.Add(s + 3);
        }
        public void AddTri(Tri tr, float dy)
        {
            int s = v.Count; var off = new Vector3(0, dy, 0);
            v.Add(tr.a + off); v.Add(tr.b + off); v.Add(tr.c + off);
            n.Add(tr.na); n.Add(tr.nb); n.Add(tr.nc);
            uv.Add(tr.ua); uv.Add(tr.ub); uv.Add(tr.uc);
            t.Add(s); t.Add(s + 1); t.Add(s + 2);
        }
    }

    static void wbOrPlant(MB pb, Tri t, int delta) { pb.AddTri(t, delta); }

    static bool InChunk(Tri t, int cx, int cz)
    {
        var cen = (t.a + t.b + t.c) / 3f;
        int lx = Mathf.FloorToInt(cen.x) - Crop.x, lz = Mathf.FloorToInt(cen.z) - Crop.y;
        return lx >= cx && lx < cx + Chunk && lz >= cz && lz < cz + Chunk;
    }

    static void EmitColumn(MB mb, int lx, int lz, int[,] H, int[,] Hn, int W, int D, int bottomY, Dictionary<long, Vector2[]> faceUV, Vector2[,][] tpl)
    {
        int wx = lx + Crop.x, wz = lz + Crop.y;
        int h = Hn[lx, lz], delta = H[lx, lz] - h;
        // mặt trên
        Vector2[] top;
        if (!faceUV.TryGetValue(Key(wx, H[lx, lz] - 1, wz, 0), out top) || !Complete(top, 0)) top = tpl[0, 0];
        if (top != null) mb.Face(new Vector3Int(wx, h - 1, wz), 0, top);
        // vách 4 hướng
        for (int d = 2; d < 6; d++)
        {
            int nx = lx + N[d].x, nz = lz + N[d].z;
            int hn = (nx < 0 || nz < 0 || nx >= W || nz >= D) ? bottomY : Hn[nx, nz];
            for (int y = Mathf.Max(hn, bottomY); y < h; y++)
            {
                Vector2[] uvs;
                if (!faceUV.TryGetValue(Key(wx, y + delta, wz, d), out uvs) || !Complete(uvs, d))
                {
                    int depth = h - 1 - y;
                    int cat = depth <= 0 ? 0 : depth <= 3 ? 1 : 2;
                    // lớp mặt: nếu cột không phải cỏ (cát, sỏi...) dùng luôn texture mặt trên cho vách
                    if (cat == 0 && top != null && tpl[0, 0] != null && UVRect(top).position != UVRect(tpl[0, 0]).position) uvs = SideFromRect(UVRect(top), d);
                    else uvs = tpl[d, cat];
                }
                if (uvs != null) mb.Face(new Vector3Int(wx, y, wz), d, uvs);
            }
        }
    }

    static Vector2[] SideFromRect(Rect r, int d)
    {
        var arr = new Vector2[8];
        for (int ox = 0; ox < 2; ox++) for (int oy = 0; oy < 2; oy++) for (int oz = 0; oz < 2; oz++)
                {
                    float s = (d == 2 || d == 3) ? oz : ox;
                    arr[ox * 4 + oy * 2 + oz] = new Vector2(Mathf.Lerp(r.xMin, r.xMax, s), Mathf.Lerp(r.yMin, r.yMax, oy));
                }
        return arr;
    }

    static void WaterSkirt(MB wb, int lx, int lz, int[,] Hn, float[,] waterTop, int W, int D, Vector2[,][] tpl)
    {
        float top = waterTop[lx, lz];
        if (top <= Hn[lx, lz] + 0.2f) return;
        int wx = lx + Crop.x, wz = lz + Crop.y;
        for (int d = 2; d < 6; d++)
        {
            int nx = lx + N[d].x, nz = lz + N[d].z;
            if (nx >= 0 && nz >= 0 && nx < W && nz < D) continue; // chỉ mép cắt
            var o = Base(d);
            Vector3Int[] cs = { o, o + U[d], o + U[d] + V[d], o + V[d] };
            var pts = new Vector3[4]; var uvs = new Vector2[4];
            float y0 = Hn[lx, lz];
            for (int i = 0; i < 4; i++)
            {
                pts[i] = new Vector3(wx + cs[i].x, cs[i].y == 0 ? y0 : top, wz + cs[i].z);
                // dùng ô nước trong atlas (tile 15,11 trong lưới 16x16)
                float s = (d == 2 || d == 3) ? cs[i].z : cs[i].x;
                uvs[i] = new Vector2((15 + s) / 16f, (11 + (cs[i].y == 0 ? 0.05f : 0.95f)) / 16f);
            }
            wb.Quad(pts[0], pts[1], pts[2], pts[3], N[d], uvs[0], uvs[1], uvs[2], uvs[3]);
        }
    }

    static int Emit(Transform parent, MB mb, string name, Material mat, bool shadows)
    {
        if (mb.v.Count == 0) return 0;
        var m = new Mesh { name = name };
        m.indexFormat = mb.v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        m.SetVertices(mb.v); m.SetNormals(mb.n); m.SetUVs(0, mb.uv); m.SetTriangles(mb.t, 0);
        m.RecalculateBounds();
        AssetDatabase.CreateAsset(m, OutDir + "/" + name + ".asset");
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.isStatic = true;
        go.AddComponent<MeshFilter>().sharedMesh = m;
        var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat;
        r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
        r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
        return mb.v.Count;
    }
}
