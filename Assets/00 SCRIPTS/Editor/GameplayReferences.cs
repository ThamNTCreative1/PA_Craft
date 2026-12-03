using System;
using System.Collections.Generic;
using System.Linq;
using Saeeh;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Resolve authored paths in the Editor, before exporting the playable.
public static class GameplayReferences
{
    private const string Folder = "Assets/Scenes/";

    private static void Set(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetMany<T>(Object target, string field, IEnumerable<T> values) where T : Object
    {
        var so = new SerializedObject(target);
        var array = so.FindProperty(field);
        var items = values.ToArray();
        array.arraySize = items.Length;
        for (int i = 0; i < items.Length; i++)
            array.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static T Ensure<T>(GameObject obj) where T : Component
    {
        return obj.GetComponent<T>() ?? obj.AddComponent<T>();
    }

    private static T At<T>(Transform parent, string path) where T : Component
    {
        var child = parent ? parent.Find(path) : null;
        return child ? child.GetComponent<T>() : null;
    }

    private static void EditPrefab(string path, Action<GameObject> bind)
    {
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            bind(root);
            if (!PrefabUtility.SaveAsPrefabAsset(root, path)) throw new Exception("Could not save " + path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    private static ModelView BindModel(GameObject root)
    {
        var view = Ensure<ModelView>(root);
        SetMany(view, "colliders", root.GetComponentsInChildren<Collider>(true));
        SetMany(view, "bodies", root.GetComponentsInChildren<Rigidbody>(true));
        SetMany(view, "meshes", root.GetComponentsInChildren<Renderer>(true));
        SetMany(view, "trails", root.GetComponentsInChildren<TrailRenderer>(true));
        Set(view, "animator", root.GetComponentInChildren<Animator>(true));
        var bones = root.GetComponentsInChildren<Transform>(true);
        Set(view, "weaponHand", bones.FirstOrDefault(t => t.name == "WeaponHand"));
        Set(view, "leftHand", bones.FirstOrDefault(t => t.name == "LeftHand"));
        return view;
    }

    private static ModelView Primitive(PrimitiveType type)
    {
        string path = Folder + "Gameplay " + type + ".prefab";
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing) return existing.GetComponent<ModelView>();
        var obj = GameObject.CreatePrimitive(type);
        try
        {
            BindModel(obj);
            return PrefabUtility.SaveAsPrefabAsset(obj, path).GetComponent<ModelView>();
        }
        finally { Object.DestroyImmediate(obj); }
    }

    private static void Catalog(EggGameData catalog)
    {
        var cache = new Dictionary<string, ModelView>();
        ModelView View(GameObject prefab)
        {
            if (!prefab) return null;
            string path = AssetDatabase.GetAssetPath(prefab);
            if (cache.TryGetValue(path, out var previous)) return previous;
            EditPrefab(path, go => BindModel(go));
            return cache[path] = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<ModelView>();
        }
        Set(catalog, "playerView", View(catalog.playerModel));
        Set(catalog, "nestView", View(catalog.nestModel));
        Set(catalog, "treadmillView", View(catalog.treadmillModel));
        Set(catalog, "sphere", Primitive(PrimitiveType.Sphere));
        Set(catalog, "cube", Primitive(PrimitiveType.Cube));
        var so = new SerializedObject(catalog);
        var art = so.FindProperty("art");
        for (int i = 0; i < catalog.art.Length; i++)
        {
            var row = art.GetArrayElementAtIndex(i);
            row.FindPropertyRelative("petView").objectReferenceValue = View(catalog.art[i].pet);
            row.FindPropertyRelative("eggView").objectReferenceValue = View(catalog.art[i].egg);
        }
        var items = so.FindProperty("itemArt");
        for (int i = 0; i < catalog.itemArt.Length; i++)
            items.GetArrayElementAtIndex(i).FindPropertyRelative("view").objectReferenceValue = View(catalog.itemArt[i].prefab);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static WorldBillboard Billboard(string path)
    {
        EditPrefab(path, obj =>
        {
            var view = Ensure<WorldBillboard>(obj);
            Set(view, "text", obj.GetComponentInChildren<TextMeshPro>(true));
            Set(view, "star", obj.GetComponentInChildren<SpriteRenderer>(true));
            Set(view, "labelRenderer", obj.GetComponent<Renderer>());
        });
        return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<WorldBillboard>();
    }

    private static void Hud(GameObject ui)
    {
        var hud = ui.GetComponent<EggHud>();
        var fields = new SerializedObject(hud);
        var root = (RectTransform)fields.FindProperty("root").objectReferenceValue;
        var phase = (TMP_Text)fields.FindProperty("phase").objectReferenceValue;
        var buttons = fields.FindProperty("hudButtons");
        var daily = (Button)buttons.GetArrayElementAtIndex(1).objectReferenceValue;
        var bag = root.Find("InventoryPanel");
        var scroll = bag.GetComponentInChildren<ScrollRect>(true);
        Set(hud, "dailyBadge", daily.transform.Find("Notify").gameObject);
        Set(hud, "phaseFrame", phase.transform.parent.GetComponent<Image>());
        Set(hud, "bagPanel", bag.gameObject);
        Set(hud, "bagScroll", scroll);
        Set(hud, "dragPreview", At<Image>(bag, "DragPreview"));
        Set(hud, "blockPanel", At<Button>(bag, "BlockPanel"));
        var tabs = new[] {"Pet Tab Button", "Egg Tab Button"}
            .Select(n => At<Button>(bag, "MainBoard/TabButtons/" + n)).ToArray();
        var faces = tabs.Select(t => At<Image>(t.transform, "Root")).ToArray();
        SetMany(hud, "bagTabs", tabs);
        SetMany(hud, "tabFaces", faces);
        SetMany(hud, "tabLabels", faces.Select(f => f.GetComponentInChildren<TMP_Text>(true).gameObject));
        var triggers = new List<EventTrigger>();
        for (int i = 5; i < 10; i++)
            triggers.Add(Ensure<EventTrigger>(((Button)buttons.GetArrayElementAtIndex(i).objectReferenceValue).gameObject));
        SetMany(hud, "slotDragEvents", triggers);

        var template = Object.Instantiate(scroll.content.Find("PetOrEggDisplay").gameObject);
        try
        {
            template.name = "Inventory Card";
            var view = Ensure<BagCardView>(template);
            var frame = template.transform.Find("Frame");
            Set(view, "icon", At<Image>(frame, "PetIcon"));
            Set(view, "itemName", At<TMP_Text>(frame, "Pet name"));
            Set(view, "weight", At<TMP_Text>(frame, "Weight"));
            Set(view, "button", frame.GetComponent<Button>());
            Set(view, "dragEvents", Ensure<EventTrigger>(frame.gameObject));
            var asset = PrefabUtility.SaveAsPrefabAsset(template, Folder + "Inventory Card.prefab");
            Set(hud, "cardPrefab", asset.GetComponent<BagCardView>());
        }
        finally { Object.DestroyImmediate(template); }
    }

    private static void Map(GameController game)
    {
        var world = game.world;
        var map = Ensure<OriginalMapBindings>(world.gameObject);
        Set(world, "mapBindings", map);
        var home = world.environmentRoot.Find("SAFE_ZONE/BASE");
        var shops = world.environmentRoot.Find("SAFE_ZONE/SHOP");
        var machine = home.Find("Treadmill");
        var pen = home.Find("UpgradePen");
        var upgrade = machine.Find("UpgradeTreadmill");
        var penPanel = pen.Find("Canvas/Pen");
        var treadmillPanel = upgrade.Find("Canvas/Treadmill");
        Set(map, "shops", shops);
        Set(map, "machine", machine);
        Set(map, "penUpgrade", pen);
        Set(map, "treadmillUpgrade", upgrade);
        Set(map, "treadmillBoardMesh", At<MeshRenderer>(upgrade, "SM_UpgradeTable1"));
        Set(map, "treadmillNotification", At<SpriteRenderer>(upgrade, "Noti/Square"));
        Set(map, "treadmillModel", machine.Find("Treadmill_1")?.gameObject);
        SetMany(map, "shopPoints", new[] {"ShopSellItem", "ShopTrail", "FuseMachine"}.Select(n => shops.Find(n)));
        SetMany(map, "worldCanvases", world.environmentRoot.GetComponentsInChildren<Canvas>(true));
        var buttons = new List<Button>();
        foreach (var panel in new[] {penPanel, treadmillPanel})
        {
            if (!panel) continue;
            var ad = panel.Find("BtnAds");
            if (ad) ad.gameObject.SetActive(false);
            var target = panel.Find("Button");
            if (!target) continue;
            var button = Ensure<Button>(target.gameObject);
            if (!button.targetGraphic) button.targetGraphic = target.GetComponent<Graphic>();
            buttons.Add(button);
        }
        SetMany(map, "upgradeButtons", buttons);
        Set(map, "fenceMesh", At<MeshFilter>(home, "Model/SM_Fence"));
        Set(map, "fenceRenderer", At<MeshRenderer>(home, "Model/SM_Fence"));
        var speed = At<TMP_Text>(machine, "Text");
        Set(map, "speedText", speed);
        if (speed)
        {
            var billboard = Ensure<WorldBillboard>(speed.gameObject);
            Set(billboard, "labelRenderer", speed.GetComponent<Renderer>());
            Set(map, "speedBillboard", billboard);
        }
        Set(map, "penLevel", At<TMP_Text>(penPanel, "txtLevel"));
        Set(map, "penDetail", At<TMP_Text>(penPanel, "txtDetail"));
        Set(map, "penPrice", At<TMP_Text>(penPanel, "Button/Text (TMP)"));
        Set(map, "treadmillLevel", At<TMP_Text>(treadmillPanel, "txtLevel"));
        Set(map, "treadmillPrice", At<TMP_Text>(treadmillPanel, "Button/Text (TMP)"));
    }

    public static void Bind(GameController game)
    {
        Catalog(game.catalog);
        EditPrefab(Folder + "Gameplay UI.prefab", Hud);
        var world = game.world;
        Set(world, "labelView", Billboard(Folder + "World Label.prefab"));
        Set(world, "penInfoView", Billboard(Folder + "Pen Pet Info.prefab"));
        Map(game);
        var motor = game.player.GetComponent<CharacterController>();
        Set(game.player, "motor", motor);
        foreach (var ring in world.GetComponentsInChildren<EndWallRing>(true))
        {
            Set(ring, "player", motor);
            Set(ring, "hud", game.hud);
            PrefabUtility.RecordPrefabInstancePropertyModifications(ring);
        }
        var residents = new SerializedObject(world).FindProperty("residentPets");
        var views = new List<ModelView>();
        for (int i = 0; i < residents.arraySize; i++)
        {
            var pet = (GameObject)residents.GetArrayElementAtIndex(i).objectReferenceValue;
            views.Add(pet ? BindModel(pet) : null);
        }
        SetMany(world, "residentViews", views);
        var rivals = new List<EggActor>();
        for (int i = 0; i < world.rivalPens.Length; i++)
        {
            var existing = world.transform.Find("Rival " + (i + 1));
            var go = existing ? existing.gameObject : new GameObject("Rival " + (i + 1));
            go.transform.SetParent(world.transform, false);
            var actor = Ensure<EggActor>(go);
            actor.isBot = true;
            actor.botIndex = i;
            Set(actor, "motor", go.GetComponent<CharacterController>());
            rivals.Add(actor);
        }
        SetMany(world, "rivalActors", rivals);
        foreach (var zone in world.originalZones)
        {
            zone.volume = zone.guardian.parent.parent.GetComponent<BoxCollider>();
            zone.sleepEffect = zone.guardian.Find("Root/VFX_Sleep")?.gameObject;
            zone.warningEffect = zone.guardian.Find("Root/Warning")?.gameObject;
            zone.warningBody = zone.guardian.GetComponentInChildren<SkinnedMeshRenderer>(true);
            zone.animator = zone.guardian.GetComponentInChildren<Animator>(true);
        }
        EditorUtility.SetDirty(world);
        AssetDatabase.SaveAssets();
    }
}
