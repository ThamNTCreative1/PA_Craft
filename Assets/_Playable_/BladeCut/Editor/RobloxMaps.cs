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
    /// Map phong cách Roblox cho Blade Cut: baseplate có stud, part màu BrickColor tươi (viền mảnh như SmoothPlastic),
    /// cây / đồi khối vuông, SpawnLocation, chướng ngại obby, kill brick neon.
    ///
    /// Menu "Rebuild Roblox Maps" CHỈ thay object "Environment" con của từng level trong scene BladeCut đang mở
    /// (+ màu nền camera của level) — giữ nguyên UI, nhân vật, quái và mọi chỉnh tay khác.
    /// </summary>
    public static class RobloxMaps
    {
        private const string Gen = "Assets/_Playable_/BladeCut/Generated/Roblox/";

        // Bảng BrickColor kinh điển.
        public static readonly Color BrightRed = new Color32(196, 40, 28, 255);
        public static readonly Color BrightBlue = new Color32(13, 105, 172, 255);
        public static readonly Color BrightYellow = new Color32(245, 205, 48, 255);
        public static readonly Color BrightGreen = new Color32(75, 151, 75, 255);
        public static readonly Color LimeGreen = new Color32(0, 200, 0, 255);
        public static readonly Color BrightOrange = new Color32(218, 133, 65, 255);
        public static readonly Color BrightViolet = new Color32(107, 50, 124, 255);
        public static readonly Color MediumStone = new Color32(163, 162, 165, 255);
        public static readonly Color DarkStone = new Color32(99, 95, 98, 255);
        public static readonly Color White = new Color32(242, 243, 243, 255);
        public static readonly Color Black = new Color32(27, 42, 53, 255);
        public static readonly Color ReddishBrown = new Color32(105, 64, 40, 255);
        public static readonly Color EarthGreen = new Color32(39, 70, 45, 255);
        public static readonly Color DarkGreen = new Color32(40, 127, 71, 255);
        public static readonly Color BrickYellow = new Color32(215, 197, 154, 255);
        public static readonly Color SandBlue = new Color32(116, 134, 157, 255);
        public static readonly Color Cyan = new Color32(4, 175, 236, 255);
        public static readonly Color Pink = new Color32(255, 102, 204, 255);

        public static readonly Color BaseplateGrey = new Color32(128, 128, 132, 255);
        public static readonly Color SkyClassic = new Color32(0x8F, 0xC9, 0xF5, 0xFF);

        private static Texture2D _partTex;
        private static Texture2D _studTex;
        private static Texture2D _windowTex;
        private static Texture2D _spawnTex;
        private static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        // ------------------------------------------------------------------ menu

        [MenuItem("Tools/Blade Cut/Rebuild Roblox Maps (giữ UI + nhân vật)")]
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
                Undo.RegisterCreatedObjectUndo(env.gameObject, "Roblox Map");
                lv.FindPropertyRelative("Background").colorValue = Sky(i);
            }
            so.ApplyModifiedProperties();
            ApplyRenderSettings();
            EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);
            EditorSceneManager.SaveScene(controller.gameObject.scene);
            Debug.Log("[BladeCut] Đã thay map Roblox cho " + levels.arraySize + " level.");
        }

        /// <summary>Gọi trước khi dựng (nạp texture / vật liệu).</summary>
        public static void Prepare()
        {
            EnsureFolder(Gen.TrimEnd('/'));
            Cache.Clear();
            _partTex = SaveTexture(PartTexture(), "T_RobloxPart", TextureWrapMode.Clamp, true);
            _studTex = SaveTexture(StudTexture(), "T_RobloxStuds", TextureWrapMode.Repeat, true);
            _windowTex = SaveTexture(WindowTexture(), "T_RobloxWindows", TextureWrapMode.Repeat, true);
            _spawnTex = SaveTexture(SpawnTexture(), "T_RobloxSpawn", TextureWrapMode.Clamp, true);
        }

        public static Transform NewEnv(Transform level)
        {
            Transform env = new GameObject("Environment").transform;
            env.SetParent(level, false);
            return env;
        }

        public static void Build(int level, Transform env)
        {
            if (level == 0) ClassicObby(env);
            else if (level == 1) GrassPlains(env);
            else RooftopCity(env);
        }

        public static Color Sky(int level)
        {
            return level == 2 ? (Color)new Color32(0x86, 0xC3, 0xF2, 0xFF) : SkyClassic;
        }

        public static void ApplyRenderSettings()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.52f, 0.58f);
            // Đèn mặt trời vừa phải để màu BrickColor không bị cháy trắng.
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (l.type == LightType.Directional) { l.intensity = 0.95f; l.color = new Color(1f, 0.98f, 0.94f); }
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color32(0xA8, 0xD4, 0xF5, 0xFF);
            RenderSettings.fogStartDistance = 55f;
            RenderSettings.fogEndDistance = 160f;
        }

        // ------------------------------------------------------------------ Level 1: baseplate + obby

        /// <summary>Baseplate xám kinh điển, SpawnLocation, đường obby nhiều màu + kill brick phía sau sân đấu.</summary>
        private static void ClassicObby(Transform env)
        {
            Random.InitState(101);
            Ground(env, "Baseplate", BaseplateGrey, 0f, 25f, 100f, 130f);
            SpawnLocation(env, new Vector3(0f, 0f, 0f));

            // Đường obby phía sau sân đấu (z > 15): bậc thang màu → kill brick → nhảy bục → tháp đích.
            Color[] rainbow = { BrightRed, BrightOrange, BrightYellow, LimeGreen, BrightBlue, BrightViolet };
            for (int i = 0; i < 6; i++)
                Box(env, "Obby Step " + i, new Vector3(-6f + i * 2.4f, 0f, 18f + i * 1.2f), new Vector3(2.2f, 0.6f + i * 0.6f, 2.2f), Part(rainbow[i]));
            Box(env, "Kill Brick", new Vector3(6f, 0f, 26f), new Vector3(6f, 0.3f, 3f), Neon(BrightRed));
            for (int i = 0; i < 4; i++)
                Box(env, "Jump Pad " + i, new Vector3(9f - i * 3.2f, 3.4f + i * 0.8f, 30f + i * 1.5f), new Vector3(2f, 0.5f, 2f), Part(rainbow[(i + 2) % 6]));
            Box(env, "Win Tower", new Vector3(-4f, 0f, 36f), new Vector3(5f, 7f, 5f), Part(DarkStone));
            Box(env, "Win Pad", new Vector3(-4f, 7f, 36f), new Vector3(4f, 0.3f, 4f), Neon(LimeGreen));
            Flag(env, new Vector3(-4f, 7.3f, 36f), BrightYellow);
            Box(env, "Wall Hop A", new Vector3(-14f, 0f, 22f), new Vector3(1f, 5f, 6f), Part(BrightBlue));
            Box(env, "Wall Hop B", new Vector3(-17f, 0f, 27f), new Vector3(1f, 6f, 6f), Part(BrightYellow));
            Box(env, "Kill Strip L", new Vector3(-15.5f, 0f, 22f), new Vector3(2f, 0.25f, 14f), Neon(BrightRed));

            // Khối rải rác 2 bên như map Roblox mới tạo.
            for (int i = 0; i < 10; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float s = Random.Range(1.2f, 2.6f);
                Box(env, "Brick " + i, new Vector3(side * Random.Range(9f, 18f), 0f, Random.Range(-4f, 14f)),
                    new Vector3(s, s * Random.Range(0.5f, 1.4f), s), Part(rainbow[Random.Range(0, rainbow.Length)]), Random.Range(0f, 40f));
            }
            BlockyMountains(env, 85f, DarkStone, MediumStone);
        }

        // ------------------------------------------------------------------ Level 2: grass plains

        /// <summary>Baseplate cỏ xanh, đường cát, cây khối, nhà Roblox, hàng rào trắng, đồi bậc thang.</summary>
        private static void GrassPlains(Transform env)
        {
            Random.InitState(202);
            Ground(env, "Grass Baseplate", BrightGreen, 0f, 25f, 100f, 130f);
            Box(env, "Sand Path", new Vector3(0f, -0.02f, 20f), new Vector3(4.5f, 0.04f, 60f), Studs(BrickYellow, 4.5f, 60f), 0f, true);
            SpawnLocation(env, new Vector3(0f, 0f, 0f));

            // Hàng rào trắng sau sân đấu.
            for (int i = 0; i <= 16; i++)
                Box(env, "Fence Post " + i, new Vector3(-12f + i * 1.5f, 0f, 17f), new Vector3(0.25f, 1.2f, 0.25f), Part(White));
            Box(env, "Fence Rail Top", new Vector3(0f, 0.85f, 17f), new Vector3(24.3f, 0.18f, 0.12f), Part(White));
            Box(env, "Fence Rail Low", new Vector3(0f, 0.4f, 17f), new Vector3(24.3f, 0.18f, 0.12f), Part(White));

            House(env, new Vector3(-15f, 0f, 24f), BrightRed);
            House(env, new Vector3(15f, 0f, 28f), BrightBlue);

            // Cây khối: hàng sau + 2 bên.
            for (int i = 0; i < 14; i++)
                BlockTree(env, "Tree " + i, new Vector3(-36f + i * 5.5f + Random.Range(-1f, 1f), 0f, 40f + Random.Range(-2f, 8f)), Random.Range(1.1f, 1.6f));
            for (int i = 0; i < 10; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                BlockTree(env, "Side Tree " + i, new Vector3(side * Random.Range(10f, 18f), 0f, -4f + i * 4f), Random.Range(0.9f, 1.3f));
            }
            // Hoa khối nhỏ trên cỏ.
            Color[] petals = { BrightRed, BrightYellow, Pink, White, BrightViolet };
            for (int i = 0; i < 40; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                Box(env, "Flower " + i, new Vector3(side * Random.Range(3.5f, 14f), 0f, Random.Range(-3f, 32f)),
                    new Vector3(0.3f, 0.3f, 0.3f), Part(petals[i % petals.Length]), Random.Range(0f, 90f));
            }
            TerracedHills(env);
        }

        // ------------------------------------------------------------------ Level 3: rooftop city

        /// <summary>Sân thượng xám có stud, viền neon, bãi trực thăng, máy lạnh; toà nhà khối màu BrickColor.</summary>
        private static void RooftopCity(Transform env)
        {
            Random.InitState(303);
            Ground(env, "Rooftop", MediumStone, 0f, 14f, 48f, 46f);
            Box(env, "Ledge Front", new Vector3(0f, 0f, 36.6f), new Vector3(48f, 0.8f, 1f), Part(DarkStone));
            Box(env, "Ledge Left", new Vector3(-24.5f, 0f, 14f), new Vector3(1f, 0.8f, 46f), Part(DarkStone));
            Box(env, "Ledge Right", new Vector3(24.5f, 0f, 14f), new Vector3(1f, 0.8f, 46f), Part(DarkStone));
            Box(env, "Neon Strip Front", new Vector3(0f, 0.8f, 36.6f), new Vector3(48f, 0.12f, 1f), Neon(Cyan));
            Box(env, "Neon Strip Left", new Vector3(-24.5f, 0.8f, 14f), new Vector3(1f, 0.12f, 46f), Neon(Pink));
            Box(env, "Neon Strip Right", new Vector3(24.5f, 0.8f, 14f), new Vector3(1f, 0.12f, 46f), Neon(Pink));
            // Tường toà nhà phía dưới mép sân thượng.
            Box(env, "Building Body", new Vector3(0f, -40f, 14f), new Vector3(50f, 39.3f, 48f), Windows(SandBlue, 10f, 8f));
            SpawnLocation(env, new Vector3(0f, 0f, 0f));

            // Bãi trực thăng phía sau khổng lồ.
            Box(env, "Helipad", new Vector3(0f, 0f, 27f), new Vector3(9f, 0.1f, 9f), Part(DarkStone), 0f, true);
            Box(env, "Helipad H L", new Vector3(-1.4f, 0.1f, 27f), new Vector3(0.7f, 0.04f, 4.4f), Part(BrightYellow), 0f, true);
            Box(env, "Helipad H R", new Vector3(1.4f, 0.1f, 27f), new Vector3(0.7f, 0.04f, 4.4f), Part(BrightYellow), 0f, true);
            Box(env, "Helipad H Mid", new Vector3(0f, 0.1f, 27f), new Vector3(2.2f, 0.04f, 0.7f), Part(BrightYellow), 0f, true);
            // Máy lạnh + bồn nước 2 bên.
            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                Vector3 p = new Vector3(side * (16f + (i / 2) * 3.5f), 0f, 6f + i * 5f);
                Box(env, "AC " + i, p, new Vector3(2.6f, 1.6f, 2.2f), Part(White));
                Box(env, "AC Grill " + i, p + new Vector3(0f, 1.6f, 0f), new Vector3(1.8f, 0.08f, 1.6f), Part(Black));
            }
            Box(env, "Water Tank Legs", new Vector3(-19f, 0f, 30f), new Vector3(3f, 2.5f, 3f), Part(ReddishBrown));
            Box(env, "Water Tank", new Vector3(-19f, 2.5f, 30f), new Vector3(3.6f, 3.4f, 3.6f), Part(BrightRed));

            // Toà nhà xa: thấp ở giữa để thấy trọn khổng lồ, cao dần ra 2 bên.
            Color[] tints = { BrightBlue, BrightRed, White, BrightYellow, SandBlue, DarkGreen, BrightOrange, MediumStone };
            float[] xs = { -46f, -33f, -21f, -9f, 5f, 18f, 31f, 44f };
            for (int i = 0; i < xs.Length; i++)
            {
                bool low = i == 3 || i == 4;
                float h = low ? Random.Range(42f, 48f) : Random.Range(62f, 90f);
                float w = Random.Range(9f, 12f);
                Vector3 p = new Vector3(xs[i], -40f, 66f + Random.Range(-4f, 10f));
                Box(env, "Building " + i, p, new Vector3(w, h, w), Windows(tints[i], w, h));
                Box(env, "Roof Cap " + i, p + new Vector3(0f, h, 0f), new Vector3(w + 0.6f, 0.8f, w + 0.6f), Part(DarkStone));
                if (!low) Box(env, "Antenna " + i, p + new Vector3(0f, h + 0.8f, 0f), new Vector3(0.3f, 5f, 0.3f), Part(MediumStone));
            }
            for (int i = 0; i < 6; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float h = Random.Range(50f, 75f);
                Vector3 p = new Vector3(side * Random.Range(38f, 46f), -40f, 8f + i * 9f);
                Box(env, "Side Building " + i, p, new Vector3(11f, h, 11f), Windows(tints[(i + 3) % tints.Length], 11f, h));
            }
        }

        // ------------------------------------------------------------------ props

        private static void Ground(Transform env, string name, Color color, float x, float z, float sx, float sz)
        {
            // Mặt trên ở y = 0.
            Box(env, name, new Vector3(x, -0.6f, z), new Vector3(sx, 0.6f, sz), Studs(color, sx, sz));
        }

        /// <summary>SpawnLocation kinh điển: bục xám + decal vòng tròn ngay chỗ người chơi xuất hiện.</summary>
        private static void SpawnLocation(Transform env, Vector3 at)
        {
            Box(env, "SpawnLocation", at + new Vector3(0f, -0.25f, 0f), new Vector3(3.6f, 0.3f, 3.6f), Part(MediumStone), 0f, true);
            var decal = GameObject.CreatePrimitive(PrimitiveType.Quad);
            decal.name = "Spawn Decal";
            Object.DestroyImmediate(decal.GetComponent<Collider>());
            decal.transform.SetParent(env, false);
            decal.transform.localPosition = at + new Vector3(0f, 0.06f, 0f);
            decal.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            decal.transform.localScale = new Vector3(3f, 3f, 1f);
            Renderer r = decal.GetComponent<Renderer>();
            r.sharedMaterial = Decal();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        private static void Flag(Transform env, Vector3 at, Color color)
        {
            Box(env, "Flag Pole", at, new Vector3(0.18f, 4f, 0.18f), Part(White));
            Box(env, "Flag", at + new Vector3(0.9f, 2.9f, 0f), new Vector3(1.6f, 1f, 0.08f), Part(color));
        }

        /// <summary>Cây kiểu Roblox: thân khối nâu, tán 2 tầng khối xanh.</summary>
        private static void BlockTree(Transform env, string name, Vector3 at, float scale)
        {
            Transform t = new GameObject(name).transform;
            t.SetParent(env, false);
            t.localPosition = at;
            t.localRotation = Quaternion.Euler(0f, Random.Range(0f, 90f), 0f);
            t.localScale = Vector3.one * scale;
            Color leaves = Random.value < 0.5f ? DarkGreen : EarthGreen;
            Box(t, "Trunk", Vector3.zero, new Vector3(0.7f, 2.6f, 0.7f), Part(ReddishBrown));
            Box(t, "Leaves", new Vector3(0f, 2.4f, 0f), new Vector3(3.2f, 2f, 3.2f), Part(leaves));
            Box(t, "Leaves Top", new Vector3(0f, 4.4f, 0f), new Vector3(2f, 1.4f, 2f), Part(leaves));
        }

        /// <summary>Nhà Roblox: tường màu, mái 2 tấm nghiêng, cửa + cửa sổ.</summary>
        private static void House(Transform env, Vector3 at, Color wall)
        {
            Transform h = new GameObject("House").transform;
            h.SetParent(env, false);
            h.localPosition = at;
            Box(h, "Walls", Vector3.zero, new Vector3(7f, 4f, 6f), Part(wall));
            Box(h, "Roof L", new Vector3(-1.9f, 4.6f, 0f), new Vector3(4.6f, 0.4f, 6.8f), Part(DarkStone), 0f, false, new Vector3(0f, 0f, 32f));
            Box(h, "Roof R", new Vector3(1.9f, 4.6f, 0f), new Vector3(4.6f, 0.4f, 6.8f), Part(DarkStone), 0f, false, new Vector3(0f, 0f, -32f));
            Box(h, "Gable", new Vector3(0f, 4f, 0f), new Vector3(4.2f, 1.6f, 5.9f), Part(wall));
            Box(h, "Door", new Vector3(0f, 0f, -3.02f), new Vector3(1.3f, 2.4f, 0.1f), Part(ReddishBrown));
            Box(h, "Window L", new Vector3(-2.3f, 1.6f, -3.02f), new Vector3(1.2f, 1.1f, 0.1f), Part(Cyan));
            Box(h, "Window R", new Vector3(2.3f, 1.6f, -3.02f), new Vector3(1.2f, 1.1f, 0.1f), Part(Cyan));
            Box(h, "Chimney", new Vector3(2f, 4.4f, 1.5f), new Vector3(0.8f, 2.2f, 0.8f), Part(DarkStone));
        }

        /// <summary>Đồi bậc thang khối cỏ phía xa.</summary>
        private static void TerracedHills(Transform env)
        {
            float[] xs = { -50f, -28f, -6f, 16f, 38f, 58f };
            for (int i = 0; i < xs.Length; i++)
            {
                float w = Random.Range(22f, 30f);
                float z = 66f + Random.Range(-4f, 8f);
                float y = 0f;
                int tiers = Random.Range(3, 5);
                for (int t = 0; t < tiers; t++)
                {
                    float hgt = Random.Range(3f, 5f);
                    float s = w * (1f - t * 0.22f);
                    Box(env, "Hill " + i + "-" + t, new Vector3(xs[i] + Random.Range(-1f, 1f), y, z), new Vector3(s, hgt, s * 0.7f),
                        Part(t % 2 == 0 ? BrightGreen : DarkGreen));
                    y += hgt;
                }
            }
        }

        private static void BlockyMountains(Transform env, float z, Color a, Color b)
        {
            for (int i = 0; i < 8; i++)
            {
                float x = -63f + i * 18f + Random.Range(-3f, 3f);
                float w = Random.Range(18f, 26f);
                float h = Random.Range(10f, 22f);
                Box(env, "Mountain " + i, new Vector3(x, 0f, z + Random.Range(-6f, 8f)), new Vector3(w, h, 16f), Part(i % 2 == 0 ? a : b));
                Box(env, "Mountain Top " + i, new Vector3(x + Random.Range(-3f, 3f), h, z), new Vector3(w * 0.5f, h * 0.45f, 10f), Part(i % 2 == 0 ? b : a));
            }
        }

        // ------------------------------------------------------------------ parts

        /// <summary>Khối đặt theo đáy (pos.y = mặt dưới). euler tuỳ chọn; yaw xoay quanh Y.</summary>
        private static GameObject Box(Transform parent, string name, Vector3 bottom, Vector3 size, Material mat, float yaw = 0f,
            bool flat = false, Vector3 euler = default(Vector3))
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = bottom + new Vector3(0f, size.y * 0.5f, 0f);
            go.transform.localRotation = Quaternion.Euler(euler.x, euler.y + yaw, euler.z);
            go.transform.localScale = size;
            Renderer r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        /// <summary>Part SmoothPlastic: màu phẳng + viền tối mảnh quanh mỗi mặt.</summary>
        private static Material Part(Color c)
        {
            return Mat("Part_" + Hex(c), c, _partTex, Vector2.one, 0.22f, false);
        }

        /// <summary>Mặt có stud (baseplate). 1 ô texture = 2×2 stud ≈ 0.8m.</summary>
        private static Material Studs(Color c, float sx, float sz)
        {
            Vector2 tiling = new Vector2(Mathf.Round(sx / 0.8f), Mathf.Round(sz / 0.8f));
            return Mat("Studs_" + Hex(c) + "_" + tiling.x + "x" + tiling.y, c, _studTex, tiling, 0.12f, false);
        }

        private static Material Neon(Color c)
        {
            return Mat("Neon_" + Hex(c), c, null, Vector2.one, 0.3f, true);
        }

        private static Material Windows(Color c, float w, float h)
        {
            Vector2 tiling = new Vector2(Mathf.Max(1f, Mathf.Round(w / 3f)), Mathf.Max(1f, Mathf.Round(h / 3.5f)));
            return Mat("Windows_" + Hex(c) + "_" + tiling.x + "x" + tiling.y, c, _windowTex, tiling, 0.2f, false);
        }

        private static Material Decal()
        {
            string key = "SpawnDecal";
            Material m;
            if (Cache.TryGetValue(key, out m)) return m;
            m = Mat(key, Color.white, _spawnTex, Vector2.one, 0.1f, false);
            // Cutout để chỉ hiện hình decal trên bục.
            m.SetFloat("_Mode", 1f);
            m.SetOverrideTag("RenderType", "TransparentCutout");
            m.SetInt("_SrcBlend", (int)BlendMode.One);
            m.SetInt("_DstBlend", (int)BlendMode.Zero);
            m.SetInt("_ZWrite", 1);
            m.EnableKeyword("_ALPHATEST_ON");
            m.SetFloat("_Cutoff", 0.5f);
            m.renderQueue = (int)RenderQueue.AlphaTest;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material Mat(string name, Color color, Texture2D tex, Vector2 tiling, float smooth, bool emissive)
        {
            Material mat;
            if (Cache.TryGetValue(name, out mat)) return mat;
            string path = Gen + "M_" + name + ".mat";
            mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard")) { name = "M_" + name };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = Shader.Find("Standard");
            mat.color = color;
            mat.mainTexture = tex;
            mat.mainTextureScale = tiling;
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Glossiness", smooth);
            if (emissive)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 1.2f);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            else mat.DisableKeyword("_EMISSION");
            EditorUtility.SetDirty(mat);
            Cache[name] = mat;
            return mat;
        }

        private static string Hex(Color c)
        {
            return ColorUtility.ToHtmlStringRGB(c);
        }

        // ------------------------------------------------------------------ textures

        /// <summary>Trắng + viền tối mảnh + vát sáng/tối nhẹ (nhân với màu part).</summary>
        private static Texture2D PartTexture()
        {
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                int d = Mathf.Min(Mathf.Min(x, y), Mathf.Min(n - 1 - x, n - 1 - y));
                float v = 1f;
                if (d < 2) v = 0.62f;
                else if (d < 5) v = (x < 5 || y >= n - 5) ? 1.0f : 0.9f;
                // Nhiễu rất nhẹ như plastic.
                v -= Mathf.PerlinNoise(x * 0.09f, y * 0.09f) * 0.04f;
                tex.SetPixel(x, y, new Color(v, v, v, 1f));
            }
            return tex;
        }

        /// <summary>2×2 stud tròn nổi: nửa trên-trái sáng, dưới-phải tối, bóng đổ nhẹ, kẻ ô mờ.</summary>
        private static Texture2D StudTexture()
        {
            const int n = 128;
            const int cell = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true);
            Vector2 light = new Vector2(-0.7f, 0.7f);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float v = 0.93f;
                int cx = x % cell, cy = y % cell;
                if (cx == 0 || cy == 0) v = 0.84f;
                Vector2 o = new Vector2(cx - cell * 0.5f, cy - cell * 0.5f);
                float r = o.magnitude;
                const float stud = 17f;
                // Bóng đổ phía dưới-phải.
                float sr = (o - new Vector2(3f, -3f)).magnitude;
                if (sr < stud && r >= stud) v = 0.8f;
                if (r < stud)
                {
                    v = 0.97f;
                    if (r > stud - 4f) v = 0.93f + 0.12f * Vector2.Dot(o / Mathf.Max(0.001f, r), light);
                }
                tex.SetPixel(x, y, new Color(v, v, v, 1f));
            }
            return tex;
        }

        /// <summary>Ô cửa kính xanh đậm, khung trắng (nhân với màu toà nhà).</summary>
        private static Texture2D WindowTexture()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                bool window = x >= 10 && x <= 54 && y >= 14 && y <= 54;
                Color c = Color.white;
                if (window)
                {
                    float shine = (x - y) > 20 ? 0.12f : 0f;
                    c = new Color(0.22f + shine, 0.3f + shine, 0.42f + shine);
                }
                else if (y < 4) c = new Color(0.8f, 0.8f, 0.8f);
                tex.SetPixel(x, y, c);
            }
            return tex;
        }

        /// <summary>Decal SpawnLocation: vòng tròn + ngôi sao trắng (nền trong suốt).</summary>
        private static Texture2D SpawnTexture()
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true);
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 o = new Vector2(x - c, y - c);
                float r = o.magnitude;
                bool ring = r > 100f && r < 118f;
                float ang = Mathf.Atan2(o.y, o.x) + Mathf.PI * 0.5f;
                // Ngôi sao 5 cánh: bán kính dao động theo góc.
                float k = Mathf.Abs(Mathf.Repeat(ang * 5f / (Mathf.PI * 2f), 1f) - 0.5f) * 2f;
                float star = Mathf.Lerp(34f, 82f, k);
                bool inStar = r < star;
                Color col = new Color(1f, 1f, 1f, 0f);
                if (ring || inStar) col = new Color(0.97f, 0.97f, 0.97f, 1f);
                tex.SetPixel(x, y, col);
            }
            return tex;
        }

        private static Texture2D SaveTexture(Texture2D tex, string name, TextureWrapMode wrap, bool mipmaps)
        {
            tex.Apply();
            string path = Gen + name + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.wrapMode = wrap;
            importer.mipmapEnabled = mipmaps;
            importer.alphaIsTransparency = true;
            importer.anisoLevel = 4;
            importer.maxTextureSize = 256;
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
