using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace WallPunch.EditorTools
{
    /// <summary>
    /// Builds Assets/_Playable_/WallPunch/WallPunch.unity (prison cell, breakable voxel wall, vacuum, grinder, shop).
    /// Run once to create the scene; after hand edits, patch the scene instead of rebuilding.
    /// Models come from Models/*.prefab (meshes extracted from the reference GLB pack, Legacy Diffuse materials).
    /// </summary>
    public static class WallPunchSceneBuilder
    {
        private const string Root = "Assets/_Playable_/WallPunch";
        private const string ScenePath = Root + "/WallPunch.unity";
        private const string FontAssetPath = "Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset";
        private const string FontMaterialPath = Root + "/Font/FFFFORWA SDF Outline.mat";
        private const string HandPath = "Assets/Texture/UI/icon_hand.png";
        private static readonly Vector2 HandPivot = new Vector2(0.28f, 0.98f);
        private static readonly Color OutlineColor = new Color32(30, 20, 12, 255);

        // room (metres). The whole front wall (z = WallZ) is the voxel wall.
        private const float HalfW = 2.25f;
        private const float Height = 3f;
        private const float WallZ = 3.4f;
        private const float WallDepth = 2.5f;
        private const int DebrisCount = 260;

        private static TMPro.TMP_FontAsset _font;
        private static Material _fontMat;

        [MenuItem("Tools/Wall Punch/Build Scene")]
        public static void Build()
        {
            if (File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog("Wall Punch", "Rebuild WallPunch.unity? Manual scene edits will be lost.", "Rebuild", "Cancel"))
                return;
            BuildNoPrompt();
        }

        public static void BuildNoPrompt()
        {
            EnsureFolder(Root + "/Font");
            EnsureFolder(Root + "/Materials");
            EnsureFolder(Root + "/Meshes");
            ConfigureImports();
            _font = MakeFontAsset();

            // ------------------------------------------------------------ materials / meshes
            Material voxelMat = Mat("M_Voxel", "Legacy Shaders/Diffuse", Tex("Textures/voxel_atlas.png"), Color.white);
            Material floorMat = Mat("M_Floor", "Legacy Shaders/Diffuse", Tex("Textures/floor.png"), new Color(0.8f, 0.78f, 0.76f));
            Material wallMat = Mat("M_Wall", "Legacy Shaders/Diffuse", Tex("Textures/wall.png"), new Color(0.92f, 0.92f, 0.95f));
            Material ceilMat = Mat("M_Ceiling", "Legacy Shaders/Diffuse", Tex("Textures/ceiling.png"), Color.white);
            Material beamMat = Mat("M_Beam", "Legacy Shaders/Particles/Additive", Tex("FX/glow.png"), new Color(0.2f, 0.7f, 0.25f, 0.22f));
            Material hintMat = Mat("M_Hint", "Legacy Shaders/Particles/Alpha Blended", null, new Color(1f, 0.85f, 0.35f, 0.15f));
            Material spriteMat = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            // Minecraft arms (Steve skin) + diamond gauntlet after the upgrade
            Mesh handR, handL;
            Material handsMat, boxerMat;
            WallPunchArms.Ensure(out handR, out handL, out handsMat, out boxerMat);
            Mesh boxerR = handR, boxerL = handL;
            foreach (var skin in WallPunchArms.IconSkins)
            {
                string iconPath = Root + "/Art/UI/fist_" + skin + ".png";
                WallPunchArms.RenderIcon(handR, Tex("Textures/arm_" + skin + ".png"), iconPath, 256);
                AssetDatabase.ImportAsset(iconPath, ImportAssetOptions.ForceUpdate);
                Sprite("UI/fist_" + skin + ".png", Vector4.zero, 256, 100);
                var iti = (TextureImporter)AssetImporter.GetAtPath(iconPath);
                iti.filterMode = FilterMode.Point;
                iti.SaveAndReimport();
            }
            var chunkMeshes = new Mesh[VoxelWall.WallTiles.Length];
            for (int i = 0; i < chunkMeshes.Length; i++)
                chunkMeshes[i] = SaveMesh(VoxelWall.MakeChunkMesh(VoxelWall.WallTiles[i], 0.13f), "Chunk_" + i);
            Mesh beamMesh = SaveMesh(Cylinder(0.85f, 3f, 24), "Beam");

            // ------------------------------------------------------------ scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.fog = false;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.48f, 0.5f);

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.93f, 0.82f);
            light.intensity = 0.85f;
            light.shadows = LightShadows.None;
            lightGo.transform.rotation = Quaternion.Euler(48f, 28f, 0f);

            // player rig + camera
            var rig = new GameObject("PlayerRig").transform;
            rig.position = new Vector3(0f, 1.55f, 1.4f);
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(rig, false);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.045f, 0.05f);
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 40f;
            camGo.AddComponent<AudioListener>();

            // blocky arms from the lower corners toward the centre (left = mirrored mesh)
            var hands = new GameObject("Hands").transform;
            hands.SetParent(camGo.transform, false);
            var hR = MeshObj("Hand_R", hands, handR, handsMat, new Vector3(0.18f, -0.21f, 0.45f), 1f);
            var hL = MeshObj("Hand_L", hands, handL, handsMat, new Vector3(-0.18f, -0.21f, 0.45f), 1f);
            hR.localRotation = Quaternion.Euler(-12f, -16f, 0f);
            hL.localRotation = Quaternion.Euler(-12f, 16f, 0f);

            // vacuum
            var vacPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Models/vacuum.prefab");
            var vac = ((GameObject)PrefabUtility.InstantiatePrefab(vacPrefab)).transform;
            PrefabUtility.UnpackPrefabInstance(vac.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            vac.name = "Vacuum";
            vac.SetParent(camGo.transform, false);
            vac.localPosition = new Vector3(0.24f, -0.34f, 0.95f);
            vac.localScale = Vector3.one * 0.8f;
            vac.localRotation = Quaternion.identity;
            var nozzle = new GameObject("Nozzle").transform;
            nozzle.SetParent(vac, false);
            nozzle.localPosition = new Vector3(-0.12f, 0.08f, 0.1f);
            var swirl = SpriteObj("Swirl", nozzle, Spr("FX/vortex.png"), spriteMat, new Color(1f, 1f, 1f, 0.8f), 0.22f);
            swirl.gameObject.SetActive(false);

            // world
            var world = new GameObject("World").transform;
            BuildRoom(world, floorMat, wallMat, ceilMat);
            var wallGo = new GameObject("VoxelWall");
            wallGo.transform.SetParent(world, false);
            wallGo.transform.position = new Vector3(-HalfW, 0f, WallZ);
            var wallMf = wallGo.AddComponent<MeshFilter>();
            var wallMr = wallGo.AddComponent<MeshRenderer>();
            wallMr.sharedMaterial = voxelMat;
            NoShadows(wallMr);
            var wall = wallGo.AddComponent<VoxelWall>();
            var wso = new SerializedObject(wall);
            wso.FindProperty("_meshFilter").objectReferenceValue = wallMf;
            wso.FindProperty("_nx").intValue = Mathf.RoundToInt(HalfW * 2f / 0.25f);
            wso.FindProperty("_ny").intValue = Mathf.RoundToInt(Height / 0.25f);
            wso.FindProperty("_nz").intValue = Mathf.RoundToInt(WallDepth / 0.25f);
            wso.FindProperty("_cell").floatValue = 0.25f;
            wso.ApplyModifiedPropertiesWithoutUndo();

            // hint square on the wall (hidden after the first punch)
            var hint = Quad("WallHint", world, hintMat, new Vector3(0f, 1.45f, WallZ - 0.01f), Quaternion.identity, new Vector2(1.5f, 1.5f), Vector2.one);

            // props from the safe cell (rotated so the door is behind the player)
            var propsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Models/safe_cell.prefab");
            var props = ((GameObject)PrefabUtility.InstantiatePrefab(propsPrefab)).transform;
            PrefabUtility.UnpackPrefabInstance(props.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            props.name = "Props";
            props.SetParent(world, false);
            props.localPosition = new Vector3(-2.2f, 0f, 0f);
            props.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var toilet = props.Find("g1_toilet_sink");
            if (toilet != null) Object.DestroyImmediate(toilet.gameObject);

            // grinder
            var grinderPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Models/grinder.prefab");
            var grinder = ((GameObject)PrefabUtility.InstantiatePrefab(grinderPrefab)).transform;
            PrefabUtility.UnpackPrefabInstance(grinder.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            grinder.name = "Grinder";
            grinder.SetParent(world, false);
            const float gs = 0.85f;
            grinder.localScale = Vector3.one * gs;
            grinder.localPosition = new Vector3(1.45f, 0.6f * gs, 0.95f);
            grinder.localRotation = Quaternion.Euler(0f, 90f, 0f);
            var hopper = new GameObject("HopperPoint").transform;
            hopper.SetParent(grinder, false);
            hopper.localPosition = new Vector3(0f, 0.1f, 0f);
            var beam = MeshObj("Beam", world, beamMesh, beamMat, new Vector3(grinder.localPosition.x, 0f, grinder.localPosition.z), 1f).gameObject;
            var arrow = SpriteObj("GrinderArrow", world, Spr("UI/arrow_down.png"), spriteMat, new Color(0.55f, 1f, 0.45f), 0.6f);

            // debris pool
            var debrisRoot = new GameObject("Debris").transform;
            debrisRoot.SetParent(world, false);
            var pieces = new Transform[DebrisCount];
            var filters = new MeshFilter[DebrisCount];
            for (int i = 0; i < DebrisCount; i++)
            {
                var p = MeshObj("Chunk_" + i, debrisRoot, chunkMeshes[0], voxelMat, Vector3.zero, 1f);
                pieces[i] = p;
                filters[i] = p.GetComponent<MeshFilter>();
                p.gameObject.SetActive(false);
            }

            var debris = debrisRoot.gameObject.AddComponent<DebrisField>();
            var dso = new SerializedObject(debris);
            dso.FindProperty("_wall").objectReferenceValue = wall;
            SetObjects(dso, "_pieces", pieces);
            SetObjects(dso, "_filters", filters);
            SetObjects(dso, "_chunkMeshes", chunkMeshes);
            dso.FindProperty("_roomX").vector2Value = new Vector2(-HalfW + 0.1f, HalfW - 0.1f);
            dso.ApplyModifiedPropertiesWithoutUndo();

            // fx pool
            var fxRoot = new GameObject("FX").transform;
            fxRoot.SetParent(world, false);
            var dustFrames = DustFrames();
            var dust = new List<SpriteRenderer>();
            for (int i = 0; i < 18; i++)
            {
                var d = SpriteObj("Dust_" + i, fxRoot, dustFrames[0], spriteMat, Color.white, 1f);
                dust.Add(d.GetComponent<SpriteRenderer>());
            }

            var flashes = new List<SpriteRenderer>();
            for (int i = 0; i < 6; i++)
            {
                var f = SpriteObj("Flash_" + i, fxRoot, Spr("FX/flash.png"), spriteMat, Color.white, 1f);
                flashes.Add(f.GetComponent<SpriteRenderer>());
            }

            var fx = fxRoot.gameObject.AddComponent<FxPool>();
            var fso = new SerializedObject(fx);
            fso.FindProperty("_camera").objectReferenceValue = camGo.transform;
            SetObjects(fso, "_dust", dust.ToArray());
            SetObjects(fso, "_flash", flashes.ToArray());
            SetObjects(fso, "_dustFrames", dustFrames);
            fso.ApplyModifiedPropertiesWithoutUndo();

            // ------------------------------------------------------------ game + audio
            var gameGo = new GameObject("Game");
            var flow = gameGo.AddComponent<WallPunchFlow>();
            var game = gameGo.AddComponent<WallPunchGame>();
            var sfx = new AudioSource[4];
            for (int i = 0; i < sfx.Length; i++)
            {
                sfx[i] = gameGo.AddComponent<AudioSource>();
                sfx[i].playOnAwake = false;
            }

            var vacLoop = LoopSource(gameGo.transform, "VacuumLoop", "vacuum_loop", 0.45f);
            var grindLoop = LoopSource(gameGo.transform, "GrinderLoop", "grinder_loop", 0.4f);
            var music = LoopSource(gameGo.transform, "Music", "bgm", 0.35f);

            // ------------------------------------------------------------ UI
            var ui = BuildUi();

            // ------------------------------------------------------------ wire
            var so = new SerializedObject(game);
            so.FindProperty("_flow").objectReferenceValue = flow;
            so.FindProperty("_wall").objectReferenceValue = wall;
            so.FindProperty("_debris").objectReferenceValue = debris;
            so.FindProperty("_fx").objectReferenceValue = fx;
            so.FindProperty("_roomX").vector2Value = new Vector2(-HalfW, HalfW);
            so.FindProperty("_rig").objectReferenceValue = rig;
            so.FindProperty("_camera").objectReferenceValue = cam;
            so.FindProperty("_handsRoot").objectReferenceValue = hands;
            so.FindProperty("_handL").objectReferenceValue = hL;
            so.FindProperty("_handR").objectReferenceValue = hR;
            so.FindProperty("_handLFilter").objectReferenceValue = hL.GetComponent<MeshFilter>();
            so.FindProperty("_handRFilter").objectReferenceValue = hR.GetComponent<MeshFilter>();
            so.FindProperty("_handLRenderer").objectReferenceValue = hL.GetComponent<MeshRenderer>();
            so.FindProperty("_handRRenderer").objectReferenceValue = hR.GetComponent<MeshRenderer>();
            so.FindProperty("_boxerMeshR").objectReferenceValue = boxerR;
            so.FindProperty("_boxerMeshL").objectReferenceValue = boxerL;
            so.FindProperty("_boxerMaterial").objectReferenceValue = boxerMat;
            so.FindProperty("_boxerScale").floatValue = 1.1f;
            so.FindProperty("_boxerOffset").vector3Value = new Vector3(0f, 0.01f, 0.02f);
            so.FindProperty("_vacuum").objectReferenceValue = vac;
            so.FindProperty("_nozzle").objectReferenceValue = nozzle;
            so.FindProperty("_vacuumSwirl").objectReferenceValue = swirl;
            so.FindProperty("_grinder").objectReferenceValue = grinder;
            so.FindProperty("_rotorA").objectReferenceValue = grinder.Find("grinder_rotor_a");
            so.FindProperty("_rotorB").objectReferenceValue = grinder.Find("grinder_rotor_b");
            so.FindProperty("_hopper").objectReferenceValue = hopper;
            so.FindProperty("_grinderBeam").objectReferenceValue = beam;
            so.FindProperty("_grinderArrow").objectReferenceValue = arrow;
            so.FindProperty("_wallHint").objectReferenceValue = hint.gameObject;
            so.FindProperty("_wallHintRenderer").objectReferenceValue = hint.GetComponent<MeshRenderer>();
            so.FindProperty("_canvasRect").objectReferenceValue = ui.Canvas;
            so.FindProperty("_moneyText").objectReferenceValue = ui.MoneyText;
            so.FindProperty("_moneyIcon").objectReferenceValue = ui.MoneyIcon;
            so.FindProperty("_missionText").objectReferenceValue = ui.MissionText;
            so.FindProperty("_missionFill").objectReferenceValue = ui.MissionFill;
            so.FindProperty("_missionGroup").objectReferenceValue = ui.MissionGroup;
            so.FindProperty("_fistSlot").objectReferenceValue = ui.FistSlot;
            so.FindProperty("_vacuumSlot").objectReferenceValue = ui.VacuumSlot;
            so.FindProperty("_slotNormal").objectReferenceValue = Spr("UI/slot.png");
            so.FindProperty("_slotSelected").objectReferenceValue = Spr("UI/slot_selected.png");
            so.FindProperty("_shopButton").objectReferenceValue = ui.ShopButton;
            so.FindProperty("_ctaButton").objectReferenceValue = ui.Cta;
            so.FindProperty("_hintText").objectReferenceValue = ui.HintText;
            so.FindProperty("_offscreenArrow").objectReferenceValue = ui.OffscreenArrow;
            so.FindProperty("_crosshair").objectReferenceValue = ui.Crosshair;
            so.FindProperty("_newTool").objectReferenceValue = ui.NewTool;
            so.FindProperty("_newToolRays").objectReferenceValue = ui.NewToolRays;
            so.FindProperty("_newToolContent").objectReferenceValue = ui.NewToolContent;
            so.FindProperty("_shop").objectReferenceValue = ui.Shop;
            so.FindProperty("_shopDim").objectReferenceValue = ui.ShopDim;
            so.FindProperty("_shopWindow").objectReferenceValue = ui.ShopWindow;
            so.FindProperty("_buyButton").objectReferenceValue = ui.BuyButton;
            so.FindProperty("_buyLabel").objectReferenceValue = ui.BuyLabel;
            so.FindProperty("_equipped").objectReferenceValue = ui.Equipped;
            so.FindProperty("_powerUp").objectReferenceValue = ui.PowerUp;
            so.FindProperty("_endCard").objectReferenceValue = ui.EndCard;
            so.FindProperty("_endPanel").objectReferenceValue = ui.EndPanel;
            so.FindProperty("_endButton").objectReferenceValue = ui.EndButton;
            so.FindProperty("_endCash").objectReferenceValue = ui.EndCash;
            so.FindProperty("_hand").objectReferenceValue = ui.Hand;
            SetObjects(so, "_coins", ui.Coins.ToArray());
            SetObjects(so, "_sfx", sfx);
            so.FindProperty("_vacuumLoop").objectReferenceValue = vacLoop;
            so.FindProperty("_grinderLoop").objectReferenceValue = grindLoop;
            so.FindProperty("_music").objectReferenceValue = music;
            so.FindProperty("_swingClip").objectReferenceValue = Clip("punch_swing_1");
            so.FindProperty("_hitLightClip").objectReferenceValue = Clip("punch_hit_light");
            so.FindProperty("_hitHeavyClip").objectReferenceValue = Clip("punch_hit_heavy");
            so.FindProperty("_breakDirtClip").objectReferenceValue = Clip("break_dirt_1");
            so.FindProperty("_breakStoneClip").objectReferenceValue = Clip("break_stone_1");
            so.FindProperty("_breakBigClip").objectReferenceValue = Clip("break_big");
            so.FindProperty("_dumpClip").objectReferenceValue = Clip("grinder_dump");
            so.FindProperty("_cashClip").objectReferenceValue = Clip("cash_ding");
            so.FindProperty("_buyClip").objectReferenceValue = Clip("ui_buy");
            so.FindProperty("_clickClip").objectReferenceValue = Clip("ui_click");
            so.FindProperty("_upgradeClip").objectReferenceValue = Clip("ui_upgrade");
            so.FindProperty("_unlockClip").objectReferenceValue = Clip("booster_autopunch");
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings();
            Debug.Log("[WallPunch] Scene built: " + ScenePath);
        }

        // ================================================================== room

        private static void BuildRoom(Transform world, Material floor, Material wall, Material ceil)
        {
            float z1 = WallZ + WallDepth;
            const float tile = 0.75f;
            // floor and ceiling run under / over the voxel wall too (tunnel)
            Quad("Floor", world, floor, new Vector3(0f, 0f, z1 * 0.5f), Quaternion.Euler(90f, 0f, 0f), new Vector2(HalfW * 2f, z1), new Vector2(HalfW * 2f / tile, z1 / tile));
            Quad("Ceiling", world, ceil, new Vector3(0f, Height, z1 * 0.5f), Quaternion.Euler(-90f, 0f, 0f), new Vector2(HalfW * 2f, z1), new Vector2(HalfW * 2f / tile, z1 / tile));
            Quad("Wall_Left", world, wall, new Vector3(-HalfW, Height * 0.5f, z1 * 0.5f), Quaternion.Euler(0f, -90f, 0f), new Vector2(z1, Height), new Vector2(z1 / tile, Height / tile));
            Quad("Wall_Right", world, wall, new Vector3(HalfW, Height * 0.5f, z1 * 0.5f), Quaternion.Euler(0f, 90f, 0f), new Vector2(z1, Height), new Vector2(z1 / tile, Height / tile));
            Quad("Wall_Back", world, wall, new Vector3(0f, Height * 0.5f, 0f), Quaternion.Euler(0f, 180f, 0f), new Vector2(HalfW * 2f, Height), new Vector2(HalfW * 2f / tile, Height / tile));
            Quad("Wall_End", world, wall, new Vector3(0f, Height * 0.5f, z1), Quaternion.identity, new Vector2(HalfW * 2f, Height), new Vector2(HalfW * 2f / tile, Height / tile));
        }

        /// <summary>Quad whose visible side is local -Z; pass rot = LookRotation(-facing).</summary>
        private static Transform Quad(string name, Transform parent, Material mat, Vector3 pos, Quaternion rot, Vector2 size, Vector2 uvScale)
        {
            string key = "Quad_" + size.x.ToString("0.##") + "x" + size.y.ToString("0.##") + "_" + uvScale.x.ToString("0.##") + "x" + uvScale.y.ToString("0.##");
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(Root + "/Meshes/" + key + ".asset");
            if (mesh == null)
            {
                mesh = new Mesh();
                float hx = size.x * 0.5f, hy = size.y * 0.5f;
                // visible side faces local -Z (like Unity's Quad)
                mesh.vertices = new[] { new Vector3(-hx, -hy, 0), new Vector3(hx, -hy, 0), new Vector3(hx, hy, 0), new Vector3(-hx, hy, 0) };
                mesh.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
                mesh.uv = new[] { new Vector2(0, 0), new Vector2(uvScale.x, 0), uvScale, new Vector2(0, uvScale.y) };
                mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
                mesh.RecalculateBounds();
                mesh = SaveMesh(mesh, key);
            }

            var t = MeshObj(name, parent, mesh, mat, pos, 1f);
            // rot = LookRotation(-facing): local -Z (the visible side) points into the room
            t.localRotation = rot;
            return t;
        }

        // ================================================================== UI

        private class UiRefs
        {
            public RectTransform Canvas;
            public TMPro.TextMeshProUGUI MoneyText;
            public RectTransform MoneyIcon;
            public TMPro.TextMeshProUGUI MissionText;
            public RectTransform MissionFill;
            public GameObject MissionGroup;
            public Image FistSlot;
            public Image VacuumSlot;
            public RectTransform ShopButton;
            public RectTransform Cta;
            public TMPro.TextMeshProUGUI HintText;
            public RectTransform OffscreenArrow;
            public RectTransform Crosshair;
            public GameObject NewTool;
            public RectTransform NewToolRays;
            public RectTransform NewToolContent;
            public GameObject Shop;
            public Image ShopDim;
            public RectTransform ShopWindow;
            public RectTransform BuyButton;
            public TMPro.TextMeshProUGUI BuyLabel;
            public GameObject Equipped;
            public GameObject PowerUp;
            public GameObject EndCard;
            public RectTransform EndPanel;
            public RectTransform EndButton;
            public TMPro.TextMeshProUGUI EndCash;
            public RectTransform Hand;
            public List<RectTransform> Coins = new List<RectTransform>();
        }

        private static UiRefs BuildUi()
        {
            var r = new UiRefs();
            var canvasGo = new GameObject("Canvas");
            canvasGo.layer = 5;
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            var c = (RectTransform)canvasGo.transform;
            r.Canvas = c;

            // crosshair
            r.Crosshair = Rect("Crosshair", c, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(18, 18));
            Img(r.Crosshair, Spr("UI/rounded.png"), new Color(1f, 1f, 1f, 0.9f));

            // HUD inside a safe frame (SafeFrame: top margin in portrait, side margins in landscape)
            var safe = Stretch("Safe", c);
            var top = Stretch("TopGroup", safe);
            var money = Rect("Money", top, new Vector2(0f, 1f), new Vector2(40, -40), new Vector2(330, 104), new Vector2(0f, 1f));
            Img(money, Spr("UI/rounded.png"), new Color(0.1f, 0.12f, 0.2f, 0.88f), true);
            r.MoneyIcon = Rect("Coin", money, new Vector2(0f, 0.5f), new Vector2(58, 0), new Vector2(84, 84));
            Img(r.MoneyIcon, Spr("UI/icon_coin.png"), Color.white).preserveAspect = true;
            var mt = Rect("Text", money, new Vector2(0f, 0.5f), new Vector2(112, 0), new Vector2(200, 90), new Vector2(0f, 0.5f));
            r.MoneyText = Tmp(mt, "0", 60);
            r.MoneyText.alignment = TMPro.TextAlignmentOptions.MidlineLeft;

            var mission = Rect("Mission", top, new Vector2(0.5f, 1f), new Vector2(0, -255), new Vector2(980, 170));
            r.MissionGroup = mission.gameObject;
            var mText = Rect("Text", mission, new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(980, 100));
            r.MissionText = Tmp(mText, "Break bricks 0/100", 62);
            var barBg = Rect("Bar", mission, new Vector2(0.5f, 1f), new Vector2(0, -125), new Vector2(560, 34));
            Img(barBg, Spr("UI/rounded.png"), new Color(0.08f, 0.08f, 0.12f, 0.85f), true);
            var fill = Rect("Fill", barBg, new Vector2(0f, 0.5f), new Vector2(4, 0), new Vector2(552, 26), new Vector2(0f, 0.5f));
            Img(fill, Spr("UI/rounded.png"), new Color(1f, 0.78f, 0.15f), true);
            fill.localScale = new Vector3(0f, 1f, 1f);
            r.MissionFill = fill;

            // tools (left)
            r.FistSlot = Slot("FistSlot", safe, new Vector2(0f, 0.5f), new Vector2(115, 120), "UI/slot_selected.png", "UI/fist_steve.png");
            r.VacuumSlot = Slot("VacuumSlot", safe, new Vector2(0f, 0.5f), new Vector2(115, -80), "UI/slot.png", "UI/icon_vacuum.png");

            // shop (right)
            var shopBtn = Rect("ShopButton", safe, new Vector2(1f, 0.5f), new Vector2(-120, 60), new Vector2(190, 190));
            Img(shopBtn, Spr("UI/slot_selected.png"), Color.white);
            var shopIcon = Rect("Icon", shopBtn, new Vector2(0.5f, 0.5f), new Vector2(0, 14), new Vector2(140, 128));
            Img(shopIcon, Spr("UI/icon_cash.png"), Color.white).preserveAspect = true;
            var shopLbl = Rect("Label", shopBtn, new Vector2(0.5f, 0f), new Vector2(0, 10), new Vector2(200, 70));
            Tmp(shopLbl, "SHOP", 48);
            r.ShopButton = shopBtn;

            // hint text
            var hint = Rect("HintText", c, new Vector2(0.5f, 0.5f), new Vector2(0, -470), new Vector2(1000, 120));
            r.HintText = Tmp(hint, "TAP & HOLD TO PUNCH", 64);

            // offscreen arrow
            r.OffscreenArrow = Rect("OffscreenArrow", c, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 150));
            Img(r.OffscreenArrow, Spr("UI/arrow_down.png"), new Color(0.55f, 1f, 0.45f));

            // corner CTA (static)
            var cta = Rect("PlayNow", safe, new Vector2(1f, 0f), new Vector2(-30, 40), new Vector2(330, 124), new Vector2(1f, 0f));
            Img(cta, Spr("UI/btn_green.png"), Color.white, true);
            var ctaL = Stretch("Label", cta);
            ctaL.offsetMin = new Vector2(20, 14);
            ctaL.offsetMax = new Vector2(-20, -8);
            Tmp(ctaL, "PLAY NOW", 54);
            r.Cta = cta;

            // coins
            var coins = Stretch("Coins", c);
            for (int i = 0; i < 24; i++)
            {
                var ci = Rect("Coin_" + i, coins, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(72, 72));
                Img(ci, Spr("UI/icon_coin.png"), Color.white);
                r.Coins.Add(ci);
            }

            // power up toast
            var pu = Rect("PowerUp", c, new Vector2(0.5f, 0.5f), new Vector2(0, 280), new Vector2(800, 200));
            var puIcon = Rect("Icon", pu, new Vector2(0.5f, 0.5f), new Vector2(-260, 0), new Vector2(170, 170));
            Img(puIcon, Spr("UI/fist_diamond.png"), Color.white).preserveAspect = true;
            var puText = Rect("Text", pu, new Vector2(0.5f, 0.5f), new Vector2(80, 0), new Vector2(520, 160));
            var put = Tmp(puText, "POWER x4!", 96);
            put.color = new Color(1f, 0.84f, 0.2f);
            r.PowerUp = pu.gameObject;

            // new tool popup
            var nt = Stretch("NewTool", c);
            Img(nt, null, new Color(0f, 0f, 0f, 0.55f));
            var ntScaler = Rect("Scaler", nt, new Vector2(0.5f, 0.5f), new Vector2(0, 80), new Vector2(900, 900));
            r.NewToolRays = Rect("Rays", ntScaler, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1100, 1100));
            Img(r.NewToolRays, Spr("UI/rays.png"), new Color(1f, 0.9f, 0.4f, 0.8f));
            r.NewToolContent = Rect("Content", ntScaler, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 900));
            var glow = Rect("Glow", r.NewToolContent, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620, 620));
            Img(glow, Spr("UI/soft_glow.png"), new Color(1f, 0.85f, 0.4f, 0.9f));
            var ntIcon = Rect("Icon", r.NewToolContent, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 437));
            Img(ntIcon, Spr("UI/icon_vacuum.png"), Color.white).preserveAspect = true;
            var ntTitle = Rect("Title", r.NewToolContent, new Vector2(0.5f, 0.5f), new Vector2(0, 340), new Vector2(900, 140));
            Tmp(ntTitle, "NEW TOOL!", 100).color = new Color(1f, 0.85f, 0.2f);
            var ntName = Rect("Name", r.NewToolContent, new Vector2(0.5f, 0.5f), new Vector2(0, -310), new Vector2(900, 120));
            Tmp(ntName, "VACUUM", 84);
            r.NewTool = nt.gameObject;

            // shop popup
            var shop = Stretch("Shop", c);
            r.ShopDim = Img(shop, null, new Color(0f, 0f, 0f, 0.6f));
            var shopScaler = Rect("Scaler", shop, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(980, 1260));
            r.ShopWindow = Rect("Window", shopScaler, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(980, 1260));
            var frame = Stretch("Frame", r.ShopWindow);
            Img(frame, Spr("UI/panel_frame.png"), Color.white, true);
            var ribbon = Rect("Ribbon", r.ShopWindow, new Vector2(0.5f, 1f), new Vector2(0, 10), new Vector2(800, 180));
            Img(ribbon, Spr("UI/ribbon.png"), Color.white);
            var ribbonText = Rect("Text", ribbon, new Vector2(0.5f, 0.5f), new Vector2(0, 22), new Vector2(560, 110));
            Tmp(ribbonText, "SHOP", 80);
            var sub = Rect("Subtitle", r.ShopWindow, new Vector2(0.5f, 1f), new Vector2(0, -175), new Vector2(860, 90));
            Tmp(sub, "UPGRADE YOUR FISTS", 52).color = new Color(1f, 0.85f, 0.3f);
            string[] names = { "DIAMOND", "EMERALD", "GOLD", "OBSIDIAN" };
            string[] icons = { "UI/fist_diamond.png", "UI/fist_emerald.png", "UI/fist_gold.png", "UI/fist_obsidian.png" };
            string[] power = { "POWER x4", "POWER x6", "POWER x8", "POWER x12" };
            string[] prices = { "$400", "$1200", "$2500", "$5000" };
            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -215f : 215f;
                float y = i < 2 ? 175f : -335f;
                var card = Rect("Card_" + names[i], r.ShopWindow, new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(400, 480));
                Img(card, Spr(i == 0 ? "UI/slot_selected.png" : "UI/slot.png"), Color.white);
                var ic = Rect("Icon", card, new Vector2(0.5f, 1f), new Vector2(0, -150), new Vector2(250, 250));
                Img(ic, Spr(icons[i]), i == 0 ? Color.white : new Color(0.75f, 0.75f, 0.75f)).preserveAspect = true;
                var nm = Rect("Name", card, new Vector2(0.5f, 1f), new Vector2(0, -42), new Vector2(340, 70));
                Tmp(nm, names[i], 50);
                var pw = Rect("Power", card, new Vector2(0.5f, 0f), new Vector2(0, 165), new Vector2(340, 64));
                Tmp(pw, power[i], 44).color = new Color(1f, 0.55f, 0.35f);
                var btn = Rect("Buy", card, new Vector2(0.5f, 0f), new Vector2(0, 72), new Vector2(300, 112));
                Img(btn, Spr("UI/btn_green.png"), i == 0 ? Color.white : new Color(0.45f, 0.45f, 0.45f), true);
                var bl = Stretch("Label", btn);
                bl.offsetMin = new Vector2(16, 12);
                bl.offsetMax = new Vector2(-16, -6);
                var blt = Tmp(bl, prices[i], 56);
                if (i == 0)
                {
                    r.BuyButton = btn;
                    r.BuyLabel = blt;
                    var eq = Rect("Equipped", card, new Vector2(0.5f, 0f), new Vector2(0, 72), new Vector2(330, 112));
                    var eqIcon = Rect("Check", eq, new Vector2(0f, 0.5f), new Vector2(40, 0), new Vector2(96, 96));
                    Img(eqIcon, Spr("UI/icon_check.png"), Color.white).preserveAspect = true;
                    var eqText = Rect("Text", eq, new Vector2(0f, 0.5f), new Vector2(92, 0), new Vector2(230, 90), new Vector2(0f, 0.5f));
                    var et = Tmp(eqText, "EQUIPPED", 40);
                    et.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
                    r.Equipped = eq.gameObject;
                }
                else
                {
                    blt.color = new Color(1f, 0.45f, 0.4f);
                }
            }

            r.Shop = shop.gameObject;

            // end card
            var end = Stretch("EndCard", c);
            Img(end, null, new Color(0f, 0f, 0f, 0.72f));
            var endScaler = Rect("Scaler", end, new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(900, 1200));
            r.EndPanel = Rect("Panel", endScaler, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 1200));
            var eTitle = Rect("Title", r.EndPanel, new Vector2(0.5f, 0.5f), new Vector2(0, 170), new Vector2(900, 150));
            Tmp(eTitle, "BREAK OUT!", 110).color = new Color(1f, 0.82f, 0.23f);
            var eCash = Rect("Cash", r.EndPanel, new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(600, 110));
            var eCoin = Rect("Coin", eCash, new Vector2(0.5f, 0.5f), new Vector2(-150, 0), new Vector2(100, 100));
            Img(eCoin, Spr("UI/icon_coin.png"), Color.white);
            var eCashText = Rect("Text", eCash, new Vector2(0.5f, 0.5f), new Vector2(60, 0), new Vector2(320, 100));
            r.EndCash = Tmp(eCashText, "$0", 80);
            var eBtn = Rect("PlayButton", r.EndPanel, new Vector2(0.5f, 0.5f), new Vector2(0, -170), new Vector2(640, 200));
            Img(eBtn, Spr("UI/btn_green.png"), Color.white, true);
            var eBtnL = Stretch("Label", eBtn);
            eBtnL.offsetMin = new Vector2(30, 22);
            eBtnL.offsetMax = new Vector2(-30, -10);
            Tmp(eBtnL, "PLAY NOW", 90);
            r.EndButton = eBtn;
            r.EndCard = end.gameObject;

            // tutorial hand (on top)
            var handLayer = Stretch("HandLayer", c);
            r.Hand = Rect("Hand", handLayer, new Vector2(0.5f, 0.5f), new Vector2(40, -260), new Vector2(170, 200), HandPivot);
            Img(r.Hand, AssetDatabase.LoadAssetAtPath<Sprite>(HandPath), Color.white);

            // orientation
            var layout = canvasGo.AddComponent<BlockCraft.OrientationLayout>();
            var lso = new SerializedObject(layout);
            lso.FindProperty("_scaler").objectReferenceValue = scaler;
            lso.FindProperty("_portraitReference").vector2Value = new Vector2(1080, 1920);
            lso.FindProperty("_landscapeReference").vector2Value = new Vector2(1920, 1080);
            SetObjects(lso, "_landscapeBigger", new Object[] { shopScaler, endScaler, ntScaler });
            lso.FindProperty("_landscapeBiggerScale").floatValue = 0.66f;
            lso.FindProperty("_topGroup").objectReferenceValue = null;
            lso.ApplyModifiedPropertiesWithoutUndo();
            var sf = canvasGo.AddComponent<SafeFrame>();
            var sfo = new SerializedObject(sf);
            sfo.FindProperty("_frame").objectReferenceValue = safe;
            sfo.ApplyModifiedPropertiesWithoutUndo();
            return r;
        }

        private static Image Slot(string name, RectTransform parent, Vector2 anchor, Vector2 pos, string bg, string icon)
        {
            var s = Rect(name, parent, anchor, pos, new Vector2(170, 170));
            var img = Img(s, Spr(bg), Color.white);
            var ic = Rect("Icon", s, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(118, 118));
            Img(ic, Spr(icon), Color.white).preserveAspect = true;
            return img;
        }

        // ================================================================== assets

        private static void ConfigureImports()
        {
            // voxel atlas: pixel art, no mips (tiles have no gutters)
            Texture("Textures/voxel_atlas.png", FilterMode.Point, false, TextureWrapMode.Clamp, 512);
            Texture("Textures/floor.png", FilterMode.Point, true, TextureWrapMode.Repeat, 64);
            Texture("Textures/wall.png", FilterMode.Point, true, TextureWrapMode.Repeat, 64);
            Texture("Textures/ceiling.png", FilterMode.Point, true, TextureWrapMode.Repeat, 64);
            Texture("FX/glow.png", FilterMode.Bilinear, false, TextureWrapMode.Clamp, 64);

            foreach (var f in new[] { "flash", "vortex", "burst_lines", "ring" }) Sprite("FX/" + f + ".png", Vector4.zero, 64, 64);
            SliceDust();
            Sprite("UI/panel_frame.png", new Vector4(120, 120, 120, 120), 512, 100);
            Sprite("UI/btn_green.png", new Vector4(40, 40, 40, 40), 128, 100);
            Sprite("UI/rounded.png", new Vector4(24, 24, 24, 24), 64, 100);
            foreach (var f in new[] { "ribbon", "btn_close", "arrow_down", "icon_fist", "icon_area", "icon_coin", "slot", "slot_selected",
                         "icon_vacuum", "icon_cash", "btn_dark_round", "icon_check", "skin_boxer", "skin_moss", "skin_bandage", "skin_cyber",
                         "soft_glow", "rays" })
                Sprite("UI/" + f + ".png", Vector4.zero, 512, 100);

            foreach (var a in Directory.GetFiles(Root + "/Audio", "*.mp3"))
            {
                var ai = AssetImporter.GetAtPath(a.Replace('\\', '/')) as AudioImporter;
                if (ai == null) continue;
                var s = ai.defaultSampleSettings;
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                ai.defaultSampleSettings = s;
                ai.forceToMono = true;
                ai.SaveAndReimport();
            }
        }

        private static void Texture(string rel, FilterMode filter, bool mips, TextureWrapMode wrap, int maxSize)
        {
            var ti = AssetImporter.GetAtPath(Root + "/Art/" + rel) as TextureImporter;
            if (ti == null) { Debug.LogWarning("[WallPunch] missing " + rel); return; }
            ti.textureType = TextureImporterType.Default;
            ti.filterMode = filter;
            ti.mipmapEnabled = mips;
            ti.wrapMode = wrap;
            ti.maxTextureSize = maxSize;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }

        private static void Sprite(string rel, Vector4 border, int maxSize, float ppu)
        {
            var ti = AssetImporter.GetAtPath(Root + "/Art/" + rel) as TextureImporter;
            if (ti == null) { Debug.LogWarning("[WallPunch] missing " + rel); return; }
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spriteBorder = border;
            ti.spritePixelsPerUnit = ppu;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.filterMode = FilterMode.Bilinear;
            ti.maxTextureSize = maxSize;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.SaveAndReimport();
        }

        private static void SliceDust()
        {
            string path = Root + "/Art/FX/dust_strip.png";
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Multiple;
            ti.spritePixelsPerUnit = 64;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
#pragma warning disable 618
            var metas = new SpriteMetaData[4];
            for (int i = 0; i < 4; i++)
            {
                metas[i] = new SpriteMetaData { name = "dust_" + i, rect = new UnityEngine.Rect(i * 64, 0, 64, 64), alignment = 0, pivot = new Vector2(0.5f, 0.5f) };
            }

            ti.spritesheet = metas;
#pragma warning restore 618
            ti.SaveAndReimport();
        }

        private static Sprite[] DustFrames()
        {
            var list = new List<Sprite>();
            foreach (var o in AssetDatabase.LoadAllAssetRepresentationsAtPath(Root + "/Art/FX/dust_strip.png"))
            {
                var s = o as Sprite;
                if (s != null) list.Add(s);
            }

            list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return list.ToArray();
        }

        private static Texture2D Tex(string rel)
        {
            return AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/" + rel);
        }

        private static Sprite Spr(string rel)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/" + rel);
            if (s == null) Debug.LogWarning("[WallPunch] sprite not found " + rel);
            return s;
        }

        private static AudioClip Clip(string name)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/" + name + ".mp3");
        }

        private static Material Mat(string name, string shader, Texture tex, Color color)
        {
            string path = Root + "/Materials/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find(shader));
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.shader = Shader.Find(shader);
            mat.mainTexture = tex;
            if (mat.HasProperty("_TintColor")) mat.SetColor("_TintColor", color);
            if (mat.HasProperty("_Color")) mat.color = color;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Mesh LoadMesh(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Mesh>(Root + "/Meshes/" + name + ".asset");
        }

        private static Mesh SaveMesh(Mesh m, string name)
        {
            string path = Root + "/Meshes/" + name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            m.name = name;
            if (existing != null)
            {
                EditorUtility.CopySerialized(m, existing);
                existing.name = name;
                EditorUtility.SetDirty(existing);
                return existing;
            }

            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        /// <summary>Mirror across X (left fist from the right one): negate x, flip winding.</summary>
        private static Mesh MirrorMesh(Mesh src, string name)
        {
            var m = new Mesh();
            var v = src.vertices;
            var n = src.normals;
            for (int i = 0; i < v.Length; i++)
            {
                v[i].x = -v[i].x;
                if (n != null && n.Length == v.Length) n[i].x = -n[i].x;
            }

            var t = src.triangles;
            for (int i = 0; i < t.Length; i += 3)
            {
                int tmp = t[i + 1];
                t[i + 1] = t[i + 2];
                t[i + 2] = tmp;
            }

            m.vertices = v;
            m.normals = n;
            m.uv = src.uv;
            m.triangles = t;
            m.RecalculateBounds();
            return SaveMesh(m, name);
        }

        /// <summary>Open cylinder (beam of light), uv.y fades along the height.</summary>
        private static Mesh Cylinder(float radius, float height, int seg)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= seg; i++)
            {
                float a = i / (float)seg * Mathf.PI * 2f;
                var p = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                verts.Add(p);
                verts.Add(p + Vector3.up * height);
                // glow.png: centre bright → edge transparent; bottom = centre, top = edge
                uvs.Add(new Vector2(0.5f, 0.5f));
                uvs.Add(new Vector2(0.5f, 1f));
            }

            for (int i = 0; i < seg; i++)
            {
                int b = i * 2;
                // double sided
                tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
                tris.Add(b + 2); tris.Add(b + 1); tris.Add(b + 3);
                tris.Add(b); tris.Add(b + 2); tris.Add(b + 1);
                tris.Add(b + 2); tris.Add(b + 3); tris.Add(b + 1);
            }

            var m = new Mesh();
            m.vertices = verts.ToArray();
            m.uv = uvs.ToArray();
            m.triangles = tris.ToArray();
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static Transform MeshObj(string name, Transform parent, Mesh mesh, Material mat, Vector3 pos, float scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one * scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            NoShadows(mr);
            return go.transform;
        }

        private static Transform SpriteObj(string name, Transform parent, Sprite sprite, Material mat, Color color, float size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sharedMaterial = mat;
            sr.color = color;
            if (sprite != null)
            {
                float w = sprite.bounds.size.x;
                go.transform.localScale = Vector3.one * (w > 0f ? size / w : 1f);
            }

            return go.transform;
        }

        private static void NoShadows(Renderer r)
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        }

        private static AudioSource LoopSource(Transform parent, string name, string clip, float volume)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var s = go.AddComponent<AudioSource>();
            s.clip = Clip(clip);
            s.loop = true;
            s.playOnAwake = false;
            s.volume = volume;
            return s;
        }

        /// <summary>FFFFORWA SDF + an outlined material preset (white face, dark outline).</summary>
        private static TMPro.TMP_FontAsset MakeFontAsset()
        {
            var fa = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(FontAssetPath);
            _fontMat = AssetDatabase.LoadAssetAtPath<Material>(FontMaterialPath);
            if (_fontMat == null)
            {
                _fontMat = new Material(fa.material);
                _fontMat.name = "FFFFORWA SDF Outline";
                _fontMat.EnableKeyword("OUTLINE_ON");
                _fontMat.SetColor("_OutlineColor", OutlineColor);
                _fontMat.SetFloat("_OutlineWidth", 0.3f);
                _fontMat.SetFloat("_FaceDilate", 0.3f);
                AssetDatabase.CreateAsset(_fontMat, FontMaterialPath);
                AssetDatabase.SaveAssets();
            }

            return fa;
        }

        private static void AddToBuildSettings()
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var s in list)
                if (s.path == ScenePath) return;
            list.Add(new EditorBuildSettingsScene(ScenePath, false));
            EditorBuildSettings.scenes = list.ToArray();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        // ------------------------------------------------------------------ UI helpers

        private static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private static RectTransform Stretch(string name, Transform parent, float inset = 0f)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
            return rt;
        }

        private static Image Img(RectTransform rt, Sprite s, Color c, bool sliced = false)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = s;
            img.color = c;
            img.raycastTarget = false;
            if (sliced) img.type = Image.Type.Sliced;
            return img;
        }

        private static TMPro.TextMeshProUGUI Tmp(RectTransform rt, string text, float size)
        {
            var t = rt.gameObject.AddComponent<TMPro.TextMeshProUGUI>();
            t.font = _font;
            t.fontSharedMaterial = _fontMat != null ? _fontMat : _font.material;
            t.text = text;
            t.fontSize = size;
            t.enableAutoSizing = true;
            t.fontSizeMax = size;
            t.fontSizeMin = size * 0.4f;
            t.color = Color.white;
            t.alignment = TMPro.TextAlignmentOptions.Center;
            t.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            t.overflowMode = TMPro.TextOverflowModes.Overflow;
            t.raycastTarget = false;
            return t;
        }

        private static void SetObjects(SerializedObject so, string prop, Object[] values)
        {
            var p = so.FindProperty(prop);
            if (p == null) { Debug.LogError("[WallPunch] missing property " + prop); return; }
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
