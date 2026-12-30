// Editor-only: chuyển castle glTF (Sketchfab) thành voxel block theo vùng + dựng monster từ glTF thành bộ phận rời.
// Không cần glTFast; output là Mesh/Prefab gốc Unity nên Luna build an toàn.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class MonsterDestructionBaker
{
    public const string CastleSrc = @"E:\Tool\brain\chats\_tmp\claude_full_20261113_141021_552958\castle_src\";
    public const string MonsterSrc = @"D:\ThamKhao\monster.gltf";
    const string OutCastle = "Assets/Models/Castle";
    const string OutMonster = "Assets/Models/Monster";
    const string MatPath = "Assets/Materials/VertexColorLit.mat";

    // ---------------------------------------------------------------- JSON
    public static object ParseJson(string s) { int i = 0; return JVal(s, ref i); }
    static void Ws(string s, ref int i) { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
    static object JVal(string s, ref int i)
    {
        Ws(s, ref i);
        char c = s[i];
        if (c == '{')
        {
            var d = new Dictionary<string, object>(); i++;
            Ws(s, ref i); if (s[i] == '}') { i++; return d; }
            while (true)
            {
                Ws(s, ref i); string k = (string)JVal(s, ref i); Ws(s, ref i); i++; // :
                d[k] = JVal(s, ref i); Ws(s, ref i);
                if (s[i] == ',') { i++; continue; }
                i++; return d;
            }
        }
        if (c == '[')
        {
            var l = new List<object>(); i++;
            Ws(s, ref i); if (s[i] == ']') { i++; return l; }
            while (true)
            {
                l.Add(JVal(s, ref i)); Ws(s, ref i);
                if (s[i] == ',') { i++; continue; }
                i++; return l;
            }
        }
        if (c == '"')
        {
            var sb = new StringBuilder(); i++;
            while (s[i] != '"')
            {
                if (s[i] == '\\') { i++; char e = s[i]; if (e == 'n') sb.Append('\n'); else if (e == 'u') { sb.Append((char)Convert.ToInt32(s.Substring(i + 1, 4), 16)); i += 4; } else sb.Append(e); }
                else sb.Append(s[i]);
                i++;
            }
            i++; return sb.ToString();
        }
        if (s.Substring(i).StartsWith("true")) { i += 4; return true; }
        if (s.Substring(i, 5) == "false") { i += 5; return false; }
        if (s.Substring(i, 4) == "null") { i += 4; return null; }
        int st = i;
        while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
        return double.Parse(s.Substring(st, i - st), System.Globalization.CultureInfo.InvariantCulture);
    }
    static Dictionary<string, object> D(object o) { return (Dictionary<string, object>)o; }
    static List<object> L(object o) { return (List<object>)o; }
    static int I(object o) { return (int)(double)o; }
    static float F(object o) { return (float)(double)o; }

    class Gltf
    {
        public Dictionary<string, object> j; public byte[] bin;
        public Gltf(string path)
        {
            j = D(ParseJson(File.ReadAllText(path)));
            string uri = (string)D(L(j["buffers"])[0])["uri"];
            bin = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(path), uri));
        }
        // Đọc accessor thành mảng float (đã normalize nếu cần), trả về số thành phần
        public float[] Read(int acc, out int comps, out int count)
        {
            var a = D(L(j["accessors"])[acc]);
            var bv = D(L(j["bufferViews"])[I(a["bufferView"])]);
            int off = (bv.ContainsKey("byteOffset") ? I(bv["byteOffset"]) : 0) + (a.ContainsKey("byteOffset") ? I(a["byteOffset"]) : 0);
            string type = (string)a["type"];
            comps = type == "SCALAR" ? 1 : type == "VEC2" ? 2 : type == "VEC3" ? 3 : 4;
            int ct = I(a["componentType"]);
            int csize = (ct == 5126 || ct == 5125) ? 4 : (ct == 5123 || ct == 5122) ? 2 : 1;
            int stride = bv.ContainsKey("byteStride") ? I(bv["byteStride"]) : comps * csize;
            bool norm = a.ContainsKey("normalized") && (bool)a["normalized"];
            count = I(a["count"]);
            var r = new float[count * comps];
            for (int e = 0; e < count; e++)
                for (int c = 0; c < comps; c++)
                {
                    int p = off + e * stride + c * csize; float v;
                    switch (ct)
                    {
                        case 5126: v = BitConverter.ToSingle(bin, p); break;
                        case 5125: v = BitConverter.ToUInt32(bin, p); break;
                        case 5123: v = BitConverter.ToUInt16(bin, p); if (norm) v /= 65535f; break;
                        case 5121: v = bin[p]; if (norm) v /= 255f; break;
                        default: v = 0; break;
                    }
                    r[e * comps + c] = v;
                }
            return r;
        }
    }

    // ---------------------------------------------------------------- Shared
    static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/'); string cur = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = cur + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]);
            cur = next;
        }
    }
    static Material GetMat()
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(MatPath);
        if (m != null) return m;
        EnsureFolder("Assets/Materials");
        m = new Material(Shader.Find("Playable/VertexColorLit"));
        AssetDatabase.CreateAsset(m, MatPath);
        return m;
    }
    static void SaveMesh(Mesh m, string path)
    {
        // ghi đè qua Mesh API (CopySerialized không cập nhật buffer GPU; xóa/tạo lại làm đứt tham chiếu)
        var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (old == null) { AssetDatabase.CreateAsset(m, path); return; }
        old.Clear();
        old.indexFormat = m.indexFormat;
        old.vertices = m.vertices; old.normals = m.normals; old.colors = m.colors; old.uv = m.uv;
        old.triangles = m.triangles;
        old.RecalculateBounds();
        EditorUtility.SetDirty(old);
    }
    static Mesh LoadMesh(string path) { return AssetDatabase.LoadAssetAtPath<Mesh>(path); }

    // ---------------------------------------------------------------- Castle voxelize
    public const float Fine = 0.1f;
    static long Key(int x, int y, int z) { return ((long)(x + 4096) << 26) | ((long)(y + 4096) << 13) | (long)(z + 4096); }
    static void Unkey(long k, out int x, out int y, out int z) { x = (int)((k >> 26) & 8191) - 4096; y = (int)((k >> 13) & 8191) - 4096; z = (int)(k & 8191) - 4096; }

    // trả về dictionary fine cell -> (r,g,b,count)
    static Dictionary<long, Vector4> VoxelizeFine()
    {
        var g = new Gltf(CastleSrc + "scene.gltf");
        var tex = new Texture2D(2, 2);
        tex.LoadImage(File.ReadAllBytes(CastleSrc + "textures/defaultMat_baseColor.jpeg"));
        var px = tex.GetPixels32(); int tw = tex.width, th = tex.height;
        UnityEngine.Object.DestroyImmediate(tex);
        var cells = new Dictionary<long, Vector4>();
        foreach (var mo in L(g.j["meshes"]))
            foreach (var po in L(D(mo)["primitives"]))
            {
                var at = D(D(po)["attributes"]); int c, n;
                float[] P = g.Read(I(at["POSITION"]), out c, out n);
                float[] N = g.Read(I(at["NORMAL"]), out c, out n);
                float[] T = g.Read(I(at["TEXCOORD_0"]), out c, out n);
                float[] X = g.Read(I(D(po)["indices"]), out c, out n);
                for (int t = 0; t < n; t += 3)
                {
                    int a = (int)X[t], b = (int)X[t + 1], d = (int)X[t + 2];
                    // glTF (x,y,z) -> node matrix + x-flip -> Unity raw (y, z, -x)
                    Vector3 p0 = new Vector3(P[a * 3 + 1], P[a * 3 + 2], -P[a * 3]);
                    Vector3 p1 = new Vector3(P[b * 3 + 1], P[b * 3 + 2], -P[b * 3]);
                    Vector3 p2 = new Vector3(P[d * 3 + 1], P[d * 3 + 2], -P[d * 3]);
                    Vector3 nn = new Vector3(N[a * 3 + 1], N[a * 3 + 2], -N[a * 3]);
                    Vector2 u0 = new Vector2(T[a * 2], T[a * 2 + 1]), u1 = new Vector2(T[b * 2], T[b * 2 + 1]), u2 = new Vector2(T[d * 2], T[d * 2 + 1]);
                    float me = Mathf.Max((p1 - p0).magnitude, Mathf.Max((p2 - p0).magnitude, (p2 - p1).magnitude));
                    int s = Mathf.Clamp(Mathf.CeilToInt(me / Fine * 1.5f), 1, 40);
                    for (int i = 0; i < s; i++)
                        for (int k = 0; k < s - i; k++)
                        {
                            float fu = (i + 0.33f) / s, fv = (k + 0.33f) / s;
                            Vector3 p = p0 + fu * (p1 - p0) + fv * (p2 - p0) - nn * (Fine * 0.5f);
                            Vector2 uv = u0 + fu * (u1 - u0) + fv * (u2 - u0);
                            int ix = Mathf.FloorToInt(p.x / Fine), iy = Mathf.FloorToInt(p.y / Fine), iz = Mathf.FloorToInt(p.z / Fine);
                            int tx = Mathf.Clamp((int)(Mathf.Repeat(uv.x, 1f) * tw), 0, tw - 1);
                            int ty = Mathf.Clamp((int)((1f - Mathf.Repeat(uv.y, 1f)) * th), 0, th - 1);
                            Color32 col = px[ty * tw + tx];
                            long key = Key(ix, iy, iz);
                            Vector4 v; cells.TryGetValue(key, out v);
                            // atlas gốc nhiều texel đen (đệm) -> gần như bỏ qua khi lấy trung bình màu
                            float wgt = (col.r + col.g + col.b < 60) ? 0.01f : 1f;
                            v.x += col.r * wgt; v.y += col.g * wgt; v.z += col.b * wgt; v.w += wgt;
                            cells[key] = v;
                        }
                }
            }
        return cells;
    }

    static Dictionary<long, Color> Downsample(Dictionary<long, Vector4> fine, int k, int minFine)
    {
        var acc = new Dictionary<long, Vector4>(); var cnt = new Dictionary<long, int>();
        foreach (var kv in fine)
        {
            int x, y, z; Unkey(kv.Key, out x, out y, out z);
            long ck = Key(Mathf.FloorToInt(x / (float)k), Mathf.FloorToInt(y / (float)k), Mathf.FloorToInt(z / (float)k));
            Vector4 v; acc.TryGetValue(ck, out v);
            Vector4 f = kv.Value;
            v += new Vector4(f.x / f.w, f.y / f.w, f.z / f.w, 1);
            acc[ck] = v;
        }
        var res = new Dictionary<long, Color>();
        foreach (var kv in acc)
            if (kv.Value.w >= minFine)
                res[kv.Key] = Brighten(new Color(kv.Value.x / kv.Value.w / 255f, kv.Value.y / kv.Value.w / 255f, kv.Value.z / kv.Value.w / 255f, 1));
        return res;
    }

    // texture gốc bake tối -> kéo sáng theo kênh lớn nhất, giữ tông màu, tăng bão hòa nhẹ
    static Color Brighten(Color c)
    {
        float m = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
        float gain = Mathf.Clamp(0.62f / Mathf.Max(m, 0.02f), 1f, 6f);
        c = c * gain;
        c = new Color(0.05f + c.r * 0.95f, 0.05f + c.g * 0.95f, 0.05f + c.b * 0.95f, 1); // nâng nhẹ vùng tối
        float avg = (c.r + c.g + c.b) / 3f;
        c = Color.LerpUnclamped(new Color(avg, avg, avg), c, 1.2f);
        c.r = Mathf.Clamp01(c.r); c.g = Mathf.Clamp01(c.g); c.b = Mathf.Clamp01(c.b); c.a = 1;
        return c;
    }

    [MenuItem("Tools/Playable/Monster/Castle Stats")]
    static void CastleStatsMenu() { Debug.Log("[Baker] " + CastleStats()); }

    public static string CastleStats()
    {
        var fine = VoxelizeFine();
        var sb = new StringBuilder();
        sb.AppendLine("fine cells " + fine.Count);
        foreach (int k in new[] { 2, 3, 4 })
        {
            var cs = Downsample(fine, k, Mathf.Max(1, k * k / 3));
            int minx = 9999, maxx = -9999, miny = 9999, maxy = -9999, minz = 9999, maxz = -9999, faces = 0;
            var hist = new Dictionary<int, int>();
            foreach (var kv in cs)
            {
                int x, y, z; Unkey(kv.Key, out x, out y, out z);
                minx = Math.Min(minx, x); maxx = Math.Max(maxx, x); miny = Math.Min(miny, y); maxy = Math.Max(maxy, y); minz = Math.Min(minz, z); maxz = Math.Max(maxz, z);
                int hv; hist.TryGetValue(y, out hv); hist[y] = hv + 1;
                for (int f = 0; f < 6; f++) if (!cs.ContainsKey(Key(x + Dx[f], y + Dy[f], z + Dz[f]))) faces++;
            }
            sb.AppendLine("k=" + k + " cells=" + cs.Count + " faces=" + faces + " x[" + minx + "," + maxx + "] y[" + miny + "," + maxy + "] z[" + minz + "," + maxz + "]");
            if (k == 3) { var ys = new List<int>(hist.Keys); ys.Sort(); foreach (var y in ys) sb.Append(y + ":" + hist[y] + " "); sb.AppendLine(); }
        }
        return sb.ToString();
    }

    static readonly int[] Dx = { 1, -1, 0, 0, 0, 0 }, Dy = { 0, 0, 1, -1, 0, 0 }, Dz = { 0, 0, 0, 0, 1, -1 };
    // 4 góc mỗi mặt (cube [0,1]); cross(b-a,c-a) = pháp tuyến ngoài
    static readonly Vector3[][] FaceCorners = {
        new[]{ new Vector3(1,0,0), new Vector3(1,1,0), new Vector3(1,1,1), new Vector3(1,0,1) },
        new[]{ new Vector3(0,0,1), new Vector3(0,1,1), new Vector3(0,1,0), new Vector3(0,0,0) },
        new[]{ new Vector3(0,1,0), new Vector3(0,1,1), new Vector3(1,1,1), new Vector3(1,1,0) },
        new[]{ new Vector3(0,0,0), new Vector3(1,0,0), new Vector3(1,0,1), new Vector3(0,0,1) },
        new[]{ new Vector3(1,0,1), new Vector3(1,1,1), new Vector3(0,1,1), new Vector3(0,0,1) },
        new[]{ new Vector3(0,0,0), new Vector3(0,1,0), new Vector3(1,1,0), new Vector3(1,0,0) },
    };

    public const int CastleK = 3, RegionCount = 7, DebrisColors = 6;
    public static bool UseOriginalMesh = true; // true: dùng đúng mesh + texture của map gốc
    public const float GroundKeepY = 5.2f;      // tam giác thấp hơn mức này thuộc nền (không phá)
    public const float GroundSurfaceY = 4.3f;   // mặt sân trong thành (đo bằng raycast)
    public const float CapY = 0.9f;             // lớp đáy che bên trong khối đất rỗng
    const string CastleTex = OutCastle + "/Castle_BaseColor.jpg";
    const string CastleMatPath = "Assets/Materials/CastleUnlit.mat";

    static Material GetCastleMat()
    {
        if (!File.Exists(CastleTex))
        {
            File.Copy(CastleSrc + "textures/defaultMat_baseColor.jpeg", CastleTex);
            AssetDatabase.ImportAsset(CastleTex, ImportAssetOptions.ForceSynchronousImport);
        }
        var ti = (TextureImporter)AssetImporter.GetAtPath(CastleTex);
        ti.filterMode = FilterMode.Point;          // sampler gốc là NEAREST
        ti.maxTextureSize = 4096;
        ti.mipmapEnabled = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.textureCompression = TextureImporterCompression.Compressed;
        ti.SaveAndReimport();
        var m = AssetDatabase.LoadAssetAtPath<Material>(CastleMatPath);
        if (m == null)
        {
            EnsureFolder("Assets/Materials");
            m = new Material(Shader.Find("Playable/UnlitTexture"));
            AssetDatabase.CreateAsset(m, CastleMatPath);
        }
        // ưu tiên bản 2k đã lấp viền đen (Luna thu nhỏ/mipmap bản gốc làm map tối sì)
        var tex2k = AssetDatabase.LoadAssetAtPath<Texture2D>(OutCastle + "/Castle_BaseColor_2k.jpg");
        m.mainTexture = tex2k != null ? tex2k : AssetDatabase.LoadAssetAtPath<Texture2D>(CastleTex);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Mesh MakeMesh(string name, List<Vector3> v, List<Vector2> uv, List<int> t, Vector3 offset, List<Color> colors = null)
    {
        var vs = new Vector3[v.Count]; for (int i = 0; i < vs.Length; i++) vs[i] = v[i] - offset;
        var m = new Mesh(); m.name = name;
        if (vs.Length > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        m.vertices = vs;
        if (colors != null) m.SetColors(colors); else m.SetUVs(0, uv);
        m.SetTriangles(t, 0); m.RecalculateBounds();
        return m;
    }

    public static bool UseVertexColor = true; // true: map dùng màu đỉnh, không texture (Luna làm tối atlas)
    const string CastleVCMatPath = "Assets/Materials/CastleVertexColor.mat";

    static Material GetCastleVCMat()
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(CastleVCMatPath);
        if (m == null)
        {
            EnsureFolder("Assets/Materials");
            m = new Material(Shader.Find("Playable/UnlitVertexColor"));
            AssetDatabase.CreateAsset(m, CastleVCMatPath);
        }
        return m;
    }

    static Color SampleTex(Color32[] px, int tw, int th, Vector2 uv)
    {
        int x = Mathf.Clamp((int)(uv.x * tw), 0, tw - 1), y = Mathf.Clamp((int)(uv.y * th), 0, th - 1);
        return px[y * tw + x];
    }

    // Màu mỗi đỉnh = texel tại UV đỉnh lùi vào tâm tam giác 35% (tránh viền đen của atlas); đen thì lấy tâm
    static List<Color> BakeVertexColors(List<Vector2> uv, List<int> tri, Color32[] px, int tw, int th)
    {
        var cols = new Color[uv.Count]; var set = new bool[uv.Count];
        for (int k = 0; k < tri.Count; k += 3)
        {
            Vector2 c = (uv[tri[k]] + uv[tri[k + 1]] + uv[tri[k + 2]]) / 3f;
            Color cc = SampleTex(px, tw, th, c);
            for (int q = 0; q < 3; q++)
            {
                int vi = tri[k + q];
                if (set[vi]) continue;
                Color s = SampleTex(px, tw, th, Vector2.Lerp(uv[vi], c, 0.35f));
                if (s.r + s.g + s.b < 0.12f) s = cc;
                s.a = 1f; cols[vi] = s; set[vi] = true;
            }
        }
        return new List<Color>(cols);
    }

    // Cắt mesh gốc theo vùng: slot 0 = nền, slot r+1 = vùng r. Toạ độ: castle-local (đơn vị = 1 voxel 0.3 raw).
    public const int ChunkSize = 3; // cạnh khối phá (đơn vị map)

    // ---- Bỏ mặt khuất theo camera cố định của game (MonsterGame.UpdateCamera) ----
    public static bool CullBackfaces = true;
    static readonly Vector3 GameCamDir = new Vector3(0.65f, 0.85f, -0.55f); // = MonsterGame.camDir
    const float GameCamDist = 62f, GameCamPortraitMul = 1.3f, GameCamHeight = 4f;
    static List<Vector3> camSamples;
    public static int culled;

    // Các vị trí camera có thể có: tâm nhìn = lerp(tâm map, vị trí quái, 0.45) + cao; quái đi khắp map; dọc/ngang; có rung
    static void BuildCamSamples()
    {
        camSamples = new List<Vector3>();
        Vector3 d = GameCamDir.normalized;
        foreach (float mul in new[] { 1f, GameCamPortraitMul })
            for (int ix = -1; ix <= 1; ix++)
                for (int iz = -1; iz <= 1; iz++)
                    foreach (float my in new[] { 4f, 20f })
                    {
                        Vector3 mon = new Vector3(ix * 20f, my, iz * 18f);
                        Vector3 focus = Vector3.Lerp(Vector3.zero, mon, 0.45f) + Vector3.up * GameCamHeight;
                        camSamples.Add(focus + d * GameCamDist * mul);
                    }
        // camera hiện tại: luôn nhìn giữa map (cao 6), khoảng cách tự vừa khung 50..130 theo tỉ lệ màn hình
        foreach (float dist in new[] { 50f, 60f, 80f, 100f, 130f })
            camSamples.Add(Vector3.up * 6f + d * dist);
    }

    static bool VisibleFromAnyCamera(Vector3 n, Vector3 c)
    {
        foreach (var cp in camSamples)
            if (Vector3.Dot(n, cp - c) > 0f) return true;
        return false;
    }

    // Cắt mesh gốc thành nền (slot 0) + các khối lưới ChunkSize (slot 1 + chunk)
    static void SplitChunks(Dictionary<long, int> regionOf, Vector3 origin, int gx0, int gz0, int cw, int ch, out List<Vector3>[] V, out List<Vector2>[] U, out List<int>[] T)
    {
        float cs = Fine * CastleK;
        int slots = 1 + cw * ch;
        BuildCamSamples(); culled = 0;
        V = new List<Vector3>[slots]; U = new List<Vector2>[slots]; T = new List<int>[slots];
        for (int s = 0; s < slots; s++) { V[s] = new List<Vector3>(); U[s] = new List<Vector2>(); T[s] = new List<int>(); }
        var g = new Gltf(CastleSrc + "scene.gltf");
        foreach (var mo in L(g.j["meshes"]))
            foreach (var po in L(D(mo)["primitives"]))
            {
                var at = D(D(po)["attributes"]); int c, n, ni;
                float[] P = g.Read(I(at["POSITION"]), out c, out n);
                float[] N = g.Read(I(at["NORMAL"]), out c, out n);
                float[] TX = g.Read(I(at["TEXCOORD_0"]), out c, out n);
                float[] X = g.Read(I(D(po)["indices"]), out c, out ni);
                var map = new Dictionary<long, int>();
                for (int t = 0; t < ni; t += 3)
                {
                    int a = (int)X[t], b = (int)X[t + 1], d = (int)X[t + 2];
                    Vector3 p0 = new Vector3(P[a * 3 + 1], P[a * 3 + 2], -P[a * 3]);
                    Vector3 p1 = new Vector3(P[b * 3 + 1], P[b * 3 + 2], -P[b * 3]);
                    Vector3 p2 = new Vector3(P[d * 3 + 1], P[d * 3 + 2], -P[d * 3]);
                    Vector3 nn = new Vector3(N[a * 3 + 1], N[a * 3 + 2], -N[a * 3]);
                    Vector3 cen = (p0 + p1 + p2) / 3f;
                    // Bỏ mặt quay lưng với MỌI vị trí camera có thể có (camera game hướng cố định) -> không bao giờ thấy
                    if (CullBackfaces)
                    {
                        Vector3 w0 = p0 / cs - origin, w1 = p1 / cs - origin, w2 = p2 / cs - origin;
                        Vector3 fn = Vector3.Cross(w2 - w0, w1 - w0); // thứ tự Unity (a, d, b)
                        if (fn.sqrMagnitude > 1e-12f && !VisibleFromAnyCamera(fn, (w0 + w1 + w2) / 3f)) { culled++; continue; }
                    }
                    float maxY = Mathf.Max(p0.y, Mathf.Max(p1.y, p2.y)) / cs - origin.y;
                    bool ground = maxY <= GroundKeepY;
                    if (!ground)
                    {
                        Vector3 q = (cen - nn * 0.05f) / cs;
                        int rr;
                        if (regionOf.TryGetValue(Key(Mathf.FloorToInt(q.x), Mathf.FloorToInt(q.y), Mathf.FloorToInt(q.z)), out rr)) ground = rr < 0;
                    }
                    int slot = 0;
                    if (!ground)
                    {
                        Vector3 w = cen / cs - origin;
                        int cx = Mathf.Clamp(Mathf.FloorToInt((w.x - gx0) / ChunkSize), 0, cw - 1);
                        int cz = Mathf.Clamp(Mathf.FloorToInt((w.z - gz0) / ChunkSize), 0, ch - 1);
                        slot = 1 + cz * cw + cx;
                    }
                    int[] ids = { a, d, b };
                    foreach (int vi in ids)
                    {
                        long key = ((long)slot << 32) | (uint)vi;
                        int nv;
                        if (!map.TryGetValue(key, out nv))
                        {
                            nv = V[slot].Count; map[key] = nv;
                            V[slot].Add(new Vector3(P[vi * 3 + 1], P[vi * 3 + 2], -P[vi * 3]) / cs - origin);
                            U[slot].Add(new Vector2(TX[vi * 2], 1f - TX[vi * 2 + 1]));
                        }
                        T[slot].Add(nv);
                    }
                }
            }
    }

    static void BakeChunks(Dictionary<long, Color> cells, Dictionary<long, int> regionOf, Vector3 origin, int minx, int maxx, int minz, int maxz)
    {
        EnsureFolder(OutCastle);
        EnsureFolder(OutCastle + "/Chunks");
        var mat = GetMat();
        var castleMat = UseVertexColor ? GetCastleVCMat() : GetCastleMat();
        float mapX0 = minx - origin.x, mapX1 = maxx + 1 - origin.x, mapZ0 = minz - origin.z, mapZ1 = maxz + 1 - origin.z;
        int gx0 = Mathf.FloorToInt(mapX0), gz0 = Mathf.FloorToInt(mapZ0);
        int gw = Mathf.CeilToInt(mapX1) - gx0, gh = Mathf.CeilToInt(mapZ1) - gz0;
        int cw = (gw + ChunkSize - 1) / ChunkSize, ch = (gh + ChunkSize - 1) / ChunkSize;
        List<Vector3>[] OV; List<Vector2>[] OU; List<int>[] OT;
        SplitChunks(regionOf, origin, gx0, gz0, cw, ch, out OV, out OU, out OT);
        // màu đỉnh lấy mẫu từ texture gốc (bỏ texture khỏi build)
        List<Color>[] OC = null;
        if (UseVertexColor)
        {
            var t0 = new Texture2D(2, 2); t0.LoadImage(File.ReadAllBytes(CastleSrc + "textures/defaultMat_baseColor.jpeg"));
            var pxA = t0.GetPixels32(); int twA = t0.width, thA = t0.height; UnityEngine.Object.DestroyImmediate(t0);
            OC = new List<Color>[OV.Length];
            for (int s = 0; s < OV.Length; s++) OC[s] = BakeVertexColors(OU[s], OT[s], pxA, twA, thA);
        }

        var root = new GameObject("Castle");
        var cd = root.AddComponent<CastleDestruction>();
        cd.debrisMaterial = mat;
        cd.groundHeight = GroundSurfaceY;
        cd.mapHalfExtents = new Vector2((mapX1 - mapX0) * 0.5f, (mapZ1 - mapZ0) * 0.5f);

        // màu mảnh vụn: lấy ngẫu nhiên từ voxel của map
        var rnd = new System.Random(11);
        var allCols = new List<Color>(cells.Values);
        var debris = new string[DebrisColors];
        for (int c = 0; c < DebrisColors; c++)
        {
            debris[c] = OutCastle + "/Debris_" + c + ".asset";
            SaveMesh(CubeMesh("Debris_" + c, allCols[rnd.Next(allCols.Count)], 1f), debris[c]);
        }

        SaveMesh(MakeMesh("Castle_Ground", OV[0], OU[0], OT[0], Vector3.zero, OC != null ? OC[0] : null), OutCastle + "/Castle_Ground.asset");
        var gGo = new GameObject("Ground"); gGo.transform.SetParent(root.transform, false);
        gGo.AddComponent<MeshFilter>();
        gGo.AddComponent<MeshRenderer>().sharedMaterial = castleMat;

        SaveMesh(CubeMesh("Castle_Cap", new Color(0.33f, 0.24f, 0.16f), 1f), OutCastle + "/Castle_Cap.asset");
        var capGo = new GameObject("Cap"); capGo.transform.SetParent(root.transform, false);
        capGo.transform.localPosition = new Vector3((mapX0 + mapX1) * 0.5f, CapY - 0.1f, (mapZ0 + mapZ1) * 0.5f);
        capGo.transform.localScale = new Vector3(mapX1 - mapX0 - 2.4f, 0.2f, mapZ1 - mapZ0 - 2.4f);
        capGo.AddComponent<MeshFilter>();
        capGo.AddComponent<MeshRenderer>().sharedMaterial = mat;

        var chunks = new List<CastleRegion>(); var chunkPaths = new List<string>();
        int totalTris = 0;
        for (int cz = 0; cz < ch; cz++)
            for (int cx = 0; cx < cw; cx++)
            {
                int slot = 1 + cz * cw + cx;
                if (OT[slot].Count < 30) continue; // khối rỗng
                totalTris += OT[slot].Count / 3;
                float maxY = 0; foreach (var v in OV[slot]) maxY = Mathf.Max(maxY, v.y);
                Vector3 piv = new Vector3(gx0 + (cx + 0.5f) * ChunkSize, GroundTop + 1, gz0 + (cz + 0.5f) * ChunkSize);
                string mp = OutCastle + "/Chunks/C_" + cx + "_" + cz + ".asset";
                SaveMesh(MakeMesh("C_" + cx + "_" + cz, OV[slot], OU[slot], OT[slot], piv, OC != null ? OC[slot] : null), mp);
                var go = new GameObject("Chunk_" + cx + "_" + cz); go.transform.SetParent(root.transform, false);
                go.transform.localPosition = piv;
                go.AddComponent<MeshFilter>();
                go.AddComponent<MeshRenderer>().sharedMaterial = castleMat;
                var cr = go.AddComponent<CastleRegion>();
                cr.height = Mathf.Max(1f, maxY - piv.y);
                cr.size = new Vector3(ChunkSize, cr.height, ChunkSize);
                chunks.Add(cr); chunkPaths.Add(mp);
            }
        cd.regions = chunks.ToArray();
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(OutCastle, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        // gán mesh sau khi asset đã import (tránh tham chiếu null)
        gGo.GetComponent<MeshFilter>().sharedMesh = LoadMesh(OutCastle + "/Castle_Ground.asset");
        capGo.GetComponent<MeshFilter>().sharedMesh = LoadMesh(OutCastle + "/Castle_Cap.asset");
        var dm = new Mesh[DebrisColors]; for (int c = 0; c < DebrisColors; c++) dm[c] = LoadMesh(debris[c]);
        for (int i = 0; i < chunks.Count; i++)
        {
            chunks[i].GetComponent<MeshFilter>().sharedMesh = LoadMesh(chunkPaths[i]);
            chunks[i].debrisMeshes = dm;
        }

        // heightmap: nền + công trình (max) + khối sở hữu ô
        int n = gw * gh;
        var hm = new float[2 * n];
        var owner = new int[n];
        for (int i = 0; i < n; i++) { hm[i] = -1f; hm[n + i] = -1f; owner[i] = -1; }
        var gcol = gGo.AddComponent<MeshCollider>();
        Physics.SyncTransforms();
        for (int z = 0; z < gh; z++) for (int x = 0; x < gw; x++) hm[z * gw + x] = CellTop(gcol, root.transform, gx0 + x, gz0 + z);
        UnityEngine.Object.DestroyImmediate(gcol);
        for (int i = 0; i < chunks.Count; i++)
        {
            var col = chunks[i].gameObject.AddComponent<MeshCollider>();
            Physics.SyncTransforms();
            Vector3 lp = chunks[i].transform.localPosition;
            int x0 = Mathf.FloorToInt(lp.x - ChunkSize * 0.5f) - gx0 - 1, z0 = Mathf.FloorToInt(lp.z - ChunkSize * 0.5f) - gz0 - 1;
            for (int z = z0; z < z0 + ChunkSize + 2; z++)
                for (int x = x0; x < x0 + ChunkSize + 2; x++)
                {
                    if (x < 0 || z < 0 || x >= gw || z >= gh) continue;
                    float h = CellTop(col, root.transform, gx0 + x, gz0 + z);
                    if (h > hm[n + z * gw + x]) { hm[n + z * gw + x] = h; owner[z * gw + x] = i; }
                }
            UnityEngine.Object.DestroyImmediate(col);
        }
        cd.heights = hm; cd.cellOwner = owner; cd.gridW = gw; cd.gridH = gh; cd.gridMin = new Vector2(gx0, gz0);

        // Nền đổ nát mỗi khối: thấp hơn mặt đất quanh đó ~0.4 (lún nhẹ), màu lấy từ texture khu đó
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(CastleSrc + "textures/defaultMat_baseColor.jpeg"));
        var px = tex.GetPixels32(); int tw = tex.width, th = tex.height; UnityEngine.Object.DestroyImmediate(tex);
        var rubblePaths = new List<string>();
        var rr = new System.Random(5);
        for (int i = 0; i < chunks.Count; i++)
        {
            Vector3 lp = chunks[i].transform.localPosition;
            int x0 = Mathf.FloorToInt(lp.x - ChunkSize * 0.5f) - gx0, z0 = Mathf.FloorToInt(lp.z - ChunkSize * 0.5f) - gz0;
            float minTop = float.MaxValue;
            // mặt đất = điểm thấp nhất trong vùng rộng quanh khối (nhà lấy theo sân bên cạnh, đồi vẫn cao)
            for (int z = z0 - 3; z < z0 + ChunkSize + 3; z++)
                for (int x = x0 - 3; x < x0 + ChunkSize + 3; x++)
                {
                    if (x < 0 || z < 0 || x >= gw || z >= gh) continue;
                    float top = Mathf.Max(hm[z * gw + x], hm[n + z * gw + x]);
                    if (top > 0f && top < minTop) minTop = top;
                }
            if (minTop == float.MaxValue) minTop = GroundSurfaceY;
            float floor = Mathf.Max(GroundSurfaceY, minTop - 0.4f);
            chunks[i].floorHeight = floor;

            // màu: trung bình texel ở các tam giác hướng lên của khối
            int slotIdx = 1 + (Mathf.FloorToInt((lp.z - gz0) / ChunkSize)) * cw + Mathf.FloorToInt((lp.x - gx0) / ChunkSize);
            var vv = OV[slotIdx]; var uu = OU[slotIdx]; var tt = OT[slotIdx];
            Color sum = Color.black; int cnt = 0;
            for (int k = 0; k < tt.Count; k += 3)
            {
                Vector3 nrm = Vector3.Cross(vv[tt[k + 1]] - vv[tt[k]], vv[tt[k + 2]] - vv[tt[k]]);
                if (nrm.sqrMagnitude < 1e-8f || Mathf.Abs(nrm.normalized.y) < 0.7f) continue;
                Vector2 uv = (uu[tt[k]] + uu[tt[k + 1]] + uu[tt[k + 2]]) / 3f;
                Color32 c32 = px[Mathf.Clamp((int)(uv.y * th), 0, th - 1) * tw + Mathf.Clamp((int)(uv.x * tw), 0, tw - 1)];
                if (c32.r + c32.g + c32.b < 60) continue;
                sum += (Color)c32; cnt++;
            }
            Color baseCol = cnt > 0 ? sum / cnt : new Color(0.45f, 0.4f, 0.35f);
            baseCol = Color.Lerp(baseCol, new Color(0.42f, 0.36f, 0.3f), 0.35f) * 0.85f; baseCol.a = 1;

            // 3x3 cột đổ nát cao thấp lệch nhau, kéo xuống sâu để che hố bên dưới
            var v = new List<Vector3>(); var nr = new List<Vector3>(); var col = new List<Color>(); var tri = new List<int>();
            for (int gz = 0; gz < ChunkSize; gz++)
                for (int gx = 0; gx < ChunkSize; gx++)
                {
                    float top = floor + (float)rr.NextDouble() * 0.45f - 0.15f;
                    Color c = baseCol * (0.85f + (float)rr.NextDouble() * 0.3f); c.a = 1;
                    Vector3 o = new Vector3(lp.x - ChunkSize * 0.5f + gx, CapY, lp.z - ChunkSize * 0.5f + gz);
                    Vector3 sz = new Vector3(1f, top - CapY, 1f);
                    for (int f = 0; f < 6; f++)
                    {
                        int b0 = v.Count;
                        for (int q = 0; q < 4; q++) { v.Add(o + Vector3.Scale(FaceCorners[f][q], sz)); nr.Add(new Vector3(Dx[f], Dy[f], Dz[f])); col.Add(c); }
                        tri.Add(b0); tri.Add(b0 + 1); tri.Add(b0 + 2); tri.Add(b0); tri.Add(b0 + 2); tri.Add(b0 + 3);
                    }
                }
            var rm = new Mesh(); rm.name = "R_" + i; rm.SetVertices(v); rm.SetNormals(nr); rm.SetColors(col); rm.SetTriangles(tri, 0); rm.RecalculateBounds();
            string rp = OutCastle + "/Chunks/Rubble_" + i + ".asset";
            SaveMesh(rm, rp); rubblePaths.Add(rp);
            var rgo = new GameObject("Rubble_" + i); rgo.transform.SetParent(root.transform, false);
            rgo.AddComponent<MeshFilter>(); rgo.AddComponent<MeshRenderer>().sharedMaterial = mat;
            chunks[i].rubble = rgo;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(OutCastle + "/Chunks", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        for (int i = 0; i < chunks.Count; i++)
        {
            chunks[i].rubble.GetComponent<MeshFilter>().sharedMesh = LoadMesh(rubblePaths[i]);
            chunks[i].rubble.SetActive(false);
        }
        // import lại có thể làm rơi tham chiếu mesh khối -> gán lại
        for (int i = 0; i < chunks.Count; i++) chunks[i].GetComponent<MeshFilter>().sharedMesh = LoadMesh(chunkPaths[i]);

        cd.enabled = true;
        PrefabUtility.SaveAsPrefabAsset(root, OutCastle + "/Castle.prefab");
        UnityEngine.Object.DestroyImmediate(root);
        Debug.Log("[Baker] chunks=" + chunks.Count + " (" + cw + "x" + ch + ") tris=" + totalTris + " groundTris=" + OT[0].Count / 3 + " culledBackfaces=" + culled);
    }

    static float CellTop(Collider col, Transform root, int x, int z)
    {
        float best = -1f;
        for (int q = 0; q < 4; q++)
        {
            Vector3 o = root.TransformPoint(new Vector3(x + 0.25f + (q % 2) * 0.5f, 80f, z + 0.25f + (q / 2) * 0.5f));
            RaycastHit hit;
            if (col.Raycast(new Ray(o, Vector3.down), out hit, 200f)) best = Mathf.Max(best, hit.point.y - root.position.y);
        }
        return best;
    }

    static void SplitOriginal(Dictionary<long, int> regionOf, Vector3 origin, Vector2[] cent, out List<Vector3>[] V, out List<Vector2>[] U, out List<int>[] T)
    {
        float cs = Fine * CastleK;
        int slots = RegionCount + 1;
        V = new List<Vector3>[slots]; U = new List<Vector2>[slots]; T = new List<int>[slots];
        for (int s = 0; s < slots; s++) { V[s] = new List<Vector3>(); U[s] = new List<Vector2>(); T[s] = new List<int>(); }
        var g = new Gltf(CastleSrc + "scene.gltf");
        foreach (var mo in L(g.j["meshes"]))
            foreach (var po in L(D(mo)["primitives"]))
            {
                var at = D(D(po)["attributes"]); int c, n, ni;
                float[] P = g.Read(I(at["POSITION"]), out c, out n);
                float[] N = g.Read(I(at["NORMAL"]), out c, out n);
                float[] TX = g.Read(I(at["TEXCOORD_0"]), out c, out n);
                float[] X = g.Read(I(D(po)["indices"]), out c, out ni);
                var map = new int[slots][];
                for (int s = 0; s < slots; s++) { map[s] = new int[n]; for (int i = 0; i < n; i++) map[s][i] = -1; }
                for (int t = 0; t < ni; t += 3)
                {
                    int a = (int)X[t], b = (int)X[t + 1], d = (int)X[t + 2];
                    Vector3 p0 = new Vector3(P[a * 3 + 1], P[a * 3 + 2], -P[a * 3]);
                    Vector3 p1 = new Vector3(P[b * 3 + 1], P[b * 3 + 2], -P[b * 3]);
                    Vector3 p2 = new Vector3(P[d * 3 + 1], P[d * 3 + 2], -P[d * 3]);
                    Vector3 nn = new Vector3(N[a * 3 + 1], N[a * 3 + 2], -N[a * 3]);
                    Vector3 cen = (p0 + p1 + p2) / 3f;
                    int slot = -1;
                    // mọi thứ thấp hơn mặt sân (đất, chân tường) giữ ở nền -> đập không thủng đáy
                    float maxY = Mathf.Max(p0.y, Mathf.Max(p1.y, p2.y)) / cs - origin.y;
                    if (maxY <= GroundKeepY) slot = 0;
                    if (slot < 0)
                    foreach (float back in new[] { 0.05f, 0.15f, -0.05f })
                    {
                        Vector3 q = (cen - nn * back) / cs;
                        int rr;
                        if (regionOf.TryGetValue(Key(Mathf.FloorToInt(q.x), Mathf.FloorToInt(q.y), Mathf.FloorToInt(q.z)), out rr)) { slot = rr + 1; break; }
                    }
                    if (slot < 0)
                    {
                        Vector3 q = cen / cs - origin;
                        if (q.y <= GroundTop + 1) slot = 0;
                        else
                        {
                            int best = 0; float bd = float.MaxValue;
                            for (int r = 0; r < RegionCount; r++) { float dd = (new Vector2(q.x, q.z) - cent[r]).sqrMagnitude; if (dd < bd) { bd = dd; best = r; } }
                            slot = best + 1;
                        }
                    }
                    // giữ winding gốc của glTF sau phép đổi trục có định thức -1 -> đảo thứ tự
                    int[] ids = { a, d, b };
                    foreach (int vi in ids)
                    {
                        int ni2 = map[slot][vi];
                        if (ni2 < 0)
                        {
                            ni2 = V[slot].Count; map[slot][vi] = ni2;
                            V[slot].Add(new Vector3(P[vi * 3 + 1], P[vi * 3 + 2], -P[vi * 3]) / cs - origin);
                            U[slot].Add(new Vector2(TX[vi * 2], 1f - TX[vi * 2 + 1]));
                        }
                        T[slot].Add(ni2);
                    }
                }
            }
    }

    static Mesh BuildVoxelMesh(string name, List<long> cells, Dictionary<long, Color> all, Dictionary<long, int> regionOf, bool forceTop, Vector3 origin)
    {
        var v = new List<Vector3>(); var nrm = new List<Vector3>(); var col = new List<Color>(); var tri = new List<int>();
        var rnd = new System.Random(name.GetHashCode());
        foreach (long k in cells)
        {
            int x, y, z; Unkey(k, out x, out y, out z);
            int myR = regionOf[k];
            Color c = all[k] * (0.93f + (float)rnd.NextDouble() * 0.14f); c.a = 1;
            for (int f = 0; f < 6; f++)
            {
                long nk = Key(x + Dx[f], y + Dy[f], z + Dz[f]);
                int nr;
                bool show = !regionOf.TryGetValue(nk, out nr) || (nr != myR && nr != -1) || (forceTop && f == 2);
                if (!show) continue;
                int b = v.Count;
                for (int q = 0; q < 4; q++) { v.Add(new Vector3(x, y, z) + FaceCorners[f][q] - origin); nrm.Add(new Vector3(Dx[f], Dy[f], Dz[f])); col.Add(c); }
                tri.Add(b); tri.Add(b + 1); tri.Add(b + 2); tri.Add(b); tri.Add(b + 2); tri.Add(b + 3);
            }
        }
        var m = new Mesh(); m.name = name;
        if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        m.SetVertices(v); m.SetNormals(nrm); m.SetColors(col); m.SetTriangles(tri, 0); m.RecalculateBounds();
        return m;
    }

    static Mesh CubeMesh(string name, Color c, float size)
    {
        var v = new List<Vector3>(); var nrm = new List<Vector3>(); var col = new List<Color>(); var tri = new List<int>();
        for (int f = 0; f < 6; f++)
        {
            int b = v.Count;
            for (int q = 0; q < 4; q++) { v.Add((FaceCorners[f][q] - Vector3.one * 0.5f) * size); nrm.Add(new Vector3(Dx[f], Dy[f], Dz[f])); col.Add(c); }
            tri.Add(b); tri.Add(b + 1); tri.Add(b + 2); tri.Add(b); tri.Add(b + 2); tri.Add(b + 3);
        }
        var m = new Mesh(); m.name = name; m.SetVertices(v); m.SetNormals(nrm); m.SetColors(col); m.SetTriangles(tri, 0); m.RecalculateBounds();
        return m;
    }

    [MenuItem("Tools/Playable/Monster/1 Bake Castle")]
    public static void BakeCastle()
    {
        var cells = Downsample(VoxelizeFine(), CastleK, 3);
        int minx = 9999, maxx = -9999, miny = 9999, minz = 9999, maxz = -9999;
        foreach (var k in cells.Keys) { int x, y, z; Unkey(k, out x, out y, out z); minx = Math.Min(minx, x); maxx = Math.Max(maxx, x); miny = Math.Min(miny, y); minz = Math.Min(minz, z); maxz = Math.Max(maxz, z); }
        Vector3 origin = new Vector3((minx + maxx + 1) * 0.5f, miny, (minz + maxz + 1) * 0.5f);

        var ground = new List<long>(); var build = new List<long>();
        var regionOf = new Dictionary<long, int>();
        foreach (var k in cells.Keys) { int x, y, z; Unkey(k, out x, out y, out z); if (y - miny <= GroundTop) { ground.Add(k); regionOf[k] = -1; } else build.Add(k); }

        // k-means theo mặt phẳng xz
        var pts = new Vector2[build.Count];
        for (int i = 0; i < build.Count; i++) { int x, y, z; Unkey(build[i], out x, out y, out z); pts[i] = new Vector2(x + 0.5f - origin.x, z + 0.5f - origin.z); }
        var cent = new Vector2[RegionCount];
        int first = 0; for (int i = 1; i < pts.Length; i++) if (pts[i].y < pts[first].y) first = i;
        cent[0] = pts[first];
        for (int r = 1; r < RegionCount; r++)
        {
            int best = 0; float bd = -1;
            for (int i = 0; i < pts.Length; i++) { float md = float.MaxValue; for (int q = 0; q < r; q++) md = Mathf.Min(md, (pts[i] - cent[q]).sqrMagnitude); if (md > bd) { bd = md; best = i; } }
            cent[r] = pts[best];
        }
        var asg = new int[pts.Length];
        for (int it = 0; it < 30; it++)
        {
            var sum = new Vector2[RegionCount]; var cnt = new int[RegionCount];
            for (int i = 0; i < pts.Length; i++)
            {
                int best = 0; float bd = float.MaxValue;
                for (int r = 0; r < RegionCount; r++) { float d = (pts[i] - cent[r]).sqrMagnitude; if (d < bd) { bd = d; best = r; } }
                asg[i] = best; sum[best] += pts[i]; cnt[best]++;
            }
            for (int r = 0; r < RegionCount; r++) if (cnt[r] > 0) cent[r] = sum[r] / cnt[r];
        }
        // thứ tự: vùng gần phía trước (z nhỏ) trước, rồi láng giềng gần nhất
        var order = new List<int>(); var used = new bool[RegionCount];
        // vùng đầu tiên = vùng gần chỗ quái đứng nhất
        int cur = 0; for (int r = 1; r < RegionCount; r++) if ((cent[r] - MonsterStart).sqrMagnitude < (cent[cur] - MonsterStart).sqrMagnitude) cur = r;
        while (order.Count < RegionCount)
        {
            order.Add(cur); used[cur] = true;
            int nb = -1; float nd = float.MaxValue;
            for (int r = 0; r < RegionCount; r++) if (!used[r]) { float d = (cent[r] - cent[cur]).sqrMagnitude; if (d < nd) { nd = d; nb = r; } }
            if (nb < 0) break; cur = nb;
        }
        var rank = new int[RegionCount]; for (int i = 0; i < order.Count; i++) rank[order[i]] = i;
        var regCells = new List<long>[RegionCount];
        for (int r = 0; r < RegionCount; r++) regCells[r] = new List<long>();
        for (int i = 0; i < build.Count; i++) { int r = rank[asg[i]]; regionOf[build[i]] = r; regCells[r].Add(build[i]); }

        if (UseOriginalMesh)
        {
            BakeChunks(cells, regionOf, origin, minx, maxx, minz, maxz);
            return;
        }

        EnsureFolder(OutCastle);
        var mat = GetMat();
        var root = new GameObject("Castle");
        var cd = root.AddComponent<CastleDestruction>();
        cd.debrisMaterial = mat;
        cd.groundHeight = UseOriginalMesh ? GroundSurfaceY : GroundTop + 1;
        float mapX0 = minx - origin.x, mapX1 = maxx + 1 - origin.x, mapZ0 = minz - origin.z, mapZ1 = maxz + 1 - origin.z;
        cd.mapHalfExtents = new Vector2((mapX1 - mapX0) * 0.5f, (mapZ1 - mapZ0) * 0.5f);

        // lớp đáy che bên trong khối đất rỗng: vùng vỡ không nhìn thủng xuống dưới
        SaveMesh(CubeMesh("Castle_Cap", new Color(0.33f, 0.24f, 0.16f), 1f), OutCastle + "/Castle_Cap.asset");
        var capGo = new GameObject("Cap"); capGo.transform.SetParent(root.transform, false);
        capGo.transform.localPosition = new Vector3((mapX0 + mapX1) * 0.5f, CapY - 0.1f, (mapZ0 + mapZ1) * 0.5f);
        capGo.transform.localScale = new Vector3(mapX1 - mapX0 - 2.4f, 0.2f, mapZ1 - mapZ0 - 2.4f);
        capGo.AddComponent<MeshFilter>();
        capGo.AddComponent<MeshRenderer>().sharedMaterial = mat;

        // Dùng geometry + texture GỐC của map, chỉ cắt theo vùng (vùng lấy từ voxel)
        List<Vector3>[] OV = null; List<Vector2>[] OU = null; List<int>[] OT = null;
        Material castleMat = mat;
        if (UseOriginalMesh)
        {
            var centRanked = new Vector2[RegionCount];
            for (int i = 0; i < RegionCount; i++) centRanked[rank[i]] = cent[i];
            SplitOriginal(regionOf, origin, centRanked, out OV, out OU, out OT);
            castleMat = GetCastleMat();
        }
        var gm = UseOriginalMesh ? MakeMesh("Castle_Ground", OV[0], OU[0], OT[0], Vector3.zero) : BuildVoxelMesh("Castle_Ground", ground, cells, regionOf, false, origin);
        SaveMesh(gm, OutCastle + "/Castle_Ground.asset");
        var gGo = new GameObject("Ground"); gGo.transform.SetParent(root.transform, false);
        gGo.AddComponent<MeshFilter>().sharedMesh = LoadMesh(OutCastle + "/Castle_Ground.asset");
        gGo.AddComponent<MeshRenderer>().sharedMaterial = castleMat;

        var regs = new CastleRegion[RegionCount];
        var log = new StringBuilder("[Baker] castle ground faces=" + gm.vertexCount / 4);
        var rnd = new System.Random(11);
        for (int r = 0; r < RegionCount; r++)
        {
            var list = regCells[r];
            float rx0 = 9999, rx1 = -9999, rz0 = 9999, rz1 = -9999, ry1 = 0;
            foreach (var k in list) { int x, y, z; Unkey(k, out x, out y, out z); rx0 = Math.Min(rx0, x); rx1 = Math.Max(rx1, x + 1); rz0 = Math.Min(rz0, z); rz1 = Math.Max(rz1, z + 1); ry1 = Math.Max(ry1, y + 1); }
            Vector3 piv = new Vector3((rx0 + rx1) * 0.5f, origin.y + GroundTop + 1, (rz0 + rz1) * 0.5f);
            string mp = OutCastle + "/Castle_R" + r + ".asset";
            var rm = UseOriginalMesh ? MakeMesh("Castle_R" + r, OV[r + 1], OU[r + 1], OT[r + 1], piv - origin) : BuildVoxelMesh("Castle_R" + r, list, cells, regionOf, false, piv);
            SaveMesh(rm, mp);
            var go = new GameObject("Region_" + r); go.transform.SetParent(root.transform, false);
            go.transform.localPosition = piv - origin;
            go.AddComponent<MeshFilter>().sharedMesh = LoadMesh(mp);
            go.AddComponent<MeshRenderer>().sharedMaterial = castleMat;
            var cr = go.AddComponent<CastleRegion>();
            cr.size = new Vector3(rx1 - rx0, ry1 - piv.y, rz1 - rz0);
            cr.height = ry1 - piv.y;
            cr.debrisMeshes = new Mesh[DebrisColors];
            for (int c = 0; c < DebrisColors; c++)
            {
                Color col = cells[list[rnd.Next(list.Count)]];
                string dp = OutCastle + "/Debris_R" + r + "_" + c + ".asset";
                SaveMesh(CubeMesh("Debris_R" + r + "_" + c, col, 1f), dp);
                cr.debrisMeshes[c] = LoadMesh(dp);
            }
            regs[r] = cr;
            log.Append(" | R" + r + " cells=" + list.Count + " faces=" + rm.vertexCount / 4 + " c=" + (piv - origin) + " h=" + cr.height);
        }
        cd.regions = regs;
        AssetDatabase.SaveAssets();
        // ép import lại để tham chiếu mesh trong prefab không bị null
        AssetDatabase.ImportAsset(OutCastle, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        // gán lại mesh sau khi asset đã ghi xuống đĩa
        gGo.GetComponent<MeshFilter>().sharedMesh = LoadMesh(OutCastle + "/Castle_Ground.asset");
        for (int r = 0; r < RegionCount; r++)
        {
            regs[r].GetComponent<MeshFilter>().sharedMesh = LoadMesh(OutCastle + "/Castle_R" + r + ".asset");
            for (int c = 0; c < DebrisColors; c++) regs[r].debrisMeshes[c] = LoadMesh(OutCastle + "/Debris_R" + r + "_" + c + ".asset");
        }
        capGo.GetComponent<MeshFilter>().sharedMesh = LoadMesh(OutCastle + "/Castle_Cap.asset");

        // heightmap theo từng slot (nền + 7 vùng) bằng raycast lên từng collider tạm
        int gx0 = Mathf.FloorToInt(mapX0), gz0 = Mathf.FloorToInt(mapZ0);
        int gw = Mathf.CeilToInt(mapX1) - gx0, gh = Mathf.CeilToInt(mapZ1) - gz0;
        var slotsGo = new GameObject[RegionCount + 1];
        slotsGo[0] = gGo; for (int r = 0; r < RegionCount; r++) slotsGo[r + 1] = regs[r].gameObject;
        var hm = new float[(RegionCount + 1) * gw * gh];
        for (int s = 0; s <= RegionCount; s++)
        {
            var col = slotsGo[s].AddComponent<MeshCollider>();
            Physics.SyncTransforms();
            for (int z = 0; z < gh; z++)
                for (int x = 0; x < gw; x++)
                {
                    // lấy cao nhất trong 4 điểm của ô
                    float best = -1f;
                    for (int q = 0; q < 4; q++)
                    {
                        Vector3 o = root.transform.TransformPoint(new Vector3(gx0 + x + 0.25f + (q % 2) * 0.5f, 80f, gz0 + z + 0.25f + (q / 2) * 0.5f));
                        RaycastHit hit;
                        if (col.Raycast(new Ray(o, Vector3.down), out hit, 200f)) best = Mathf.Max(best, hit.point.y - root.transform.position.y);
                    }
                    hm[s * gw * gh + z * gw + x] = best;
                }
            UnityEngine.Object.DestroyImmediate(col);
        }
        cd.heights = hm; cd.gridW = gw; cd.gridH = gh; cd.gridMin = new Vector2(gx0, gz0);
        cd.enabled = true; // từng bị lưu ở trạng thái tắt -> vùng không sụp
        PrefabUtility.SaveAsPrefabAsset(root, OutCastle + "/Castle.prefab");
        UnityEngine.Object.DestroyImmediate(root);
        Debug.Log(log.ToString());
    }

    // ---------------------------------------------------------------- Monster
    public const float MonsterHeight = 12f;          // cỡ tháp trái của keep (vòng đỏ ảnh tham chiếu)
    public const int GroundTop = 4;                  // các lớp voxel <= này là nền đất không phá
    public static readonly Vector2 MonsterStart = new Vector2(-10f, -2f); // sân bên trái tháp chính (theo góc camera), nền y=5

    [MenuItem("Tools/Playable/Monster/2 Build Monster")]
    public static void BuildMonster()
    {
        var g = new Gltf(MonsterSrc);
        var nodes = L(g.j["nodes"]);
        var parent = new int[nodes.Count]; for (int i = 0; i < parent.Length; i++) parent[i] = -1;
        var local = new Matrix4x4[nodes.Count];
        for (int i = 0; i < nodes.Count; i++)
        {
            var n = D(nodes[i]);
            if (n.ContainsKey("children")) foreach (var c in L(n["children"])) parent[I(c)] = i;
            Vector3 t = Vector3.zero; Quaternion q = Quaternion.identity; Vector3 s = Vector3.one;
            if (n.ContainsKey("translation")) { var a = L(n["translation"]); t = new Vector3(F(a[0]), F(a[1]), F(a[2])); }
            if (n.ContainsKey("rotation")) { var a = L(n["rotation"]); q = new Quaternion(F(a[0]), F(a[1]), F(a[2]), F(a[3])); }
            if (n.ContainsKey("scale")) { var a = L(n["scale"]); s = new Vector3(F(a[0]), F(a[1]), F(a[2])); }
            local[i] = Matrix4x4.TRS(t, q, s);
        }
        Func<string, Vector3> boneWorld = name =>
        {
            int idx = -1; for (int i = 0; i < nodes.Count; i++) if ((string)D(nodes[i])["name"] == name) idx = i;
            Matrix4x4 m = local[idx]; int p = parent[idx];
            while (p >= 0) { m = local[p] * m; p = parent[p]; }
            Vector3 w = m.MultiplyPoint3x4(Vector3.zero);
            return new Vector3(-w.x, w.y, w.z);
        };
        Vector3 hips = boneWorld("Hips"), neck = boneWorld("Head"), shL = boneWorld("UpperArm.L"), shR = boneWorld("UpperArm.R"), hipL = boneWorld("UpperLeg.L"), hipR = boneWorld("UpperLeg.R");

        EnsureFolder(OutMonster);
        var mat = GetMat();
        var meshes = L(g.j["meshes"]);
        float minY = float.MaxValue, maxY = float.MinValue; float teethZ = 0;
        var built = new Dictionary<string, Mesh>();
        foreach (var mo in meshes)
        {
            string mname = ((string)D(mo)["name"]).Replace(".001", "");
            var v = new List<Vector3>(); var nr = new List<Vector3>(); var col = new List<Color>(); var tri = new List<int>();
            foreach (var po in L(D(mo)["primitives"]))
            {
                var at = D(D(po)["attributes"]); int c, n, cc, cn;
                float[] P = g.Read(I(at["POSITION"]), out c, out n);
                float[] N = g.Read(I(at["NORMAL"]), out c, out n);
                float[] C = at.ContainsKey("COLOR_0") ? g.Read(I(at["COLOR_0"]), out cc, out cn) : null; cc = C != null ? C.Length / n : 0;
                float[] X = g.Read(I(D(po)["indices"]), out c, out cn);
                int b = v.Count;
                for (int i = 0; i < n; i++)
                {
                    v.Add(new Vector3(-P[i * 3], P[i * 3 + 1], P[i * 3 + 2]));
                    nr.Add(new Vector3(-N[i * 3], N[i * 3 + 1], N[i * 3 + 2]));
                    Color lc = C != null ? new Color(C[i * cc], C[i * cc + 1], C[i * cc + 2], 1) : Color.white;
                    col.Add(lc.gamma);
                    minY = Mathf.Min(minY, P[i * 3 + 1]); maxY = Mathf.Max(maxY, P[i * 3 + 1]);
                    if (mname == "Teeth") teethZ += P[i * 3 + 2] / n;
                }
                for (int i = 0; i < cn; i += 3) { tri.Add(b + (int)X[i]); tri.Add(b + (int)X[i + 2]); tri.Add(b + (int)X[i + 1]); }
            }
            var m = new Mesh(); m.name = "Monster_" + mname.Replace(" ", "");
            m.SetVertices(v); m.SetNormals(nr); m.SetColors(col); m.SetTriangles(tri, 0); m.RecalculateBounds();
            built[mname] = m;
        }

        var root = new GameObject("Monster");
        Func<string, Transform, Vector3, Vector3, Transform> pivot = (nm, par, worldPos, parentWorld) =>
        {
            var t = new GameObject(nm).transform; t.SetParent(par, false); t.localPosition = worldPos - parentWorld; return t;
        };
        Action<string, Transform, Vector3> attach = (mname, par, pivotWorld) =>
        {
            var m = built[mname];
            var vs = m.vertices; for (int i = 0; i < vs.Length; i++) vs[i] -= pivotWorld + new Vector3(0, minY, 0) * 0; m.vertices = vs; m.RecalculateBounds();
            string p = OutMonster + "/" + m.name + ".asset"; SaveMesh(m, p);
            var go = new GameObject(mname); go.transform.SetParent(par, false);
            go.AddComponent<MeshFilter>().sharedMesh = LoadMesh(p);
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        };
        Vector3 feet = new Vector3(0, minY, 0);
        var model = new GameObject("Model").transform; model.SetParent(root.transform, false); model.localPosition = -feet;
        var body = pivot("Body", model, hips, Vector3.zero);
        var head = pivot("Head", body, neck, hips);
        var armL = pivot("ArmL", body, shL, hips);
        var armR = pivot("ArmR", body, shR, hips);
        var legL = pivot("LegL", model, hipL, Vector3.zero);
        var legR = pivot("LegR", model, hipR, Vector3.zero);
        attach("Torso", body, hips);
        attach("Head and mouth", head, neck);
        attach("Teeth", head, neck);
        attach("Left arm", armL, shL);
        attach("Right arm", armR, shR);
        attach("Left leg", legL, hipL);
        attach("Right leg", legR, hipR);
        float sc = MonsterHeight / (maxY - minY);
        root.transform.localScale = Vector3.one * sc;
        var rig = root.AddComponent<MonsterRig>();
        rig.body = body; rig.head = head; rig.armL = armL; rig.armR = armR; rig.legL = legL; rig.legR = legR;
        AssetDatabase.SaveAssets();
        PrefabUtility.SaveAsPrefabAsset(root, OutMonster + "/Monster.prefab");
        UnityEngine.Object.DestroyImmediate(root);
        Debug.Log("[Baker] monster rawH=" + (maxY - minY) + " scale=" + sc + " teethZ=" + teethZ + " shL=" + shL + " hips=" + hips);
    }

    // ---------------------------------------------------------------- Scene
    [MenuItem("Tools/Playable/Monster/3 Build Scene")]
    public static void BuildScene()
    {
        var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        foreach (var n in new[] { "Castle", "Monster", "Grass", "GameManager", "Canvas", "EventSystem" })
        {
            var o = GameObject.Find(n); if (o != null) UnityEngine.Object.DestroyImmediate(o);
        }
        var mat = GetMat();
        var castle = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(OutCastle + "/Castle.prefab"));
        castle.transform.position = Vector3.zero;
        var monster = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(OutMonster + "/Monster.prefab"));
        // chọn chỗ đứng trống (bàn chân không đè lên nhà) gần MonsterStart, theo heightmap
        var cdz = castle.GetComponent<CastleDestruction>();
        Vector3 best = new Vector3(MonsterStart.x, 0, MonsterStart.y); float bestScore = float.MaxValue;
        for (float dx = -6; dx <= 6; dx += 0.5f)
            for (float dz = -6; dz <= 6; dz += 0.5f)
            {
                Vector3 p = new Vector3(MonsterStart.x + dx, 0, MonsterStart.y + dz);
                float h = 0;
                for (float ox = -2f; ox <= 2f; ox += 1f)
                    for (float oz = -2f; oz <= 2f; oz += 1f) h = Mathf.Max(h, cdz.HeightAt(p + new Vector3(ox, 0, oz)));
                float score = h * 10f + (dx * dx + dz * dz) * 0.05f;
                if (score < bestScore) { bestScore = score; best = new Vector3(p.x, h, p.z); }
            }
        monster.transform.position = best;
        Debug.Log("[Baker] monster spot " + best);

        var cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.8f, 1f);
        cam.fieldOfView = 50; cam.nearClipPlane = 0.5f; cam.farClipPlane = 600;
        // đặt sẵn camera giống runtime (MonsterGame.UpdateCamera, landscape) để chụp ở Edit mode đúng góc
        Vector3 camDir = new Vector3(0.65f, 0.85f, -0.55f).normalized;
        Vector3 focus = Vector3.up * 6f; // map luôn ở chính giữa (giống MonsterGame.UpdateCamera)
        cam.transform.position = focus + camDir * 60f;
        cam.transform.rotation = Quaternion.LookRotation(-camDir, Vector3.up);

        // UI
        var font = AssetDatabase.LoadAssetAtPath<Font>(ApplyGameFont.FontPath); // font game (FFF Forward)
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = 0.5f;
        Func<string, Transform, RectTransform> rt = (nm, par) => { var t = new GameObject(nm, typeof(RectTransform)).GetComponent<RectTransform>(); t.SetParent(par, false); return t; };

        var bar = rt("ProgressBar", canvasGo.transform);
        bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 1f); bar.pivot = new Vector2(0.5f, 1f);
        bar.anchoredPosition = new Vector2(0, -180); // tránh tai thỏ (notch) bar.sizeDelta = new Vector2(600, 75); // tỉ lệ 8:1 như ảnh 1024x128
        var bg = bar.gameObject.AddComponent<UnityEngine.UI.Image>(); bg.raycastTarget = false;
        bg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/ProgressBg.png");
        // thanh xanh cùng khung với nền (ảnh vẽ sẵn để chồng khít), lấp đầy theo fillAmount
        var fill = rt("Fill", bar); fill.anchorMin = Vector2.zero; fill.anchorMax = Vector2.one; fill.offsetMin = Vector2.zero; fill.offsetMax = Vector2.zero;
        var fi = fill.gameObject.AddComponent<UnityEngine.UI.Image>(); fi.raycastTarget = false;
        fi.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/ProgressFill.png");
        fi.type = UnityEngine.UI.Image.Type.Filled; fi.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
        fi.fillOrigin = (int)UnityEngine.UI.Image.OriginHorizontal.Left; fi.fillAmount = 0f;

        // bàn tay tutorial: chỉ vào map, đầu ngón trỏ là pivot
        var hand = rt("TutorialHand", canvasGo.transform);
        hand.anchorMin = hand.anchorMax = Vector2.zero; hand.sizeDelta = new Vector2(164, 192); hand.pivot = new Vector2(0.36f, 0.98f);
        var hi = hand.gameObject.AddComponent<UnityEngine.UI.Image>(); hi.raycastTarget = false;
        hi.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Hand.png");

        var tut = rt("Tutorial", canvasGo.transform);
        tut.anchorMin = tut.anchorMax = new Vector2(0.5f, 0.22f); tut.sizeDelta = new Vector2(900, 160);
        for (int i = 0; i < 2; i++)
        {
            var tt = rt(i == 0 ? "Shadow" : "Label", tut); tt.anchorMin = Vector2.zero; tt.anchorMax = Vector2.one; tt.offsetMin = tt.offsetMax = Vector2.zero;
            if (i == 0) tt.anchoredPosition = new Vector2(5, -6);
            var tx = tt.gameObject.AddComponent<UnityEngine.UI.Text>();
            tx.font = font; tx.fontSize = 64; tx.fontStyle = FontStyle.Bold; tx.alignment = TextAnchor.MiddleCenter; tx.raycastTarget = false;
            tx.horizontalOverflow = HorizontalWrapMode.Overflow; tx.text = "TAP A HOUSE\nTO DESTROY IT!"; tx.verticalOverflow = VerticalWrapMode.Overflow; tx.lineSpacing = 1.1f;
            tx.color = i == 0 ? new Color(0.25f, 0.05f, 0.15f, 0.9f) : Color.white;
        }

        // End card: nền tối + tiêu đề + ảnh + nút Play Now (khối nội dung tự co theo màn hình ở MonsterGame)
        var endPanel = rt("EndCard", canvasGo.transform); endPanel.anchorMin = Vector2.zero; endPanel.anchorMax = Vector2.one; endPanel.offsetMin = endPanel.offsetMax = Vector2.zero;
        var dim = endPanel.gameObject.AddComponent<UnityEngine.UI.Image>(); dim.color = new Color(0.04f, 0.02f, 0.08f, 0.72f); dim.raycastTarget = false;
        var endContent = rt("Content", endPanel); endContent.anchorMin = endContent.anchorMax = new Vector2(0.5f, 0.5f); endContent.sizeDelta = new Vector2(760, 1180);
        for (int i = 0; i < 2; i++)
        {
            var tt = rt(i == 0 ? "TitleShadow" : "Title", endContent); tt.anchorMin = tt.anchorMax = new Vector2(0.5f, 1f); tt.pivot = new Vector2(0.5f, 1f);
            tt.sizeDelta = new Vector2(1000, 150); tt.anchoredPosition = i == 0 ? new Vector2(6, -6) : Vector2.zero;
            var tx = tt.gameObject.AddComponent<UnityEngine.UI.Text>();
            tx.font = font; tx.fontSize = 48; tx.fontStyle = FontStyle.Bold; tx.alignment = TextAnchor.MiddleCenter; tx.raycastTarget = false;
            tx.horizontalOverflow = HorizontalWrapMode.Overflow; tx.text = "CASTLE CRUSHED!";
            tx.color = i == 0 ? new Color(0.35f, 0.05f, 0.2f, 0.95f) : new Color(1f, 0.85f, 0.2f);
        }
        var card = rt("Card", endContent); card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f); card.sizeDelta = new Vector2(620, 640); card.anchoredPosition = new Vector2(0, 30);
        var ci2 = card.gameObject.AddComponent<UnityEngine.UI.Image>(); ci2.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/EndCard.png"); ci2.raycastTarget = false; ci2.preserveAspect = true;
        ci2.material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/EndCardRounded.mat"); // bo góc + viền + làm nét bằng shader
        var play = rt("PlayNow", endContent); play.anchorMin = play.anchorMax = new Vector2(0.5f, 0f); play.pivot = new Vector2(0.5f, 0f);
        play.sizeDelta = new Vector2(540, 179); play.anchoredPosition = new Vector2(0, 20);
        var pi = play.gameObject.AddComponent<UnityEngine.UI.Image>(); pi.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/PlayNow.png"); pi.raycastTarget = false; pi.preserveAspect = true;
        var lay = endPanel.gameObject.AddComponent<EndCardLayout>();
        lay.content = endContent; lay.card = card; lay.playNow = play;
        lay.title = (RectTransform)endContent.Find("Title"); lay.titleShadow = (RectTransform)endContent.Find("TitleShadow");
        endPanel.gameObject.SetActive(false);

        var cta = rt("CTAButton", canvasGo.transform); cta.anchorMin = Vector2.zero; cta.anchorMax = Vector2.one; cta.offsetMin = cta.offsetMax = Vector2.zero;
        var ci = cta.gameObject.AddComponent<UnityEngine.UI.Image>(); ci.color = new Color(1, 1, 1, 0);
        var btn = cta.gameObject.AddComponent<UnityEngine.UI.Button>(); btn.transition = UnityEngine.UI.Selectable.Transition.None;

        new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));

        var gmGo = new GameObject("GameManager");
        var game = gmGo.AddComponent<MonsterGame>();
        game.monster = monster.GetComponent<MonsterRig>();
        game.castle = castle.GetComponent<VoxelVillage>(); // map giờ là VoxelVillage (Tools/Playable/Monster/Import Minecraft Village)
        game.cam = cam; game.progressFill = fill; game.tutorial = tut; game.ctaButton = btn;
        game.progressFillImage = fi; game.tutorialHand = hand;
        game.sfx = gmGo.AddComponent<AudioSource>(); game.sfx.playOnAwake = false; game.sfx.spatialBlend = 0f;
        game.footstepClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_footstep.wav");
        game.smashClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_smash.wav");
        var dbg = rt("DebugText", canvasGo.transform); dbg.anchorMin = new Vector2(0, 0); dbg.anchorMax = new Vector2(1, 0); dbg.pivot = new Vector2(0.5f, 0); dbg.sizeDelta = new Vector2(-40, 160); dbg.anchoredPosition = new Vector2(0, 20);
        var dtx = dbg.gameObject.AddComponent<UnityEngine.UI.Text>(); dtx.font = font; dtx.fontSize = 30; dtx.color = new Color(1f, 0.2f, 0.2f); dtx.raycastTarget = false; dtx.alignment = TextAnchor.LowerLeft;
        dbg.gameObject.SetActive(false);
        game.debugText = dtx;
        game.bgmSource = gmGo.AddComponent<AudioSource>(); game.bgmSource.playOnAwake = false; game.bgmSource.loop = true; game.bgmSource.spatialBlend = 0f;
        game.bgmClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/bgm_dungeon_boss_30s.wav");
        game.endCard = endPanel; game.endContent = endContent; game.playNow = play; game.canvasRect = canvasGo.GetComponent<RectTransform>();

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
        Debug.Log("[Baker] scene built");
    }
}
