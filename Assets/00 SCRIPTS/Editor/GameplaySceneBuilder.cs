using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Saeeh;

public static class GameplaySceneBuilder
{
    public static void MeasurePetGeometry(PetArt entry)
    {
        var root = entry.pet.transform;
        float bottom = float.PositiveInfinity, top = float.NegativeInfinity;
        var baked = new Mesh();
        try
        {
            foreach (var skin in root.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (!skin.enabled || !skin.sharedMesh) continue;
                skin.BakeMesh(baked, true);
                var toRoot = root.worldToLocalMatrix * skin.transform.localToWorldMatrix;
                foreach (var vertex in baked.vertices)
                {
                    float y = toRoot.MultiplyPoint3x4(vertex).y;
                    bottom = Mathf.Min(bottom, y);
                    top = Mathf.Max(top, y);
                }
            }
        }
        finally { Object.DestroyImmediate(baked); }
        if (bottom >= top) throw new System.InvalidOperationException("Missing pet geometry: " + entry.id);
        entry.verticalExtent = new Vector2(bottom, top);
    }

    public static void MoveLunaManagerToSceneRoot(EggHud hud)
    {
        var settings = new SerializedObject(hud);
        var binding = settings.FindProperty("playworks");
        var nested = (LunaController)binding.objectReferenceValue;
        if (!nested || !nested.transform.parent) return;

        var manager = new GameObject(nested.name);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(manager, hud.gameObject.scene);
        var controller = manager.AddComponent<LunaController>();
        EditorUtility.CopySerialized(nested, controller);
        binding.objectReferenceValue = controller;
        settings.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.RecordPrefabInstancePropertyModifications(hud);
        Object.DestroyImmediate(nested.gameObject);
    }

