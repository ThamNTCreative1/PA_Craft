#if UNITY_EDITOR
// Dựng nhà mèo + cây hồng cho scene CBBW2_TutorialBuildCat thành mesh đã gộp (chỉ chạy trong Editor).
// Menu: Tools/Playable/Build Cat House. Sửa hình nhà ở Layout(), rồi chạy lại menu.
// Kết quả: CatHouse/Built (phần đã xây) + CatHouse/Missing/<NN_Loai> (mỗi object = đúng 1 block, theo thứ tự đặt).
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PlayableTools
{
    public static partial class CatHouseBuilder
    {
        static string Dir = "Assets/_Playable_/TutorialBuildCat/";   // cbbw2_v30 đổi sang thư mục riêng khi dựng (BlueHouseBuilder)
        static string MeshPrefix = "TBC_";
        const string ScenePath = "Assets/_Playable_/Scenes/CBBW2_TutorialBuildCat.unity";
        const float Cell = 0.75f;
        // tâm ô (0,0,0) của nhà, nằm trên lưới của BlockPlacer
        static readonly Vector3 Origin = new Vector3(31.725f, -7.025f, -18.225f);

        // số ô trong atlas 4x4; Glass / Tulip / Leaves dùng material riêng
        const int Pink = 0, White = 1, Black = 2, Yellow = 3, Cyan = 4, Log = 5, LogTop = 6, Glass = 100, Tulip = 101, Leaves = 102;

        static Dictionary<Vector3Int, int> cells;
        static HashSet<Vector3Int> missing;      // mọi ô còn thiếu
        static List<Vector3Int> order;           // ô người chơi đặt trước, ô tự xây sau
        static int tapCount;                     // số ô đầu của order do người chơi đặt
        const int MapLayer = 10;                 // layer của đất + thân cây trong Map
        static bool single;                      // đang dựng block mẫu: không đổ bóng góc, giữ mặt đáy
        static Vector3Int DoorCell = new Vector3Int(5, 0, 0);

        static void Set(int x, int y, int z, int type) { cells[new Vector3Int(x, y, z)] = type; }

        static void Fill(int x0, int x1, int y0, int y1, int z0, int z1, int type)
        {
            for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++) Set(x, y, z, type);
        }

        static void Clear(int x, int y, int z) { cells.Remove(new Vector3Int(x, y, z)); }

        static void Tap(int x, int y, int z)
        {
            var c = new Vector3Int(x, y, z);
            if (!cells.ContainsKey(c) || !missing.Add(c)) { Debug.LogError("[CatHouse] ô sai hoặc trùng: " + c); return; }
            order.Add(c);
        }

        static void Auto(int x0, int x1, int y0, int y1, int z0, int z1)
        {
            if (tapCount == 0) tapCount = order.Count;
            for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++)
            {
                var c = new Vector3Int(x, y, z);
                if (cells.ContainsKey(c) && missing.Add(c)) order.Add(c);
            }
        }

        // x: trái -> phải, y: dưới -> trên, z: trước (âm) -> sau
        static void Layout()
        {
            cells = new Dictionary<Vector3Int, int>();
            missing = new HashSet<Vector3Int>(); order = new List<Vector3Int>(); tapCount = 0;

            // tầng trệt hồng, rỗng bên trong
            for (int x = 0; x <= 11; x++) for (int y = 0; y <= 3; y++) for (int z = 0; z <= 5; z++)
                if (x == 0 || x == 11 || z == 0 || z == 5) Set(x, y, z, Pink);
            Fill(1, 3, 1, 2, 0, 0, Glass);
            Fill(7, 10, 1, 2, 0, 0, Glass);
            Fill(0, 0, 1, 2, 2, 3, Glass);
            Fill(11, 11, 1, 2, 2, 3, Glass);
            Clear(5, 0, 0); Clear(5, 1, 0); // chỗ cửa

            // thân mèo
            Fill(6, 11, 4, 5, 1, 5, White);
            Fill(6, 10, 6, 6, 1, 5, White);
            Fill(6, 9, 7, 7, 2, 4, White);
            Clear(11, 5, 1); Clear(11, 5, 5); Clear(10, 6, 1); Clear(10, 6, 5);
            // đuôi
            Fill(12, 12, 1, 4, 4, 4, White);
            Fill(12, 12, 1, 1, 1, 3, White);
            Set(12, 2, 1, Pink);

            // đầu, nhô ra trước 1 ô
            Fill(0, 7, 4, 8, -1, 3, White);
            for (int z = -1; z <= 3; z += 4) { Clear(0, 8, z); Clear(7, 8, z); Clear(0, 4, z); Clear(7, 4, z); }
            // mõm + mũi
            Fill(2, 5, 4, 5, -2, -2, White);
            Clear(2, 5, -2); Clear(5, 5, -2);
            Set(3, 5, -2, Pink); Set(4, 5, -2, Pink);
            // mắt: trái vàng, phải xanh
            Fill(1, 1, 6, 7, -1, -1, Yellow); Fill(2, 2, 6, 7, -1, -1, Black);
            Fill(6, 6, 6, 7, -1, -1, Cyan); Fill(5, 5, 6, 7, -1, -1, Black);
            // tai
            Fill(0, 2, 9, 9, 0, 1, White); Fill(1, 1, 10, 10, 0, 1, White); Set(1, 9, 0, Pink);
            Fill(5, 7, 9, 9, 0, 1, White); Fill(6, 6, 10, 10, 0, 1, White); Set(6, 9, 0, Pink);

            // hoa trước nhà
            Fill(1, 3, 0, 0, -1, -1, Tulip);
            Fill(8, 10, 0, 0, -1, -1, Tulip);

            // ---- phần còn thiếu: 1 ô = 1 lần chạm, theo thứ tự đặt (ô nhìn thấy từ camera) ----
            // Bước 1: 4 block hồng
            Tap(8, 3, 0); Tap(9, 3, 0); Tap(10, 3, 0); Tap(11, 3, 0);
            // đỉnh đầu + tai phải (ô đầu tiên là block trắng của Bước 2)
            Tap(5, 8, -1); Tap(6, 8, -1); Tap(7, 8, 0);
            Tap(5, 9, 0); Tap(7, 9, 0); Tap(6, 10, 0);
            // bậc thang trên lưng, từ dưới lên
            Tap(9, 5, 1); Tap(10, 5, 1); Tap(11, 5, 2); Tap(9, 6, 1); Tap(10, 6, 2); Tap(9, 7, 2);
            // đuôi
            Tap(12, 1, 1); Tap(12, 3, 4); Tap(12, 4, 4);
            order.Add(DoorCell);
            for (int x = 1; x <= 3; x++) Tap(x, 0, -1);
            for (int x = 8; x <= 10; x++) Tap(x, 0, -1);
            for (int y = 1; y <= 2; y++) for (int x = 7; x <= 10; x++) Tap(x, y, 0);
            for (int y = 0; y <= 2; y++) Tap(11, y, 0);
            Tap(12, 2, 1);
            // ô khuất phía sau: không bắt người chơi đặt, tự xây nốt lúc kết thúc
            Auto(5, 7, 8, 8, -1, 3);
            Auto(5, 7, 9, 10, 0, 1);
            missing.Remove(new Vector3Int(6, 9, 0)); order.Remove(new Vector3Int(6, 9, 0));   // lòng tai hồng xây sẵn để tai không bị hổng
            missing.Remove(new Vector3Int(6, 8, 0)); order.Remove(new Vector3Int(6, 8, 0));
            Auto(9, 11, 5, 7, 1, 5);
            Auto(12, 12, 1, 4, 1, 4);
        }

        [MenuItem("Tools/Playable/Build Cat House", false, 40)]
        public static void BuildMenu() { Debug.Log("[CatHouse] " + Build()); }

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path == BlueScene) return BuildBlue();
            if (scene.path != ScenePath) return "Mở scene " + ScenePath + " trước.";

            Material atlas = Mat("TBC_Blocks", "Stone", "tbc_atlas");
            Material glass = Mat("TBC_Glass", "Short_Grass", "tbc_glass");
            Material tulip = Mat("TBC_Tulip", "Short_Grass", "tbc_pink_tulip");
            Material leaves = Mat("TBC_PinkLeaves", "Oak_Leaves", "tbc_cherry_leaves");

            Layout();
            var old = GameObject.Find("CatHouse"); if (old != null) Object.DestroyImmediate(old);
            var root = new GameObject("CatHouse"); root.transform.position = Origin;

            var built = new List<Vector3Int>();
            foreach (var kv in cells) if (!missing.Contains(kv.Key)) built.Add(kv.Key);
            Part(root.transform, "Built", built, atlas, glass, tulip, leaves, true);
            var miss = new GameObject("Missing"); miss.transform.SetParent(root.transform, false);

            // mỗi ô = 1 BuildSpot; nối lại vào flow nếu scene đã có
            var spots = new BuildSpot[order.Count];
            for (int i = 0; i < order.Count; i++)
            {
                var c = order[i];
                BlockType type = BlockType.Door;
                if (c != DoorCell) { int t = cells[c]; type = t == Pink ? BlockType.Pink : t == Glass ? BlockType.Glass : t == Tulip ? BlockType.Tulip : BlockType.White; }
                string name = (i + 1).ToString("00") + "_" + type;
                var g = c == DoorCell ? Door(miss.transform, name) : Part(miss.transform, name, new List<Vector3Int> { c }, atlas, glass, tulip, leaves, false);
                spots[i] = g.AddComponent<BuildSpot>();
                spots[i].type = type; spots[i].auto = i >= tapCount; spots[i].cellPos = new Vector3(c.x, c.y, c.z);
            }

            // block mẫu cho lúc chơi tự do: tâm ô ở gốc, đủ 6 mặt, có collider để NPC tránh
            var house = cells;
            var tmpl = new GameObject("Templates"); tmpl.transform.SetParent(root.transform, false);
            var types = new[] { Pink, -1, Tulip, White, Glass };
            var templates = new GameObject[types.Length];
            single = true;
            for (int i = 0; i < types.Length; i++)
            {
                string name = "Block_" + (BlockType)i;
                cells = new Dictionary<Vector3Int, int>(); 
                if (types[i] >= 0) cells[Vector3Int.zero] = types[i];
                var g = types[i] < 0 ? Door(tmpl.transform, name) : Part(tmpl.transform, name, new List<Vector3Int> { Vector3Int.zero }, atlas, glass, tulip, leaves, false);
                g.transform.localPosition = Vector3.zero;
                if (types[i] >= 0 && types[i] != Tulip) { var bc = g.AddComponent<BoxCollider>(); bc.center = Vector3.zero; bc.size = Vector3.one * Cell; }
                g.SetActive(false); templates[i] = g;
            }
            single = false; cells = house;
            var flow = Object.FindFirstObjectByType<TutorialBuildFlow>();
            if (flow != null)
            {
                var fb = flow.GetComponent<FreeBuilder>(); if (fb == null) fb = flow.gameObject.AddComponent<FreeBuilder>();
                fb.origin = Origin; fb.cell = Cell; fb.builtCells = new int[built.Count * 3];
                for (int i = 0; i < built.Count; i++) { fb.builtCells[i * 3] = built[i].x; fb.builtCells[i * 3 + 1] = built[i].y; fb.builtCells[i * 3 + 2] = built[i].z; }
                fb.templates = templates;
                fb.houseLow = Vector3.zero; fb.houseHigh = new Vector3(11, 3, 5); fb.mapMask = 1 << MapLayer;
                flow.spots = spots; flow.builder = fb; flow.hero.builder = fb; flow.catCamera.builder = fb;
                foreach (var o in new Object[] { fb, flow, flow.hero, flow.catCamera }) EditorUtility.SetDirty(o);
            }

            int total = cells.Count + 2, lack = missing.Count + 2;
            string trees = Trees(atlas, glass, tulip, leaves);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            return "tổng " + total + " ô, còn thiếu " + lack + " ô (người chơi đặt " + tapCount + " block, tự xây " + (order.Count - tapCount) + "), đã xây " + Mathf.RoundToInt(100f * (total - lack) / total) + "%. " + trees;
        }

        static GameObject Door(Transform parent, string name, Material mat = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Playable_/Prefabs/Blocks/Block_Cherry_Door.prefab");
            var door = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            door.name = name; door.transform.SetParent(parent, false);
            door.transform.localPosition = new Vector3(DoorCell.x, DoorCell.y, DoorCell.z) * Cell;
            door.GetComponentInChildren<MeshRenderer>().sharedMaterial = mat != null ? mat : Mat("TBC_Door", "Short_Grass", "tbc_cherry_door");
            foreach (var c in door.GetComponentsInChildren<Collider>()) c.enabled = false;
            return door;
        }

        static string Trees(Material atlas, Material glass, Material tulip, Material leaves, string rootName = "PinkTrees")
        {
            var old = GameObject.Find(rootName); if (old != null) Object.DestroyImmediate(old);
            cells = new Dictionary<Vector3Int, int>();
            Fill(0, 0, 0, 5, 0, 0, Log);
            for (int y = 4; y <= 8; y++)
            {
                float r = y == 4 ? 2.3f : y == 8 ? 1.5f : y == 7 ? 2.3f : 3.2f;
                for (int x = -3; x <= 3; x++) for (int z = -3; z <= 3; z++)
                    if (x * x + z * z <= r * r && !cells.ContainsKey(new Vector3Int(x, y, z))) Set(x, y, z, Leaves);
            }
            var root = new GameObject(rootName);
            var a = Part(root.transform, "PinkTree_1", new List<Vector3Int>(cells.Keys), atlas, glass, tulip, leaves, false);
            a.transform.position = new Vector3(27.975f, -7.025f, -13.725f);
            AddTrunk(a); a.layer = MapLayer;
            var b = Object.Instantiate(a, root.transform); b.name = "PinkTree_2";
            b.transform.position = new Vector3(44.475f, -7.025f, -16.725f);
            b.transform.rotation = Quaternion.Euler(0, 90, 0);
            return "2 cây hồng.";
        }

        static void AddTrunk(GameObject go)
        {
            var c = go.AddComponent<BoxCollider>();
            c.center = new Vector3(0, 2 * Cell, 0); c.size = new Vector3(Cell, 5 * Cell, Cell);
        }

        // ------------------------------------------------------------------ mesh

        class Buf
        {
            public readonly List<Vector3> v = new List<Vector3>(); public readonly List<Vector2> uv = new List<Vector2>();
            public readonly List<Color32> c = new List<Color32>(); public readonly List<Vector3> n = new List<Vector3>();
            public readonly Dictionary<Material, List<int>> tris = new Dictionary<Material, List<int>>();
            public List<int> T(Material m) { List<int> l; if (!tris.TryGetValue(m, out l)) tris[m] = l = new List<int>(); return l; }
        }

        static bool Opaque(Vector3Int p)
        {
            if (single) return false;
            if (p.y < 0) return true; // mặt đất
            int t; return cells.TryGetValue(p, out t) && t < 100;
        }

        static GameObject Part(Transform parent, string name, List<Vector3Int> list, Material atlas, Material glass, Material tulip, Material leaves, bool colliders)
        {
            var own = new HashSet<Vector3Int>(list);
            var b = new Buf();
            foreach (var p in list)
            {
                int type = cells[p];
                if (type == Tulip) { Cross(b, p, tulip); continue; }
                if (type >= Fence) { Special(b, p, type, atlas); continue; }
                foreach (var d in Dirs)
                {
                    var q = p + d;
                    int qt = own.Contains(q) ? cells[q] : -1;
                    if (qt >= 0 && qt < 100) continue;         // bị block đặc cùng phần che
                    if (qt == type) continue;                  // kính-kính, lá-lá
                    if (!single && p.y == 0 && d == Vector3Int.down) continue;
                    Material m = type == Glass ? glass : type == Leaves ? leaves : atlas;
                    int tile = type == Log && d.y != 0 ? LogTop : type;
                    Face(b, p, d, m, type >= 100 ? -1 : tile);
                }
            }

            // ghi thẳng vào asset cũ (giữ GUID); không dùng CopySerialized vì GPU giữ lại dữ liệu cũ
            string path = Dir + "Meshes/" + MeshPrefix + name + ".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null) { mesh = new Mesh(); AssetDatabase.CreateAsset(mesh, path); }
            mesh.Clear(); mesh.name = MeshPrefix + name;
            mesh.SetVertices(b.v); mesh.SetUVs(0, b.uv); mesh.SetColors(b.c); mesh.SetNormals(b.n);
            var mats = new List<Material>(b.tris.Keys);
            mesh.subMeshCount = mats.Count;
            for (int i = 0; i < mats.Count; i++) mesh.SetTriangles(b.tris[mats[i]], i);
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);

            var go = new GameObject(name); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = mats.ToArray();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            if (colliders)
            {
                var c = go.AddComponent<BoxCollider>(); // chặn nhân vật đi xuyên nhà
                c.center = new Vector3(5.5f, 1.5f, 2.5f) * Cell; c.size = new Vector3(12, 4, 6) * Cell;
            }
            return go;
        }

        static readonly Vector3Int[] Dirs = { Vector3Int.right, Vector3Int.left, Vector3Int.up, Vector3Int.down, new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1) };

        static void Face(Buf b, Vector3Int p, Vector3Int d, Material m, int tile)
        {
            FaceBox(b, p, d, m, tile, -Vector3.one * 0.5f, Vector3.one * 0.5f);
        }

        // một mặt của hộp lo..hi (tính theo ô, tâm ô = 0); khối đầy đủ là -0.5..0.5
        static void FaceBox(Buf b, Vector3Int p, Vector3Int d, Material m, int tile, Vector3 lo, Vector3 hi)
        {
            Vector3 n = new Vector3(d.x, d.y, d.z);
            // trục ngang / dọc của mặt, dọc luôn hướng lên với 4 mặt bên
            Vector3 up = d.y != 0 ? Vector3.forward : Vector3.up;
            Vector3 right = Vector3.Cross(up, n) * -1f;
            float shade = d.y > 0 ? 1f : d.y < 0 ? 0.62f : d.z != 0 ? 0.92f : 0.78f;
            int s = b.v.Count;
            Vector3 center = new Vector3(p.x, p.y, p.z);
            for (int i = 0; i < 4; i++)
            {
                float sx = i == 1 || i == 2 ? 1f : -1f, sy = i >= 2 ? 1f : -1f;
                Vector3 k3 = n * 0.5f + right * sx * 0.5f + up * sy * 0.5f;
                k3 = new Vector3(k3.x < 0 ? lo.x : hi.x, k3.y < 0 ? lo.y : hi.y, k3.z < 0 ? lo.z : hi.z);
                b.v.Add((center + k3) * Cell);
                b.n.Add(n);
                Vector2 uv = new Vector2(Vector3.Dot(k3, right) + 0.5f, Vector3.Dot(k3, up) + 0.5f);
                if (tile >= 0)
                {
                    float e = 0.02f;
                    uv.x = (tile % 4 + Mathf.Lerp(e, 1 - e, uv.x)) / 4f;
                    uv.y = (3 - tile / 4 + Mathf.Lerp(e, 1 - e, uv.y)) / 4f;
                }
                b.uv.Add(uv);
                // đổ bóng góc kiểu Minecraft
                var r = Vector3Int.RoundToInt(right * sx); var u = Vector3Int.RoundToInt(up * sy);
                bool s1 = Opaque(p + d + r), s2 = Opaque(p + d + u), co = Opaque(p + d + r + u);
                int ao = s1 && s2 ? 3 : (s1 ? 1 : 0) + (s2 ? 1 : 0) + (co ? 1 : 0);
                byte k = (byte)(255 * shade * (1f - 0.13f * ao));
                b.c.Add(new Color32(k, k, k, 255));
            }
            var t = b.T(m);
            Vector3 gn = Vector3.Cross(b.v[s + 2] - b.v[s], b.v[s + 1] - b.v[s]);
            if (Vector3.Dot(gn, n) > 0) t.AddRange(new[] { s, s + 2, s + 1, s, s + 3, s + 2 });
            else t.AddRange(new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
        }

        static void Cross(Buf b, Vector3Int p, Material m)
        {
            Vector3 c = new Vector3(p.x, p.y, p.z);
            for (int k = 0; k < 2; k++)
            {
                Vector3 r = new Vector3(0.45f, 0, k == 0 ? 0.45f : -0.45f);
                int s = b.v.Count;
                Vector3[] v = { c - r + Vector3.down * 0.5f, c + r + Vector3.down * 0.5f, c + r + Vector3.up * 0.5f, c - r + Vector3.up * 0.5f };
                Vector2[] uv = { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
                for (int i = 0; i < 4; i++) { b.v.Add(v[i] * Cell); b.uv.Add(uv[i]); b.n.Add(Vector3.up); b.c.Add(new Color32(255, 255, 255, 255)); }
                // 2 mặt
                b.T(m).AddRange(new[] { s, s + 2, s + 1, s, s + 3, s + 2, s, s + 1, s + 2, s, s + 2, s + 3 });
            }
        }

        // ------------------------------------------------------------------ material

        public static Material Mat(string name, string template, string texture)
        {
            string path = Dir + "Materials/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                var src = AssetDatabase.LoadAssetAtPath<Material>("Assets/Texture/Model_3D/forest/Materials/" + template + ".mat");
                m = new Material(src) { name = name };
                AssetDatabase.CreateAsset(m, path);
            }
            string tp = Dir + "Textures/" + texture + ".png";
            var imp = (TextureImporter)AssetImporter.GetAtPath(tp);
            if (imp.filterMode != FilterMode.Point || imp.mipmapEnabled || imp.textureCompression != TextureImporterCompression.Uncompressed)
            {
                imp.filterMode = FilterMode.Point; imp.mipmapEnabled = false; imp.alphaIsTransparency = true;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.wrapMode = texture == "tbc_atlas" ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                imp.SaveAndReimport();
            }
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(tp);
            m.mainTexture = tex; if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
            m.color = Color.white;
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
#endif
