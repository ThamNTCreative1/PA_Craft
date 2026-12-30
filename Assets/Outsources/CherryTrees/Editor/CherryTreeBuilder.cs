using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Thay toàn bộ cây trong map Minecraft (FBX từ Mineways) bằng cây anh đào voxel.
/// Menu: Tools/Cherry Map/Rebuild Cherry Trees
/// </summary>
public static class CherryTreeBuilder
{
    const string OutDir = "Assets/Outsources/CherryTrees";
    const string RootName = "CherryBlossomMap";
    const string MapName = "minecraft-map-crop-extended";
    const string TreesName = "CherryTrees";

    static readonly string[] LeafMeshes = { "map_Material_12_n14", "map_Material_13_n15" };
    static readonly string[] LogMeshes = { "map_Material_24_n31", "map_Material_25_n32" };
    const string WaterPrefix = "map_Material_21";

    const int TILE = 16;
    const int T_LEAF_A = 0, T_LEAF_B = 1, T_LEAF_C = 2, T_LOG_SIDE = 3, T_LOG_TOP = 4, T_PETAL = 5, TILES = 6;

    const byte LOG = 1, LEAF = 2;

    struct Tree { public Vector3Int basePos; public int origHeight; }

    /// <summary>Do MapCropper đặt: chênh lệch độ cao mới-cũ theo cột (x,z), và vùng giữ lại.</summary>
    public static System.Func<int, int, int> HeightDelta;
    public static RectInt? Crop;

    [MenuItem("Tools/Cherry Map/Rebuild Cherry Trees")]
    public static void Rebuild()
    {
        var root = GameObject.Find(RootName);
        if (root == null) { Debug.LogError("[CherryTreeBuilder] Không tìm thấy " + RootName); return; }
        var map = root.transform.Find(MapName);
        if (map == null) { Debug.LogError("[CherryTreeBuilder] Không tìm thấy " + MapName); return; }

        // 1. Tìm thân cây gốc
        var logCells = new HashSet<Vector3Int>();
        foreach (var n in LogMeshes) CollectCells(map.Find(n), logCells);
        var trees = BuildTrees(logCells);

        // 2. Heightmap địa hình (bỏ lá/thân)
        var ground = new Dictionary<Vector2Int, int>();
        var water = new HashSet<Vector2Int>();
        foreach (Transform c in map)
        {
            if (System.Array.IndexOf(LeafMeshes, c.name) >= 0 || System.Array.IndexOf(LogMeshes, c.name) >= 0) continue;
            AccumulateHeight(c, ground, water, c.name.StartsWith(WaterPrefix));
        }

        if (HeightDelta != null)
        {
            var keys = new List<Vector2Int>(ground.Keys);
            foreach (var k in keys) ground[k] = ground[k] + HeightDelta(k.x, k.y);
            for (int i = trees.Count - 1; i >= 0; i--)
            {
                var t = trees[i];
                if (Crop.HasValue && !Crop.Value.Contains(new Vector2Int(t.basePos.x, t.basePos.z))) { trees.RemoveAt(i); continue; }
                t.basePos.y += HeightDelta(t.basePos.x, t.basePos.z);
                trees[i] = t;
            }
        }

        // 3. Ẩn cây cũ
        foreach (var n in LeafMeshes) { var t = map.Find(n); if (t) t.gameObject.SetActive(false); }
        foreach (var n in LogMeshes) { var t = map.Find(n); if (t) t.gameObject.SetActive(false); }

        // 4. Sinh voxel cây anh đào
        var vox = new Dictionary<Vector3Int, byte>();
        var petals = new HashSet<Vector2Int>();
        foreach (var t in trees) GrowCherry(t, vox, ground, water, petals);
        if (Crop.HasValue)
        {
            var rc = Crop.Value; var drop = new List<Vector3Int>();
            foreach (var k in vox.Keys) if (!rc.Contains(new Vector2Int(k.x, k.z))) drop.Add(k);
            foreach (var k in drop) vox.Remove(k);
            petals.RemoveWhere(q => !rc.Contains(q));
        }

        // 5. Asset: texture, material, mesh
        Directory.CreateDirectory(OutDir);
        var atlas = BuildAtlas();
        var blockMat = GetMaterial(OutDir + "/CherryBlocks.mat", atlas, false);
        var petalMat = GetMaterial(OutDir + "/CherryPetals.mat", atlas, true);
        // chia chunk 32 block theo trục X: mỗi mesh < 65k đỉnh (index 16-bit, hợp WebGL/Luna) và culling tốt hơn
        var chunkKeys = new SortedSet<int>(); foreach (var k in vox.Keys) chunkKeys.Add(FloorDiv(k.x, ChunkSize));
        var blockMeshes = new List<Mesh>();
        foreach (var ck in chunkKeys) blockMeshes.Add(SaveMesh(BuildBlockMesh(vox, ck), OutDir + "/CherryBlocks_Mesh_" + ck + ".asset"));
        var petalMesh = SaveMesh(BuildPetalMesh(petals, ground), OutDir + "/CherryPetals_Mesh.asset");
        foreach (var f in Directory.GetFiles(OutDir, "CherryBlocks_Mesh*.asset")) { var fp = f.Replace('\\', '/'); bool used = false; foreach (var m in blockMeshes) if (AssetDatabase.GetAssetPath(m) == fp) used = true; if (!used) AssetDatabase.DeleteAsset(fp); }

        // 6. Scene objects
        var old = root.transform.Find(TreesName);
        if (old) Object.DestroyImmediate(old.gameObject);
        var holder = new GameObject(TreesName);
        holder.transform.SetParent(root.transform, false);
        for (int i = 0; i < blockMeshes.Count; i++) MakeRenderer(holder.transform, "CherryBlocks_" + i, blockMeshes[i], blockMat, ShadowCastingMode.On);
        MakeRenderer(holder.transform, "CherryPetals", petalMesh, petalMat, ShadowCastingMode.Off);

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log($"[CherryTreeBuilder] {trees.Count} cây anh đào, {vox.Count} block, {petals.Count} ô cánh hoa.");
    }