    [MenuItem("SAEEH/Build Gameplay Scene")]
    public static void Build()
    {
        const string folder = "Assets/01 RESOURCES/Gameplay";
        var json = AssetDatabase.LoadAssetAtPath<TextAsset>(folder + "/SourceBalance.json");
        BalanceData balance = JsonUtility.FromJson<BalanceData>(json.text.TrimStart('\uFEFF'));
        EggGameData catalog = AssetDatabase.LoadAssetAtPath<EggGameData>(folder + "/GameplayCatalog.asset");
        if (catalog == null) { catalog = ScriptableObject.CreateInstance<EggGameData>(); AssetDatabase.CreateAsset(catalog, folder + "/GameplayCatalog.asset"); }
        BindHudSprites(catalog);
        catalog.balanceJson = json;
        catalog.rareEggEffect = StandardArtConverter.Prefab("Assets/Game/ImportedAssets/Zones/VFX/VFX_Mutation_Super.prefab");
        catalog.labelFont = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/Game/Fonts/Inter/Inter_24pt-Bold SDF.asset");
        var art = new List<PetArt>();
        var playablePets = new HashSet<string>();
        foreach (var zone in balance.zones) playablePets.UnionWith(zone.petIds);
        foreach (PetDefinition p in balance.pets)
        {
            if (!playablePets.Contains(p.id))
            {
                if (p.id == EggWorld.LargePenPetId || p.id == EggWorld.LavaDragonId)
                    art.Add(new PetArt { id = p.id, pet = StandardArtConverter.Prefab(p.visualPath) });
                continue;
            }
            var entry = catalog.art == null ? null : System.Array.Find(catalog.art, item => item.id == p.id);
            if (entry == null) entry = new PetArt { id = p.id };
            entry.pet = StandardArtConverter.Prefab(p.visualPath);
            entry.egg = StandardArtConverter.Prefab(p.eggPath);
            art.Add(entry);
        }
        foreach (var entry in art) MeasurePetGeometry(entry);
        catalog.art = art.ToArray(); catalog.playerModel = StandardArtConverter.Prefab(balance.playerPath); catalog.nestModel = StandardArtConverter.Prefab(balance.nestPath); catalog.treadmillModel = StandardArtConverter.Prefab(balance.treadmillPath);
        var itemArt = new List<ItemArt>();
        foreach (ShopDefinition p in balance.shop)
            if (p.kind == "Trails" && EggActor.IsPlayableTrail(p.id))
                itemArt.Add(new ItemArt { id = p.id, prefab = AssetDatabase.LoadAssetAtPath<GameObject>(p.visualPath) });
        // The tutorial upgrades the initial treadmill once before the board opens the download popup.
        itemArt.Add(new ItemArt { id = "treadmill_1", prefab = catalog.treadmillModel });
        itemArt.Add(new ItemArt { id = "treadmill_2", prefab = StandardArtConverter.Prefab(balance.treadmills[1].visualPath) });
        catalog.itemArt = itemArt.ToArray();
        EditorUtility.SetDirty(catalog);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var root = new GameObject("GameManager");
        var session = root.AddComponent<GameController>(); session.catalog = catalog;
        var world = new GameObject("World").AddComponent<EggWorld>(); world.catalog = catalog; session.world = world; ImportOriginalMap(world);
        var sessionSettings = new SerializedObject(session);
        sessionSettings.FindProperty("gameplayCamera").objectReferenceValue = Camera.main;
        sessionSettings.FindProperty("nightWallTimer").objectReferenceValue = world.nightWall.transform.Find("TextTimeNight").GetComponent<TMPro.TextMeshPro>();
        sessionSettings.ApplyModifiedPropertiesWithoutUndo();
        var player = new GameObject("Player").AddComponent<EggActor>(); player.transform.position = world.playerSpawn; session.player = player;
        player.GetComponent<CharacterController>().stepOffset = 0.35f;
        var worldSettings = new SerializedObject(world);
        worldSettings.FindProperty("eggInfoPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<EggWorldInfo>("Assets/Game/Prefabs/UI/EggWorldInfo.prefab");
        var labelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Scenes/World Label.prefab");
        worldSettings.FindProperty("labelPrefab").objectReferenceValue = labelPrefab.GetComponent<TMPro.TextMeshPro>();
        worldSettings.FindProperty("penPetInfo").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Scenes/Pen Pet Info.prefab");
        worldSettings.ApplyModifiedPropertiesWithoutUndo();
        var uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Scenes/Gameplay UI.prefab");
        var ui = (GameObject)PrefabUtility.InstantiatePrefab(uiPrefab, scene);
        session.hud = ui.GetComponent<EggHud>();
        MoveLunaManagerToSceneRoot(session.hud);
        var events = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        events.GetComponent<UnityEngine.EventSystems.EventSystem>().sendNavigationEvents = false;
        var camera = Camera.main; camera.transform.rotation = Quaternion.Euler(18, 20, 0); camera.transform.position = world.playerSpawn + Vector3.up * 1.45f - camera.transform.forward * 5; camera.fieldOfView = 60; camera.farClipPlane = 500; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.46f, 0.73f, 0.88f);
        var follow = camera.gameObject.AddComponent<EggCamera>(); follow.target = player.transform; follow.distance = 5; follow.pitch = 18; follow.yaw = 20;
        var cameraSettings = new SerializedObject(follow);
        sessionSettings.FindProperty("tutorialCamera").objectReferenceValue = follow;
        sessionSettings.ApplyModifiedPropertiesWithoutUndo();
        cameraSettings.FindProperty("sceneCamera").objectReferenceValue = camera;
        cameraSettings.FindProperty("obstacles").objectReferenceValue = camera.GetComponent<CameraObstacleAvoider>();
        cameraSettings.FindProperty("hud").objectReferenceValue = session.hud;
        cameraSettings.ApplyModifiedPropertiesWithoutUndo();
        UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline = null; QualitySettings.renderPipeline = null;
        ApplyOriginalSky(session);
        BindTreadmill(session);
        if (session.treadmillBurst)
        {
            var burstSettings = new SerializedObject(session.treadmillBurst);
            burstSettings.FindProperty("viewCamera").objectReferenceValue = camera;
            burstSettings.ApplyModifiedPropertiesWithoutUndo();
        }
        BindPen(session);
        PlaceResidentPets(world);
        GameplayReferences.Bind(session);
        // Persist generated materials so the scene remains intact after reopening the editor.
        if (!AssetDatabase.IsValidFolder(folder + "/MapMaterials")) AssetDatabase.CreateFolder(folder, "MapMaterials");
        int count = 0;
        foreach (Renderer renderer in world.GetComponentsInChildren<Renderer>())
        {
            Material material = renderer.sharedMaterial;
            if (material == null || AssetDatabase.Contains(material)) continue;
            string path = folder + "/MapMaterials/Material" + count++ + ".mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) { EditorUtility.CopySerialized(material, existing); renderer.sharedMaterial = existing; }
            else AssetDatabase.CreateAsset(material, path);
        }
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/StealAnEgg.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/StealAnEgg.unity", true) };
        AssetDatabase.SaveAssets();
        Debug.Log("SAEEH gameplay scene built: 10 zones, 80 pets, original balance and art.");
    }
    public static void BindHudSprites(EggGameData catalog)
    {
        var panel = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Resources/UI/GamePanel.prefab");
        var sprites = new List<Sprite>();
        foreach (var image in panel.GetComponentsInChildren<UnityEngine.UI.Image>(true))
            if (image.sprite && !sprites.Contains(image.sprite)) sprites.Add(image.sprite);
        var inventory = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Resources/UI/InventoryPanel.prefab");
        foreach (var image in inventory.GetComponentsInChildren<UnityEngine.UI.Image>(true))
            if (image.sprite && !sprites.Contains(image.sprite)) sprites.Add(image.sprite);
        sprites.Add(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game/Textures/UI/GamePanel/fr_day.png"));
        // Pocket images are assigned from the stored item when the HUD refreshes.
        sprites.RemoveAll(sprite => sprite && (sprite.name.StartsWith("icon_weapon") || sprite.name == "egg_001" || sprite.name == "icon_brokenEgg" || AssetDatabase.GetAssetPath(sprite).StartsWith("Assets/Game/Textures/Halloween/")));
        catalog.hudSprites = sprites.ToArray();
        EditorUtility.SetDirty(catalog);
    }

    public static void BindPen(GameController session)
    {
        var catalog = session.catalog;
        int levels = catalog.Balance.bases.Length;
        catalog.fenceMeshes = new Mesh[levels];
        catalog.fenceMaterials = new Material[levels];
        for (int i = 0; i < levels; i++)
        {
            var config = AssetDatabase.LoadAssetAtPath<BaseConfig>("Assets/Game/Data/Bases/BaseConfig " + (i + 1) + ".asset");
            if (!config || !config.FenceMesh || !config.FenceMaterial)
                throw new System.InvalidOperationException("Missing original pen art for level " + (i + 1));
            catalog.fenceMeshes[i] = config.FenceMesh;
            catalog.fenceMaterials[i] = StandardArtConverter.ConvertMaterial(config.FenceMaterial);
        }
        var model = session.world.environmentRoot.Find("SAFE_ZONE/BASE/Model");
        var worldSettings = new SerializedObject(session.world);
        foreach (Transform child in model)
            if (child.name == "Ground" && child.TryGetComponent(out MeshRenderer ground))
                worldSettings.FindProperty("penSurfaceY").floatValue = ground.bounds.max.y;
        worldSettings.ApplyModifiedPropertiesWithoutUndo();
        var fence = model.Find("SM_Fence");
        fence.GetComponent<MeshFilter>().sharedMesh = catalog.fenceMeshes[0];
        fence.GetComponent<MeshRenderer>().sharedMaterial = catalog.fenceMaterials[0];
        var botBases = session.world.environmentRoot.Find("SAFE_ZONE/BASE_AI");
        if (botBases)
        {
            int number = 1;
            session.world.rivalPens = new Transform[botBases.childCount];
            foreach (Transform baseSlot in botBases)
            {
                var pen = Object.Instantiate(model, botBases.parent);
                pen.name = "Pen " + number++;
                pen.SetPositionAndRotation(baseSlot.position, baseSlot.rotation);
                session.world.rivalPens[number - 2] = pen;
            }
            Object.DestroyImmediate(botBases.gameObject);
        }
        EditorUtility.SetDirty(catalog);
    }

    private static void PlaceResidentPets(EggWorld world)
    {
        var settings = new SerializedObject(world);
        var pets = settings.FindProperty("residentPets");
        pets.arraySize = world.rivalPens.Length * 2;
        for (int index = 0; index < pets.arraySize; index++)
        {
            int pen = index / 2, slot = index % 2;
            var parent = world.rivalPens[pen];
            string id = EggWorld.ResidentSpecies(pen, slot, out int tier);
            var pet = (GameObject)PrefabUtility.InstantiatePrefab(world.catalog.Visual(id, false), parent);
            pet.name = world.catalog.Balance.Pet(id).name;
            pet.transform.localPosition = new Vector3(slot == 0 ? -3 : 3, 0.05f, -2.72f);
            pet.transform.localScale *= world.catalog.Balance.Tier(tier).petScale;
            PrefabUtility.RecordPrefabInstancePropertyModifications(pet);
            PrefabUtility.RecordPrefabInstancePropertyModifications(pet.transform);
            pets.GetArrayElementAtIndex(index).objectReferenceValue = pet;
        }
        settings.ApplyModifiedPropertiesWithoutUndo();
    }
    public static void BindTreadmill(GameController session)
    {
        var machine = session.world.environmentRoot.Find("SAFE_ZONE/BASE/Treadmill");
        var original = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Environment/BASE.prefab");
        var source = original.GetComponentInChildren<TreadmillSpeedBurstEffect>(true);
        var effect = machine.GetComponent<TreadmillSpeedBurstEffect>() ?? machine.gameObject.AddComponent<TreadmillSpeedBurstEffect>();
        EditorUtility.CopySerialized(source, effect);
        effect.iconMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        session.treadmillBurst = effect;
        session.treadmillTrigger = machine.GetComponent<BoxCollider>();
        StandardArtConverter.RefreshBeltMaterials();
        EditorUtility.SetDirty(session);
    }

    public static void ApplyOriginalSky(GameController session)
    {
        var light = Object.FindFirstObjectByType<Light>();
        var original = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Gameplay/Directional Light.prefab");
        EditorUtility.CopySerialized(original.GetComponent<Light>(), light);
        light.transform.rotation = original.transform.rotation;
        var sky = light.GetComponent<SkyCycle>() ?? light.gameObject.AddComponent<SkyCycle>();
        var dayMaterial = BindSky(original.GetComponent<SkyCycle>(), sky, "DayNightSky", light);
        session.sky = sky;
        RenderSettings.sun = light;
        RenderSettings.skybox = dayMaterial;
        ApplyMapFog();
        Camera.main.clearFlags = CameraClearFlags.Skybox;
    }

    public static void ApplyMapFog()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 150f;
        RenderSettings.fogEndDistance = 250f;
        RenderSettings.fogColor = new Color(.2f, .66f, .93f);
    }

