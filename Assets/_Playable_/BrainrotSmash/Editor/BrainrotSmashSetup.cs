using System;
using System.IO;
using Playable.BladeCut;
using Playable.BladeCut.EditorTools;
using Playable.CannonLaunch;
using Playable.TowerShoot.EditorTools;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Playable.BrainrotSmash.EditorTools
{
    /// <summary>
    /// Dựng playable "Brainrot Smash" vào scene MỚI Assets/_Playable_/Scenes/BrainrotSmash.unity.
    /// Map đồng cỏ như playable demo (dùng lại DemoMaps của Blade Cut). Nhân vật BaconHair cầm vợt điện.
    /// Quái: Lirili Larila + Tralalero (model Brainrot có sẵn trong project).
    /// Sau khi đã chỉnh tay trong scene thì KHÔNG chạy lại menu này (sẽ mất chỉnh sửa).
    /// </summary>
    public static class BrainrotSmashSetup
    {
        private const string Root = "Assets/_Playable_/BrainrotSmash/";
        private const string Gen = Root + "Generated/";
        private const string ScenePath = "Assets/_Playable_/Scenes/BrainrotSmash.unity";
        private const string FontPath = "Assets/_Playable_/ChooseMonster/Generated/FFFFORWA Static SDF.asset";
        private const string FontOutlinePath = "Assets/_Playable_/ChooseMonster/Generated/FFFFORWA Static Outline.mat";
        private const string HandPath = "Assets/_Playable_/TempleRun/UI/Sprites/hand.png";
        private const string ButtonPath = "Assets/_Playable_/TowerShoot/Generated/T_ButtonGreen.png";
        private const string ShadowPath = "Assets/_Playable_/TowerShoot/Generated/T_BlobShadow.png";
        private const string RingPath = "Assets/_Playable_/BladeCut/Generated/T_JoystickRing.png";
        private const string KnobPath = "Assets/_Playable_/BladeCut/Generated/T_JoystickKnob.png";
        private const string LiriliPath = "Assets/MiniGames/StealAnEgg/Models/Monsters/Lirili_Larila/Lirili_Larila.fbx";
        private const string TralaleroPath = "Assets/_Playable_/TempleRun/Generated/Prefabs/TR_Tralalero.prefab";
        private const string Fx = "Assets/Epic Toon FX/Prefabs/";
        private const string MonsterAudio = "Assets/_Playable_/MonsterArmy/Audio/";

        private static readonly Vector4 Arena = new Vector4(-7f, 7f, -3f, 13f);

        private static TMP_FontAsset _font;
        private static Material _fontOutline;
        private static Sprites _sp;

        private sealed class Sprites
        {
            public Sprite Ring, Knob, White, Bar, Button, Hand, Shadow;
        }

        private sealed class Ui
        {
            public BrainrotSmashHud Hud;
            public Button EndCard;
        }

        [MenuItem("Tools/Brainrot Smash/Setup Playable")]
        public static void Apply()
        {
            bool exists = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null;
            if (exists && !Application.isBatchMode && !EditorUtility.DisplayDialog("Brainrot Smash",
                    "BrainrotSmash.unity đã tồn tại. Dựng lại sẽ XOÁ mọi chỉnh tay trong scene đó. Tiếp tục?", "Dựng lại", "Huỷ"))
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
            UnityEngine.Random.InitState(4321);

            _sp = BuildSprites();
            DemoMaps.Prepare();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            DemoMaps.ApplyRenderSettings();

            var root = new GameObject("BrainrotSmashPlayable");
            CreateEventSystem(root.transform);
            CreateAudioManager(root.transform);
            CreateLight(root.transform);

            // Đồng cỏ như demo.
            Transform map = new GameObject("Map").transform;
            map.SetParent(root.transform, false);
            DemoMaps.Build(1, DemoMaps.NewEnv(map));

            RacketHero player = MakePlayer(root.transform, Vector3.zero);
            BrainrotMonster lirili = MakeLirili(root.transform, new Vector3(-3f, 0f, 7f), 160f);
            BrainrotMonster tralalero = MakeTralalero(root.transform, new Vector3(3.5f, 0f, 9.5f), 210f);

            FollowCamera cam = CreateCamera(root.transform, player.transform);
            Ui ui = BuildUi(root.transform);
            GameManager gameManager = CreateGameManager(root, ui);

            var controller = root.AddComponent<BrainrotSmashController>();
            var so = new SerializedObject(controller);
            so.FindProperty("_gameManager").objectReferenceValue = gameManager;
            so.FindProperty("_camera").objectReferenceValue = cam;
            so.FindProperty("_hud").objectReferenceValue = ui.Hud;
            so.FindProperty("_player").objectReferenceValue = player;
            SerializedProperty monsters = so.FindProperty("_monsters");
            monsters.arraySize = 2;
            monsters.GetArrayElementAtIndex(0).objectReferenceValue = lirili;
            monsters.GetArrayElementAtIndex(1).objectReferenceValue = tralalero;
            so.FindProperty("_arena").vector4Value = Arena;
            SerializedProperty f = so.FindProperty("_framing");
            // Camera thấp sau lưng (chúc ~30°), nhân vật nằm phía trên chữ hướng dẫn.
            so.FindProperty("_attackReach").floatValue = 1.5f;
            so.FindProperty("_bodyRadius").floatValue = 0.6f;
            f.FindPropertyRelative("PortraitOffset").vector3Value = new Vector3(0f, 5.4f, -6.6f);
            f.FindPropertyRelative("LandscapeOffset").vector3Value = new Vector3(0f, 4.6f, -7f);
            f.FindPropertyRelative("LookOffset").vector3Value = new Vector3(0f, 0.6f, 1.8f);
            f.FindPropertyRelative("PortraitFov").floatValue = 56f;
            f.FindPropertyRelative("LandscapeFov").floatValue = 44f;
            Ref(so, "_hitFx", Fx + "Combat/Brawling/Cartoony/CartoonyPunchMedium.prefab");
            Ref(so, "_sparkFx", Fx + "Combat/Explosions/- Misc/SparkExplosion.prefab");
            Ref(so, "_bloodHitFx", Fx + "Combat/Blood/Red/BloodSplatDirectional.prefab");
            Ref(so, "_killFx", Fx + "Combat/Brawling/Cartoony/CartoonyPunchExtreme.prefab");
            Ref(so, "_bloodBurstFx", Fx + "Combat/Blood/Red/BloodExplosion.prefab");
            Ref(so, "_bloodPoolFx", Fx + "Combat/Blood/Red/BloodPoolGrowing.prefab");
            Ref(so, "_bloodFlowFx", Fx + "Combat/Blood/Red/BloodFlowing.prefab");
            Ref(so, "_swingClip", "Assets/Game/Audios/SoundFX/weapons/sword-sound.mp3");
            Ref(so, "_hitClip", MonsterAudio + "Kick.ogg");
            Ref(so, "_dieClip", MonsterAudio + "EnemyGetDamage.ogg");
            Ref(so, "_winClip", "Assets/Sound/win.wav");
            Ref(so, "_cheerClip", "Assets/_Playable_/Sound/yeah-kids.mp3");
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[BrainrotSmash] Đã dựng " + ScenePath);
        }

        // ------------------------------------------------------------------ player

        private static RacketHero MakePlayer(Transform parent, Vector3 position)
        {
            var root = new GameObject("Player").transform;
            root.SetParent(parent, false);

            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(BaconHairCharacter.PrefabPath);
            if (asset == null) asset = BaconHairCharacter.BuildPrefab();
            var body = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            body.transform.SetParent(root, false);
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.identity;
            Transform b = body.transform;

            // Vợt dựng trong toạ độ gốc nhân vật lúc A-pose rồi gắn vào xương bàn tay phải (cán theo +Z như kiếm Blade Cut).
            Transform hand = BaconHairCharacter.Find(b, BaconHairCharacter.RightEnd);
            Transform racket = BuildRacket(root);
            racket.position = hand.position + new Vector3(0.02f, -0.07f, 0.03f);
            racket.rotation = Quaternion.identity;
            racket.SetParent(hand, true);
            // Vợt to hơn tỉ lệ thật cho dễ thấy từ camera sau lưng (phóng quanh tay cầm).
            racket.localScale *= 1.3f;

            AddShadow(root, 1.1f);

            RacketHero hero = root.gameObject.AddComponent<RacketHero>();
            var so = new SerializedObject(hero);
            so.FindProperty("_model").objectReferenceValue = body.transform.Find("Model");
            so.FindProperty("_spine").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:Spine_02_21");
            so.FindProperty("_chest").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:Spine2_04_23");
            so.FindProperty("_head").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:Head_06_25");
            so.FindProperty("_rightArm").objectReferenceValue = BaconHairCharacter.Find(b, BaconHairCharacter.RightUpper);
            so.FindProperty("_rightForeArm").objectReferenceValue = BaconHairCharacter.Find(b, BaconHairCharacter.RightLower);
            so.FindProperty("_leftArm").objectReferenceValue = BaconHairCharacter.Find(b, BaconHairCharacter.LeftUpper);
            so.FindProperty("_leftForeArm").objectReferenceValue = BaconHairCharacter.Find(b, BaconHairCharacter.LeftLower);
            so.FindProperty("_rightUpLeg").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:RightUpLeg_028_48");
            so.FindProperty("_rightLeg").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:RightLeg_029_49");
            so.FindProperty("_leftUpLeg").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:LeftUpLeg_023_43");
            so.FindProperty("_leftLeg").objectReferenceValue = BaconHairCharacter.Find(b, "mixamorig:LeftLeg_024_44");
            so.ApplyModifiedPropertiesWithoutUndo();

            root.localPosition = position;
            // Nhân vật to hơn quái một chút cho nổi bật.
            root.localScale = Vector3.one * 1.4f;
            return hero;
        }

        /// <summary>
        /// Vợt đập kiểu demo (khối vuông Roblox): cán gỗ nâu dài, đầu vợt là tấm lưới trắng kẻ ô xám,
        /// loe rộng dần lên trên, mép răng cưa pixel. Cán tại gốc, đầu vợt theo +Z; mặt vợt nằm trong mặt phẳng YZ
        /// để đập xuống bằng mặt vợt.
        /// </summary>
        private static Transform BuildRacket(Transform parent)
        {
            Transform s = new GameObject("Racket").transform;
            s.SetParent(parent, false);
            FillRacket(s);
            return s;
        }

        private static void FillRacket(Transform s)
        {
            Material wood = Lit("M_RacketWood", new Color(0.5f, 0.31f, 0.16f), null, 0f, 0.15f);
            Material woodDark = Lit("M_RacketWoodDark", new Color(0.36f, 0.21f, 0.1f), null, 0f, 0.15f);
            Material net = NetMaterial();

            Prim(s, PrimitiveType.Cube, "Handle", new Vector3(0f, 0f, 0.2f), Quaternion.identity, new Vector3(0.055f, 0.055f, 0.66f), wood);
            Prim(s, PrimitiveType.Cube, "Grip", new Vector3(0f, 0f, -0.04f), Quaternion.identity, new Vector3(0.065f, 0.065f, 0.16f), woodDark);
            Prim(s, PrimitiveType.Cube, "Collar", new Vector3(0f, 0f, 0.52f), Quaternion.identity, new Vector3(0.12f, 0.06f, 0.05f), woodDark);
            // Lưới = 2 quad áp lưng nhau (không dùng cube mỏng: shader trong suốt vẽ cả mặt trên/dưới lệch nhau
            // theo độ dày → nhìn như tấm lưới bị tách đôi, mặt cạnh kéo dãn texture thành vệt).
            // Mặt vợt nằm trong mặt phẳng XZ, chiều dọc texture (V) theo +Z (đầu vợt) ở cả 2 mặt.
            var netScale = new Vector3(0.5f, 0.54f, 1f);
            Prim(s, PrimitiveType.Quad, "Net Front", new Vector3(0f, 0f, 0.8f), Quaternion.Euler(90f, 0f, 0f), netScale, net);
            Prim(s, PrimitiveType.Quad, "Net Back", new Vector3(0f, 0f, 0.8f), Quaternion.Euler(-90f, 180f, 0f), netScale, net);
        }

        /// <summary>Menu: chỉ thay hình vợt của nhân vật trong scene đang mở (giữ mọi chỉnh tay khác).</summary>
        [MenuItem("Tools/Brainrot Smash/Rebuild Racket In Open Scene")]
        public static void RebuildRacketInOpenScene()
        {
            RacketHero hero = Object.FindFirstObjectByType<RacketHero>();
            if (hero == null) throw new InvalidOperationException("Không tìm thấy RacketHero trong scene đang mở.");
            Transform racket = null;
            foreach (Transform t in hero.GetComponentsInChildren<Transform>(true))
                if (t.name == "Racket") { racket = t; break; }
            if (racket == null) throw new InvalidOperationException("Không tìm thấy object 'Racket'.");
            for (int i = racket.childCount - 1; i >= 0; i--) Object.DestroyImmediate(racket.GetChild(i).gameObject);
            FillRacket(racket);
            EditorSceneManager.MarkSceneDirty(racket.gameObject.scene);
            EditorSceneManager.SaveScene(racket.gameObject.scene);
        }

        // ------------------------------------------------------------------ monsters

        private static BrainrotMonster MakeLirili(Transform parent, Vector3 position, float yaw)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(LiriliPath);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
            Animator animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.runtimeAnimatorController = LiriliController();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            // FBX không kèm texture: submesh 0 = đầu/thân voi (xám), 1–2 = chân xương rồng (xanh).
            Material elephant = Lit("M_Lirili_Elephant", new Color(0.5f, 0.46f, 0.46f), null, 0f, 0.15f);
            Material cactus = Lit("M_Lirili_Cactus", new Color(0.36f, 0.72f, 0.3f), null, 0f, 0.15f);
            foreach (SkinnedMeshRenderer smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                smr.sharedMaterials = new[] { elephant, cactus, cactus };
            return MakeMonster(parent, "Lirili Larila", model, animator, "idle", "walk", position, yaw, 2.5f, 1f,
                new Vector2(1.6f, 0.7f));
        }

        private static BrainrotMonster MakeTralalero(Transform parent, Vector3 position, float yaw)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TralaleroPath);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            Animator animator = model.GetComponent<Animator>();
            if (animator != null)
            {
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            }
            return MakeMonster(parent, "Tralalero", model, animator, "", "Run", position, yaw, 2.1f, 1f,
                new Vector2(1.5f, 0.6f));
        }

        /// <summary>Gốc (AI) → Model (scale, punch) → model gốc (căn giữa theo bounds, đặt chân xuống đất) + bóng + thanh máu.</summary>
        private static BrainrotMonster MakeMonster(Transform parent, string name, GameObject model, Animator animator,
            string idle, string move, Vector3 position, float yaw, float targetHeight, float radius, Vector2 shadowScale)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            var pivot = new GameObject("Model").transform;
            pivot.SetParent(root, false);
            model.transform.SetParent(pivot, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;

            Bounds bounds = RendererBounds(model);
            float scale = targetHeight / Mathf.Max(0.01f, bounds.size.y);
            pivot.localScale = Vector3.one * scale;
            model.transform.localPosition = new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z);
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>(true))
            {
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
            foreach (Collider c in model.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);

            GameObject shadow = AddShadow(root, 1f);
            shadow.transform.localScale = new Vector3(shadowScale.x * 1.4f, Mathf.Max(shadowScale.x, bounds.size.z * scale * 0.5f), 1f);

            // Thanh máu: nền tối + phần máu (sprite 1 đơn vị), xoay theo camera.
            var bar = new GameObject("Health Bar").transform;
            bar.SetParent(root, false);
            bar.localPosition = new Vector3(0f, targetHeight + 0.35f, 0f);
            const float width = 1.4f;
            SpriteRenderer bg = BarSprite(bar, "Background", new Color(0.08f, 0.08f, 0.1f, 0.85f), 20);
            bg.transform.localScale = new Vector3(width + 0.12f, 0.3f, 1f);
            SpriteRenderer fill = BarSprite(bar, "Fill", new Color(0.35f, 0.95f, 0.3f), 21);
            fill.transform.localScale = new Vector3(width, 0.2f, 1f);
            fill.transform.localPosition = new Vector3(0f, 0f, -0.01f);

            BrainrotMonster m = root.gameObject.AddComponent<BrainrotMonster>();
            var so = new SerializedObject(m);
            so.FindProperty("_model").objectReferenceValue = pivot;
            so.FindProperty("_animator").objectReferenceValue = animator;
            so.FindProperty("_idleState").stringValue = idle;
            so.FindProperty("_moveState").stringValue = move;
            so.FindProperty("_maxHp").intValue = 5;
            so.FindProperty("_radius").floatValue = radius;
            so.FindProperty("_height").floatValue = targetHeight;
            so.FindProperty("_healthBar").objectReferenceValue = bar;
            so.FindProperty("_healthFill").objectReferenceValue = fill.transform;
            so.FindProperty("_healthFillRenderer").objectReferenceValue = fill;
            so.FindProperty("_healthBarWidth").floatValue = width;
            so.FindProperty("_shadow").objectReferenceValue = shadow;
            so.ApplyModifiedPropertiesWithoutUndo();

            root.localPosition = position;
            root.localRotation = Quaternion.Euler(0f, yaw, 0f);
            return m;
        }

        private static AnimatorController LiriliController()
        {
            string path = Gen + "BS_Lirili.controller";
            AssetDatabase.DeleteAsset(path);
            AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
            AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
            AnimationClip idle = null, walk = null;
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(LiriliPath))
            {
                var clip = o as AnimationClip;
                if (clip == null || clip.name.StartsWith("__preview__")) continue;
                if (clip.name == "idle") idle = clip;
                else if (clip.name == "walk") walk = clip;
            }
            AnimatorState si = sm.AddState("idle");
            si.motion = idle;
            AnimatorState sw = sm.AddState("walk");
            sw.motion = walk;
            sm.defaultState = si;
            EditorUtility.SetDirty(ctrl);
            return ctrl;
        }

        private static Bounds RendererBounds(GameObject go)
        {
            var b = new Bounds();
            bool first = true;
            Matrix4x4 toLocal = go.transform.worldToLocalMatrix;
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer) continue;
                Bounds w = r.bounds;
                // Bounds thế giới → local của model (model chưa xoay/scale khác nên đủ chính xác).
                Vector3 c = toLocal.MultiplyPoint3x4(w.center);
                Vector3 e = toLocal.MultiplyVector(w.extents);
                e = new Vector3(Mathf.Abs(e.x), Mathf.Abs(e.y), Mathf.Abs(e.z));
                var lb = new Bounds(c, e * 2f);
                if (first) { b = lb; first = false; }
                else b.Encapsulate(lb);
            }
            return b;
        }

        private static SpriteRenderer BarSprite(Transform parent, string name, Color color, int order)
        {
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.SetParent(parent, false);
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = _sp.Bar;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }

        private static GameObject AddShadow(Transform root, float size)
        {
            var sh = new GameObject("Shadow", typeof(SpriteRenderer));
            sh.transform.SetParent(root, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            sh.transform.localScale = new Vector3(size, size, 1f);
            var sr = sh.GetComponent<SpriteRenderer>();
            sr.sprite = _sp.Shadow;
            sr.color = new Color(0f, 0f, 0f, 0.45f);
            sr.sortingOrder = -10;
            return sh;
        }

        // ------------------------------------------------------------------ materials / sprites

        private static Material Lit(string name, Color color, Texture2D tex, float metallic = 0f, float smooth = 0.1f)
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
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", smooth);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>
        /// Lưới vợt như demo nhưng đều: nền trắng, kẻ ô xám đều nhau (đối xứng qua trục giữa), viền xám liền
        /// theo hình loe rộng dần về đầu vợt (mép thẳng, khử răng cưa). Ngoài hình trong suốt
        /// (Unlit/Transparent — an toàn với Luna). Lọc bilinear + mipmap để vạch không nhấp nháy khi nhìn xa.
        /// </summary>
        private static Material NetMaterial()
        {
            const int n = 128;
            const float cell = 16f, lineW = 3f, border = 6f;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var white = new Color(0.97f, 0.97f, 0.96f);
            var line = new Color(0.68f, 0.68f, 0.7f);
            var frame = new Color(0.6f, 0.6f, 0.62f);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                // Mặt ±Y của cube: trục V (y) chạy dọc vợt (0 = phía cán, 1 = đầu vợt), trục U (x) là bề ngang.
                float px = x + 0.5f - n * 0.5f;
                float py = y + 0.5f;
                float half = Mathf.Lerp(0.36f, 0.48f, py / n) * n;
                // Khoảng cách (pixel) tới mép hình: âm = bên trong.
                float d = Mathf.Max(Mathf.Abs(px) - half, Mathf.Max(1.5f - py, py - (n - 1.5f)));
                float alpha = Mathf.Clamp01(0.5f - d);
                Color c;
                if (d > -border) c = frame;
                else
                {
                    // Vạch đều, đối xứng qua tâm theo bề ngang; theo chiều dọc tính từ mép dưới bên trong.
                    float gx = Mathf.Repeat(Mathf.Abs(px) + lineW * 0.5f, cell);
                    float gy = Mathf.Repeat(py - border - 1.5f + lineW * 0.5f, cell);
                    c = gx < lineW || gy < lineW ? line : white;
                }
                c.a = alpha;
                tex.SetPixel(x, y, c);
            }
            tex.Apply();
            Texture2D saved = SaveTexture(tex, "T_RacketNet", TextureWrapMode.Clamp);
            var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(saved));
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = true;
            importer.SaveAndReimport();
            string path = Gen + "M_RacketNet.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Unlit/Transparent")) { name = "M_RacketNet" };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = Shader.Find("Unlit/Transparent");
            mat.mainTexture = saved;
            mat.mainTextureScale = Vector2.one;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Sprites BuildSprites()
        {
            var sp = new Sprites();
            sp.Ring = AssetDatabase.LoadAssetAtPath<Sprite>(RingPath);
            sp.Knob = AssetDatabase.LoadAssetAtPath<Sprite>(KnobPath);
            sp.White = SquareSprite("T_White", 100f);
            // 8px ở 8 px/unit = sprite 1 đơn vị — thanh máu scale theo mét.
            sp.Bar = SquareSprite("T_Bar", 8f);
            sp.Button = AssetDatabase.LoadAssetAtPath<Sprite>(ButtonPath);
            sp.Hand = AssetDatabase.LoadAssetAtPath<Sprite>(HandPath);
            sp.Shadow = AssetDatabase.LoadAssetAtPath<Sprite>(ShadowPath);
            if (sp.Ring == null || sp.Knob == null) Debug.LogWarning("[BrainrotSmash] Missing joystick sprites from Blade Cut");
            if (sp.Button == null) Debug.LogWarning("[BrainrotSmash] Missing " + ButtonPath);
            if (sp.Hand == null) Debug.LogWarning("[BrainrotSmash] Missing " + HandPath);
            return sp;
        }

        private static Sprite SquareSprite(string name, float pixelsPerUnit)
        {
            var tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                tex.SetPixel(x, y, Color.white);
            tex.Apply();
            Texture2D saved = SaveTexture(tex, name, TextureWrapMode.Clamp);
            string path = AssetDatabase.GetAssetPath(saved);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Texture2D SaveTexture(Texture2D tex, string name, TextureWrapMode wrap)
        {
            string path = Gen + name + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.wrapMode = wrap;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 256;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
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
            go.transform.position = new Vector3(0f, 5.4f, -6.6f);
            go.transform.LookAt(new Vector3(0f, 0.6f, 1.8f));
            var cam = go.GetComponent<Camera>();
            // SolidColor (không dùng Skybox) — tránh lỗi vệt trắng khi build Luna.
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = DemoMaps.Sky(1);
            cam.fieldOfView = 56f;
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
            // Luna "End Time" = 40s: hết giờ mà chưa xong → end card, rồi mở store sau 1s.
            so.FindProperty("_endTime").intValue = 40;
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
            ui.Hud = layout.gameObject.AddComponent<BrainrotSmashHud>();

            // Tiến độ (trên cùng giữa): "SMASH THE BRAINROTS" + "0/2".
            RectTransform progress = Rect("Progress", layout);
            TMP_Text progressLabel = Text("Label", progress, "SMASH THE BRAINROTS", 70f, true);
            Stretch(progressLabel.rectTransform, 0f, 0.52f, 1f, 1f);
            AutoSize(progressLabel, 80f);
            TMP_Text progressCount = Text("Count", progress, "0/2", 120f, true);
            progressCount.color = new Color(1f, 0.85f, 0.2f);
            Stretch(progressCount.rectTransform, 0f, 0f, 1f, 0.55f);
            AutoSize(progressCount, 120f);

            // Joystick nổi + chữ hướng dẫn + bàn tay.
            TMP_Text tutorial = Text("Tutorial Text", layout, "TAP & DRAG TO MOVE", 90f, true);
            AutoSize(tutorial, 110f);

            Image ring = Img("Joystick", layout, _sp.Ring);
            ring.color = new Color(1f, 1f, 1f, 0.95f);
            CanvasGroup joyGroup = ring.gameObject.AddComponent<CanvasGroup>();
            joyGroup.blocksRaycasts = false;
            Image knob = Img("Knob", ring.rectTransform, _sp.Knob);
            Stretch(knob.rectTransform, 0.3f, 0.3f, 0.7f, 0.7f);

            Image hand = Img("Hand", layout, _sp.Hand);
            hand.rectTransform.pivot = new Vector2(0.36f, 0.97f); // đầu ngón trỏ trong hand.png
            hand.gameObject.SetActive(false);

            // Banner COMPLETE!: phủ toàn màn, lớp đen mờ, chữ ở giữa, pháo giấy đè lên.
            RectTransform complete = Full("Complete", layout);
            CanvasGroup completeGroup = complete.gameObject.AddComponent<CanvasGroup>();
            completeGroup.blocksRaycasts = false;
            Image completeDim = Img("Dim", complete, _sp.White);
            completeDim.preserveAspect = false;
            completeDim.color = new Color(0f, 0f, 0f, 0.6f);
            Stretch(completeDim.rectTransform, 0f, 0f, 1f, 1f);
            TMP_Text completeText = Text("Text", complete, "COMPLETE!", 220f, true);
            completeText.color = new Color(1f, 0.82f, 0.2f);
            AutoSize(completeText, 260f);
            RectTransform confettiRect = Full("Confetti", complete);
            UIConfetti confetti = confettiRect.gameObject.AddComponent<UIConfetti>();
            var cso = new SerializedObject(confetti);
            cso.FindProperty("_sprite").objectReferenceValue = _sp.White;
            cso.ApplyModifiedPropertiesWithoutUndo();
            complete.gameObject.SetActive(false);

            // End card = _btnBlock của GameManager: chạm bất kỳ đâu là mở store.
            RectTransform card = Full("End Card", layout);
            Image dim = card.gameObject.AddComponent<Image>();
            dim.color = new Color(0.04f, 0.05f, 0.12f, 0.72f);
            ui.EndCard = card.gameObject.AddComponent<Button>();
            ui.EndCard.targetGraphic = dim;
            ui.EndCard.transition = Selectable.Transition.None;
            CanvasGroup group = card.gameObject.AddComponent<CanvasGroup>();
            RectTransform content = Full("Content", card);
            TMP_Text title = Text("Title", content, "COMPLETE!", 220f, true);
            title.color = new Color(1f, 0.82f, 0.2f);
            AutoSize(title, 300f);
            TMP_Text sub = Text("Subtitle", content, "CATCH ALL THE BRAINROTS!", 90f, true);
            sub.textWrappingMode = TextWrappingModes.Normal;
            AutoSize(sub, 110f);
            Image installButton = Img("Install Button", content, _sp.Button);
            installButton.preserveAspect = false;
            TMP_Text label = Text("Label", installButton.rectTransform, "INSTALL NOW", 120f, true);
            Stretch(label.rectTransform, 0.08f, 0.2f, 0.92f, 0.86f);
            AutoSize(label, 150f);
            card.gameObject.SetActive(false);

            var so = new SerializedObject(ui.Hud);
            so.FindProperty("_canvas").objectReferenceValue = canvas;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_progressText").objectReferenceValue = progressCount;
            so.FindProperty("_tutorialText").objectReferenceValue = tutorial;
            so.FindProperty("_joystick").objectReferenceValue = ring.rectTransform;
            so.FindProperty("_knob").objectReferenceValue = knob.rectTransform;
            so.FindProperty("_joystickGroup").objectReferenceValue = joyGroup;
            so.FindProperty("_hand").objectReferenceValue = hand.rectTransform;
            so.FindProperty("_complete").objectReferenceValue = complete;
            so.FindProperty("_completeGroup").objectReferenceValue = completeGroup;
            so.FindProperty("_completeText").objectReferenceValue = completeText.rectTransform;
            so.FindProperty("_confetti").objectReferenceValue = confetti;
            so.FindProperty("_endCard").objectReferenceValue = card;
            so.FindProperty("_endCardGroup").objectReferenceValue = group;
            so.FindProperty("_endCardContent").objectReferenceValue = content;
            so.FindProperty("_installButton").objectReferenceValue = installButton.rectTransform;
            so.FindProperty("_endTitle").objectReferenceValue = title;
            so.ApplyModifiedPropertiesWithoutUndo();

            ApplyLayout(progress, tutorial.rectTransform, ring.rectTransform, hand.rectTransform, completeText.rectTransform,
                title.rectTransform, sub.rectTransform, installButton.rectTransform);
            return ui;
        }

        /// <summary>
        /// Bố cục khởi đầu (đặt MỘT LẦN, người dựng chỉnh tay sau). Bộ DỌC ghi thẳng vào RectTransform, bộ NGANG
        /// lưu trong OrientationLayout (chuột phải component → Capture/Preview để chỉnh). Canvas luôn cao 1920;
        /// dọc rộng ~880–1080, ngang ~2600–4200.
        /// Dọc: tiến độ trên cùng, chữ hướng dẫn + joystick ở nửa dưới (ngón cái dễ với).
        /// Ngang: màn thấp nên chữ to hơn, tiến độ sát mép trên, joystick thấp hơn để không che quái.
        /// </summary>
        private static void ApplyLayout(RectTransform progress, RectTransform tutorial, RectTransform joystick, RectTransform hand,
            RectTransform complete, RectTransform title, RectTransform sub, RectTransform button)
        {
            Vector2 top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f), mid = new Vector2(0.5f, 0.5f);

            // Dọc.
            Anchor(progress, top, top, new Vector2(0f, -80f), new Vector2(860f, 240f));
            // Chữ dài neo giãn theo bề ngang (lề 4%) để không tràn ở màn dọc hẹp (9:20 ≈ 860 đơn vị).
            Row(tutorial, 0f, 0f, 560f, 130f, 0.04f);
            Anchor(joystick, bottom, mid, new Vector2(0f, 330f), new Vector2(300f, 300f));
            hand.sizeDelta = new Vector2(210f, 210f);
            Row(complete, 0.5f, 0.5f, 0f, 420f, 0.03f);
            Row(title, 0.5f, 0.5f, 430f, 300f, 0.03f);
            Row(sub, 0.5f, 0.5f, 170f, 200f, 0.06f);
            Row(button, 0.5f, 0.5f, -300f, 270f, 0.1f);

            // Ngang.
            Orient(progress, true, Slot(top, top, new Vector2(0f, -50f), new Vector2(1500f, 270f)));
            Orient(tutorial, true, Slot(bottom, bottom, new Vector2(0f, 380f), new Vector2(1900f, 160f)));
            Orient(joystick, true, Slot(bottom, mid, new Vector2(0f, 210f), new Vector2(280f, 280f)));
            Orient(hand, false, Slot(hand.anchorMin, hand.pivot, hand.anchoredPosition, new Vector2(240f, 240f)));
            Orient(complete, true, Slot(mid, mid, Vector2.zero, new Vector2(2400f, 520f)));
            Orient(title, true, Slot(mid, mid, new Vector2(0f, 470f), new Vector2(2200f, 380f)));
            Orient(sub, true, Slot(mid, mid, new Vector2(0f, 170f), new Vector2(2400f, 200f)));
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
            if (asset == null) Debug.LogWarning("[BrainrotSmash] Missing asset: " + path);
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