    // ---------------------------------------------------------------- analysis
    static void CollectCells(Transform t, HashSet<Vector3Int> cells)
    {
        if (t == null) return;
        var mf = t.GetComponent<MeshFilter>(); var m = mf.sharedMesh;
        var v = m.vertices; var nrm = m.normals; var tri = m.triangles;
        for (int i = 0; i < tri.Length; i += 3)
        {
            var a = t.TransformPoint(v[tri[i]]); var b = t.TransformPoint(v[tri[i + 1]]); var c = t.TransformPoint(v[tri[i + 2]]);
            var n = t.TransformDirection(nrm[tri[i]]).normalized;
            var p = (a + b + c) / 3f - n * 0.5f;
            cells.Add(new Vector3Int(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y), Mathf.FloorToInt(p.z)));
        }
    }

    static List<Tree> BuildTrees(HashSet<Vector3Int> logs)
    {
        var cols = new Dictionary<Vector2Int, Vector2Int>();
        foreach (var p in logs)
        {
            var k = new Vector2Int(p.x, p.z);
            cols[k] = cols.TryGetValue(k, out var r) ? new Vector2Int(Mathf.Min(r.x, p.y), Mathf.Max(r.y, p.y)) : new Vector2Int(p.y, p.y);
        }
        // gộp các cột sát nhau (cây 2x2 / cành ngang)
        var used = new HashSet<Vector2Int>(); var list = new List<Tree>();
        foreach (var kv in cols)
        {
            if (used.Contains(kv.Key)) continue;
            var stack = new Stack<Vector2Int>(); stack.Push(kv.Key); used.Add(kv.Key);
            var best = kv.Key; int lo = kv.Value.x, hi = kv.Value.y;
            while (stack.Count > 0)
            {
                var c = stack.Pop();
                var r = cols[c];
                if (r.y - r.x > cols[best].y - cols[best].x) best = c;
                lo = Mathf.Min(lo, r.x); hi = Mathf.Max(hi, r.y);
                for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++)
                {
                    var nb = new Vector2Int(c.x + dx, c.y + dz);
                    if (cols.ContainsKey(nb) && used.Add(nb)) stack.Push(nb);
                }
            }
            list.Add(new Tree { basePos = new Vector3Int(best.x, cols[best].x, best.y), origHeight = hi - lo + 1 });
        }
        return list;
    }

    static void AccumulateHeight(Transform t, Dictionary<Vector2Int, int> ground, HashSet<Vector2Int> water, bool isWater)
    {
        var mf = t.GetComponent<MeshFilter>(); if (mf == null || mf.sharedMesh == null) return;
        var m = mf.sharedMesh; var v = m.vertices; var nrm = m.normals; var tri = m.triangles;
        for (int i = 0; i < tri.Length; i += 3)
        {
            var n = t.TransformDirection(nrm[tri[i]]).normalized;
            if (n.y < 0.9f) continue;
            var a = t.TransformPoint(v[tri[i]]); var b = t.TransformPoint(v[tri[i + 1]]); var c = t.TransformPoint(v[tri[i + 2]]);
            var p = (a + b + c) / 3f;
            var k = new Vector2Int(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.z));
            int y = Mathf.RoundToInt(p.y);
            if (!ground.TryGetValue(k, out var cur) || y >= cur)
            {
                ground[k] = y;
                if (isWater) water.Add(k); else water.Remove(k);
            }
        }
    }

    // ---------------------------------------------------------------- growth
    static readonly Vector3Int[] Horiz = { new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0), new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1) };

    static void GrowCherry(Tree t, Dictionary<Vector3Int, byte> vox, Dictionary<Vector2Int, int> ground, HashSet<Vector2Int> water, HashSet<Vector2Int> petals)
    {
        var rng = new System.Random(t.basePos.x * 73856093 ^ t.basePos.z * 19349663 ^ 12345);
        int H = Mathf.Clamp(t.origHeight + rng.Next(0, 2), 4, 7);
        var lean = Horiz[rng.Next(4)];

        // thân: thẳng rồi uốn nhẹ ở ngọn
        var p = t.basePos;
        for (int y = 0; y < H; y++)
        {
            if (y == H - 2) p += lean;
            vox[p] = LOG;
            p += Vector3Int.up;
        }
        var top = p - Vector3Int.up;

        // cành phụ về phía ngược lại
        var side = -lean;
        var b = t.basePos + Vector3Int.up * (H - 3) + side;
        vox[b] = LOG; b += side + Vector3Int.up; vox[b] = LOG;
        var branchTop = b;

        float R = 3.4f + (float)rng.NextDouble() * 1.1f;
        Canopy(top + Vector3Int.up, R, vox, ground, rng);
        Canopy(branchTop + Vector3Int.up, R * 0.62f, vox, ground, rng);

        // cánh hoa rơi dưới gốc
        int pr = Mathf.CeilToInt(R) + 1;
        for (int dx = -pr; dx <= pr; dx++)
            for (int dz = -pr; dz <= pr; dz++)
            {
                if (dx * dx + dz * dz > pr * pr) continue;
                var k = new Vector2Int(t.basePos.x + dx, t.basePos.z + dz);
                if (!ground.ContainsKey(k) || water.Contains(k)) continue;
                if (rng.NextDouble() < 0.45) petals.Add(k);
            }
    }

    static void Canopy(Vector3Int c, float R, Dictionary<Vector3Int, byte> vox, Dictionary<Vector2Int, int> ground, System.Random rng)
    {
        float ax = 0.85f + (float)rng.NextDouble() * 0.3f, az = 0.85f + (float)rng.NextDouble() * 0.3f;
        float[] layerR = { R - 0.6f, R + 0.3f, R - 0.4f, R - 1.9f };
        int[] layerY = { -1, 0, 1, 2 };
        int ext = Mathf.CeilToInt(R) + 1;
        for (int li = 0; li < layerY.Length; li++)
        {
            float r = layerR[li]; if (r < 0.8f) continue;
            for (int dx = -ext; dx <= ext; dx++)
                for (int dz = -ext; dz <= ext; dz++)
                {
                    float d = Mathf.Sqrt(dx * dx / (ax * ax) + dz * dz / (az * az));
                    float jitter = ((float)rng.NextDouble() - 0.5f) * 0.9f;
                    if (d > r + jitter) continue;
                    var pos = new Vector3Int(c.x + dx, c.y + layerY[li], c.z + dz);
                    SetLeaf(pos, vox, ground);
                    // rủ xuống ở mép tầng dưới
                    if (li == 0 && d > r - 1.3f && rng.NextDouble() < 0.4)
                    {
                        int drop = rng.NextDouble() < 0.45 ? 2 : 1;
                        for (int k = 1; k <= drop; k++) SetLeaf(pos - Vector3Int.up * k, vox, ground);
                    }
                }
        }
    }

    static void SetLeaf(Vector3Int pos, Dictionary<Vector3Int, byte> vox, Dictionary<Vector2Int, int> ground)
    {
        if (vox.ContainsKey(pos)) return;
        if (ground.TryGetValue(new Vector2Int(pos.x, pos.z), out var g) && pos.y < g) return;
        vox[pos] = LEAF;
    }

    // ---------------------------------------------------------------- mesh
    static readonly Vector3Int[] FaceN = { Vector3Int.up, Vector3Int.down, Vector3Int.right, Vector3Int.left, new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1) };
    static readonly Vector3[] FaceU = { new Vector3(0, 0, 1), new Vector3(1, 0, 0), new Vector3(0, 1, 0), new Vector3(0, 0, 1), new Vector3(1, 0, 0), new Vector3(0, 1, 0) };
    static readonly Vector3[] FaceV = { new Vector3(1, 0, 0), new Vector3(0, 0, 1), new Vector3(0, 0, 1), new Vector3(0, 1, 0), new Vector3(0, 1, 0), new Vector3(1, 0, 0) };

    const int ChunkSize = 32;
    static int FloorDiv(int a, int b) { return a >= 0 ? a / b : -((-a + b - 1) / b); }

    static Mesh BuildBlockMesh(Dictionary<Vector3Int, byte> vox, int chunk)
    {
        var verts = new List<Vector3>(); var norms = new List<Vector3>(); var uvs = new List<Vector2>(); var tris = new List<int>();
        foreach (var kv in vox)
        {
            var cell = kv.Key;
            if (FloorDiv(cell.x, ChunkSize) != chunk) continue;
            for (int f = 0; f < 6; f++)
            {
                if (vox.ContainsKey(cell + FaceN[f])) continue;
                int tile;
                if (kv.Value == LOG) tile = (f <= 1) ? T_LOG_TOP : T_LOG_SIDE;
                else { int h = Hash(cell.x, cell.y, cell.z); tile = (h % 10) < 5 ? T_LEAF_A : ((h % 10) < 8 ? T_LEAF_B : T_LEAF_C); }
                var n = (Vector3)FaceN[f];
                var o = new Vector3(Mathf.Max(n.x, 0), Mathf.Max(n.y, 0), Mathf.Max(n.z, 0));
                var u = FaceU[f]; var v = FaceV[f];
                Vector3[] corners = { o, o + u, o + u + v, o + v };
                int start = verts.Count;
                foreach (var cc in corners)
                {
                    verts.Add(cell + cc); norms.Add(n);
                    float s, t;
                    if (f <= 1) { s = cc.x; t = cc.z; } else { s = (FaceN[f].x != 0) ? cc.z : cc.x; t = cc.y; }
                    uvs.Add(TileUV(tile, s, t));
                }
                tris.Add(start); tris.Add(start + 1); tris.Add(start + 2);
                tris.Add(start); tris.Add(start + 2); tris.Add(start + 3);
            }
        }
        return Finish("CherryBlocks_Mesh_" + chunk, verts, norms, uvs, tris);
    }

    static Mesh BuildPetalMesh(HashSet<Vector2Int> cells, Dictionary<Vector2Int, int> ground)
    {
        var verts = new List<Vector3>(); var norms = new List<Vector3>(); var uvs = new List<Vector2>(); var tris = new List<int>();
        foreach (var c in cells)
        {
            float y = ground[c] + 0.03f;
            int start = verts.Count;
            int rot = Hash(c.x, 7, c.y) % 4;
            Vector3[] q = { new Vector3(c.x, y, c.y), new Vector3(c.x, y, c.y + 1), new Vector3(c.x + 1, y, c.y + 1), new Vector3(c.x + 1, y, c.y) };
            Vector2[] st = { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) };
            for (int i = 0; i < 4; i++) { verts.Add(q[i]); norms.Add(Vector3.up); var s = st[(i + rot) % 4]; uvs.Add(TileUV(T_PETAL, s.x, s.y)); }
            tris.Add(start); tris.Add(start + 1); tris.Add(start + 2);
            tris.Add(start); tris.Add(start + 2); tris.Add(start + 3);
        }
        return Finish("CherryPetals_Mesh", verts, norms, uvs, tris);
    }

    static Mesh Finish(string name, List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> t)
    {
        var m = new Mesh { name = name, indexFormat = v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0);
        m.RecalculateBounds(); m.RecalculateTangents();
        return m;
    }

    static Vector2 TileUV(int tile, float s, float t)
    {
        const float inset = 0.02f;
        s = Mathf.Lerp(inset, 1 - inset, s); t = Mathf.Lerp(inset, 1 - inset, t);
        return new Vector2((tile + s) / TILES, t);
    }

    static int Hash(int x, int y, int z)
    {
        unchecked { int h = x * 73856093 ^ y * 19349663 ^ z * 83492791; h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15; return h & 0x7fffffff; }
    }

    // ---------------------------------------------------------------- assets
    static Texture2D BuildAtlas()
    {
        var tex = new Texture2D(TILE * TILES, TILE, TextureFormat.RGBA32, false);
        var rng = new System.Random(2026);
        Color[] pink = { Hex("FCE1EC"), Hex("F8C6DA"), Hex("F3AECB"), Hex("EC97BC"), Hex("DE7DA9"), Hex("C9649A") };
        int[][] weights = { new[] { 2, 5, 7, 5, 2, 1 }, new[] { 3, 6, 6, 4, 2, 1 }, new[] { 1, 4, 6, 6, 3, 2 } };
        for (int v = 0; v < 3; v++)
        {
            for (int y = 0; y < TILE; y++)
                for (int x = 0; x < TILE; x++)
                {
                    var c = pink[Pick(weights[v], rng)];
                    // cụm hoa sáng
                    if (rng.NextDouble() < 0.07) c = Hex("FFF1F6");
                    tex.SetPixel(v * TILE + x, y, c);
                }
        }
        // log side: vỏ cây anh đào tím-nâu sẫm, sọc dọc
        Color[] bark = { Hex("2B1A22"), Hex("3A2430"), Hex("47303C"), Hex("553A48") };
        int[] colShade = new int[TILE]; for (int x = 0; x < TILE; x++) colShade[x] = rng.Next(4);
        for (int y = 0; y < TILE; y++)
            for (int x = 0; x < TILE; x++)
            {
                int k = colShade[x]; if (rng.NextDouble() < 0.25) k = Mathf.Clamp(k + (rng.Next(2) == 0 ? -1 : 1), 0, 3);
                tex.SetPixel(T_LOG_SIDE * TILE + x, y, bark[k]);
            }
        // log top: vòng gỗ hồng nhạt
        Color[] ring = { Hex("E7B9BE"), Hex("D49CA6"), Hex("C3878F") };
        for (int y = 0; y < TILE; y++)
            for (int x = 0; x < TILE; x++)
            {
                float d = Mathf.Max(Mathf.Abs(x - 7.5f), Mathf.Abs(y - 7.5f));
                Color c = d > 6.5f ? bark[1 + rng.Next(2)] : ring[((int)d) % 3];
                tex.SetPixel(T_LOG_TOP * TILE + x, y, c);
            }
        // petal: điểm cánh hoa rải rác, nền trong suốt
        for (int y = 0; y < TILE; y++) for (int x = 0; x < TILE; x++) tex.SetPixel(T_PETAL * TILE + x, y, new Color(0, 0, 0, 0));
        for (int i = 0; i < 14; i++)
        {
            int x = rng.Next(1, TILE - 2), y = rng.Next(1, TILE - 2);
            var c = pink[rng.Next(1, 5)];
            tex.SetPixel(T_PETAL * TILE + x, y, c);
            if (rng.NextDouble() < 0.6) tex.SetPixel(T_PETAL * TILE + x + 1, y, c);
            if (rng.NextDouble() < 0.4) tex.SetPixel(T_PETAL * TILE + x, y + 1, pink[1]);
        }
        tex.Apply();

        string path = OutDir + "/cherry_atlas.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Default;
        imp.filterMode = FilterMode.Point;
        imp.mipmapEnabled = false;
        imp.wrapMode = TextureWrapMode.Clamp;
        imp.alphaIsTransparency = true;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Material GetMaterial(string path, Texture2D tex, bool cutout)
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null) { mat = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(mat, path); }
        mat.mainTexture = tex;
        mat.SetFloat("_Glossiness", 0f);
        mat.SetFloat("_Metallic", 0f);
        if (cutout)
        {
            mat.SetFloat("_Mode", 1); mat.SetFloat("_Cutoff", 0.5f);
            mat.EnableKeyword("_ALPHATEST_ON"); mat.renderQueue = (int)RenderQueue.AlphaTest;
            mat.SetOverrideTag("RenderType", "TransparentCutout");
            mat.doubleSidedGI = true;
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Mesh SaveMesh(Mesh m, string path)
    {
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null) { existing.Clear(); EditorUtility.CopySerialized(m, existing); Object.DestroyImmediate(m); EditorUtility.SetDirty(existing); AssetDatabase.SaveAssets(); return existing; }
        AssetDatabase.CreateAsset(m, path); AssetDatabase.SaveAssets();
        return m;
    }

    static void MakeRenderer(Transform parent, string name, Mesh mesh, Material mat, ShadowCastingMode shadows)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = shadows;
        go.isStatic = true;
    }

    static int Pick(int[] w, System.Random rng)
    {
        int sum = 0; foreach (var x in w) sum += x;
        int r = rng.Next(sum);
        for (int i = 0; i < w.Length; i++) { if (r < w[i]) return i; r -= w[i]; }
        return w.Length - 1;
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
}
