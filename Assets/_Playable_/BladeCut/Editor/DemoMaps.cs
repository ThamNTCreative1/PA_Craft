using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Playable.BladeCut.EditorTools
{
    /// <summary>
    /// Map theo bố cục của playable demo (dựng lại bằng asset trong project + texture tự sinh, không lấy asset của demo):
    ///  L1 bãi đá nứt xám + cục đá, đồi cỏ phía sau. L2 đồng cỏ, đồi đá phủ cỏ, cây, hàng hoa tím.
    ///  L3 sân thượng trắng kẻ ô xanh, nhà cao tầng gạch đỏ sẫm + nhà trắng. Trời xanh có mây (tấm nền xa, không dùng Skybox).
    ///
    /// Menu "Rebuild Demo Maps" CHỈ thay object "Environment" của từng level trong scene BladeCut đang mở
    /// (+ màu nền camera, ánh sáng) — giữ nguyên UI, nhân vật, quái và mọi chỉnh tay khác.
    /// </summary>
    public static class DemoMaps
    {
        private const string Gen = "Assets/_Playable_/BladeCut/Generated/Demo/";
        private const string GrassPath = "Assets/Epic Toon FX/Demo/Textures/grass.png";
        private const string StonePath = "Assets/Epic Toon FX/Demo/Textures/stone.png";

        private static Texture2D _cracked, _grass, _stone, _rooftop, _brick, _whiteFacade, _sky;
        private static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        [MenuItem("Tools/Blade Cut/Rebuild Demo Maps (giữ UI + nhân vật)")]
        public static void RebuildInOpenScene()
        {
            var controller = Object.FindFirstObjectByType<BladeCutController>(FindObjectsInactive.Include);
            if (controller == null) throw new InvalidOperationException("Mở scene BladeCut trước.");
            Prepare();

            var so = new SerializedObject(controller);
            SerializedProperty levels = so.FindProperty("_levels");
            for (int i = 0; i < levels.arraySize; i++)
            {
                SerializedProperty lv = levels.GetArrayElementAtIndex(i);
                var root = lv.FindPropertyRelative("Root").objectReferenceValue as GameObject;
                if (root == null) continue;
                Transform old = root.transform.Find("Environment");
                int sibling = old != null ? old.GetSiblingIndex() : 0;
                if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
                Transform env = NewEnv(root.transform);
                env.SetSiblingIndex(sibling);
                Build(i, env);
                Undo.RegisterCreatedObjectUndo(env.gameObject, "Demo Map");
                lv.FindPropertyRelative("Background").colorValue = Sky(i);
            }
            so.ApplyModifiedProperties();
            ApplyRenderSettings();
            EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);
            EditorSceneManager.SaveScene(controller.gameObject.scene);
            Debug.Log("[BladeCut] Đã thay map kiểu demo cho " + levels.arraySize + " level.");
        }

        public static void Prepare()
        {
            EnsureFolder(Gen.TrimEnd('/'));
            Cache.Clear();
            _grass = Repeat(GrassPath);
            _stone = Repeat(StonePath);
            _cracked = SaveTexture(CrackedStoneTexture(), "T_CrackedStone", TextureWrapMode.Repeat, 512);
            _rooftop = SaveTexture(RooftopTexture(), "T_RooftopGrid", TextureWrapMode.Repeat, 256);
            _brick = SaveTexture(FacadeTexture(true), "T_BrickFacade", TextureWrapMode.Repeat, 128);
            _whiteFacade = SaveTexture(FacadeTexture(false), "T_WhiteFacade", TextureWrapMode.Repeat, 128);
            _sky = SaveTexture(SkyTexture(), "T_SkyClouds", TextureWrapMode.Clamp, 512);
        }

        public static Transform NewEnv(Transform level)
        {
            Transform env = new GameObject("Environment").transform;
            env.SetParent(level, false);
            return env;
        }

        public static void Build(int level, Transform env)
        {
            if (level == 0) RockyField(env);
            else if (level == 1) GrassHills(env);
            else Rooftop(env);
        }

        /// <summary>Màu nền camera = màu chân trời của tấm trời (phòng khi lộ mép).</summary>
        public static Color Sky(int level)
        {
            return new Color32(0x9C, 0xCB, 0xEE, 0xFF);
        }

        public static void ApplyRenderSettings()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.7f);
            RenderSettings.fog = false;
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (l.type == LightType.Directional)
                {
                    l.intensity = 1f;
                    l.color = new Color(1f, 0.97f, 0.92f);
                    l.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
                }
        }

        // ------------------------------------------------------------------ Level 1

        /// <summary>Bãi đá nứt xám có các cục đá; phía sau là dãy đồi cỏ xanh.</summary>
        private static void RockyField(Transform env)
        {
            Random.InitState(11);
            SkyBackdrop(env);
            Plane(env, "Cracked Ground", new Vector3(0f, 0f, 22f), new Vector2(120f, 110f), Lit("Cracked", new Color(0.7f, 0.69f, 0.66f), _cracked, new Vector2(18f, 16f)));
            Plane(env, "Far Grass", new Vector3(0f, -0.02f, 95f), new Vector2(400f, 50f), Lit("FarGrass", new Color(0.45f, 0.78f, 0.28f), _grass, new Vector2(40f, 5f)));
            // Mép cỏ chạy ngang ngay sau bãi đá.
            Box(env, "Grass Lip", new Vector3(0f, 0f, 77.5f), new Vector3(400f, 0.35f, 1.2f), Lit("GrassLip", new Color(0.4f, 0.72f, 0.25f), _grass, new Vector2(60f, 1f)));

            // Sỏi đá dùng texture stone.png (Epic Toon FX).
            Material rock = Lit("Rock", Color.white, _stone, new Vector2(1f, 1f));
            Material hill = Lit("L1Hill", new Color(0.5f, 0.8f, 0.3f), _grass, new Vector2(8f, 4f));
            Material hillDark = Lit("L1HillDark", new Color(0.4f, 0.68f, 0.24f), _grass, new Vector2(8f, 4f));

            // Đồi cỏ thoai thoải phía sau bãi đá: 2 lớp so le (lớp sau cao hơn, tối hơn).
            float[] back = { -70f, -40f, -12f, 16f, 44f, 72f };
            for (int i = 0; i < back.Length; i++)
                Blob(env, "Hill Back " + i, new Vector3(back[i] + Random.Range(-4f, 4f), -9f, 120f + Random.Range(-6f, 6f)),
                    new Vector3(Random.Range(44f, 56f), Random.Range(22f, 28f), 34f), hillDark, Random.Range(-10f, 10f));
            float[] front = { -55f, -26f, 2f, 30f, 58f };
            for (int i = 0; i < front.Length; i++)
                Blob(env, "Hill " + i, new Vector3(front[i] + Random.Range(-4f, 4f), -7f, 98f + Random.Range(-4f, 4f)),
                    new Vector3(Random.Range(36f, 46f), Random.Range(13f, 17f), 28f), hill, Random.Range(-10f, 10f));

            // Cục đá: vài tảng lớn hai bên + rải đá nhỏ trên bãi.
            Blob(env, "Boulder Left", new Vector3(-13f, -0.6f, 16f), new Vector3(6f, 4.2f, 5f), rock, 20f);
            Blob(env, "Boulder Left Back", new Vector3(-17f, -0.6f, 34f), new Vector3(8f, 5.5f, 6f), rock, -15f);
            Blob(env, "Boulder Right", new Vector3(14f, -0.6f, 24f), new Vector3(7f, 4.8f, 5.5f), rock, 35f);
            Blob(env, "Boulder Right Back", new Vector3(10f, -0.6f, 48f), new Vector3(5f, 3.4f, 4.5f), rock, 0f);
            Blob(env, "Boulder Center Back", new Vector3(-4f, -0.6f, 58f), new Vector3(6f, 3.8f, 5f), rock, 60f);
            for (int i = 0; i < 14; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                Blob(env, "Rock " + i, new Vector3(side * Random.Range(7f, 22f), -0.2f, Random.Range(-4f, 70f)),
                    new Vector3(Random.Range(0.8f, 2.4f), Random.Range(0.6f, 1.4f), Random.Range(0.8f, 2.2f)), rock, Random.Range(0f, 360f));
            }
        }

        // ------------------------------------------------------------------ Level 2

        /// <summary>Đồng cỏ rộng; đồi đá phủ cỏ phía sau có cây; hàng hoa tím chạy ngang chân đồi.</summary>
        private static void GrassHills(Transform env)
        {
            Random.InitState(22);
            SkyBackdrop(env);
            Plane(env, "Grass Ground", new Vector3(0f, 0f, 30f), new Vector2(160f, 130f), Lit("Grass", new Color(0.55f, 0.88f, 0.34f), _grass, new Vector2(18f, 15f)));

            Material rock = Lit("HillRock", new Color(0.95f, 0.95f, 0.9f), _stone, new Vector2(4f, 3f));
            Material hillGrass = Lit("HillGrass", new Color(0.5f, 0.78f, 0.32f), _grass, new Vector2(6f, 4f));
            // Đồi: lõi đá xám, chỏm phủ cỏ — xếp so le thành dãy phía sau.
            float[] xs = { -55f, -30f, -6f, 18f, 42f, 64f };
            for (int i = 0; i < xs.Length; i++)
            {
                float w = Random.Range(30f, 42f), h = Random.Range(18f, 30f), z = Random.Range(62f, 74f);
                Blob(env, "Hill Rock " + i, new Vector3(xs[i], -h * 0.35f, z), new Vector3(w, h, 26f), rock, Random.Range(-10f, 10f));
                Blob(env, "Hill Grass " + i, new Vector3(xs[i] + Random.Range(-3f, 3f), h * 0.12f, z - 2f), new Vector3(w * 0.8f, h * 0.55f, 22f), hillGrass, Random.Range(-10f, 10f));
            }
            // Cây trên đồi + rìa đồng cỏ.
            for (int i = 0; i < 18; i++)
            {
                float x = -48f + i * 5.6f + Random.Range(-1.5f, 1.5f);
                Tree(env, "Hill Tree " + i, new Vector3(x, Random.Range(1f, 7f), 58f + Random.Range(-2f, 8f)), Random.Range(1.3f, 2f));
            }
            for (int i = 0; i < 8; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                Tree(env, "Side Tree " + i, new Vector3(side * Random.Range(15f, 24f), 0f, 4f + i * 5f), Random.Range(1.1f, 1.6f));
            }
            // Hàng hoa tím (lavender) dày ngang chân đồi.
            Material lavender = Lit("Lavender", new Color(0.72f, 0.55f, 0.95f), null, Vector2.one);
            Material lavenderDark = Lit("LavenderDark", new Color(0.58f, 0.42f, 0.85f), null, Vector2.one);
            for (int i = 0; i < 90; i++)
            {
                float x = -60f + i * 1.35f + Random.Range(-0.4f, 0.4f);
                Blob(env, "Lavender " + i, new Vector3(x, 0f, 47f + Random.Range(-1.5f, 1.5f)),
                    new Vector3(Random.Range(1.2f, 2f), Random.Range(0.7f, 1.2f), Random.Range(1f, 1.6f)), i % 3 == 0 ? lavenderDark : lavender, 0f);
            }
        }

        // ------------------------------------------------------------------ Level 3

        /// <summary>Sân thượng trắng kẻ ô xanh; nhà cao tầng gạch đỏ sẫm hai bên, nhà trắng thấp ở giữa.</summary>
        private static void Rooftop(Transform env)
        {
            Random.InitState(33);
            SkyBackdrop(env);
            Plane(env, "Rooftop", new Vector3(0f, 0f, 14f), new Vector2(60f, 50f), Lit("Rooftop", new Color(0.5f, 0.53f, 0.58f), _rooftop, new Vector2(10f, 8.33f), 0.05f));
            Box(env, "Parapet", new Vector3(0f, 0f, 39.2f), new Vector3(60f, 0.6f, 0.4f), Lit("Parapet", new Color(0.46f, 0.49f, 0.55f), null, Vector2.one));
            // Phần thân toà nhà phía dưới sân thượng (thấy được khi màn ngang / nhìn xa).
            Box(env, "Roof Building", new Vector3(0f, -40f, 14f), new Vector3(60f, 39.98f, 50f), Facade(false, 60f, 40f));

            // Hàng sau: gạch đỏ cao xen nhà trắng thấp (nhà trắng đứng ngay sau khổng lồ như demo).
            Tower(env, new Vector3(-26f, 70f), 10f, 70f, true);
            Tower(env, new Vector3(-14f, 84f), 9f, 58f, true);
            Tower(env, new Vector3(-6f, 55f), 9f, 14f, false);
            Tower(env, new Vector3(6f, 58f), 11f, 12f, false);
            Tower(env, new Vector3(16f, 76f), 10f, 52f, true);
            Tower(env, new Vector3(28f, 66f), 9f, 66f, true);
            Tower(env, new Vector3(40f, 88f), 12f, 80f, true);
            Tower(env, new Vector3(-40f, 92f), 12f, 76f, true);
            Tower(env, new Vector3(-20f, 50f), 8f, 10f, false);
            Tower(env, new Vector3(22f, 48f), 8f, 9f, false);
            // Hai bên xa.
            for (int i = 0; i < 6; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                Tower(env, new Vector3(side * Random.Range(44f, 54f), 10f + i * 10f), 11f, Random.Range(40f, 70f), i % 3 != 2);
            }
        }

        /// <summary>Toà nhà đặt chân ở mặt đất thành phố (thấp hơn sân thượng 40m); height tính từ mặt sân thượng.</summary>
        private static void Tower(Transform env, Vector3 xz, float width, float height, bool brick)
        {
            float total = height + 40f;
            Box(env, (brick ? "Brick Tower" : "White Building") + " " + xz.x, new Vector3(xz.x, -40f, xz.y), new Vector3(width, total, width),
                Facade(brick, width, total));
            Box(env, "Roof Cap " + xz.x, new Vector3(xz.x, height, xz.y), new Vector3(width + 0.4f, 0.5f, width + 0.4f),
                Lit(brick ? "BrickCap" : "WhiteCap", brick ? new Color(0.3f, 0.08f, 0.08f) : new Color(0.85f, 0.87f, 0.9f), null, Vector2.one));
        }

        // ------------------------------------------------------------------ props

        /// <summary>Tấm trời có mây đặt xa phía sau (Unlit, không dùng Skybox — tránh lỗi Luna).</summary>
        private static void SkyBackdrop(Transform env)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "Sky Backdrop";
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(env, false);
            go.transform.localPosition = new Vector3(0f, 55f, 150f);
            go.transform.localScale = new Vector3(560f, 160f, 1f);
            Renderer r = go.GetComponent<Renderer>();
            Material m;
            if (!Cache.TryGetValue("Sky", out m))
            {
                m = Asset("Sky", Shader.Find("Unlit/Texture"));
                m.mainTexture = _sky;
                EditorUtility.SetDirty(m);
                Cache["Sky"] = m;
            }
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        private static void Tree(Transform env, string name, Vector3 at, float scale)
        {
            Transform t = new GameObject(name).transform;
            t.SetParent(env, false);
            t.localPosition = at;
            t.localScale = Vector3.one * scale;
            Material trunk = Lit("Trunk", new Color(0.33f, 0.24f, 0.17f), _stone, new Vector2(1f, 2f));
            Material leaves = Lit("Leaves", new Color(0.3f, 0.55f, 0.22f), _grass, new Vector2(2f, 2f));
            Material leavesLight = Lit("LeavesLight", new Color(0.42f, 0.68f, 0.28f), _grass, new Vector2(2f, 2f));
            Prim(t, PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 1.8f, 0f), Vector3.zero, new Vector3(0.45f, 1.8f, 0.45f), trunk);
            for (int i = 0; i < 4; i++)
            {
                float a = i * 1.7f + Random.Range(0f, 0.6f);
                Vector3 p = new Vector3(Mathf.Cos(a) * 0.9f, 3.8f + Random.Range(-0.3f, 0.9f), Mathf.Sin(a) * 0.9f);
                float s = Random.Range(1.8f, 2.6f);
                Prim(t, PrimitiveType.Sphere, "Leaves " + i, p, Vector3.zero, new Vector3(s, s * 0.85f, s), i % 2 == 0 ? leaves : leavesLight);
            }
            Prim(t, PrimitiveType.Sphere, "Leaves Top", new Vector3(0f, 5.2f, 0f), Vector3.zero, new Vector3(2.2f, 2f, 2.2f), leavesLight);
        }

        private static void Plane(Transform env, string name, Vector3 center, Vector2 size, Material mat)
        {
            Box(env, name, new Vector3(center.x, -0.5f + center.y, center.z), new Vector3(size.x, 0.5f, size.y), mat);
        }

        private static GameObject Blob(Transform env, string name, Vector3 bottom, Vector3 size, Material mat, float yaw)
        {
            return Prim(env, PrimitiveType.Sphere, name, bottom + new Vector3(0f, size.y * 0.5f, 0f), new Vector3(0f, yaw, 0f), size, mat);
        }

        private static GameObject Box(Transform env, string name, Vector3 bottom, Vector3 size, Material mat)
        {
            return Prim(env, PrimitiveType.Cube, name, bottom + new Vector3(0f, size.y * 0.5f, 0f), Vector3.zero, size, mat);
        }

        private static GameObject Prim(Transform parent, PrimitiveType type, string name, Vector3 center, Vector3 euler, Vector3 size, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = size;
            Renderer r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        // ------------------------------------------------------------------ materials

        private static Material Facade(bool brick, float w, float h)
        {
            Vector2 tiling = new Vector2(Mathf.Max(1f, Mathf.Round(w / 3f)), Mathf.Max(1f, Mathf.Round(h / 3.2f)));
            Color c = brick ? new Color(0.5f, 0.15f, 0.14f) : new Color(0.95f, 0.96f, 0.98f);
            return Lit((brick ? "Brick_" : "White_") + tiling.x + "x" + tiling.y, c, brick ? _brick : _whiteFacade, tiling);
        }

        private static Material Lit(string name, Color color, Texture2D tex, Vector2 tiling, float smooth = 0.08f)
        {
            Material mat;
            if (Cache.TryGetValue(name, out mat)) return mat;
            mat = Asset(name, Shader.Find("Standard"));
            mat.color = color;
            mat.mainTexture = tex;
            mat.mainTextureScale = tiling;
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Glossiness", smooth);
            EditorUtility.SetDirty(mat);
            Cache[name] = mat;
            return mat;
        }

        private static Material Asset(string name, Shader shader)
        {
            string path = Gen + "M_" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader) { name = "M_" + name };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = shader;
            return mat;
        }

        // ------------------------------------------------------------------ textures

        /// <summary>Đá phiến nứt: các mảng Voronoi xám đậm nhạt, khe nứt tối giữa các mảng (lặp liền mạch).</summary>
        private static Texture2D CrackedStoneTexture()
        {
            const int n = 512;
            const int cells = 9;
            var rng = new System.Random(7);
            var pts = new Vector2[cells * cells];
            var shade = new float[cells * cells];
            for (int i = 0; i < pts.Length; i++)
            {
                pts[i] = new Vector2((i % cells + (float)rng.NextDouble()) / cells, (i / cells + (float)rng.NextDouble()) / cells);
                shade[i] = 0.62f + (float)rng.NextDouble() * 0.2f;
            }
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 p = new Vector2((float)x / n, (float)y / n);
                float d1 = 9f, d2 = 9f;
                int best = 0;
                for (int i = 0; i < pts.Length; i++)
                for (int oy = -1; oy <= 1; oy++)
                for (int ox = -1; ox <= 1; ox++)
                {
                    float d = (pts[i] + new Vector2(ox, oy) - p).sqrMagnitude;
                    if (d < d1) { d2 = d1; d1 = d; best = i; }
                    else if (d < d2) d2 = d;
                }
                float edge = Mathf.Sqrt(d2) - Mathf.Sqrt(d1);
                float noise = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.12f + Mathf.PerlinNoise(x * 0.25f, y * 0.25f) * 0.06f;
                float v = shade[best] + noise - 0.08f;
                // Mép mảng hơi sáng (gờ đá), khe nứt tối.
                if (edge < 0.006f) v = 0.22f + edge * 30f;
                else if (edge < 0.016f) v += 0.08f;
                tex.SetPixel(x, y, new Color(v, v * 0.99f, v * 0.96f, 1f));
            }
            return tex;
        }

        /// <summary>Sàn trắng, kẻ ô xanh nhạt (vạch đôi) như sân thượng trong demo.</summary>
        private static Texture2D RooftopTexture()
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true);
            Color floor = new Color(0.95f, 0.96f, 0.98f);
            Color line = new Color(0.5f, 0.66f, 0.92f);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                bool l = x < 10 || y < 10 || (x > 16 && x < 21) || (y > 16 && y < 21);
                float shadeV = 1f - Mathf.PerlinNoise(x * 0.03f, y * 0.03f) * 0.04f;
                Color c = l ? line : floor;
                tex.SetPixel(x, y, c * shadeV);
            }
            return tex;
        }

        /// <summary>Mặt tiền: ô cửa sổ lưới. brick = nền gạch (nhân màu đỏ), ngược lại nền trắng cửa xám xanh.</summary>
        private static Texture2D FacadeTexture(bool brick)
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                bool window = x >= 12 && x <= 52 && y >= 16 && y <= 52;
                Color c;
                if (window) c = brick ? new Color(0.45f, 0.38f, 0.4f) : new Color(0.55f, 0.62f, 0.72f);
                else
                {
                    float mortar = brick && (y % 8 == 0 || (x + (y / 8) * 8) % 16 == 0) ? 0.82f : 1f;
                    c = Color.white * mortar;
                }
                if (window && x >= 30 && x <= 33) c = brick ? new Color(0.75f, 0.7f, 0.7f) : Color.white;
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
            return tex;
        }

        /// <summary>Trời: xanh đậm trên → nhạt dưới, mây trắng bồng bềnh (fBm), chân trời gần như trắng.</summary>
        private static Texture2D SkyTexture()
        {
            const int w = 512, h = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            Color top = new Color32(0x4F, 0x9B, 0xE0, 0xFF);
            Color horizon = new Color32(0xC6, 0xE2, 0xF6, 0xFF);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float t = (float)y / (h - 1);
                Color c = Color.Lerp(horizon, top, Mathf.Pow(t, 0.8f));
                float f = 0f, amp = 0.5f, freq = 0.012f;
                for (int o = 0; o < 4; o++)
                {
                    f += Mathf.PerlinNoise(x * freq + 13.1f, y * freq * 1.8f + 7.7f) * amp;
                    amp *= 0.5f;
                    freq *= 2.1f;
                }
                float band = Mathf.Clamp01(1f - Mathf.Abs(t - 0.45f) * 2.2f);
                float cloud = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((f - 0.52f) * 4f)) * band;
                Color cloudCol = Color.Lerp(new Color(0.86f, 0.9f, 0.96f), Color.white, Mathf.Clamp01((f - 0.5f) * 3f));
                c = Color.Lerp(c, cloudCol, cloud);
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
            return tex;
        }

        private static Texture2D Repeat(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer != null && importer.wrapMode != TextureWrapMode.Repeat)
            {
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D SaveTexture(Texture2D tex, string name, TextureWrapMode wrap, int maxSize)
        {
            tex.Apply();
            string path = Gen + name + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.wrapMode = wrap;
            importer.mipmapEnabled = true;
            importer.anisoLevel = 4;
            importer.maxTextureSize = maxSize;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
