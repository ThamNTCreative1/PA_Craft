using System;
using System.IO;
using Playable.CannonLaunch;
using Playable.TowerShoot.EditorTools;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Playable.BladeCut.EditorTools
{
    /// <summary>
    /// Dựng playable "Blade Cut" vào scene MỚI Assets/_Playable_/Scenes/BladeCut.unity (không đụng Gameplay.unity).
    /// Nhân vật chính = nhân vật obby BaconHair (cùng prefab với Tower Shoot). Quái = BaconHair nhuộm đỏ.
    /// Sau khi đã chỉnh tay trong scene thì KHÔNG chạy lại menu này (sẽ mất chỉnh sửa).
    /// </summary>
    public static class BladeCutSetup
    {
        private const string Root = "Assets/_Playable_/BladeCut/";
        private const string Gen = Root + "Generated/";
        private const string ScenePath = "Assets/_Playable_/Scenes/BladeCut.unity";
        private const string FontPath = "Assets/_Playable_/ChooseMonster/Generated/FFFFORWA Static SDF.asset";
        private const string FontOutlinePath = "Assets/_Playable_/ChooseMonster/Generated/FFFFORWA Static Outline.mat";
        private const string HandPath = "Assets/_Playable_/TempleRun/UI/Sprites/hand.png";
        private const string ButtonPath = "Assets/_Playable_/TowerShoot/Generated/T_ButtonGreen.png";
        private const string ShadowPath = "Assets/_Playable_/TowerShoot/Generated/T_BlobShadow.png";
        private const string Fx = "Assets/Epic Toon FX/Prefabs/";
        private const string MonsterAudio = "Assets/_Playable_/MonsterArmy/Audio/";

        private static TMP_FontAsset _font;
        private static Material _fontOutline;
        private static Mats _m;
        private static Sprites _sp;

        private sealed class Mats
        {
            public Material Blade, Guard, Handle, EnemyBlade, Enemy;
        }

        private sealed class Sprites
        {
            public Sprite Ring, Knob, White, Button, Hand, Shadow;
        }

        private sealed class Ui
        {
            public BladeCutHud Hud;
            public Button EndCard;
        }

        [MenuItem("Tools/Blade Cut/Setup Playable")]
        public static void Apply()
        {
            bool exists = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null;
            if (exists && !Application.isBatchMode && !EditorUtility.DisplayDialog("Blade Cut",
                    "BladeCut.unity đã tồn tại. Dựng lại sẽ XOÁ mọi chỉnh tay trong scene đó. Tiếp tục?", "Dựng lại", "Huỷ"))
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
            Random.InitState(1234);

            _m = BuildMaterials();
            _sp = BuildSprites();
            DemoMaps.Prepare();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            DemoMaps.ApplyRenderSettings();

            var root = new GameObject("BladeCutPlayable");
            CreateEventSystem(root.transform);
            CreateAudioManager(root.transform);
            CreateLight(root.transform);

            Fighter player = MakeFighter(root.transform, "Player", Vector3.zero, 0f, 1f, false, null, _m.Blade);
            var levels = new BladeCutController.Level[3];
            levels[0] = BuildLevel1(root.transform);
            levels[1] = BuildLevel2(root.transform);
            levels[2] = BuildLevel3(root.transform);

            FollowCamera cam = CreateCamera(root.transform, player.transform);
            Ui ui = BuildUi(root.transform);
            GameManager gameManager = CreateGameManager(root, ui);

            var controller = root.AddComponent<BladeCutController>();
            var so = new SerializedObject(controller);
            so.FindProperty("_gameManager").objectReferenceValue = gameManager;
            so.FindProperty("_camera").objectReferenceValue = cam;
            so.FindProperty("_cameraComponent").objectReferenceValue = cam.GetComponent<Camera>();
            so.FindProperty("_hud").objectReferenceValue = ui.Hud;
            so.FindProperty("_player").objectReferenceValue = player;
            WriteLevels(so.FindProperty("_levels"), levels);
            Ref(so, "_slashFx", Fx + "Combat/Sword/Slash/SwordSlashThick/SwordSlashThickWhite.prefab");
            Ref(so, "_bloodFx", Fx + "Combat/Blood/Red/BloodExplosion.prefab");
            Ref(so, "_bigBloodFx", Fx + "Combat/Blood/Red/BloodSplatCritical.prefab");
            Ref(so, "_dustFx", Fx + "Environment/Dust/DustDirtyPoof.prefab");
            Ref(so, "_swingClip", "Assets/Game/Audios/SoundFX/weapons/sword-sound.mp3");
            Ref(so, "_hitClip", MonsterAudio + "AxeHit.ogg");
            Ref(so, "_dieClip", MonsterAudio + "EnemyGetDamage.ogg");
            Ref(so, "_giantFallClip", "Assets/_Playable_/Sound/446625__idkmrgarcia__explosion.wav");
            Ref(so, "_winClip", "Assets/Sound/win.wav");
            Ref(so, "_cheerClip", "Assets/_Playable_/Sound/yeah-kids.mp3");
            Ref(so, "_whooshClip", MonsterAudio + "Fireball.ogg");
            so.ApplyModifiedPropertiesWithoutUndo();

            // Chỉ level 1 bật lúc mở scene.
            for (int i = 0; i < levels.Length; i++) levels[i].Root.SetActive(i == 0);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[BladeCut] Đã dựng " + ScenePath);
        }

        private static void WriteLevels(SerializedProperty prop, BladeCutController.Level[] levels)
        {
            prop.arraySize = levels.Length;
            for (int i = 0; i < levels.Length; i++)
            {
                BladeCutController.Level lv = levels[i];
                SerializedProperty e = prop.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("Root").objectReferenceValue = lv.Root;
                e.FindPropertyRelative("PlayerSpawn").objectReferenceValue = lv.PlayerSpawn;
                SerializedProperty enemies = e.FindPropertyRelative("Enemies");
                enemies.arraySize = lv.Enemies.Length;
                for (int j = 0; j < lv.Enemies.Length; j++) enemies.GetArrayElementAtIndex(j).objectReferenceValue = lv.Enemies[j];
                e.FindPropertyRelative("Giant").boolValue = lv.Giant;
                e.FindPropertyRelative("Hint").stringValue = lv.Hint;
                e.FindPropertyRelative("Background").colorValue = lv.Background;
                e.FindPropertyRelative("Arena").vector4Value = lv.Arena;
                SerializedProperty f = e.FindPropertyRelative("Framing");
                f.FindPropertyRelative("PortraitOffset").vector3Value = lv.Framing.PortraitOffset;
                f.FindPropertyRelative("LandscapeOffset").vector3Value = lv.Framing.LandscapeOffset;
                f.FindPropertyRelative("LookOffset").vector3Value = lv.Framing.LookOffset;
                f.FindPropertyRelative("PortraitFov").floatValue = lv.Framing.PortraitFov;
                f.FindPropertyRelative("LandscapeFov").floatValue = lv.Framing.LandscapeFov;
            }
        }

        // ------------------------------------------------------------------ levels

        /// <summary>Level 1 — bãi đá xám, đồi đá phía xa. Đối đầu 1:1.</summary>
        private static BladeCutController.Level BuildLevel1(Transform parent)
        {
            Transform lv = new GameObject("Level 1 - Rocky Field").transform;
            lv.SetParent(parent, false);
            // Map theo bố cục playable demo (xem DemoMaps).
            DemoMaps.Build(0, DemoMaps.NewEnv(lv));
            Transform spawn = Spawn(lv, new Vector3(0f, 0f, 0f));
            Fighter e = MakeFighter(lv, "Enemy", new Vector3(0f, 0f, 7f), 180f, 1f, true, _m.Enemy, _m.EnemyBlade);
            return new BladeCutController.Level
            {
                Root = lv.gameObject, PlayerSpawn = spawn, Enemies = new[] { e }, Giant = false,
                Hint = "DRAG TO USE BLADE CUT", Background = DemoMaps.Sky(0),
                Arena = new Vector4(-6f, 6f, -2f, 12f), Framing = NormalFraming()
            };
        }

        /// <summary>Level 2 — đồi cỏ, cây, hoa tím. Đối đầu 1:3.</summary>
        private static BladeCutController.Level BuildLevel2(Transform parent)
        {
            Transform lv = new GameObject("Level 2 - Grass Hills").transform;
            lv.SetParent(parent, false);
            // Map theo bố cục playable demo (xem DemoMaps).
            DemoMaps.Build(1, DemoMaps.NewEnv(lv));
            Transform spawn = Spawn(lv, new Vector3(0f, 0f, 0f));
            Fighter a = MakeFighter(lv, "Enemy Left", new Vector3(-2.8f, 0f, 8.5f), 160f, 1f, true, _m.Enemy, _m.EnemyBlade);
            Fighter b = MakeFighter(lv, "Enemy Center", new Vector3(0f, 0f, 11.5f), 180f, 1f, true, _m.Enemy, _m.EnemyBlade);
            Fighter c = MakeFighter(lv, "Enemy Right", new Vector3(2.8f, 0f, 8.5f), 200f, 1f, true, _m.Enemy, _m.EnemyBlade);
            return new BladeCutController.Level
            {
                Root = lv.gameObject, PlayerSpawn = spawn, Enemies = new[] { a, b, c }, Giant = false,
                Hint = "DRAG TO USE BLADE CUT", Background = DemoMaps.Sky(1),
                Arena = new Vector4(-7f, 7f, -2f, 16f), Framing = NormalFraming()
            };
        }

        /// <summary>Level 3 — sân thượng thành phố, quái khổng lồ. Chạm → CTA.</summary>
        private static BladeCutController.Level BuildLevel3(Transform parent)
        {
            Transform lv = new GameObject("Level 3 - Giant Rooftop").transform;
            lv.SetParent(parent, false);
            // Map theo bố cục playable demo (xem DemoMaps).
            DemoMaps.Build(2, DemoMaps.NewEnv(lv));
            Transform spawn = Spawn(lv, new Vector3(0f, 0f, 0f));
            Fighter main = MakeFighter(lv, "Giant", new Vector3(0f, 0f, 11f), 180f, 4.2f, true, _m.Enemy, _m.EnemyBlade);
            Fighter left = MakeFighter(lv, "Giant Left", new Vector3(-8.5f, 0f, 16f), 165f, 3.6f, true, _m.Enemy, _m.EnemyBlade);
            Fighter right = MakeFighter(lv, "Giant Right", new Vector3(8.5f, 0f, 16f), 195f, 3.6f, true, _m.Enemy, _m.EnemyBlade);
            return new BladeCutController.Level
            {
                Root = lv.gameObject, PlayerSpawn = spawn, Enemies = new[] { main, left, right }, Giant = true,
                Hint = "TAP TO KILL THE GIANT", Background = DemoMaps.Sky(2),
                Arena = new Vector4(-10f, 10f, -2f, 20f),
                Framing = new FollowCamera.Framing
                {
                    PortraitOffset = new Vector3(0f, 2.6f, -8.5f), LandscapeOffset = new Vector3(0f, 2.8f, -9.5f),
                    LookOffset = new Vector3(0f, 5.5f, 10f), PortraitFov = 66f, LandscapeFov = 50f
                }
            };
        }

        private static FollowCamera.Framing NormalFraming()
        {
            return new FollowCamera.Framing
            {
                PortraitOffset = new Vector3(0f, 4.6f, -6.2f), LandscapeOffset = new Vector3(0f, 3.9f, -6.6f),
                LookOffset = new Vector3(0f, 1f, 5f), PortraitFov = 60f, LandscapeFov = 40f
            };
        }

        private static Transform Spawn(Transform parent, Vector3 position)
        {
            Transform t = new GameObject("Player Spawn").transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            return t;
        }

        // ------------------------------------------------------------------ fighters

        /// <summary>Nhân vật BaconHair + kiếm tay phải + bóng + Fighter. tint = null giữ màu gốc (người chơi).</summary>
        private static Fighter MakeFighter(Transform parent, string name, Vector3 position, float yaw, float scale, bool guard,
            Material tint, Material bladeMat)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);

            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(BaconHairCharacter.PrefabPath);
            if (asset == null) asset = BaconHairCharacter.BuildPrefab();
            var body = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            body.transform.SetParent(root, false);
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.identity;
            if (tint != null)
                foreach (SkinnedMeshRenderer smr in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    smr.sharedMaterial = tint;
            Transform model = body.transform.Find("Model");

            // Kiếm dựng trong toạ độ gốc nhân vật lúc A-pose (chưa xoay/scale), rồi gắn vào xương bàn tay phải.
            Transform hand = BaconHairCharacter.Find(body.transform, BaconHairCharacter.RightEnd);
            Transform sword = BuildSword(root, bladeMat);
            sword.position = hand.position + new Vector3(0.02f, -0.07f, 0.03f);
            sword.rotation = Quaternion.identity;
            sword.SetParent(hand, true);

            GameObject shadow = null;
            if (_sp.Shadow != null)
            {
                var sh = new GameObject("Shadow", typeof(SpriteRenderer));
                sh.transform.SetParent(root, false);
                sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
                sh.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                sh.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
                var sr = sh.GetComponent<SpriteRenderer>();
                sr.sprite = _sp.Shadow;
                sr.color = new Color(0f, 0f, 0f, 0.45f);
                sr.sortingOrder = -10;
                shadow = sh;
            }

            Fighter f = root.gameObject.AddComponent<Fighter>();
            var so = new SerializedObject(f);
            Transform b = body.transform;
            so.FindProperty("_model").objectReferenceValue = model;
            so.FindProperty("_hips").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:Hips_01_20");
            so.FindProperty("_spine").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:Spine_02_21");
            so.FindProperty("_chest").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:Spine2_04_23");
            so.FindProperty("_head").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:Head_06_25");
            so.FindProperty("_rightArm").objectReferenceValue = BaconHairCharacter.Find(b, BaconHairCharacter.RightUpper);
            so.FindProperty("_rightForeArm").objectReferenceValue = BaconHairCharacter.Find(b, BaconHairCharacter.RightLower);
            so.FindProperty("_rightHand").objectReferenceValue = hand;
            so.FindProperty("_leftArm").objectReferenceValue = BaconHairCharacter.Find(b, BaconHairCharacter.LeftUpper);
            so.FindProperty("_leftForeArm").objectReferenceValue = BaconHairCharacter.Find(b, BaconHairCharacter.LeftLower);
            so.FindProperty("_leftHand").objectReferenceValue = BaconHairCharacter.Find(b, BaconHairCharacter.LeftEnd);
            so.FindProperty("_rightUpLeg").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:RightUpLeg_028_48");
            so.FindProperty("_rightLeg").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:RightLeg_029_49");
            so.FindProperty("_leftUpLeg").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:LeftUpLeg_023_43");
            so.FindProperty("_leftLeg").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:LeftLeg_024_44");
            so.FindProperty("_sword").objectReferenceValue = sword;
            so.FindProperty("_shadow").objectReferenceValue = shadow;
            so.FindProperty("_guard").boolValue = guard;
            so.ApplyModifiedPropertiesWithoutUndo();

            root.localPosition = position;
            root.localRotation = Quaternion.Euler(0f, yaw, 0f);
            root.localScale = Vector3.one * scale;
            return f;
        }

        /// <summary>Kiếm bản rộng: chuôi tại gốc, lưỡi chĩa +Z.</summary>
        private static Transform BuildSword(Transform parent, Material bladeMat)
        {
            Transform s = new GameObject("Sword").transform;
            s.SetParent(parent, false);
            Prim(s, PrimitiveType.Cylinder, "Handle", new Vector3(0f, 0f, 0.02f), Quaternion.Euler(90f, 0f, 0f), new Vector3(0.05f, 0.11f, 0.05f), _m.Handle);
            Prim(s, PrimitiveType.Sphere, "Pommel", new Vector3(0f, 0f, -0.1f), Quaternion.identity, new Vector3(0.08f, 0.08f, 0.08f), _m.Guard);
            Prim(s, PrimitiveType.Cube, "Guard", new Vector3(0f, 0f, 0.14f), Quaternion.identity, new Vector3(0.3f, 0.05f, 0.06f), _m.Guard);
            Prim(s, PrimitiveType.Cube, "Blade", new Vector3(0f, 0f, 0.66f), Quaternion.identity, new Vector3(0.1f, 0.022f, 0.96f), bladeMat);
            Prim(s, PrimitiveType.Cube, "Tip", new Vector3(0f, 0f, 1.14f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.071f, 0.022f, 0.071f), bladeMat);
            return s;
        }

        // ------------------------------------------------------------------ materials / sprites

        private static Mats BuildMaterials()
        {
            var baconTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Playable_/TowerShoot/Character/BaconHair/Source/textures/Scene_-_Root_diffuse.png");
            var m = new Mats();
            m.Blade = Lit("M_Blade", new Color(0.86f, 0.88f, 0.92f), null, Vector2.one, 0.85f, 0.75f);
            m.EnemyBlade = Lit("M_EnemyBlade", new Color(0.55f, 0.57f, 0.62f), null, Vector2.one, 0.7f, 0.6f);
            m.Guard = Lit("M_SwordGuard", new Color(0.95f, 0.72f, 0.2f), null, Vector2.one, 0.6f, 0.6f);
            m.Handle = Lit("M_SwordHandle", new Color(0.22f, 0.13f, 0.08f), null, Vector2.one);
            // Quái: BaconHair nhuộm đỏ cho khác hẳn người chơi.
            m.Enemy = Lit("M_Enemy", new Color(1f, 0.42f, 0.38f), baconTex, Vector2.one, 0f, 0.25f);
            return m;
        }

        private static Material Lit(string name, Color color, Texture2D tex, Vector2 tiling, float metallic = 0f, float smooth = 0.1f)
        {
            string path = Gen + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard")) { name = name };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = Shader.Find("Standard");
            mat.color = color;
            mat.mainTexture = tex;
            mat.mainTextureScale = tiling;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", smooth);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Sprites BuildSprites()
        {
            var sp = new Sprites();
            sp.Ring = CircleSprite("T_JoystickRing", true);
            sp.Knob = CircleSprite("T_JoystickKnob", false);
            sp.White = SquareSprite("T_White");
            sp.Button = AssetDatabase.LoadAssetAtPath<Sprite>(ButtonPath);
            sp.Hand = AssetDatabase.LoadAssetAtPath<Sprite>(HandPath);
            sp.Shadow = AssetDatabase.LoadAssetAtPath<Sprite>(ShadowPath);
            if (sp.Button == null) Debug.LogWarning("[BladeCut] Missing " + ButtonPath);
            if (sp.Hand == null) Debug.LogWarning("[BladeCut] Missing " + HandPath);
            return sp;
        }

        private static Sprite CircleSprite(string name, bool ring)
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                // Lõi trắng + viền tối mờ bên ngoài để nổi trên cả nền sáng (sàn trắng Level 3).
                const float edge = 10f;
                float outer = Mathf.Clamp01(c - 2f - d);
                float white;
                if (ring)
                {
                    float inner = Mathf.Clamp01(d - (c - 16f - edge));
                    white = Mathf.Min(Mathf.Clamp01(c - 2f - edge - d), Mathf.Clamp01(d - (c - 16f)));
                    outer = Mathf.Min(outer, inner);
                }
                else white = Mathf.Clamp01(c - 2f - edge - d);
                float shade = outer * 0.45f;
                float a = white + shade * (1f - white);
                float v = a > 0f ? white / a : 1f;
                tex.SetPixel(x, y, new Color(v, v, v, a));
            }
            tex.Apply();
            return SaveSprite(SaveTexture(tex, name, TextureWrapMode.Clamp), name);
        }

        private static Sprite SquareSprite(string name)
        {
            var tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                tex.SetPixel(x, y, Color.white);
            tex.Apply();
            return SaveSprite(SaveTexture(tex, name, TextureWrapMode.Clamp), name);
        }

        private static Texture2D SaveTexture(Texture2D tex, string name, TextureWrapMode wrap)
        {
            string path = Gen + name + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.wrapMode = wrap;
            importer.mipmapEnabled = wrap == TextureWrapMode.Repeat;
            importer.maxTextureSize = 512;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Sprite SaveSprite(Texture2D tex, string name)
        {
            string path = AssetDatabase.GetAssetPath(tex);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ------------------------------------------------------------------ scene basics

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
            go.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.97f, 0.92f);
            light.intensity = 1.1f;
            light.shadows = LightShadows.None;
        }

        private static FollowCamera CreateCamera(Transform parent, Transform target)
        {
            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            go.tag = "MainCamera";
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, 4.6f, -6.2f);
            go.transform.LookAt(new Vector3(0f, 1f, 5f));
            var cam = go.GetComponent<Camera>();
            // SolidColor (không dùng Skybox) — tránh lỗi vệt trắng khi build Luna.
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0xA9, 0xD3, 0xF0, 0xFF);
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 200f;
            FollowCamera c = go.AddComponent<FollowCamera>();
            var so = new SerializedObject(c);
            so.FindProperty("_target").objectReferenceValue = target;
            so.ApplyModifiedPropertiesWithoutUndo();
            return c;
        }

        private static GameManager CreateGameManager(GameObject root, Ui ui)
        {
            GameManager manager = root.AddComponent<GameManager>();
            var so = new SerializedObject(manager);
            // Luna "End Time" = 45s: hết giờ mà chưa xong → end card, rồi mở store sau 1s.
            so.FindProperty("_endTime").intValue = 45;
            so.FindProperty("_storeOnEndTime").boolValue = false;
            so.FindProperty("_autoStoreAfterEndcard").boolValue = false;
            so.FindProperty("_tapToCtaMode").boolValue = false;
            so.FindProperty("_eggRaisingMode").boolValue = false;
            so.FindProperty("_totalEvent").intValue = 0;
            so.FindProperty("_btnBlock").objectReferenceValue = ui.EndCard;
            Ref(so, "_backgroundMusic", MonsterAudio + "BattleMusic.ogg");
            so.ApplyModifiedPropertiesWithoutUndo();
            return manager;
        }

        // ------------------------------------------------------------------ UI

        private static Ui BuildUi(Transform parent)
        {
            var canvasGo = new GameObject("UI Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(parent, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            ResponsiveCanvasScaler responsive = canvasGo.AddComponent<ResponsiveCanvasScaler>();
            // Khớp theo chiều cao ở mọi hướng: canvas luôn cao 1920; bố cục ngang lưu riêng trong OrientationLayout.
            var rso = new SerializedObject(responsive);
            rso.FindProperty("_portraitMatch").floatValue = 1f;
            rso.FindProperty("_landscapeMatch").floatValue = 1f;
            rso.FindProperty("_squareMatch").floatValue = 1f;
            rso.ApplyModifiedPropertiesWithoutUndo();

            var ui = new Ui();
            RectTransform layout = Full("Layout Root", canvasGo.transform);
            ui.Hud = layout.gameObject.AddComponent<BladeCutHud>();

            // Chữ Level (trên cùng giữa) — KHÔNG có icon game / nút Play Now.
            TMP_Text level = Text("Level Text", layout, "LEVEL 1", 110f, true);
            AutoSize(level, 150f);

            // Joystick nổi + chữ hướng dẫn + bàn tay.
            TMP_Text tutorial = Text("Tutorial Text", layout, "DRAG TO USE BLADE CUT", 90f, true);
            tutorial.color = Color.white;
            AutoSize(tutorial, 110f);

            Image ring = Img("Joystick", layout, _sp.Ring);
            ring.color = new Color(1f, 1f, 1f, 0.95f);
            CanvasGroup joyGroup = ring.gameObject.AddComponent<CanvasGroup>();
            joyGroup.blocksRaycasts = false;
            Image knob = Img("Knob", ring.rectTransform, _sp.Knob);
            Stretch(knob.rectTransform, 0.3f, 0.3f, 0.7f, 0.7f);
            knob.color = Color.white;

            Image hand = Img("Hand", layout, _sp.Hand);
            hand.rectTransform.pivot = new Vector2(0.36f, 0.97f); // đầu ngón trỏ trong hand.png
            hand.gameObject.SetActive(false);

            // Banner LEVEL COMPLETED: phủ toàn màn, lớp đen alpha 0.8, chữ ở giữa.
            RectTransform complete = Full("Level Complete", layout);
            CanvasGroup completeGroup = complete.gameObject.AddComponent<CanvasGroup>();
            completeGroup.blocksRaycasts = false;
            Image completeDim = Img("Dim", complete, _sp.White);
            completeDim.preserveAspect = false;
            completeDim.color = new Color(0f, 0f, 0f, 0.8f);
            Stretch(completeDim.rectTransform, 0f, 0f, 1f, 1f);
            TMP_Text completeText = Text("Text", complete, "LEVEL\nCOMPLETED", 200f, true);
            completeText.color = new Color(1f, 0.82f, 0.2f);
            completeText.textWrappingMode = TextWrappingModes.Normal;
            AutoSize(completeText, 260f);
            // Pháo giấy UI nằm trên cùng (đè lên lớp đen + chữ).
            RectTransform confettiRect = Full("Confetti", complete);
            UIConfetti confetti = confettiRect.gameObject.AddComponent<UIConfetti>();
            var cso = new SerializedObject(confetti);
            cso.FindProperty("_sprite").objectReferenceValue = _sp.White;
            cso.ApplyModifiedPropertiesWithoutUndo();
            complete.gameObject.SetActive(false);

            // Màn trắng chuyển cảnh.
            Image fade = Img("Fade", layout, _sp.White);
            fade.preserveAspect = false;
            Stretch(fade.rectTransform, 0f, 0f, 1f, 1f);
            CanvasGroup fadeGroup = fade.gameObject.AddComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;

            // End card = _btnBlock của GameManager: chạm bất kỳ đâu là mở store.
            RectTransform card = Full("End Card", layout);
            Image dim = card.gameObject.AddComponent<Image>();
            dim.color = new Color(0.04f, 0.05f, 0.12f, 0.7f);
            ui.EndCard = card.gameObject.AddComponent<Button>();
            ui.EndCard.targetGraphic = dim;
            ui.EndCard.transition = Selectable.Transition.None;
            CanvasGroup group = card.gameObject.AddComponent<CanvasGroup>();
            RectTransform content = Full("Content", card);
            TMP_Text title = Text("Title", content, "YOU WIN!", 220f, true);
            title.color = new Color(1f, 0.82f, 0.2f);
            AutoSize(title, 340f);
            TMP_Text sub = Text("Subtitle", content, "SLICE THROUGH EVERY LEVEL!", 90f, true);
            sub.textWrappingMode = TextWrappingModes.Normal;
            AutoSize(sub, 110f);
            Image endButton = Img("Play Button", content, _sp.Button);
            endButton.preserveAspect = false;
            TMP_Text label = Text("Label", endButton.rectTransform, "PLAY NOW", 120f, true);
            Stretch(label.rectTransform, 0.08f, 0.2f, 0.92f, 0.86f);
            AutoSize(label, 150f);
            card.gameObject.SetActive(false);

            var so = new SerializedObject(ui.Hud);
            so.FindProperty("_canvas").objectReferenceValue = canvas;
            so.FindProperty("_levelText").objectReferenceValue = level;
            so.FindProperty("_tutorialText").objectReferenceValue = tutorial;
            so.FindProperty("_joystick").objectReferenceValue = ring.rectTransform;
            so.FindProperty("_knob").objectReferenceValue = knob.rectTransform;
            so.FindProperty("_joystickGroup").objectReferenceValue = joyGroup;
            so.FindProperty("_hand").objectReferenceValue = hand.rectTransform;
            so.FindProperty("_levelComplete").objectReferenceValue = complete;
            so.FindProperty("_levelCompleteGroup").objectReferenceValue = completeGroup;
            so.FindProperty("_levelCompleteText").objectReferenceValue = completeText.rectTransform;
            so.FindProperty("_confetti").objectReferenceValue = confetti;
            so.FindProperty("_fade").objectReferenceValue = fadeGroup;
            so.FindProperty("_endCard").objectReferenceValue = card;
            so.FindProperty("_endCardGroup").objectReferenceValue = group;
            so.FindProperty("_endCardContent").objectReferenceValue = content;
            so.FindProperty("_endCardButton").objectReferenceValue = endButton.rectTransform;
            so.FindProperty("_endTitle").objectReferenceValue = title;
            so.FindProperty("_endSubtitle").objectReferenceValue = sub;
            so.ApplyModifiedPropertiesWithoutUndo();

            ApplyLayout(level.rectTransform, tutorial.rectTransform, ring.rectTransform, hand.rectTransform, completeText.rectTransform,
                title.rectTransform, sub.rectTransform, endButton.rectTransform);
            return ui;
        }

        /// <summary>
        /// Bố cục khởi đầu (đặt MỘT LẦN, người dựng chỉnh tay sau). Bộ DỌC ghi thẳng vào RectTransform, bộ NGANG
        /// lưu trong OrientationLayout. Canvas luôn cao 1920; dọc rộng ~880–1080, ngang ~2600–4200.
        /// Chữ / nút của Level Completed + end card để to ở cả 2 hướng (ngang dùng khung rộng hơn hẳn).
        /// </summary>
        private static void ApplyLayout(RectTransform level, RectTransform tutorial, RectTransform joystick, RectTransform hand,
            RectTransform complete, RectTransform title, RectTransform sub, RectTransform button)
        {
            Vector2 top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f), mid = new Vector2(0.5f, 0.5f);

            // Dọc.
            Anchor(level, top, top, new Vector2(0f, -110f), new Vector2(760f, 150f));
            // Chữ dài neo giãn theo bề ngang (lề 4%) để không tràn ở màn dọc hẹp (9:20 ≈ 860 đơn vị).
            Row(tutorial, 0f, 0f, 500f, 130f, 0.04f);
            Anchor(joystick, bottom, mid, new Vector2(0f, 330f), new Vector2(300f, 300f));
            hand.sizeDelta = new Vector2(210f, 210f);
            Row(complete, 0.5f, 0.5f, 0f, 560f, 0.03f);
            Row(title, 0.5f, 0.5f, 430f, 300f, 0.03f);
            Row(sub, 0.5f, 0.5f, 150f, 220f, 0.06f);
            Row(button, 0.5f, 0.5f, -320f, 270f, 0.1f);

            // Ngang.
            Orient(level, true, Slot(top, top, new Vector2(0f, -70f), new Vector2(1100f, 190f)));
            Orient(tutorial, true, Slot(bottom, bottom, new Vector2(0f, 470f), new Vector2(1900f, 170f)));
            Orient(joystick, true, Slot(bottom, mid, new Vector2(0f, 270f), new Vector2(340f, 340f)));
            Orient(hand, false, Slot(hand.anchorMin, hand.pivot, hand.anchoredPosition, new Vector2(240f, 240f)));
            Orient(complete, true, Slot(mid, mid, Vector2.zero, new Vector2(2200f, 700f)));
            Orient(title, true, Slot(mid, mid, new Vector2(0f, 470f), new Vector2(2200f, 380f)));
            Orient(sub, true, Slot(mid, mid, new Vector2(0f, 150f), new Vector2(2400f, 200f)));
            Orient(button, true, Slot(mid, mid, new Vector2(0f, -330f), new Vector2(1100f, 358f)));
        }

        private static OrientationLayout.Slot Slot(Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            return new OrientationLayout.Slot { AnchorMin = anchor, AnchorMax = anchor, Pivot = pivot, Position = position, Size = size };
        }

        private static void Orient(RectTransform rect, bool applyPosition, OrientationLayout.Slot landscape)
        {
            OrientationLayout layout = rect.GetComponent<OrientationLayout>();
            if (layout == null) layout = rect.gameObject.AddComponent<OrientationLayout>();
            layout.SetSlots(layout.CurrentAsSlot(), landscape);
            var lso = new SerializedObject(layout);
            lso.FindProperty("_applyPosition").boolValue = applyPosition;
            lso.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(layout);
        }

        /// <summary>Hàng giãn ngang chừa lề margin mỗi bên; anchorY / pivotY theo trục dọc; cao height, cách mốc y.</summary>
        private static void Row(RectTransform rect, float anchorY, float pivotY, float y, float height, float margin)
        {
            rect.anchorMin = new Vector2(margin, anchorY);
            rect.anchorMax = new Vector2(1f - margin, anchorY);
            rect.pivot = new Vector2(0.5f, pivotY);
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
            if (asset == null) Debug.LogWarning("[BladeCut] Missing asset: " + path);
            so.FindProperty(field).objectReferenceValue = asset;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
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

        private static void AutoSize(TMP_Text text, float max)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = 20f;
            text.fontSizeMax = max;
        }
    }
}
