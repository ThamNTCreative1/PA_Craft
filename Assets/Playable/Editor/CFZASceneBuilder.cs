#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using CFZA.Playable;

public static class CFZASceneBuilder
{
    private const string Root = "Assets/Playable";
    private const string Shared = "Assets/Playable/V01Shared";
    private const float S = 3.6f;                      // Minecraft GUI scale for the HUD
    private static readonly Color McYellow = new Color(1f, 0.87f, 0.2f);

    // ------------------------------------------------------------------ preview helpers

    [MenuItem("Tools/Playable/Preview Gameplay (Minigun)")]
    public static void PreviewGameplay() { Preview(0); }

    [MenuItem("Tools/Playable/Preview Gameplay (Desert Eagle)")]
    public static void PreviewDesertEagle() { Preview(1); }

    [MenuItem("Tools/Playable/Preview End Card")]
    public static void PreviewEndCard()
    {
        Preview(0);
        FindSceneObject("Game HUD").SetActive(false);
        FindSceneObject("End Card").SetActive(true);
    }

    [MenuItem("Tools/Playable/Return To Selection")]
    public static void ReturnToSelection()
    {
        FindSceneObject("Selection Screen").SetActive(true);
        FindSceneObject("Game HUD").SetActive(false);
        FindSceneObject("End Card").SetActive(false);
        FindSceneObject("Held Minigun").SetActive(false);
        FindSceneObject("Held Desert Eagle").SetActive(false);
    }

    private static void Preview(int gun)
    {
        FindSceneObject("Selection Screen").SetActive(false);
        FindSceneObject("Game HUD").SetActive(true);
        FindSceneObject("End Card").SetActive(false);
        FindSceneObject("Held Minigun").SetActive(gun == 0);
        FindSceneObject("Held Desert Eagle").SetActive(gun == 1);
    }

    private static GameObject FindSceneObject(string name)
    {
        foreach (var item in Resources.FindObjectsOfTypeAll<GameObject>())
            if (item.name == name && item.scene.IsValid()) return item;
        return null;
    }

    // ------------------------------------------------------------------ build