    private static Material BindSky(MonoBehaviour source, MonoBehaviour target, string name, Object reference)
    {
        EditorUtility.CopySerialized(source, target);
        var serialized = new SerializedObject(target);
        var slot = serialized.FindProperty("skyboxMaterial");
        var original = (Material)slot.objectReferenceValue;
        string path = StandardArtConverter.Folder + "/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!material)
        {
            material = new Material(Shader.Find("SAEEH/BuiltIn/" + name));
            foreach (var property in original.GetTexturePropertyNames())
                material.SetTexture(property, original.GetTexture(property));
            AssetDatabase.CreateAsset(material, path);
        }
        slot.objectReferenceValue = material;
        serialized.FindProperty("sunLight").objectReferenceValue = reference;
        serialized.FindProperty("petMaterial").objectReferenceValue = null;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return material;
    }

    private static void ImportOriginalMap(EggWorld world)
    {
        var target = world.gameObject.scene;
        var source = EditorSceneManager.OpenScene("Assets/Game/Scenes/GameScene.unity", OpenSceneMode.Additive);
        GameObject sourceRoot = null;
        foreach (GameObject go in source.GetRootGameObjects()) if (go.name == "ENVIRONMENT") sourceRoot = go;
        if (sourceRoot == null) throw new System.InvalidOperationException("Original ENVIRONMENT root missing.");
        GameObject copy = Object.Instantiate(sourceRoot); copy.name = "Original game map";
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(copy, target); copy.transform.SetParent(world.transform, true);
        foreach (Transform t in copy.GetComponentsInChildren<Transform>(true))
            if (PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject)) PrefabUtility.UnpackPrefabInstance(t.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        world.environmentRoot = copy.transform;
        TrimMapToPlayableZones(world);
        StandardArtConverter.ConvertHierarchy(copy);
        PlaceEndWallRing(world);
        world.playerSpawn = new Vector3(0, 0.1f, 23);
        world.safeBoundaryZ = copy.transform.Find("SAFE_ZONE/SafeBoundaryGameplay").position.z;
        world.treadmillPosition = copy.transform.Find("SAFE_ZONE/BASE/Treadmill").position;
        world.penPosition = new Vector3(0, 0.15f, -2.72f);
        world.nightWall = copy.transform.Find("SAFE_ZONE/WallSafeZone").gameObject; world.nightWall.SetActive(false);
        Transform zoneRoot = copy.transform.Find("ZONE"); world.originalZones = new EggZoneLayout[world.catalog.Balance.zones.Length];
        for (int i = 0; i < world.originalZones.Length; i++)
        {
            Transform zone = zoneRoot.Find("Zone " + (i + 1));
            Transform guardian = zone.Find("PET/PetGuard");
            if (guardian == null)
                foreach (Transform child in zone.Find("PET")) if (child.name.StartsWith("PetGuard")) { guardian = child; break; }
            var nests = new List<Vector3>();
            var spawnPoints = new List<Transform>();
            foreach (Transform t in zone.GetComponentsInChildren<Transform>(true))
                if (t.name == "EggSpawnPoint") { nests.Add(t.position); spawnPoints.Add(t); }
            world.originalZones[i] = new EggZoneLayout { center = zone.position, guardianHome = zone.Find("GuardianHome").position, guardian = guardian, nests = nests.ToArray() };
            world.originalZones[i].spawnPoints = spawnPoints.ToArray();
            foreach (Transform board in zone)
            {
                if (board.name != "EggGuardBoard" || !board.gameObject.activeSelf) continue;
                foreach (Transform group in board)
                    if (group.name == "Infor")
                        foreach (Transform label in group)
                        {
                            if (!label.TryGetComponent(out TMPro.TextMeshPro text)) continue;
                            if (label.name == "TextSpeed") world.originalZones[i].recommendedSpeed = text;
                            if (label.name == "Text") world.originalZones[i].recommendedCaption = text;
                        }
            }
            if (guardian != null) foreach (Collider collider in guardian.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
        }
        EditorSceneManager.CloseScene(source, true);
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(target);
    }

    public static void PlaceEndWallRing(EggWorld world)
    {
        var walls = world.environmentRoot.Find("Map117/Zone " + world.catalog.Balance.zones.Length + "/WALL");
        if (walls.Find("End Wall Ring")) return;
        var wall = walls.Find("End Wall").GetComponent<Collider>().bounds;
        var ground = walls.GetChild(0).GetComponent<Collider>().bounds;
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Scenes/End Wall Ring.prefab");
        var portal = (GameObject)PrefabUtility.InstantiatePrefab(prefab, walls);
        portal.transform.position = new Vector3(wall.center.x, ground.max.y, wall.min.z - 3f);
    }

    public static void TrimMapToPlayableZones(EggWorld world)
    {
        int count = world.catalog.Balance.zones.Length;
        var terrain = world.environmentRoot.Find("Map117");
        foreach (var path in new[] {
            "Map117/MapHome/Decor", "Map117/Board", "Map117/Plane", "ZONE/Zone 1/EggGuardBoard",
            "SAFE_ZONE/BASE/UpgradePen/Canvas/Pen/BtnAds",
            "SAFE_ZONE/BASE/Treadmill/UpgradeTreadmill/Canvas/Treadmill/BtnAds"
        })
        {
            var unused = world.environmentRoot.Find(path);
            if (unused) Object.DestroyImmediate(unused.gameObject);
        }
        foreach (var group in new[] { terrain, world.environmentRoot.Find("ZONE") })
        {
            for (int i = group.childCount - 1; i >= 0; i--)
            {
                var child = group.GetChild(i);
                if (child.name.StartsWith("Zone ") && int.TryParse(child.name.Substring(5), out int zone) && zone > count)
                    Object.DestroyImmediate(child.gameObject);
            }
        }
        if (world.originalZones != null && world.originalZones.Length > count)
            System.Array.Resize(ref world.originalZones, count);

        var walls = terrain.Find("Zone " + count + "/WALL");
        if (walls.Find("End Wall")) return;
        var floor = walls.GetChild(0).GetComponent<Collider>().bounds;
        var side = walls.GetChild(1);
        foreach (var source in new[] { side, walls.GetChild(2) })
        {
            var cap = Object.Instantiate(source, walls, false);
            cap.name = source == side ? "End Wall" : "End Wall Trim";
            cap.rotation = Quaternion.Euler(0, 90, 0);
            cap.position = new Vector3(floor.center.x, source.position.y, floor.max.z + side.localScale.x * .5f);
            cap.localScale = new Vector3(source.localScale.x, source.localScale.y, floor.size.x + 2 * side.localScale.x);
        }
    }
}
