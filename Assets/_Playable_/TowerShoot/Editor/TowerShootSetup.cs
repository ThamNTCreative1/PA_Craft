using System;
using System.Collections.Generic;
using System.IO;
using Playable.CannonLaunch;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Playable.TowerShoot.EditorTools
{
    /// <summary>
    /// Dựng playable "Tower Shoot" vào Assets/_Playable_/Scenes/Gameplay.unity.
    ///
    /// Theo quy ước repo: nội dung cũ của Gameplay.unity bị XOÁ. Lần chạy đầu sẽ sao lưu bản hiện tại sang
    /// Assets/_Playable_/Scenes/CannonLaunch.unity (nếu chưa có).
    /// Sau khi đã chỉnh tay trong scene thì KHÔNG chạy lại menu này (sẽ mất chỉnh sửa).
    /// </summary>
    public static class TowerShootSetup
    {
        private const string Root = "Assets/_Playable_/TowerShoot/";
        private const string Gen = Root + "Generated/";
        private const string ScenePath = "Assets/_Playable_/Scenes/Gameplay.unity";
        private const string BackupPath = "Assets/_Playable_/Scenes/CannonLaunch.unity";
        private const string FontPath = "Assets/_Playable_/ChooseMonster/Generated/FFFFORWA Static SDF.asset";
        private const string FontOutlinePath = "Assets/_Playable_/ChooseMonster/Generated/FFFFORWA Static Outline.mat";
        private const string HandPath = "Assets/_Playable_/TempleRun/UI/Sprites/hand.png";
        private const string Fx = "Assets/Epic Toon FX/Prefabs/";
        private const string MonsterAudio = "Assets/_Playable_/MonsterArmy/Audio/";

        // Tháp Jenga: 18 tầng × 3 thanh.
        private const float TowerZ = 13f;
        private const int Layers = 18;
        private const float BlockLength = 1.86f;
        private const float BlockHeight = 0.36f;
        private const float BlockWidth = 0.6f;
        private const float BlockStep = 0.62f;

        // Súng đặt trên vai phải nhân vật (toạ độ local của nhân vật, nhân vật quay mặt +Z).
        private static readonly Vector3 GunPosition = new Vector3(0.52f, 1.42f, 0.12f);

        private static TMP_FontAsset _font;
        private static Material _fontOutline;

        private sealed class Mats
        {
            public Material Ground, GunBody, GunMetal, GunDark, GunStripe, RocketBody, RocketTip;
            public Material[] Rainbow;
        }

        private sealed class Sprites
        {
            public Sprite Green, Shoot, RocketIcon, Hand, Dot, Shadow;
        }

        private sealed class Ui
        {
            public TowerShootHud Hud;
            public Button Download, Shoot, EndCard;
        }

        [MenuItem("Tools/Tower Shoot/Setup Playable")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorUtility.DisplayDialog("Tower Shoot",
                    "Xoá sạch nội dung hiện tại của Gameplay.unity rồi dựng lại playable Tower Shoot?\n" +
                    "(Lần đầu sẽ sao lưu sang Scenes/CannonLaunch.unity)",
                    "Dựng", "Huỷ"))
                return;
            Build();
        }

        /// <summary>Bản không hỏi — gọi được từ script/MCP.</summary>
        public static void Build()
        {
            EnsureFolder(Gen.TrimEnd('/'));
            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            _fontOutline = AssetDatabase.LoadAssetAtPath<Material>(FontOutlinePath);
            if (_font == null) throw new InvalidOperationException("Missing font: " + FontPath);

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(BackupPath) == null)
            {
                if (!AssetDatabase.CopyAsset(ScenePath, BackupPath)) throw new InvalidOperationException("Backup failed: " + BackupPath);
                Debug.Log("[TowerShoot] Đã sao lưu Gameplay.unity → " + BackupPath);
            }

            Mats m = BuildMaterials();
            Sprites sp = BuildSprites();

            var scene = EditorSceneManager.OpenScene(ScenePath);
            foreach (GameObject old in scene.GetRootGameObjects()) Object.DestroyImmediate(old);
            ConfigureRenderSettings();

            var root = new GameObject("TowerShootPlayable");
            CreateEventSystem(root.transform);
            CreateAudioManager(root.transform);
            CreateLight(root.transform);
            BuildGround(root.transform, m, sp);
            JengaTower tower = BuildTower(root.transform, m, sp);

            Transform gun, muzzle;
            BuildCharacter(root.transform, m, sp, out gun, out muzzle);
            Rocket rocket = BuildRocketTemplate(root.transform, m);

            ShooterCamera cam = CreateCamera(root.transform);
            Ui ui = BuildUi(root.transform, sp);
            GameManager gameManager = CreateGameManager(root, ui);

            var controller = root.AddComponent<TowerShootController>();
            var so = new SerializedObject(controller);
            so.FindProperty("_gameManager").objectReferenceValue = gameManager;
            so.FindProperty("_camera").objectReferenceValue = cam;
            so.FindProperty("_hud").objectReferenceValue = ui.Hud;
            so.FindProperty("_shootButton").objectReferenceValue = ui.Shoot;
            so.FindProperty("_downloadButton").objectReferenceValue = ui.Download;
            so.FindProperty("_tower").objectReferenceValue = tower;
            so.FindProperty("_gun").objectReferenceValue = gun;
            so.FindProperty("_character").objectReferenceValue = gun.parent;
            so.FindProperty("_muzzle").objectReferenceValue = muzzle;
            so.FindProperty("_rocketTemplate").objectReferenceValue = rocket;
            Ref(so, "_muzzleFx", Fx + "Combat/Muzzleflash/RocketMuzzle/RocketMuzzleFire.prefab");
            Ref(so, "_hitFx", Fx + "Combat/Explosions/FireballExplosion/ExplosionFireballFire.prefab");
            Ref(so, "_collapseFx", Fx + "Combat/Explosions/MegaExplosion/MegaExplosionYellow.prefab");
            Ref(so, "_dustFx", Fx + "Environment/Dust/DustDirtyPoof.prefab");
            Ref(so, "_fireClip", "Assets/Sound/launch1.ogg");
            Ref(so, "_whooshClip", MonsterAudio + "Fireball.ogg");
            Ref(so, "_hitClip", MonsterAudio + "GrinadeBoom1.ogg");
            Ref(so, "_blockClip", MonsterAudio + "BoxDestroy.ogg");
            Ref(so, "_collapseClip", "Assets/_Playable_/Sound/446625__idkmrgarcia__explosion.wav");
            Ref(so, "_crumbleClip", "Assets/SoundFX/Destruction Sound.mp3");
            Ref(so, "_winClip", "Assets/Sound/win.wav");
            Ref(so, "_cheerClip", "Assets/_Playable_/Sound/yeah-kids.mp3");
            Ref(so, "_timeUpClip", "Assets/Sound/game-over.mp3");
            Ref(so, "_clickClip", "Assets/SoundFX/sfx_click.wav");
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[TowerShoot] Dựng xong playable vào " + ScenePath);
        }

        // ------------------------------------------------------------------ materials / textures

        private static Mats BuildMaterials()
        {
            var m = new Mats();
            m.Ground = Lit("M_Ground", Color.white, null, Vector2.one);
            ApplyBaseplate(m.Ground);
            m.Rainbow = new Material[RainbowOffsets.Length];
            for (int i = 0; i < m.Rainbow.Length; i++) m.Rainbow[i] = Lit("M_Rainbow" + i, Color.white, null, Vector2.one);
            ApplyRainbow(m.Rainbow);
            m.GunBody = Lit("M_GunBody", new Color(0.36f, 0.45f, 0.24f), null, Vector2.one, 0.1f, 0.35f);
            m.GunMetal = Lit("M_GunMetal", new Color(0.72f, 0.74f, 0.78f), null, Vector2.one, 0.6f, 0.6f);
            m.GunDark = Lit("M_GunDark", new Color(0.14f, 0.14f, 0.16f), null, Vector2.one);
            m.GunStripe = Lit("M_GunStripe", new Color(1f, 0.78f, 0.12f), null, Vector2.one, 0f, 0.4f);
            m.RocketBody = Lit("M_RocketBody", new Color(0.28f, 0.34f, 0.2f), null, Vector2.one, 0.1f, 0.4f);
            m.RocketTip = Lit("M_RocketTip", new Color(0.95f, 0.2f, 0.15f), null, Vector2.one, 0f, 0.5f);
            return m;
        }

        // Vài biến thể lệch pha cầu vồng để các thanh không giống hệt nhau.
        private static readonly float[] RainbowOffsets = { 0f, 0.27f, 0.53f, 0.79f };

        /// <summary>Gán lại nền baseplate + tháp cầu vồng cho các vật liệu đang dùng trong scene (không dựng lại scene).</summary>
        [MenuItem("Tools/Tower Shoot/Apply Baseplate + Rainbow Tower")]
        public static void ApplyOriginalLook()
        {
            var ground = AssetDatabase.LoadAssetAtPath<Material>(Gen + "M_Ground.mat");
            if (ground == null) throw new InvalidOperationException("Missing " + Gen + "M_Ground.mat");
            ApplyBaseplate(ground);
            var mats = new Material[RainbowOffsets.Length];
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = AssetDatabase.LoadAssetAtPath<Material>(Gen + "M_Rainbow" + i + ".mat");
                if (mats[i] == null) throw new InvalidOperationException("Missing " + Gen + "M_Rainbow" + i + ".mat");
            }
            ApplyRainbow(mats);
            AssetDatabase.SaveAssets();
        }

        private static void ApplyBaseplate(Material mat)
        {
            Texture2D tex = SaveTexture(BaseplateTexture(), "T_Baseplate", TextureWrapMode.Repeat, true);
            mat.mainTexture = tex;
            mat.color = Color.white;
            mat.mainTextureScale = new Vector2(150f, 220f);
            mat.mainTextureOffset = Vector2.zero;
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Glossiness", 0.1f);
            EditorUtility.SetDirty(mat);
        }

        private static void ApplyRainbow(Material[] mats)
        {
            Texture2D rainbow = SaveTexture(RainbowTexture(), "T_Rainbow", TextureWrapMode.Repeat, true);
            for (int i = 0; i < mats.Length; i++)
            {
                Material mat = mats[i];
                mat.mainTexture = rainbow;
                mat.color = Color.white;
                mat.mainTextureScale = Vector2.one;
                mat.mainTextureOffset = new Vector2(RainbowOffsets[i % RainbowOffsets.Length], 0f);
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Glossiness", 0.25f);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", new Color(0.18f, 0.18f, 0.18f));
                mat.SetTexture("_EmissionMap", rainbow);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                EditorUtility.SetDirty(mat);
            }
        }

        /// <summary>Gạch nền kiểu baseplate: ô xanh lá, viền sáng trên-trái, viền tối dưới-phải.</summary>
        private static Texture2D BaseplateTexture()
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            Color baseC = new Color32(0x5C, 0xD6, 0x3C, 0xFF);
            Color light = new Color32(0x8C, 0xEE, 0x6A, 0xFF);
            Color dark = new Color32(0x3E, 0xA8, 0x28, 0xFF);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                Color c = baseC;
                bool edge = x < 4 || y < 4 || x >= size - 4 || y >= size - 4;
                if (edge) c = Color.Lerp(baseC, dark, 0.55f);
                // Ô nổi ở giữa: cạnh trên-trái sáng, dưới-phải tối.
                int ix = x - 24, iy = y - 24, inner = size - 48;
                if (ix >= 0 && iy >= 0 && ix < inner && iy < inner)
                {
                    if (ix < 6 || iy >= inner - 6) c = light;
                    else if (iy < 6 || ix >= inner - 6) c = dark;
                }
                tex.SetPixel(x, y, c);
            }
            return tex;
        }

        /// <summary>Dải cầu vồng theo trục U, viền tối mỏng quanh mép để thấy rõ từng thanh.</summary>
        private static Texture2D RainbowTexture()
        {
            const int w = 256, h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w;
                float v = (y + 0.5f) / h;
                Color c = Color.HSVToRGB(Mathf.Repeat(u, 1f), 0.82f, 1f);
                c = Color.Lerp(c, Color.white, 0.12f * (1f - Mathf.Abs(v - 0.65f) * 2f));
                if (y < 3 || y >= h - 3) c *= 0.55f;
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
            return tex;
        }

        private static Material Lit(string name, Color color, Texture2D tex, Vector2 tiling, float metallic = 0f, float smooth = 0.1f,
            Vector2 offset = default(Vector2), bool save = true)
        {
            var mat = new Material(Shader.Find("Standard")) { name = name };
            mat.color = color;
            if (tex != null)
            {
                mat.mainTexture = tex;
                mat.mainTextureScale = tiling;
                mat.mainTextureOffset = offset;
            }
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", smooth);
            string path = Gen + name + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mat, path);
            if (save) Save(mat);
            return mat;
        }

        private static void Save(Object asset)
        {
            EditorUtility.SetDirty(asset);
        }

        private static Texture2D SaveTexture(Texture2D tex, string name, TextureWrapMode wrap, bool mipmaps,
            FilterMode filter = FilterMode.Bilinear)
        {
            tex.Apply();
            string path = Gen + name + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.mipmapEnabled = mipmaps;
            importer.wrapMode = wrap;
            importer.filterMode = filter;
            importer.anisoLevel = 4;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // ------------------------------------------------------------------ sprites

        private static Sprites BuildSprites()
        {
            var s = new Sprites();
            s.Green = Pill("T_ButtonGreen", 620, 200, new Color32(0x9C, 0xF2, 0x3A, 0xFF), new Color32(0x2E, 0xB8, 0x2A, 0xFF),
                new Color32(0x17, 0x7A, 0x1C, 0xFF), new Color32(0x0B, 0x3A, 0x0E, 0xFF), 96f, 10f);
            s.Shoot = Circle("T_ShootButton");
            s.RocketIcon = RocketIcon("T_IconRocket");
            s.Dot = Dot("T_Crosshair");
            s.Shadow = Shadow("T_BlobShadow");
            s.Hand = AssetDatabase.LoadAssetAtPath<Sprite>(HandPath);
            return s;
        }

        /// <summary>Nút bo tròn có gradient, gờ tối dưới đáy, viền đậm, dải bóng phía trên.</summary>
        private static Sprite Pill(string name, int w, int h, Color top, Color bottom, Color lip, Color outline, float radius, float border)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float lipSize = Mathf.Min(18f, h * 0.2f);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float d = RoundRect(x + 0.5f, y + 0.5f, w, h, radius);
                Color c;
                if (border > 0f && d > -border) c = outline;
                else
                {
                    float v = (y - border) / (h - border * 2f);
                    c = Color.Lerp(bottom, top, Mathf.SmoothStep(0f, 1f, v));
                    if (y < border + lipSize) c = Color.Lerp(lip, c, (y - border) / lipSize);
                    if (v > 0.62f && v < 0.86f && d + border < -lipSize) c = Color.Lerp(c, Color.white, 0.3f);
                }
                c.a = Mathf.Clamp01(0.5f - d) * (border > 0f && d > -border ? outline.a : 1f);
                if (border <= 0f) c.a = Mathf.Clamp01(0.5f - d);
                tex.SetPixel(x, y, c);
            }
            return SaveSprite(tex, name);
        }

        /// <summary>Nút bắn tròn: viền trắng dày, lòng đỏ cam gradient, bóng sáng nửa trên.</summary>
        private static Sprite Circle(string name)
        {
            const int size = 320;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color outline = new Color32(0x1A, 0x10, 0x10, 0xFF);
            Color rim = Color.white;
            Color top = new Color32(0xFF, 0x7A, 0x3A, 0xFF);
            Color bottom = new Color32(0xE0, 0x28, 0x18, 0xFF);
            float r0 = size * 0.5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - r0, dy = y + 0.5f - r0;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                Color c;
                if (d > r0 - 10f) c = outline;
                else if (d > r0 - 30f) c = rim;
                else if (d > r0 - 36f) c = outline;
                else
                {
                    float v = (y + 0.5f) / size;
                    c = Color.Lerp(bottom, top, v);
                    // Bóng sáng hình elip ở nửa trên.
                    float ex = dx / (r0 * 0.62f), ey = (dy - r0 * 0.38f) / (r0 * 0.3f);
                    if (ex * ex + ey * ey < 1f) c = Color.Lerp(c, Color.white, 0.25f);
                }
                c.a = Mathf.Clamp01(r0 - d);
                tex.SetPixel(x, y, c);
            }
            return SaveSprite(tex, name);
        }

        /// <summary>Biểu tượng bazooka chéo 30°: ống xám viền đen, đầu rocket đỏ, tay cầm.</summary>
        private static Sprite RocketIcon(string name)
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color outline = new Color32(0x14, 0x14, 0x18, 0xFF);
            Color tube = new Color32(0x6E, 0x86, 0x48, 0xFF);
            Color ring = new Color32(0xD8, 0xDC, 0xE2, 0xFF);
            Color red = new Color32(0xF0, 0x34, 0x28, 0xFF);
            float angle = 30f * Mathf.Deg2Rad;
            float cs = Mathf.Cos(angle), sn = Mathf.Sin(angle);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float px = x + 0.5f - size * 0.5f, py = y + 0.5f - size * 0.5f;
                // Toạ độ dọc theo nòng (u) và vuông góc (v).
                float u = px * cs + py * sn;
                float v = -px * sn + py * cs;
                Color c = new Color(0f, 0f, 0f, 0f);
                // Tay cầm (vẽ trước, nằm dưới ống).
                if (Box(u + 18f, v + 34f, 14f, 26f) < 0f) c = Box(u + 18f, v + 34f, 14f, 26f) > -7f ? outline : tube * 0.7f;
                float body = Box(u + 8f, v, 82f, 22f);
                if (body < 0f)
                {
                    c = body > -7f ? outline : tube;
                    if (body <= -7f && (Mathf.Abs(u + 8f - 70f) < 7f || Mathf.Abs(u + 8f + 70f) < 7f)) c = ring;
                    if (body <= -7f && v > 6f) c = Color.Lerp(c, Color.white, 0.25f);
                }
                // Đầu rocket ló ra ở miệng nòng: hình thoi đỏ.
                float tipU = u - 92f;
                float tip = Mathf.Abs(tipU) * 0.75f + Mathf.Abs(v) - 22f;
                if (tip < 0f && tipU > -16f) c = tip > -7f ? outline : red;
                tex.SetPixel(x, y, c);
            }
            return SaveSprite(tex, name);
        }

        private static float Box(float x, float y, float hx, float hy)
        {
            float qx = Mathf.Abs(x) - hx, qy = Mathf.Abs(y) - hy;
            return new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qy), 0f);
        }

        /// <summary>Tâm ngắm: chấm trắng viền tối.</summary>
        private static Sprite Dot(string name)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r0 = size * 0.5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - r0, dy = y + 0.5f - r0;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                Color c = d < r0 - 12f ? Color.white : new Color(0.1f, 0.1f, 0.12f);
                c.a = Mathf.Clamp01(r0 - 1f - d);
                tex.SetPixel(x, y, c);
            }
            return SaveSprite(tex, name);
        }

        /// <summary>Bóng mờ tròn dưới chân (thay cho shadow map để nhẹ trên Luna).</summary>
        private static Sprite Shadow(string name)
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r0 = size * 0.5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - r0, dy = y + 0.5f - r0;
                float d = Mathf.Sqrt(dx * dx + dy * dy) / r0;
                float a = Mathf.Clamp01(1f - d);
                tex.SetPixel(x, y, new Color(0f, 0.12f, 0f, a * a * 0.45f));
            }
            return SaveSprite(tex, name);
        }

        private static float RoundRect(float x, float y, float w, float h, float r)
        {
            float qx = Mathf.Abs(x - w * 0.5f) - (w * 0.5f - r);
            float qy = Mathf.Abs(y - h * 0.5f) - (h * 0.5f - r);
            float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
            return outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        private static Sprite SaveSprite(Texture2D tex, string name)
        {
            tex.Apply();
            string path = Gen + name + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ------------------------------------------------------------------ scene

        private static void ConfigureRenderSettings()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.66f, 0.7f, 0.76f);
            RenderSettings.fog = false;
        }

        private static void CreateEventSystem(Transform parent)
        {
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            go.transform.SetParent(parent, false);
        }

        private static void CreateAudioManager(Transform parent)
        {
            var go = new GameObject("AudioManager");
            go.transform.SetParent(parent, false);
            var music = go.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            music.volume = 0.3f;
            var sound = go.AddComponent<AudioSource>();
            sound.playOnAwake = false;
            AudioManager manager = go.AddComponent<AudioManager>();
            var so = new SerializedObject(manager);
            so.FindProperty("_audioMusic").objectReferenceValue = music;
            so.FindProperty("_audioSound").objectReferenceValue = sound;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateLight(Transform parent)
        {
            var go = new GameObject("Directional Light");
            go.transform.SetParent(parent, false);
            go.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.97f, 0.92f);
            light.intensity = 1.05f;
            light.shadows = LightShadows.None;
        }

        private static ShooterCamera CreateCamera(Transform parent)
        {
            // Camera ngay sau lưng nhân vật (x = 0), cao hơn đầu để chân tháp nằm trên đầu: nhân vật + tháp cùng ở giữa màn.
            // Ngang: lùi xa hơn + chúc xuống để thấy trọn người (cả chân) lẫn tháp.
            Transform portrait = Home(parent, "Camera Home Portrait", new Vector3(0f, 3.3f, -5.4f), new Vector3(0f, 2.0f, TowerZ));
            Transform landscape = Home(parent, "Camera Home Landscape", new Vector3(0f, 3.6f, -8.5f), new Vector3(0f, 1.6f, TowerZ));

            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            go.tag = "MainCamera";
            go.transform.SetParent(parent, false);
            go.transform.position = portrait.position;
            go.transform.rotation = portrait.rotation;
            var cam = go.GetComponent<Camera>();
            // SolidColor (không dùng Skybox) — tránh lỗi vệt trắng khi build Luna.
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0xB4, 0xE2, 0xF5, 0xFF);
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 220f;
            ShooterCamera c = go.AddComponent<ShooterCamera>();
            var so = new SerializedObject(c);
            so.FindProperty("_portraitHome").objectReferenceValue = portrait;
            so.FindProperty("_landscapeHome").objectReferenceValue = landscape;
            so.FindProperty("_portraitFov").floatValue = 62f;
            so.FindProperty("_landscapeFov").floatValue = 42f;
            so.ApplyModifiedPropertiesWithoutUndo();
            return c;
        }

        private static Transform Home(Transform parent, string name, Vector3 position, Vector3 lookAt)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = position;
            t.rotation = Quaternion.LookRotation(lookAt - position);
            return t;
        }

        private static void BuildGround(Transform parent, Mats m, Sprites sp)
        {
            var env = new GameObject("Environment").transform;
            env.SetParent(parent, false);
            Block(env, "Baseplate", new Vector3(0f, -0.1f, 60f), new Vector3(300f, 0.2f, 440f), m.Ground);
            BlobShadow(env, "Character Shadow", new Vector3(0.1f, 0.01f, 0.05f), new Vector2(1.3f, 1.1f), sp.Shadow);
        }

        private static GameObject BlobShadow(Transform parent, string name, Vector3 position, Vector2 size, Sprite sprite)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f) / (sprite.bounds.size.x);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.sortingOrder = -10;
            return go;
        }

        private static JengaTower BuildTower(Transform parent, Mats m, Sprites sp)
        {
            var go = new GameObject("Jenga Tower");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, 0f, TowerZ);
            var pivot = new GameObject("Lean Pivot").transform;
            pivot.SetParent(go.transform, false);

            var blocks = new List<Transform>();
            var rng = new System.Random(5);
            for (int layer = 0; layer < Layers; layer++)
            {
                bool alongZ = layer % 2 == 1;
                float y = BlockHeight * 0.5f + layer * BlockHeight;
                for (int i = 0; i < 3; i++)
                {
                    float o = (i - 1) * BlockStep;
                    Vector3 pos = alongZ ? new Vector3(o, y, 0f) : new Vector3(0f, y, o);
                    // Khối nằm dọc trục Z: xoay 90° quanh Y để UV gỗ chạy theo chiều dài.
                    Quaternion rot = alongZ ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;
                    Material mat = m.Rainbow[rng.Next(m.Rainbow.Length)];
                    GameObject b = Prim(pivot, PrimitiveType.Cube, "Block " + layer + "-" + i, pos, rot,
                        new Vector3(BlockLength, BlockHeight, BlockWidth), mat);
                    blocks.Add(b.transform);
                }
            }

            // Tâm ngắm trên mặt trước, giữa thân tháp.
            var dot = new GameObject("Crosshair");
            dot.transform.SetParent(pivot, false);
            dot.transform.localPosition = new Vector3(0f, Layers * BlockHeight * 0.5f, -BlockLength * 0.5f - 0.05f);
            dot.transform.localScale = Vector3.one * (0.22f / sp.Dot.bounds.size.x);
            var dr = dot.AddComponent<SpriteRenderer>();
            dr.sprite = sp.Dot;
            dr.sortingOrder = 10;

            GameObject shadow = BlobShadow(go.transform, "Tower Shadow", go.transform.position + new Vector3(0.3f, 0.01f, 0.4f),
                new Vector2(3.4f, 3.4f), sp.Shadow);

            // Mảnh vụn mẫu.
            GameObject debris = Prim(go.transform, PrimitiveType.Cube, "Debris Template", Vector3.zero, Quaternion.identity,
                Vector3.one * 0.2f, m.Rainbow[0]);
            debris.SetActive(false);

            JengaTower tower = go.AddComponent<JengaTower>();
            var so = new SerializedObject(tower);
            so.FindProperty("_pivot").objectReferenceValue = pivot;
            SetArray(so, "_blocks", blocks.ToArray());
            SetArray(so, "_hideOnCollapse", new Object[] { dot, shadow });
            so.FindProperty("_debrisTemplate").objectReferenceValue = debris.transform;
            so.FindProperty("_targetY").vector2Value = new Vector2(1.0f, Layers * BlockHeight - 1.2f);
            so.ApplyModifiedPropertiesWithoutUndo();
            return tower;
        }

        /// <summary>Nhân vật Bacon Hair quay lưng về camera, vác bazooka trên vai phải; ArmPose ép 2 tay cầm súng.</summary>
        private static void BuildCharacter(Transform parent, Mats m, Sprites sp, out Transform gun, out Transform muzzle)
        {
            var root = new GameObject("Character");
            root.transform.SetParent(parent, false);

            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(BaconHairCharacter.PrefabPath);
            if (asset == null) asset = BaconHairCharacter.BuildPrefab();
            var model = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            model.transform.SetParent(root.transform, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;

            // Bazooka dựng bằng khối cơ bản.
            gun = new GameObject("Bazooka").transform;
            gun.SetParent(root.transform, false);
            gun.localPosition = GunPosition;
            Quaternion along = Quaternion.Euler(90f, 0f, 0f);
            Prim(gun, PrimitiveType.Cylinder, "Tube", new Vector3(0f, 0f, 0.2f), along, new Vector3(0.26f, 0.86f, 0.26f), m.GunBody);
            Prim(gun, PrimitiveType.Cylinder, "Front Ring", new Vector3(0f, 0f, 1.02f), along, new Vector3(0.36f, 0.1f, 0.36f), m.GunMetal);
            Prim(gun, PrimitiveType.Cylinder, "Front Bore", new Vector3(0f, 0f, 1.1f), along, new Vector3(0.24f, 0.02f, 0.24f), m.GunDark);
            Prim(gun, PrimitiveType.Cylinder, "Back Ring", new Vector3(0f, 0f, -0.66f), along, new Vector3(0.38f, 0.12f, 0.38f), m.GunMetal);
            Prim(gun, PrimitiveType.Cylinder, "Back Bore", new Vector3(0f, 0f, -0.77f), along, new Vector3(0.26f, 0.02f, 0.26f), m.GunDark);
            Prim(gun, PrimitiveType.Cylinder, "Stripe", new Vector3(0f, 0f, 0.45f), along, new Vector3(0.28f, 0.04f, 0.28f), m.GunStripe);
            Prim(gun, PrimitiveType.Cylinder, "Stripe 2", new Vector3(0f, 0f, -0.2f), along, new Vector3(0.28f, 0.04f, 0.28f), m.GunStripe);
            Prim(gun, PrimitiveType.Cube, "Grip", new Vector3(0f, -0.24f, 0.6f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(0.08f, 0.24f, 0.1f), m.GunDark);
            Prim(gun, PrimitiveType.Cube, "Sight", new Vector3(-0.1f, 0.15f, 0.3f), Quaternion.identity, new Vector3(0.06f, 0.12f, 0.22f), m.GunDark);
            muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(gun, false);
            muzzle.localPosition = new Vector3(0f, 0f, 1.15f);

            Transform gripR = new GameObject("Grip Right Hand").transform;
            gripR.SetParent(gun, false);
            gripR.localPosition = new Vector3(0.02f, -0.37f, 0.65f);
            Transform gripL = new GameObject("Grip Left Hand").transform;
            gripL.SetParent(gun, false);
            gripL.localPosition = new Vector3(-0.1f, -0.12f, 0.5f);

            BaconHairCharacter.AttachArmPose(model, gun);
        }

        /// <summary>Rocket mẫu (inactive): thân + đầu đỏ + cánh + vệt lửa ETFX (đã bỏ AudioSource).</summary>
        private static Rocket BuildRocketTemplate(Transform parent, Mats m)
        {
            var go = new GameObject("Rocket Template");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, -5f, 0f);
            Quaternion along = Quaternion.Euler(90f, 0f, 0f);
            Prim(go.transform, PrimitiveType.Cylinder, "Body", Vector3.zero, along, new Vector3(0.16f, 0.22f, 0.16f), m.RocketBody);
            Prim(go.transform, PrimitiveType.Sphere, "Tip", new Vector3(0f, 0f, 0.24f), Quaternion.identity, new Vector3(0.16f, 0.16f, 0.24f), m.RocketTip);
            Prim(go.transform, PrimitiveType.Cube, "Fin H", new Vector3(0f, 0f, -0.2f), Quaternion.identity, new Vector3(0.36f, 0.03f, 0.12f), m.GunDark);
            Prim(go.transform, PrimitiveType.Cube, "Fin V", new Vector3(0f, 0f, -0.2f), Quaternion.identity, new Vector3(0.03f, 0.36f, 0.12f), m.GunDark);

            var trailAsset = AssetDatabase.LoadAssetAtPath<GameObject>(Fx + "Combat/Missiles/Rocket/RocketMissileFire.prefab");
            if (trailAsset != null)
            {
                var trail = (GameObject)PrefabUtility.InstantiatePrefab(trailAsset);
                PrefabUtility.UnpackPrefabInstance(trail, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                trail.name = "Trail";
                trail.transform.SetParent(go.transform, false);
                trail.transform.localPosition = new Vector3(0f, 0f, -0.15f);
                trail.transform.localRotation = Quaternion.identity;
                trail.transform.localScale = Vector3.one * 0.6f;
                foreach (AudioSource a in trail.GetComponentsInChildren<AudioSource>(true)) Object.DestroyImmediate(a);
            }
            else Debug.LogWarning("[TowerShoot] Missing rocket trail FX");

            Rocket rocket = go.AddComponent<Rocket>();
            go.SetActive(false);
            return rocket;
        }

        // ------------------------------------------------------------------ UI

        private static Ui BuildUi(Transform parent, Sprites sp)
        {
            var canvasGo = new GameObject("UI Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(parent, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            ResponsiveCanvasScaler responsive = canvasGo.AddComponent<ResponsiveCanvasScaler>();
            // Khớp theo chiều cao ở mọi hướng: canvas luôn cao 1920, bố cục neo góc giữ đúng tỉ lệ.
            var rso = new SerializedObject(responsive);
            rso.FindProperty("_portraitMatch").floatValue = 1f;
            rso.FindProperty("_landscapeMatch").floatValue = 1f;
            rso.FindProperty("_squareMatch").floatValue = 1f;
            rso.ApplyModifiedPropertiesWithoutUndo();

            var ui = new Ui();
            RectTransform layout = Full("Layout Root", canvasGo.transform);
            ui.Hud = layout.gameObject.AddComponent<TowerShootHud>();

            ui.Download = MakeButton("Download Button", layout, sp.Green, "DOWNLOAD", 3.1f);

            // Nút bắn tròn + icon bazooka.
            Image shootBg = Img("Shoot Button", layout, sp.Shoot);
            shootBg.raycastTarget = true;
            ui.Shoot = shootBg.gameObject.AddComponent<Button>();
            ui.Shoot.targetGraphic = shootBg;
            ui.Shoot.transition = Selectable.Transition.None;
            CanvasGroup shootGroup = shootBg.gameObject.AddComponent<CanvasGroup>();
            Image icon = Img("Icon", shootBg.rectTransform, sp.RocketIcon);
            Stretch(icon.rectTransform, 0.14f, 0.14f, 0.86f, 0.86f);

            TMP_Text tutorial = Text("Tutorial Text", layout, "TAP TO SHOOT!", 90f, true);
            tutorial.color = new Color(1f, 0.92f, 0.3f);
            // Cho xuống dòng: khung dọc hẹp → 2 dòng, khung ngang rộng → 1 dòng (auto-size chọn cỡ lớn nhất).
            tutorial.textWrappingMode = TextWrappingModes.Normal;
            AutoSize(tutorial);

            Image hand = Img("Hand", layout, sp.Hand);
            hand.rectTransform.pivot = new Vector2(0.36f, 0.97f); // đầu ngón trỏ trong hand.png
            hand.gameObject.SetActive(false);

            // End card = _btnBlock của GameManager: chạm bất kỳ đâu là mở store.
            RectTransform card = Full("End Card", layout);
            Image dim = card.gameObject.AddComponent<Image>();
            dim.color = new Color(0.05f, 0.06f, 0.13f, 0.62f);
            ui.EndCard = card.gameObject.AddComponent<Button>();
            ui.EndCard.targetGraphic = dim;
            ui.EndCard.transition = Selectable.Transition.None;
            CanvasGroup group = card.gameObject.AddComponent<CanvasGroup>();
            RectTransform content = Full("Content", card);
            TMP_Text title = Text("Title", content, "TOWER DOWN!", 150f, true);
            title.color = new Color(1f, 0.86f, 0.2f);
            AutoSize(title);
            StretchRow(title.rectTransform, 300f, 260f);
            TMP_Text sub = Text("Subtitle", content, "CAN YOU KNOCK THEM ALL DOWN?", 60f, true);
            AutoSize(sub);
            StretchRow(sub.rectTransform, 110f, 110f, 0.14f);
            Button endButton = MakeButton("Download Button", content, sp.Green, "DOWNLOAD", 3.1f);
            var endButtonRect = (RectTransform)endButton.transform;
            Object.DestroyImmediate(endButton);
            endButtonRect.GetComponent<Image>().raycastTarget = false;
            Anchor(endButtonRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 320f), new Vector2(680f, 219f));
            card.gameObject.SetActive(false);

            var so = new SerializedObject(ui.Hud);
            so.FindProperty("_downloadButton").objectReferenceValue = ui.Download.transform;
            so.FindProperty("_shootButton").objectReferenceValue = ui.Shoot.transform;
            so.FindProperty("_shootGroup").objectReferenceValue = shootGroup;
            so.FindProperty("_tutorial").objectReferenceValue = tutorial.rectTransform;
            so.FindProperty("_hand").objectReferenceValue = hand.rectTransform;
            so.FindProperty("_endCard").objectReferenceValue = card;
            so.FindProperty("_endCardGroup").objectReferenceValue = group;
            so.FindProperty("_endCardContent").objectReferenceValue = content;
            so.FindProperty("_endCardButton").objectReferenceValue = endButtonRect;
            so.FindProperty("_endTitle").objectReferenceValue = title;
            so.FindProperty("_endSubtitle").objectReferenceValue = sub;
            so.ApplyModifiedPropertiesWithoutUndo();

            ApplyLayout(ui, tutorial.rectTransform, hand.rectTransform);
            return ui;
        }

        /// <summary>
        /// Bố cục khởi đầu (đặt MỘT LẦN, người dựng chỉnh tay sau). Bộ DỌC ghi thẳng vào RectTransform, bộ NGANG
        /// lưu trong OrientationLayout. Canvas luôn cao 1920 (match height); màn dọc rộng ~880–1080, ngang ~2600–4200.
        /// </summary>
        private static void ApplyLayout(Ui ui, RectTransform tutorial, RectTransform hand)
        {
            var download = (RectTransform)ui.Download.transform;
            var shoot = (RectTransform)ui.Shoot.transform;
            Vector2 topRight = new Vector2(1f, 1f), bottomRight = new Vector2(1f, 0f);

            // Dọc. Cách mép trên 110 để né tai thỏ.
            Anchor(download, topRight, topRight, new Vector2(-40f, -110f), new Vector2(380f, 123f));
            // Dọc: nhân vật ở giữa màn nên nút + chữ nằm gọn trong cột trống bên phải (~250 đơn vị ở màn 9:20).
            Anchor(shoot, bottomRight, bottomRight, new Vector2(-20f, 100f), new Vector2(210f, 210f));
            Anchor(tutorial, bottomRight, bottomRight, new Vector2(-14f, 320f), new Vector2(222f, 150f));
            hand.sizeDelta = new Vector2(190f, 190f);

            // Ngang.
            Orient(download, true, Slot(topRight, topRight, new Vector2(-60f, -60f), new Vector2(520f, 168f)));
            Orient(shoot, true, Slot(bottomRight, bottomRight, new Vector2(-160f, 140f), new Vector2(440f, 440f)));
            Orient(tutorial, true, Slot(bottomRight, bottomRight, new Vector2(-110f, 600f), new Vector2(540f, 230f)));
            Orient(hand, false, Slot(hand.anchorMin, hand.pivot, hand.anchoredPosition, new Vector2(270f, 270f)));
        }

        private static OrientationLayout.Slot Slot(Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            return new OrientationLayout.Slot { AnchorMin = anchor, AnchorMax = anchor, Pivot = pivot, Position = position, Size = size };
        }

        private static void Orient(RectTransform rect, bool applyPosition, OrientationLayout.Slot landscape)
        {
            if (rect == null) return;
            OrientationLayout layout = rect.GetComponent<OrientationLayout>();
            if (layout == null) layout = rect.gameObject.AddComponent<OrientationLayout>();
            layout.SetSlots(layout.CurrentAsSlot(), landscape);
            var lso = new SerializedObject(layout);
            lso.FindProperty("_applyPosition").boolValue = applyPosition;
            lso.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(layout);
        }

        /// <summary>Hàng ngang chừa lề margin mỗi bên (mặc định 5% → rộng 90% cha), cao height, tâm cách giữa cha y đơn vị.</summary>
        private static void StretchRow(RectTransform rect, float y, float height, float margin = 0.05f)
        {
            rect.anchorMin = new Vector2(margin, 0.5f);
            rect.anchorMax = new Vector2(1f - margin, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(0f, height);
            rect.anchoredPosition = new Vector2(0f, y);
        }

        private static void Anchor(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        private static Button MakeButton(string name, Transform parent, Sprite sprite, string label, float aspect)
        {
            Image img = Img(name, parent, sprite);
            img.preserveAspect = false;
            img.raycastTarget = true;
            img.rectTransform.sizeDelta = new Vector2(540f, 540f / aspect);
            var button = img.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            button.transition = Selectable.Transition.None;
            TMP_Text text = Text("Label", img.rectTransform, label, 80f, true);
            Stretch(text.rectTransform, 0.1f, 0.2f, 0.9f, 0.85f);
            AutoSize(text);
            return button;
        }

        private static GameManager CreateGameManager(GameObject root, Ui ui)
        {
            GameManager manager = root.AddComponent<GameManager>();
            var so = new SerializedObject(manager);
            // Luna "End Time" = 15s: hết giờ mà chưa đổ tháp → end card, rồi mở store sau 1s.
            so.FindProperty("_endTime").intValue = 15;
            so.FindProperty("_storeOnEndTime").boolValue = false;
            so.FindProperty("_autoStoreAfterEndcard").boolValue = false;
            so.FindProperty("_tapToCtaMode").boolValue = false;
            so.FindProperty("_eggRaisingMode").boolValue = false;
            so.FindProperty("_totalEvent").intValue = 0;
            so.FindProperty("_btnBlock").objectReferenceValue = ui.EndCard;
            Ref(so, "_backgroundMusic", "Assets/Sound/Easy Parkour Music.mp3");
            so.ApplyModifiedPropertiesWithoutUndo();
            return manager;
        }

        // ------------------------------------------------------------------ helpers

        private static GameObject Block(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            return Prim(parent, PrimitiveType.Cube, name, position, Quaternion.identity, size, material);
        }

        private static GameObject Prim(Transform parent, PrimitiveType type, string name, Vector3 localPosition,
            Quaternion localRotation, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = localRotation;
            go.transform.localScale = scale;
            Renderer r = go.GetComponent<Renderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        private static void Ref(SerializedObject so, string field, string path)
        {
            Object asset = AssetDatabase.LoadAssetAtPath<Object>(path);
            if (asset == null) Debug.LogWarning("[TowerShoot] Missing asset: " + path);
            so.FindProperty(field).objectReferenceValue = asset;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        private static void SetArray(SerializedObject so, string field, Object[] values)
        {
            SerializedProperty property = so.FindProperty(field);
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        private static RectTransform Rect(string name, Transform parent)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            return rect;
        }

        private static RectTransform Full(string name, Transform parent)
        {
            RectTransform rect = Rect(name, parent);
            Stretch(rect, 0f, 0f, 1f, 1f);
            return rect;
        }

        private static void Stretch(RectTransform rect, float xMin, float yMin, float xMax, float yMax)
        {
            rect.anchorMin = new Vector2(xMin, yMin);
            rect.anchorMax = new Vector2(xMax, yMax);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static Image Img(string name, Transform parent, Sprite sprite)
        {
            RectTransform rect = Rect(name, parent);
            rect.sizeDelta = new Vector2(200f, 200f);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        private static TMP_Text Text(string name, Transform parent, string value, float size, bool outline)
        {
            RectTransform rect = Rect(name, parent);
            rect.sizeDelta = new Vector2(900f, 200f);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = _font;
            if (outline && _fontOutline != null) text.fontSharedMaterial = _fontOutline;
            text.text = value;
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return text;
        }

        private static void AutoSize(TMP_Text text)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = 6f;
            text.fontSizeMax = 400f;
        }
    }
}