    [MenuItem("Tools/Playable/Build CFZA V02 Scene")]
    public static void Build()
    {
        AssetDatabase.Refresh();
        ConfigureFrames("Minigun");
        ConfigureFrames("DesertEagle");
        ConfigurePixelTexture("Assets/Outsources/generated-assets/textures/Mineways2Skfb-RGBA.png", false);
        foreach (var n in new[] { "Tex_OakPlanks", "Tex_TargetBlock", "Tex_TargetTop" })
            ConfigurePixelTexture(Root + "/Art/Blocks/" + n + ".png", false);
        foreach (var file in Directory.GetFiles(Shared + "/Textures", "UI_*.png"))
            ConfigurePixelTexture(file.Replace('\\', '/'), true);
        foreach (var file in Directory.GetFiles(Shared + "/Sound", "*.mp3"))
            ConfigureAudio(file.Replace('\\', '/'));
        foreach (var file in Directory.GetFiles(Root + "/Audio", "*.mp3"))
            ConfigureAudio(file.Replace('\\', '/'));
        AssetDatabase.Refresh();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var controller = new GameObject("CFZA Playable Controller").AddComponent<CFZAPlayable>();
        controller.gameObject.AddComponent<CFZASound>();
        var luna = new GameObject("LunaController").AddComponent<LunaController>();
        // light placeholders: the real card videos are set in the Luna Playground
        UnityEngine.Video.VideoClip[] videos =
        {
            AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(Root + "/Video/CardVideo_Placeholder1.mp4"),
            AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(Root + "/Video/CardVideo_Placeholder2.mp4")
        };
        var bgm = AssetDatabase.LoadAssetAtPath<AudioClip>(Shared + "/Sound/soundCZPE.mp3");
        luna.timeEnd = 40f;
        luna.ctaAfter = 3;
        luna.card1Video = videos[0];
        luna.card2Video = videos[1];
        luna.backgroundMusic = bgm;
        var camera = CreateCamera();
        BuildWorld(camera.transform, out CFZAViewModel[] guns);
        Sprite[] icons =
        {
            RenderItemIcon("Assets/Outsources/minigun/minigun-m134.obj", "UI_Item_Minigun"),
            RenderItemIcon("Assets/Outsources/desert-eagle/desert-eagle-mk-xix.obj", "UI_Item_DesertEagle")
        };
        guns[0].gameObject.SetActive(false);
        guns[1].gameObject.SetActive(false);

        var ui = BuildUi(controller);

        var so = new SerializedObject(controller);
        so.FindProperty("ctaTrigger").enumValueIndex = (int)CFZACtaTrigger.AfterTarget3;
        SetObjects(so.FindProperty("cardVideos"), ui.cardVideos);
        SetObjects(so.FindProperty("defaultVideos"), videos);
        var players = new UnityEngine.Video.VideoPlayer[2];
        for (int i = 0; i < 2; i++)
        {
            players[i] = CreateCardPlayer(ui.cardVideos[i], i);
            players[i].clip = videos[i];      // never leave the clip empty (Luna OnEnable reads it)
            players[i].enabled = false;       // enabled by CFZAPlayable once the final clip is set
        }
        SetObjects(so.FindProperty("cardPlayers"), players);
        so.FindProperty("clickClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/sfx_click.mp3");
        so.FindProperty("defaultMusic").objectReferenceValue = bgm;
        so.FindProperty("selectionScreen").objectReferenceValue = ui.selection;
        so.FindProperty("instruction").objectReferenceValue = ui.instruction;
        SetObjects(so.FindProperty("cards"), ui.cards);
        SetObjects(so.FindProperty("cardBorders"), ui.cardBorders);
        SetObjects(so.FindProperty("cardButtons"), ui.cardButtons);
        so.FindProperty("pointerHand").objectReferenceValue = ui.pointerHand;

        so.FindProperty("gameScreen").objectReferenceValue = ui.game;
        so.FindProperty("gameCamera").objectReferenceValue = camera;
        SetObjects(so.FindProperty("guns"), guns);
        SetObjects(so.FindProperty("gunIcons"), icons);
        so.FindProperty("hotbarIcon").objectReferenceValue = ui.hotbarIcon;
        so.FindProperty("progressText").objectReferenceValue = ui.progress;
        so.FindProperty("hintText").objectReferenceValue = ui.hint;
        so.FindProperty("crosshair").objectReferenceValue = ui.crosshair;
        so.FindProperty("zoomButton").objectReferenceValue = ui.zoomButton;
        so.FindProperty("zoomLabel").objectReferenceValue = ui.zoomLabel;
        so.FindProperty("fireButton").objectReferenceValue = ui.fireButton;
        so.FindProperty("fireTutorial").objectReferenceValue = ui.fireTutorial;
        so.FindProperty("lookTutorial").objectReferenceValue = ui.lookTutorial;
        so.FindProperty("lookHand").objectReferenceValue = ui.lookHand;
        so.FindProperty("holdTutorial").objectReferenceValue = ui.holdTutorial;
        so.FindProperty("holdRing").objectReferenceValue = ui.holdRing;
        SetObjects(so.FindProperty("shotClips"), new Object[]
        {
            // same shot sounds as CFZA_V01: automatic MK556 -> minigun, USP pistol -> desert eagle
            AssetDatabase.LoadAssetAtPath<AudioClip>(Shared + "/Sound/guneffect2.mp3"),
            AssetDatabase.LoadAssetAtPath<AudioClip>(Shared + "/Sound/guneffect.mp3")
        });
        so.FindProperty("hitClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/sfx_target_hit.mp3");

        so.FindProperty("endCard").objectReferenceValue = ui.endCard;
        so.FindProperty("endPanel").objectReferenceValue = ui.endPanel;
        so.FindProperty("endTitle").objectReferenceValue = ui.endTitle;
        so.FindProperty("endSubtitle").objectReferenceValue = ui.endSubtitle;
        so.FindProperty("ctaRect").objectReferenceValue = ui.ctaRect;
        so.FindProperty("ctaButton").objectReferenceValue = ui.ctaButton;
        so.FindProperty("endCardTap").objectReferenceValue = ui.endTap;
        so.ApplyModifiedPropertiesWithoutUndo();

        // ---- portrait + landscape
        var canvasGo = ui.selection.transform.parent.gameObject;
        var orientation = canvasGo.AddComponent<CFZAOrientation>();
        var os = new SerializedObject(orientation);
        os.FindProperty("scaler").objectReferenceValue = canvasGo.GetComponent<CanvasScaler>();
        var layouts = os.FindProperty("layouts");
        Transform cv = canvasGo.transform;
        // name path, landscape position, landscape scale (the canvas is 1920 units tall in landscape)
        var entries = new System.Collections.Generic.List<object[]>
        {
            new object[] { ui.cards[0], new Vector2(-700f, -110f), 1f },     // card scale is done by CFZAPlayable
            new object[] { ui.cards[1], new Vector2(700f, -110f), 1f },
            new object[] { cv.Find("Selection Screen/Title"), new Vector2(0f, -190f), 1.35f },
            new object[] { cv.Find("Selection Screen/Instruction"), new Vector2(0f, -330f), 1.3f },
            new object[] { cv.Find("Game HUD/Progress"), new Vector2(0f, -150f), 1.3f },
            new object[] { cv.Find("Game HUD/Hint"), new Vector2(0f, -275f), 1.3f },
            new object[] { cv.Find("Game HUD/Look Tutorial/Content"), new Vector2(0f, -300f), 1.35f },
            new object[] { cv.Find("Game HUD/Hold Tutorial/Content"), new Vector2(0f, -120f), 1.35f },
            new object[] { cv.Find("Game HUD/Bottom HUD"), new Vector2(0f, 36f), 1.35f },
            new object[] { cv.Find("Game HUD/Crosshair"), Vector2.zero, 1.2f },
            new object[] { cv.Find("Game HUD/Fire Button"), new Vector2(-280f, 330f), 1.55f },
            new object[] { cv.Find("Game HUD/Fire Tutorial Anchor"), new Vector2(-280f, 330f), 1.55f },
            new object[] { cv.Find("Game HUD/Zoom Button"), new Vector2(-280f, 700f), 1.55f },
            new object[] { cv.Find("End Card/Panel"), new Vector2(0f, 40f), 1.35f },
        };
        layouts.arraySize = entries.Count;
        for (int i = 0; i < entries.Count; i++)
        {
            var l = layouts.GetArrayElementAtIndex(i);
            var target = entries[i][0] as Transform;
            if (target == null) Debug.LogError("CFZA landscape layout target missing: #" + i);
            l.FindPropertyRelative("target").objectReferenceValue = target;
            l.FindPropertyRelative("landscapePosition").vector2Value = (Vector2)entries[i][1];
            l.FindPropertyRelative("landscapeScale").floatValue = (float)entries[i][2];
        }
        SetObjects(os.FindProperty("guns"), guns);
        var offsets = os.FindProperty("landscapeGunOffsets");
        offsets.arraySize = 2;
        offsets.GetArrayElementAtIndex(0).vector3Value = new Vector3(0.09f, 0f, 0f);
        offsets.GetArrayElementAtIndex(1).vector3Value = new Vector3(0.13f, 0f, 0f);
        os.ApplyModifiedPropertiesWithoutUndo();

        Directory.CreateDirectory("Assets/Scenes");
        const string scenePath = "Assets/Scenes/SampleScene.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        Debug.Log("CFZA V02 scene built: " + scenePath);
    }

    // ------------------------------------------------------------------ import settings

    private static void ConfigureFrames(string folder)
    {
        foreach (string path in Directory.GetFiles(Root + "/VideoFrames/" + folder, "*.jpg"))
        {
            var importer = AssetImporter.GetAtPath(path.Replace('\\', '/')) as TextureImporter;
            if (importer == null) continue;
            if (importer.textureType == TextureImporterType.Sprite && !importer.mipmapEnabled &&
                importer.maxTextureSize == 512) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.SaveAndReimport();
        }
    }

    private static void ConfigurePixelTexture(string path, bool sprite)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;
        bool isSprite = importer.textureType == TextureImporterType.Sprite;
        if (importer.filterMode == FilterMode.Point && !importer.mipmapEnabled && isSprite == sprite &&
            importer.textureCompression == TextureImporterCompression.Uncompressed) return;
        if (sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
        }
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        if (!sprite) importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    // ------------------------------------------------------------------ world

    private static Camera CreateCamera()
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        var camera = go.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.55f, 0.75f, 0.98f);
        camera.fieldOfView = 60f;
        camera.nearClipPlane = 0.02f;
        camera.farClipPlane = 150f;
        go.AddComponent<AudioListener>();
        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.transform.rotation = Quaternion.Euler(50f, -35f, 0);
        RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.68f);
        return camera;
    }

    private static Material MakeMat(string name, string shader, Color color, Texture texture = null)
    {
        string path = Root + "/Art/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = Shader.Find(shader);
        material.color = color;
        material.mainTexture = texture;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider = false)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    private static void BuildWorld(Transform camera, out CFZAViewModel[] guns)
    {
        var world = new GameObject("Shooting Range").transform;
        var terrainProbes = new System.Collections.Generic.List<MeshCollider>();
        // cropped copy of the map (only what the standing player can ever see) - see CFZAMapCropper
        var mapTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/Outsources/generated-assets/textures/Mineways2Skfb-RGBA.png");
        var mapMaterial = MakeMat("MinecraftTerrain", "Unlit/Transparent Cutout", Color.white, mapTexture);
        var mapSource = AssetDatabase.LoadAssetAtPath<GameObject>(CFZAMapCropper.PrefabPath);
        if (mapSource == null) mapSource = CFZAMapCropper.Bake(mapMaterial);
        if (mapSource != null)
        {
            var map = (GameObject)PrefabUtility.InstantiatePrefab(mapSource, world);
            map.name = "Minecraft Terrain";
            foreach (var renderer in map.GetComponentsInChildren<MeshRenderer>(true))
                renderer.sharedMaterial = mapMaterial;
            // temporary colliders on every terrain mesh so the stands sit on the real ground
            foreach (var filter in map.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null) continue;
                var probe = filter.gameObject.AddComponent<MeshCollider>();
                probe.sharedMesh = filter.sharedMesh;
                terrainProbes.Add(probe);
            }
            Physics.SyncTransforms();
        }

        float playerGround = GroundHeight(2f, 0f, 0f);
        Vector3 eye = new Vector3(0, playerGround + 1.62f, 2f);
        camera.position = eye;
        camera.LookAt(new Vector3(0, playerGround + 1.9f, 24f));

        var plank = MakeMat("Block_OakPlanks", "Legacy Shaders/Diffuse", Color.white,
            AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Blocks/Tex_OakPlanks.png"));
        var targetMat = MakeMat("Block_Target", "Legacy Shaders/Diffuse", Color.white,
            AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Blocks/Tex_TargetBlock.png"));
        var targetTop = MakeMat("Block_TargetTop", "Legacy Shaders/Diffuse", Color.white,
            AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Art/Blocks/Tex_TargetTop.png"));

        Vector3[] spots = { new Vector3(-3.5f, 0, 21f), new Vector3(0.45f, 0, 25f), new Vector3(2.9f, 0, 19f) };
        int[] heights = { 2, 3, 3 };
        for (int i = 0; i < spots.Length; i++)
        {
            Vector3 p = spots[i];
            p.y = GroundHeight(p.z, p.x, playerGround);
            BuildTarget(world, i, p, eye, heights[i], plank, targetMat, targetTop);
        }

        guns = new CFZAViewModel[2];
        guns[0] = BuildGun(camera, true);
        guns[1] = BuildGun(camera, false);
        foreach (var probe in terrainProbes) Object.DestroyImmediate(probe);
    }

    private static void BuildTarget(Transform world, int index, Vector3 ground, Vector3 eye, int planks,
        Material plank, Material target, Material top)
    {
        var stand = new GameObject("Target " + (index + 1)).transform;
        stand.SetParent(world, false);
        stand.position = ground;
        Vector3 away = ground - eye;
        away.y = 0f;
        stand.rotation = Quaternion.LookRotation(away.normalized);   // local -Z faces the player

        // pivot on the back bottom edge so the stack tips over backwards
        var fall = new GameObject("Falling Stack").transform;
        fall.SetParent(stand, false);
        fall.localPosition = new Vector3(0, 0, 0.5f);
        for (int b = 0; b < planks; b++)
            Cube("Oak Planks " + b, fall, new Vector3(0, 0.5f + b, -0.5f), Vector3.one, plank);
        var block = Cube("Target Block", fall, new Vector3(0, 0.5f + planks, -0.5f), Vector3.one, target, true);
        Cube("Target Top", fall, new Vector3(0, 1.0005f + planks, -0.5f), new Vector3(1.001f, 0.002f, 1.001f), top);
        var t = block.AddComponent<CFZATarget>();
        t.SetFallRoot(fall);
        t.SetChipMaterial(target);
        t.SetFallClip(AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/sfx_target_fall.mp3"));
    }

    private static float GroundHeight(float z, float x, float fallback)
    {
        // highest terrain surface (ignores the target blocks, which are built later)
        var hits = Physics.RaycastAll(new Vector3(x, 60f, z), Vector3.down, 200f);
        float best = float.MinValue;
        foreach (var h in hits)
            if (h.collider is MeshCollider && h.point.y > best) best = h.point.y;
        return best > float.MinValue ? best : fallback;
    }

    // ------------------------------------------------------------------ guns + arms

    private static CFZAViewModel BuildGun(Transform camera, bool minigun)
    {
        var holder = new GameObject(minigun ? "Held Minigun" : "Held Desert Eagle");
        holder.transform.SetParent(camera, false);
        var vm = holder.AddComponent<CFZAViewModel>();

        string modelPath = minigun
            ? "Assets/Outsources/minigun/minigun-m134.obj"
            : "Assets/Outsources/desert-eagle/desert-eagle-mk-xix.obj";
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath), holder.transform);
        model.name = minigun ? "M134 Model" : "Desert Eagle Model";
        // models point their muzzle to -Z: turn them so the barrel points forward (+Z)
        model.transform.localRotation = Quaternion.Euler(0, 180f, 0);
        float scale = minigun ? 0.30f : 0.075f;
        model.transform.localScale = Vector3.one * scale;
        Bounds b = model.GetComponentInChildren<MeshFilter>().sharedMesh.bounds;
        // centre the gun on the holder origin (model space -> holder space: x,z flipped by the 180 turn)
        Vector3 c = new Vector3(-b.center.x, b.center.y, -b.center.z) * scale;
        model.transform.localPosition = -c;
        foreach (var r in model.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        float halfLen = b.extents.z * scale;
        float halfH = b.extents.y * scale;
        float halfW = b.extents.x * scale;

        // muzzle flash quad at the barrel tip
        var flash = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(flash.GetComponent<Collider>());
        flash.name = "Muzzle Flash";
        flash.transform.SetParent(holder.transform, false);
        flash.transform.localScale = Vector3.one * (minigun ? 0.22f : 0.16f);
        flash.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Shared + "/Materials/Mat_MuzzleFlash.mat");
        flash.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        var armR = AssetDatabase.LoadAssetAtPath<GameObject>(Shared + "/Prefabs/Player_Arm.prefab");
        var armL = AssetDatabase.LoadAssetAtPath<GameObject>(Shared + "/Prefabs/Player_ArmL.prefab");

        if (minigun)
        {
            // TaCZ reference pose: barrel straight at the crosshair, gun low in the screen,
            // right hand on the top carry handle (forearm along the gun), left hand on the front housing
            flash.transform.localPosition = new Vector3(-0.005f, 0.018f, halfLen + 0.025f);
            PlaceArm(holder.transform, armR, "Right Arm", new Vector3(0.01f, 0.11f, -0.07f),
                new Vector3(0.4f, -0.5f, -0.77f), 0.064f);
            PlaceArm(holder.transform, armL, "Left Arm", new Vector3(-0.09f, -0.02f, 0.04f),
                new Vector3(-0.55f, -0.45f, -0.7f), 0.07f);
            vm.automatic = true;
            vm.fireInterval = 0.07f;
            vm.hipPosition = new Vector3(0.085f, -0.245f, 0.56f);
            vm.hipEuler = new Vector3(-5f, -3f, 0f);
            // no sights on a minigun: zooming only drops it a little so the hands cover less
            vm.adsPosition = new Vector3(0.09f, -0.275f, 0.56f);
            vm.adsEuler = new Vector3(-6f, -3f, 0f);
            vm.recoilOffset = new Vector3(0f, 0.004f, -0.02f);
            vm.recoilPitch = -1.5f;
            vm.shake = 0.006f;
        }
        else
        {
            flash.transform.localPosition = new Vector3(0f, halfH * 0.45f, halfLen + 0.03f);
            // two-hand pistol grip: both palms wrap the handle at the back
            Vector3 grip = new Vector3(0f, -halfH * 0.35f, -halfLen * 0.62f);
            PlaceArm(holder.transform, armR, "Right Arm", grip + new Vector3(halfW * 0.9f, 0f, -0.01f),
                new Vector3(0.35f, -0.55f, -0.75f), 0.058f);
            PlaceArm(holder.transform, armL, "Left Arm", grip + new Vector3(-0.03f, -0.019f, 0.007f),
                new Vector3(-0.8f, -0.45f, -0.4f), 0.058f);
            vm.automatic = false;
            vm.fireInterval = 0.3f;
            vm.hipPosition = new Vector3(0.085f, -0.15f, 0.52f);
            vm.hipEuler = new Vector3(-5f, -12f, -4f);
            vm.adsPosition = new Vector3(0f, -0.105f, 0.44f);
            vm.adsEuler = new Vector3(0f, 0f, 0f);
            vm.recoilOffset = new Vector3(0f, 0.03f, -0.07f);
            vm.recoilPitch = -14f;
            vm.shake = 0f;
        }
        vm.muzzleFlash = flash;
        vm.tracerMaterial = TracerMaterial();
        vm.tracerWidth = minigun ? 0.025f : 0.02f;
        flash.SetActive(false);
        holder.transform.localPosition = vm.hipPosition;
        holder.transform.localRotation = Quaternion.Euler(vm.hipEuler);
        return vm;
    }

    private static Material TracerMaterial()
    {
        string path = Root + "/Art/Mat_Tracer.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = Shader.Find("Legacy Shaders/Particles/Additive");
        mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Shared + "/Textures/UI_White.png");
        mat.SetColor("_TintColor", new Color(1f, 0.85f, 0.45f, 0.75f));
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static void PlaceArm(Transform holder, GameObject prefab, string name, Vector3 palm, Vector3 towardShoulder, float scale)
    {
        if (prefab == null) return;
        var arm = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        arm.name = name;
        arm.transform.SetParent(holder, false);
        arm.transform.localRotation = Quaternion.FromToRotation(Vector3.up, towardShoulder.normalized);
        arm.transform.localScale = Vector3.one * scale;
        arm.transform.localPosition = palm;   // prefab pivot = palm
        foreach (var r in arm.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private static Sprite RenderItemIcon(string modelPath, string name)
    {
        string path = Root + "/Art/" + name + ".png";
        var source = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (source == null) return null;
        var inst = (GameObject)Object.Instantiate(source);
        inst.transform.position = new Vector3(0, -500, 0);
        inst.transform.rotation = Quaternion.Euler(0, 90, -30);
        var rends = inst.GetComponentsInChildren<Renderer>();
        Bounds bounds = rends[0].bounds;
        foreach (var r in rends) bounds.Encapsulate(r.bounds);
        var camGO = new GameObject("IconCam");
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(bounds.extents.x, bounds.extents.y) * 1.05f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0, 0, 0, 0);
        cam.transform.position = bounds.center - Vector3.forward * 20f;
        cam.transform.rotation = Quaternion.identity;
        var light = camGO.AddComponent<Light>();
        light.type = LightType.Directional;
        var rt = new RenderTexture(128, 128, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, 128, 128), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        File.WriteAllBytes(path, tex.EncodeToPNG());
        cam.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(camGO);
        Object.DestroyImmediate(inst);
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // ------------------------------------------------------------------ UI

    private sealed class UiRefs
    {
        public GameObject selection, game, endCard;
        public Text instruction, progress, hint, zoomLabel, endTitle, endSubtitle;
        public RectTransform[] cards;
        public Image[] cardBorders;
        public RawImage[] cardVideos;
        public Button[] cardButtons;
        public RectTransform pointerHand, fireTutorial, endPanel, ctaRect, lookHand;
        public GameObject lookTutorial, holdTutorial;
        public Image holdRing;
        public Image hotbarIcon, crosshair;
        public Button zoomButton, ctaButton, endTap;
        public CFZAHoldButton fireButton;
    }

    private static Sprite Ui(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(Shared + "/Textures/" + name + ".png");
    }

    private static UiRefs BuildUi(CFZAPlayable controller)
    {
        var ui = new UiRefs();
        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
        var canvas = new GameObject("Playable Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        Transform root = canvas.transform;

        BuildSelection(root, ui);
        BuildGameHud(root, ui, controller);
        BuildEndCard(root, ui);
        return ui;
    }

    private static void BuildSelection(Transform root, UiRefs ui)
    {
        var white = Ui("UI_White");
        ui.selection = Stretch(Img("Selection Screen", root, white, new Color(0.03f, 0.05f, 0.08f, 0.62f))).gameObject;
        Transform sel = ui.selection.transform;

        Txt("Title", sel, "CHOOSE YOUR GUN", 84, McYellow, new Vector2(0.5f, 1f), new Vector2(0, -230), new Vector2(1040, 140), 6f);
        ui.instruction = Txt("Instruction", sel, "TAP A CARD TO PLAY", 50, Color.white,
            new Vector2(0.5f, 1f), new Vector2(0, -360), new Vector2(1040, 90), 5f);

        ui.cards = new RectTransform[2];
        ui.cardBorders = new Image[2];
        ui.cardVideos = new RawImage[2];
        ui.cardButtons = new Button[2];
        string[] names = { "MINIGUN", "DESERT EAGLE" };
        for (int i = 0; i < 2; i++)
        {
            Vector2 pos = new Vector2(0f, i == 0 ? 190f : -500f);   // stacked landscape cards
            // black outline -> flashing border -> dark inner panel -> black inset -> video
            var outline = Img("Card " + i, sel, white, Color.black, new Vector2(0.5f, 0.5f), pos, new Vector2(960, 660));
            ui.cards[i] = outline.rectTransform;
            ui.cardButtons[i] = outline.gameObject.AddComponent<Button>();
            ui.cardButtons[i].transition = Selectable.Transition.None;
            ui.cardBorders[i] = Img("Border", outline.transform, white, new Color(0.78f, 0.78f, 0.78f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(944, 644));
            var inner = Img("Inner Bevel", outline.transform, white, new Color(0.33f, 0.33f, 0.36f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(912, 612));
            Img("Inner Shadow", inner.transform, white, new Color(0.18f, 0.18f, 0.2f),
                new Vector2(0.5f, 0.5f), new Vector2(3, -3), new Vector2(906, 606));
            var inset = Img("Video Outline", inner.transform, white, Color.black,
                new Vector2(0.5f, 1f), new Vector2(0, -16), new Vector2(880, 500));
            inset.rectTransform.pivot = new Vector2(0.5f, 1f);
            var viewport = Img("Video Viewport", inset.transform, white, Color.black,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(868, 488));
            viewport.gameObject.AddComponent<RectMask2D>();
            // full 16:9 landscape video frame
            var video = new GameObject("Video Frames", typeof(RectTransform), typeof(RawImage));
            video.layer = 5;
            video.transform.SetParent(viewport.transform, false);
            Stretch((RectTransform)video.transform);
            ui.cardVideos[i] = video.GetComponent<RawImage>();
            foreach (var g in outline.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            outline.raycastTarget = true;
            var label = Txt("Gun Name", inner.transform, names[i], 56, Color.white,
                new Vector2(0.5f, 0f), new Vector2(0, 52), new Vector2(880, 90), 4f);
            label.raycastTarget = false;
        }

        var hand = Img("Pointer Hand", sel, Ui("UI_TutorialHand"), Color.white, new Vector2(0.5f, 0.5f),
            new Vector2(260f, 70f), new Vector2(13 * 14f, 16 * 14f));
        hand.rectTransform.pivot = new Vector2(0.36f, 0.97f);
        hand.rectTransform.localRotation = Quaternion.Euler(0, 0, 18f);
        hand.raycastTarget = false;
        ui.pointerHand = hand.rectTransform;
    }

    private static void BuildGameHud(Transform root, UiRefs ui, CFZAPlayable controller)
    {
        var white = Ui("UI_White");
        var game = new GameObject("Game HUD", typeof(RectTransform));
        game.transform.SetParent(root, false);
        Stretch((RectTransform)game.transform);
        ui.game = game;
        Transform g = game.transform;

        var touch = Stretch(Img("World Touch", g, white, new Color(1, 1, 1, 0)));
        touch.gameObject.AddComponent<CFZAAimInput>().SetPlayable(controller);

        ui.progress = Txt("Progress", g, "TARGETS 0/3", 80, McYellow, new Vector2(0.5f, 1f), new Vector2(0, -170), new Vector2(1000, 130), 6f);
        ui.hint = Txt("Hint", g, "TAP FIRE TO SHOOT!", 46, Color.white, new Vector2(0.5f, 1f), new Vector2(0, -280), new Vector2(1040, 90), 5f);

        ui.crosshair = Img("Crosshair", g, Ui("UI_Crosshair"), Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10 * S * 1.9f, 10 * S * 1.9f));
        ui.crosshair.raycastTarget = false;

        // ---- Minecraft bottom HUD (hotbar, xp, hearts, armor, hunger)
        var bottom = Rect("Bottom HUD", g, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(182 * S, 60 * S));
        Img("Hotbar", bottom, Ui("UI_Hotbar"), Color.white, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(182 * S, 22 * S), new Vector2(0.5f, 0f));
        Img("Hotbar Select", bottom, Ui("UI_HotbarSelect"), Color.white, new Vector2(0.5f, 0f), new Vector2((-91 + 11) * S, -1 * S), new Vector2(24 * S, 24 * S), new Vector2(0.5f, 0f));
        ui.hotbarIcon = Img("Item 0", bottom, null, Color.white, new Vector2(0.5f, 0f), new Vector2((-91 + 11) * S, 11 * S), new Vector2(18 * S, 18 * S));
        ui.hotbarIcon.preserveAspect = true;
        float xpY = 24 * S;
        Img("XP Back", bottom, Ui("UI_XpBack"), Color.white, new Vector2(0.5f, 0f), new Vector2(0f, xpY), new Vector2(182 * S, 5 * S), new Vector2(0.5f, 0f));
        Img("XP Fill", bottom, Ui("UI_XpFill"), Color.white, new Vector2(0.5f, 0f), new Vector2(-91 * S, xpY), new Vector2(182 * S * 0.62f, 5 * S), new Vector2(0f, 0f));
        Txt("XP Level", bottom, "16", (int)(10 * S), new Color(0.5f, 1f, 0.25f), new Vector2(0.5f, 0f), new Vector2(0f, xpY + 9 * S), new Vector2(160, 60), 3f);
        float rowY = xpY + 8 * S;
        for (int i = 0; i < 10; i++)
        {
            Img("Heart " + i, bottom, Ui("UI_HeartFull"), Color.white, new Vector2(0.5f, 0f), new Vector2((-91 + i * 8) * S, rowY), new Vector2(7 * S + 2, 7 * S + 2), new Vector2(0f, 0f));
            Img("Armor " + i, bottom, Ui("UI_Armor"), Color.white, new Vector2(0.5f, 0f), new Vector2((-91 + i * 8) * S, rowY + 9 * S), new Vector2(7 * S + 2, 7 * S + 2), new Vector2(0f, 0f));
            Img("Hunger " + i, bottom, Ui("UI_Hunger"), Color.white, new Vector2(0.5f, 0f), new Vector2((91 - i * 8) * S, rowY), new Vector2(7 * S + 2, 8 * S + 2), new Vector2(1f, 0f));
        }
        foreach (var gr in bottom.GetComponentsInChildren<Graphic>()) gr.raycastTarget = false;

        // ---- controls (no movement joystick: the player stands still)
        var circle = Ui("UI_Circle");
        var fire = RoundButton("Fire Button", g, circle, Ui("UI_IconShoot"), "FIRE", new Color(0.95f, 0.2f, 0.15f), new Vector2(-180f, 480f), 250f, out Text fireLabel);
        ui.fireButton = fire.gameObject.AddComponent<CFZAHoldButton>();
        var zoom = RoundButton("Zoom Button", g, circle, Ui("UI_IconZoom"), "ZOOM", new Color(0.25f, 0.6f, 1f), new Vector2(-180f, 760f), 175f, out ui.zoomLabel);
        ui.zoomButton = zoom.gameObject.AddComponent<Button>();
        ui.zoomButton.transition = Selectable.Transition.None;

        // ---- tutorial hand tapping FIRE
        var tutRoot = Rect("Fire Tutorial Anchor", g, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-180f, 480f), new Vector2(10, 10));
        var hand = Img("Hand", tutRoot, Ui("UI_TutorialHand"), Color.white, new Vector2(0.5f, 0.5f), new Vector2(40f, -60f), new Vector2(13 * 13f, 16 * 13f));
        hand.rectTransform.pivot = new Vector2(0.36f, 0.97f);
        hand.rectTransform.localRotation = Quaternion.Euler(0, 0, 20f);
        hand.raycastTarget = false;
        ui.fireTutorial = hand.rectTransform;

        // ---- tutorial: drag to look around (V01 style arrows + swiping hand)
        // full-screen dark overlay (does not block the drag) + tutorial centred low on the screen
        var look = Rect("Look Tutorial", g, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Stretch(look);
        ui.lookTutorial = look.gameObject;
        var dim = Stretch(Img("Dim", look, white, new Color(0f, 0f, 0f, 0.6f)));
        dim.GetComponent<Image>().raycastTarget = false;
        var content = Rect("Content", look, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -260f), new Vector2(10, 10));
        Txt("Label", content, "DRAG TO LOOK AROUND", 64, McYellow, new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(1040, 110), 6f);
        Txt("Arrow Left", content, "<", 130, Color.white, new Vector2(0.5f, 0.5f), new Vector2(-250f, 0f), new Vector2(160, 160), 6f);
        Txt("Arrow Right", content, ">", 130, Color.white, new Vector2(0.5f, 0.5f), new Vector2(250f, 0f), new Vector2(160, 160), 6f);
        var lookHand = Img("Swipe Hand", content, Ui("UI_TutorialHand"), Color.white, new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(13 * 15f, 16 * 15f));
        lookHand.rectTransform.pivot = new Vector2(0.36f, 0.97f);
        lookHand.rectTransform.localRotation = Quaternion.Euler(0, 0, 15f);
        lookHand.raycastTarget = false;
        ui.lookHand = lookHand.rectTransform;

        // ---- minigun tutorial: hold FIRE. Overlay sits just below the FIRE button so the button stays bright.
        var hold = Rect("Hold Tutorial", g, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Stretch(hold);
        hold.SetSiblingIndex(fire.transform.GetSiblingIndex());
        ui.holdTutorial = hold.gameObject;
        var holdDim = Stretch(Img("Dim", hold, white, new Color(0f, 0f, 0f, 0.6f)));
        holdDim.GetComponent<Image>().raycastTarget = false;
        var holdContent = Rect("Content", hold, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -120f), new Vector2(10, 10));
        Txt("Label", holdContent, "HOLD FIRE TO SHOOT", 64, McYellow, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1040, 110), 6f);
        Txt("Sub", holdContent, "KEEP YOUR FINGER DOWN!", 40, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0f, -90f), new Vector2(1040, 80), 4f);
        hold.gameObject.SetActive(false);
        var ring = Img("Hold Ring", fire.transform, circle, McYellow, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300f, 300f));
        ring.transform.SetAsFirstSibling();
        ring.type = Image.Type.Filled;
        ring.fillMethod = Image.FillMethod.Radial360;
        ring.fillOrigin = (int)Image.Origin360.Top;
        ring.fillClockwise = true;
        ring.fillAmount = 0f;
        ring.raycastTarget = false;
        ring.gameObject.SetActive(false);
        ui.holdRing = ring;
        game.SetActive(false);
    }

    private static Image RoundButton(string name, Transform parent, Sprite circle, Sprite icon, string label, Color color,
        Vector2 posFromBottomRight, float size, out Text text)
    {
        var bg = Img(name, parent, circle, color, new Vector2(1f, 0f), posFromBottomRight, new Vector2(size, size));
        var ic = Img("Icon", bg.transform, icon, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, size * 0.08f), new Vector2(size * 0.5f, size * 0.5f));
        ic.raycastTarget = false;
        text = Txt("Label", bg.transform, label, (int)(size * 0.17f), Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, -size * 0.3f), new Vector2(size, size * 0.3f), 3f);
        text.raycastTarget = false;
        return bg;
    }

    private static void BuildEndCard(Transform root, UiRefs ui)
    {
        var white = Ui("UI_White");
        var bg = Stretch(Img("End Card", root, white, new Color(0f, 0f, 0f, 0f)));   // transparent tap-to-CTA catcher
        ui.endCard = bg.gameObject;
        ui.endTap = bg.gameObject.AddComponent<Button>();
        ui.endTap.transition = Selectable.Transition.None;

        var panelOutline = Img("Panel", bg, white, Color.black, new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(920, 700));
        ui.endPanel = panelOutline.rectTransform;
        var panel = Img("Panel Face", panelOutline.transform, Ui("UI_Panel"), Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 680));
        panel.type = Image.Type.Sliced;
        var dark = Img("Panel Inset", panel.transform, white, new Color(0.14f, 0.14f, 0.16f, 0.92f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(840, 620));
        ui.endTitle = Txt("Title", dark.transform, "PERFECT SHOT!", 86, McYellow, new Vector2(0.5f, 1f), new Vector2(0, -110), new Vector2(820, 140), 6f);
        ui.endSubtitle = Txt("Subtitle", dark.transform, "UNLOCK MORE GUNS", 46, Color.white, new Vector2(0.5f, 1f), new Vector2(0, -235), new Vector2(820, 90), 4f);

        var ctaOutline = Img("CTA", dark.transform, white, Color.black, new Vector2(0.5f, 0f), new Vector2(0, 150), new Vector2(620, 170));
        ui.ctaRect = ctaOutline.rectTransform;
        ui.ctaButton = ctaOutline.gameObject.AddComponent<Button>();
        ui.ctaButton.transition = Selectable.Transition.None;
        var face = Img("Face", ctaOutline.transform, Ui("UI_ButtonGreen"), Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(604, 154));
        face.type = Image.Type.Sliced;
        face.raycastTarget = false;
        var cta = Txt("Label", ctaOutline.transform, "PLAY NOW", 70, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, 4), new Vector2(600, 150), 5f);
        cta.raycastTarget = false;
        foreach (var gr in panelOutline.GetComponentsInChildren<Graphic>()) gr.raycastTarget = false;
        ctaOutline.raycastTarget = true;
        bg.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------------ UI helpers

    private static Image Img(string name, Transform parent, Sprite sprite, Color color)
    {
        return Img(name, parent, sprite, color, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 100));
    }

    private static Image Img(string name, Transform parent, Sprite sprite, Color color, Vector2 anchor,
        Vector2 pos, Vector2 size, Vector2? pivot = null)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot ?? new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        return image;
    }

    private static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        return rect;
    }

    /// <summary>Minecraft font text with a Luna-safe black outline + drop shadow (TextOutlineCopies).</summary>
    private static Text Txt(string name, Transform parent, string value, int fontSize, Color color,
        Vector2 anchor, Vector2 pos, Vector2 size, float outline)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var label = go.GetComponent<Text>();
        label.font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Fonts/Monocraft.ttf");
        if (label.font == null) label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = value;
        label.fontSize = fontSize;
        label.fontStyle = FontStyle.Bold;
        label.color = color;
        label.alignment = TextAnchor.MiddleCenter;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.raycastTarget = false;
        if (outline > 0f)
        {
            var o = go.AddComponent<TextOutlineCopies>();
            o.outlineColor = Color.black;
            o.outlineSize = outline;
            o.shadow = true;
            o.shadowColor = new Color(0f, 0f, 0f, 0.55f);
            o.shadowOffset = new Vector2(outline * 1.2f, -outline * 1.6f);
        }
        return label;
    }

    private static RectTransform Stretch(Image image) { return Stretch(image.rectTransform); }

    private static RectTransform Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static void SetObjects(SerializedProperty property, Object[] values)
    {
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    /// <summary>Packs the extracted video frames into one sprite sheet (8 columns, 256x144 cells).</summary>
    /// <summary>VideoPlayer on the card that renders into a RenderTexture shown by the card RawImage.</summary>
    private static UnityEngine.Video.VideoPlayer CreateCardPlayer(RawImage target, int index)
    {
        string rtPath = Root + "/Video/CardRT_" + index + ".renderTexture";
        var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(rtPath);
        if (rt == null)
        {
            rt = new RenderTexture(640, 360, 0, RenderTextureFormat.ARGB32);
            rt.name = "CardRT_" + index;
            AssetDatabase.CreateAsset(rt, rtPath);
        }
        target.texture = rt;
        target.uvRect = new Rect(0, 0, 1, 1);
        var vp = target.gameObject.AddComponent<UnityEngine.Video.VideoPlayer>();
        vp.playOnAwake = false;
        vp.isLooping = true;
        vp.renderMode = UnityEngine.Video.VideoRenderMode.RenderTexture;
        vp.targetTexture = rt;
        vp.audioOutputMode = UnityEngine.Video.VideoAudioOutputMode.None;
        vp.waitForFirstFrame = true;
        vp.skipOnDrop = true;
        return vp;
    }

    private static Texture2D BuildVideoSheet(string folder)
    {
        // pre-made HD sheet (extracted from the 1080p card video): 6 columns x 10 rows of 341x192
        string hd = Root + "/Art/VideoSheets/VideoSheet_" + folder + ".jpg";
        if (File.Exists(hd))
        {
            ConfigureSheet(hd);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(hd);
        }
        const int cols = 6, cw = 341, ch = 192;
        string[] files = Directory.GetFiles(Root + "/VideoFrames/" + folder, "*.jpg");
        System.Array.Sort(files, System.StringComparer.Ordinal);
        int rows = Mathf.Max(1, Mathf.CeilToInt(files.Length / (float)cols));
        var sheet = new Texture2D(cols * cw, rows * ch, TextureFormat.RGB24, false);
        var rt = RenderTexture.GetTemporary(cw, ch, 0, RenderTextureFormat.ARGB32);
        var cell = new Texture2D(cw, ch, TextureFormat.RGB24, false);
        for (int i = 0; i < cols * rows; i++)
        {
            var src = new Texture2D(2, 2);
            src.LoadImage(File.ReadAllBytes(files[Mathf.Min(i, files.Length - 1)]));   // pad with the last frame
            Graphics.Blit(src, rt);
            RenderTexture.active = rt;
            cell.ReadPixels(new Rect(0, 0, cw, ch), 0, 0);
            cell.Apply();
            RenderTexture.active = null;
            int cx = i % cols, cy = i / cols;
            sheet.SetPixels(cx * cw, (rows - 1 - cy) * ch, cw, ch, cell.GetPixels());
            Object.DestroyImmediate(src);
        }
        RenderTexture.ReleaseTemporary(rt);
        sheet.Apply();
        string path = Root + "/Art/VideoSheet_" + folder + ".jpg";
        File.WriteAllBytes(path, sheet.EncodeToJPG(82));
        Object.DestroyImmediate(sheet);
        Object.DestroyImmediate(cell);
        AssetDatabase.ImportAsset(path);
        ConfigureSheet(path);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void ConfigureSheet(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null) return;
        importer.textureType = TextureImporterType.Default;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = 2048;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }

    /// <summary>Luna can't read compressed-in-memory clips ("Cannot get data on compressed samples"):
    /// every clip is imported as Decompress On Load.</summary>
    private static void ConfigureAudio(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as AudioImporter;
        if (importer == null) return;
        var st = importer.defaultSampleSettings;
        if (st.loadType == AudioClipLoadType.DecompressOnLoad && importer.forceToMono) return;
        st.loadType = AudioClipLoadType.DecompressOnLoad;
        st.compressionFormat = AudioCompressionFormat.Vorbis;
        st.quality = 0.6f;
        importer.defaultSampleSettings = st;
        importer.forceToMono = true;
        importer.loadInBackground = false;
        importer.SaveAndReimport();
    }

    private static void SetSprites(SerializedProperty property, string folder)
    {
        string[] files = Directory.GetFiles(Root + "/VideoFrames/" + folder, "*.jpg");
        System.Array.Sort(files, System.StringComparer.Ordinal);
        property.arraySize = files.Length;
        for (int i = 0; i < files.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Sprite>(files[i].Replace('\\', '/'));
    }
}
#endif
