using System.Collections.Generic;
using System.IO;
using CherryGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// Dựng toàn bộ gameplay cho scene CherryBlossomMap (tương thích Luna Playable):
/// nhân vật Alex + camera góc 3 + joystick, hotbar kiểu Minecraft với 5 vật phẩm, nền gỗ anh đào,
/// và bake heightmap voxel (VoxelWorld) thay cho Physics/Collider.
/// Menu: Tools/Cherry Map/Setup Gameplay
/// </summary>
public static class GameplaySetup
{
    const string Root = "Assets/Game";
    const string TexDir = Root + "/Art/Textures";
    const string UiDir = Root + "/Art/UI";
    const string IconDir = Root + "/Art/Icons";
    const string MatDir = Root + "/Art/Materials";
    const string MeshDir = Root + "/Art/Meshes";
    const string PrefabDir = Root + "/Prefabs";
    const string ItemDir = Root + "/Items";
    const string SkinPath = "Assets/Outsources/minecraft-alex-character-animated/textures/alex_skin.png";
    const string MapRootName = "CherryBlossomMap";
    const string MapName = "minecraft-map-crop-extended";

    // Nền gỗ: góc nhỏ nhất (block) và kích thước. Mặt đất ở y = 34.
    public static Vector3Int PlatformMin = new Vector3Int(-30, 34, -4);
    public static Vector2Int PlatformSize = new Vector2Int(16, 11);

    const float PX = 0.9f / 16f; // 1 pixel skin = 0.05625 unit -> nhân vật cao 1.8

    [MenuItem("Tools/Cherry Map/Setup Gameplay (Alex + Hotbar + Platform)")]
    public static void SetupAll()
    {
        var mapRoot = GameObject.Find(MapRootName);
        if (mapRoot == null) { Debug.LogError("[GameplaySetup] Hãy mở scene CherryBlossomMap trước."); return; }
        foreach (var d in new[] { TexDir, UiDir, IconDir, MatDir, MeshDir, PrefabDir, PrefabDir + "/Items", ItemDir }) Directory.CreateDirectory(d);
        AssetDatabase.Refresh();

        VoxelWorld world;
        if (mapRoot.transform.Find(MapName) != null) { RemoveColliders(mapRoot); world = BakeTerrain(mapRoot); }
        else
        {   // map đã được cắt bởi MapCropper: giữ heightmap hiện có
            world = mapRoot.GetComponent<VoxelWorld>();
            if (world == null) { Debug.LogError("[GameplaySetup] Thiếu VoxelWorld."); return; }
        }

        var mats = BuildBlockMaterials();
        var items = BuildItems(mats);
        BuildPlatform(mapRoot.transform, world, mats["pink"], mats["planks"]);
        BakeTrees(mapRoot.transform, world);
        EditorUtility.SetDirty(world);

        var player = BuildPlayer(world);
        var cam = SetupCamera(player.transform, world);
        var joy = BuildUI(items, player);
        var ctrl = player.GetComponent<ThirdPersonController>();
        ctrl.cameraTransform = cam.transform; ctrl.joystick = joy; ctrl.world = world;
        PrefabUtility.RecordPrefabInstancePropertyModifications(ctrl);

        LunaSetup.Setup(player, items);
        AssetDatabase.SaveAssets();
        var scene = player.scene;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[GameplaySetup] Xong: VoxelWorld " + world.sizeX + "x" + world.sizeZ + ", Player, Hotbar, Platform.");
    }

    // =====================================================================  WORLD (heightmap thay Physics)
    static void RemoveColliders(GameObject root)
    {
        int n = 0;
        foreach (var c in root.GetComponentsInChildren<Collider>(true)) { Object.DestroyImmediate(c); n++; }
        var bounds = root.transform.Find("MapBounds"); if (bounds) Object.DestroyImmediate(bounds.gameObject);
        if (n > 0) Debug.Log("[GameplaySetup] Đã gỡ " + n + " collider (Luna dùng heightmap).");
    }

    static VoxelWorld BakeTerrain(GameObject mapRoot)
    {
        var map = mapRoot.transform.Find(MapName);
        Bounds bb = new Bounds(); bool first = true;
        foreach (var r in map.GetComponentsInChildren<Renderer>()) { if (first) { bb = r.bounds; first = false; } else bb.Encapsulate(r.bounds); }

        var world = mapRoot.GetComponent<VoxelWorld>(); if (!world) world = mapRoot.AddComponent<VoxelWorld>();
        world.originX = Mathf.FloorToInt(bb.min.x); world.originZ = Mathf.FloorToInt(bb.min.z);
        world.sizeX = Mathf.CeilToInt(bb.max.x) - world.originX; world.sizeZ = Mathf.CeilToInt(bb.max.z) - world.originZ;
        int count = world.sizeX * world.sizeZ;
        var ground = new int[count]; var water = new int[count];
        for (int i = 0; i < count; i++) { ground[i] = int.MinValue; water[i] = int.MinValue; }

        foreach (Transform c in map)
        {
            if (!c.gameObject.activeSelf) continue;
            var r = c.GetComponent<MeshRenderer>(); var mf = c.GetComponent<MeshFilter>();
            if (!r || !mf || !r.sharedMaterial) continue;
            int[] target = r.sharedMaterial.name == "Map_Opaque" ? ground : r.sharedMaterial.name == "Map_Water" ? water : null;
            if (target == null) continue;
            var m = mf.sharedMesh; var v = m.vertices; var nrm = m.normals; var tri = m.triangles;
            for (int i = 0; i < tri.Length; i += 3)
            {
                if (c.TransformDirection(nrm[tri[i]]).normalized.y < 0.9f) continue;
                var p = c.TransformPoint((v[tri[i]] + v[tri[i + 1]] + v[tri[i + 2]]) / 3f);
                int ix = Mathf.FloorToInt(p.x) - world.originX, iz = Mathf.FloorToInt(p.z) - world.originZ;
                if (ix < 0 || iz < 0 || ix >= world.sizeX || iz >= world.sizeZ) continue;
                int h = Mathf.RoundToInt(p.y * 2f);
                int idx = ix + iz * world.sizeX;
                if (h > target[idx]) target[idx] = h;
            }
        }
        world.heights = new int[count]; world.blocked = new byte[count];
        for (int i = 0; i < count; i++)
        {
            int g = ground[i];
            if (water[i] != int.MinValue && water[i] >= g) { world.heights[i] = water[i]; world.blocked[i] = 1; }
            else if (g == int.MinValue) { world.heights[i] = 0; world.blocked[i] = 1; }
            else world.heights[i] = g;
        }
        return world;
    }

    /// <summary>Chặn các cột có thân cây / lá anh đào thấp ngang người.</summary>
    public static void BakeTrees(Transform mapRoot, VoxelWorld world)
    {
        var trees = mapRoot.Find("CherryTrees"); if (!trees) return;
        int n = 0;
        var solids = new HashSet<int>();
        foreach (var mf in trees.GetComponentsInChildren<MeshFilter>())
        {
            if (!mf.name.StartsWith("CherryBlocks")) continue;
            var t = mf.transform; var m = mf.sharedMesh; var v = m.vertices; var nrm = m.normals; var tri = m.triangles;
            for (int i = 0; i < tri.Length; i += 3)
            {
                var nw = t.TransformDirection(nrm[tri[i]]).normalized;
                var p = t.TransformPoint((v[tri[i]] + v[tri[i + 1]] + v[tri[i + 2]]) / 3f) - nw * 0.5f;
                solids.Add(VoxelWorld.Key(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y), Mathf.FloorToInt(p.z)));
                if (Mathf.Abs(nw.y) > 0.5f) continue;
                int ix = Mathf.FloorToInt(p.x) - world.originX, iz = Mathf.FloorToInt(p.z) - world.originZ;
                if (ix < 0 || iz < 0 || ix >= world.sizeX || iz >= world.sizeZ) continue;
                int idx = ix + iz * world.sizeX;
                float groundTop = world.heights[idx] * 0.5f;
                float cellY = Mathf.Floor(p.y);
                if (cellY < groundTop + 1.8f && cellY + 1f > groundTop && world.blocked[idx] == 0) { world.blocked[idx] = 1; n++; }
            }
        }
        world.staticSolids = new List<int>(solids).ToArray();
        Debug.Log("[GameplaySetup] Chặn " + n + " cột thân cây/lá, " + solids.Count + " ô cây đặc.");
    }

    // =====================================================================  TEXTURES
    static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString("#" + h, out c); return c; }
    static Color A(Color c, float a) { c.a = a; return c; }
    static void P(Texture2D t, int x, int y, Color c) { t.SetPixel(x, t.height - 1 - y, c); } // gốc trên-trái

    static Texture2D NewTex(int w, int h, Color fill)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var px = new Color[w * h]; for (int i = 0; i < px.Length; i++) px[i] = fill;
        t.SetPixels(px); return t;
    }

    static string Save(Texture2D t, string path, bool sprite, bool point = true)
    {
        t.Apply();
        File.WriteAllBytes(path, t.EncodeToPNG());
        Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
        if (sprite) imp.spriteImportMode = SpriteImportMode.Single;
        imp.filterMode = point ? FilterMode.Point : FilterMode.Bilinear;
        imp.mipmapEnabled = !sprite; // texture khối 16px: bật mipmap để tránh nhiễu ở xa
        imp.mipmapFilter = TextureImporterMipFilter.BoxFilter;
        imp.alphaIsTransparency = true;
        imp.wrapMode = TextureWrapMode.Clamp;
        imp.npotScale = TextureImporterNPOTScale.None;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();
        return path;
    }

    static Texture2D PlanksTexture(System.Random rng)
    {
        Color[] wood = { Hex("EDB9C2"), Hex("E4AAB6"), Hex("DA9DAB") };
        Color seam = Hex("B27A8B"), knot = Hex("C68D9C");
        int[] seamX = { 11, 4, 13, 7 };
        var t = NewTex(16, 16, Color.white);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int row = y / 4;
                Color c;
                if (y % 4 == 3) c = seam;
                else if (x == seamX[row]) c = knot;
                else { double r = rng.NextDouble(); c = r < 0.55 ? wood[0] : (r < 0.88 ? wood[1] : wood[2]); }
                P(t, x, y, c);
            }
        return t;
    }

    static Dictionary<string, Material> BuildBlockMaterials()
    {
        var rng = new System.Random(77);
        Save(PlanksTexture(rng), TexDir + "/cherry_planks.png", false);

        // Cửa anh đào 16x32
        {
            Color[] wood = { Hex("EDB9C2"), Hex("E4AAB6") };
            Color frame = Hex("B27A8B"), dark = Hex("9C6676"), pane = Hex("F8E4E9"), shine = Hex("FFFFFF");
            var t = NewTex(16, 32, wood[0]);
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 16; x++)
                {
                    Color c = rng.NextDouble() < 0.6 ? wood[0] : wood[1];
                    bool border = x == 0 || x == 15 || y == 0 || y == 31;
                    if (border) c = frame;
                    else if (y == 15 || y == 16) c = dark;
                    else if (y < 15)
                    {
                        bool lattice = x <= 1 || x >= 14 || y <= 1 || y >= 13 || x == 7 || x == 8 || y == 7;
                        if (!lattice) c = (x - y == 1 || x - y == 9) ? shine : pane;
                        else if (x == 7 || x == 8 || y == 7) c = frame;
                    }
                    else
                    {
                        if (x == 5 || x == 10) c = Hex("C68D9C");
                        if (y == 17 || y == 30) c = Hex("C68D9C");
                    }
                    P(t, x, y, c);
                }
            P(t, 12, 18, Hex("5E4B4B")); P(t, 12, 19, Hex("5E4B4B"));
            Save(t, TexDir + "/cherry_door.png", false);
        }
        // Kính 16x16
        {
            var t = NewTex(16, 16, A(Hex("E6F5FA"), 0.14f));
            for (int i = 0; i < 16; i++)
            {
                P(t, i, 0, Hex("E4F2F7")); P(t, 0, i, Hex("E4F2F7"));
                P(t, i, 15, Hex("A9C7D3")); P(t, 15, i, Hex("A9C7D3"));
            }
            int[,] hl = { { 3, 2 }, { 2, 3 }, { 4, 2 }, { 2, 4 }, { 3, 3 }, { 11, 9 }, { 10, 10 }, { 9, 11 }, { 12, 12 } };
            for (int i = 0; i < hl.GetLength(0); i++) P(t, hl[i, 0], hl[i, 1], A(Color.white, 0.85f));
            Save(t, TexDir + "/glass.png", false);
        }
        // Khối trắng 16x16
        {
            var t = NewTex(16, 16, Color.white);
            Color[] w = { Hex("F4F6F6"), Hex("EAEDED"), Hex("FDFDFD"), Hex("E2E6E6") };
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) { double r = rng.NextDouble(); P(t, x, y, r < 0.5 ? w[0] : r < 0.8 ? w[1] : r < 0.95 ? w[2] : w[3]); }
            Save(t, TexDir + "/white_block.png", false);
        }
        // Khối hồng (viền nền)
        {
            var t = NewTex(16, 16, Color.white);
            Color[] pk = { Hex("DE8DB5"), Hex("D785AD"), Hex("E596BC"), Hex("CF7DA6") };
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) { double r = rng.NextDouble(); P(t, x, y, r < 0.5 ? pk[0] : r < 0.75 ? pk[1] : r < 0.93 ? pk[2] : pk[3]); }
            Save(t, TexDir + "/pink_block.png", false);
        }

        var mats = new Dictionary<string, Material>();
        mats["pink"] = Mat("Pink_Block", TexDir + "/pink_block.png", 0);
        mats["planks"] = Mat("Cherry_Planks", TexDir + "/cherry_planks.png", 0);
        mats["door"] = Mat("Cherry_Door", TexDir + "/cherry_door.png", 0);
        mats["glass"] = Mat("Glass", TexDir + "/glass.png", 2);
        mats["white"] = Mat("White_Block", TexDir + "/white_block.png", 0);
        mats["skin"] = Mat("Alex_Skin", SkinPath, 1);
        var si = (TextureImporter)AssetImporter.GetAtPath(SkinPath);
        si.filterMode = FilterMode.Point; si.mipmapEnabled = false; si.textureCompression = TextureImporterCompression.Uncompressed; si.alphaIsTransparency = true; si.SaveAndReimport();
        return mats;
    }

    /// <summary>mode: 0 opaque, 1 cutout, 2 fade</summary>
    static Material Mat(string name, string texPath, int mode)
    {
        string path = MatDir + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, path); }
        m.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        m.SetFloat("_Glossiness", mode == 2 ? 0.7f : 0f); m.SetFloat("_Metallic", 0f);
        m.SetFloat("_Mode", mode);
        m.DisableKeyword("_ALPHATEST_ON"); m.DisableKeyword("_ALPHABLEND_ON"); m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        if (mode == 0) { m.SetOverrideTag("RenderType", ""); m.SetInt("_SrcBlend", 1); m.SetInt("_DstBlend", 0); m.SetInt("_ZWrite", 1); m.renderQueue = -1; }
        else if (mode == 1) { m.SetOverrideTag("RenderType", "TransparentCutout"); m.SetInt("_SrcBlend", 1); m.SetInt("_DstBlend", 0); m.SetInt("_ZWrite", 1); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cutoff", 0.5f); m.renderQueue = 2450; }
        else { m.SetOverrideTag("RenderType", "Transparent"); m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0); m.EnableKeyword("_ALPHABLEND_ON"); m.renderQueue = 3000; }
        m.enableInstancing = true;
        EditorUtility.SetDirty(m);
        return m;
    }

    // =====================================================================  ITEMS
    static readonly Rect Full = new Rect(0, 0, 1, 1);

    static ItemDefinition[] BuildItems(Dictionary<string, Material> mats)
    {
        Mesh cube, slab, door;
        { var b = new BlockMeshBuilder(); b.Box(new Vector3(-.5f, -.5f, -.5f), new Vector3(.5f, .5f, .5f), f => Full); cube = SaveMesh(b.ToMesh("Item_Cube")); }
        {
            var b = new BlockMeshBuilder(); var half = new Rect(0, 0, 1, 0.5f);
            b.Box(new Vector3(-.5f, -.5f, -.5f), new Vector3(.5f, 0f, .5f), f => (f == BoxFace.Top || f == BoxFace.Bottom) ? Full : half);
            slab = SaveMesh(b.ToMesh("Item_Slab"));
        }
        {
            var b = new BlockMeshBuilder(); float th = 3f / 32f;
            b.Box(new Vector3(-.5f, -1f, -th), new Vector3(.5f, 1f, th), f =>
                f == BoxFace.Front || f == BoxFace.Back ? Full :
                f == BoxFace.Left || f == BoxFace.Right ? new Rect(0, 0, 3f / 16f, 1) : new Rect(0, 1 - 3f / 32f, 1, 3f / 32f));
            door = SaveMesh(b.ToMesh("Item_Door"));
        }

        return new[]
        {
            Item("cherry_planks", "Cherry Planks", cube, mats["planks"], new Vector3(0, 45, 0), 0.95f, 30f, 0.32f),
            Item("cherry_door", "Cherry Door", door, mats["door"], new Vector3(0, -25, 0), 1.15f, 8f, 0.28f),
            Item("glass", "Glass", cube, mats["glass"], new Vector3(0, 45, 0), 0.95f, 30f, 0.32f),
            Item("cherry_slab", "Cherry Slab", slab, mats["planks"], new Vector3(0, 45, 0), 0.95f, 30f, 0.32f),
            Item("white_block", "White Block", cube, mats["white"], new Vector3(0, 45, 0), 0.95f, 30f, 0.32f),
        };
    }

    static ItemDefinition Item(string id, string display, Mesh mesh, Material mat, Vector3 iconEuler, float iconSize, float iconPitch, float heldScale)
    {
        var go = new GameObject(id);
        var vis = new GameObject("Mesh"); vis.transform.SetParent(go.transform, false);
        vis.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = vis.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
        mr.lightProbeUsage = LightProbeUsage.Off; mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
        string prefabPath = PrefabDir + "/Items/" + id + ".prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);

        string iconPath = IconDir + "/" + id + ".png";
        RenderIcon(prefab, iconPath, iconEuler, iconSize, iconPitch);

        string defPath = ItemDir + "/" + id + ".asset";
        var def = AssetDatabase.LoadAssetAtPath<ItemDefinition>(defPath);
        if (def == null) { def = ScriptableObject.CreateInstance<ItemDefinition>(); AssetDatabase.CreateAsset(def, defPath); }
        def.displayName = display;
        def.icon = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
        def.heldPrefab = prefab;
        def.heldScale = heldScale;
        bool isDoor = id.Contains("door");
        def.heldPosition = isDoor ? new Vector3(0f, -0.04f, 0.1f) : new Vector3(0f, -0.06f, 0.12f);
        def.heldEuler = isDoor ? new Vector3(0f, 90f, 0f) : new Vector3(0f, 45f, 0f);
        def.placeable = true;
        def.shape = isDoor ? PlaceShape.Door : id.Contains("slab") ? PlaceShape.Slab : PlaceShape.Cube;
        EditorUtility.SetDirty(def);
        return def;
    }

    static void RenderIcon(GameObject prefab, string path, Vector3 euler, float orthoSize, float pitch)
    {
        const int layer = 31; const int size = 128;
        // tắt đèn trong scene để icon không bị cháy sáng
        var sceneLights = new List<Light>();
        foreach (var sl in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (sl.enabled) { sl.enabled = false; sceneLights.Add(sl); }
        var oldAmbient = RenderSettings.ambientMode; var oldColor = RenderSettings.ambientLight;
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.55f);

        var center = new Vector3(0, 5000, 0);
        var go = (GameObject)Object.Instantiate(prefab, center, Quaternion.Euler(euler));
        foreach (var t in go.GetComponentsInChildren<Transform>()) t.gameObject.layer = layer;
        var camGo = new GameObject("IconCam");
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true; cam.orthographicSize = orthoSize;
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0, 0, 0, 0);
        cam.cullingMask = 1 << layer; cam.nearClipPlane = 0.1f; cam.farClipPlane = 50f;
        var rot = Quaternion.Euler(pitch, 0, 0);
        cam.transform.SetPositionAndRotation(center - rot * Vector3.forward * 10f, rot);
        var lightGo = new GameObject("IconLight"); var l = lightGo.AddComponent<Light>();
        l.type = LightType.Directional; l.intensity = 0.75f; l.cullingMask = 1 << layer; l.shadows = LightShadows.None;
        lightGo.transform.rotation = Quaternion.Euler(50f, -40f, 0f);

        var rt = RenderTexture.GetTemporary(size, size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        cam.targetTexture = rt; cam.Render();
        var prev = RenderTexture.active; RenderTexture.active = rt;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, size, size), 0, 0);
        RenderTexture.active = prev; cam.targetTexture = null; RenderTexture.ReleaseTemporary(rt);
        Object.DestroyImmediate(go); Object.DestroyImmediate(camGo); Object.DestroyImmediate(lightGo);

        foreach (var sl in sceneLights) sl.enabled = true;
        RenderSettings.ambientMode = oldAmbient; RenderSettings.ambientLight = oldColor;
        Save(tex, path, true, false);
    }

    /// <summary>Lưu mỗi mesh thành 1 file .asset riêng (giữ GUID ổn định khi build lại).</summary>
    static Mesh SaveMesh(Mesh m)
    {
        string path = MeshDir + "/" + m.name + ".asset";
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
        {
            existing.Clear();
            EditorUtility.CopySerialized(m, existing);
            Object.DestroyImmediate(m);
            EditorUtility.SetDirty(existing);
            return existing;
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    // =====================================================================  PLATFORM
    static void BuildPlatform(Transform root, VoxelWorld world, Material borderMat, Material planks)
    {
        var old = root.Find("CherryPlatform"); if (old) Object.DestroyImmediate(old.gameObject);

        int x0 = PlatformMin.x, z0 = PlatformMin.z, y = PlatformMin.y, w = PlatformSize.x, d = PlatformSize.y;
        // 1 = khối đầy (viền), 2 = phiến (lòng nền)
        var cells = new Dictionary<Vector3Int, byte>();
        for (int x = 0; x < w; x++)
            for (int z = 0; z < d; z++)
            {
                bool edge = x == 0 || z == 0 || x == w - 1 || z == d - 1;
                cells[new Vector3Int(x0 + x, y, z0 + z)] = edge ? (byte)1 : (byte)2;
            }
        // móng: lấp khoảng trống phía dưới nếu địa hình thấp hơn
        var extra = new List<Vector3Int>();
        foreach (var c in cells.Keys)
        {
            float g = world.SurfaceAt(c.x + .5f, c.z + .5f);
            for (int yy = Mathf.RoundToInt(g); yy < y; yy++) extra.Add(new Vector3Int(c.x, yy, c.z));
        }
        foreach (var e in extra) cells[e] = 1;

        var go = new GameObject("CherryPlatform");
        go.transform.SetParent(root, false);
        go.isStatic = true;
        Vector3Int[] dirs = { new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1), Vector3Int.right, Vector3Int.left, Vector3Int.up, Vector3Int.down };
        var half = new Rect(0, 0, 1, 0.5f);
        foreach (byte kind in new byte[] { 1, 2 })
        {
            var b = new BlockMeshBuilder();
            foreach (var kv in cells)
            {
                if (kv.Value != kind) continue;
                var c = kv.Key; bool isSlab = kv.Value == 2;
                b.Box(c, c + new Vector3(1, isSlab ? 0.5f : 1f, 1), f =>
                {
                    var n = dirs[(int)f];
                    byte nb;
                    if (f == BoxFace.Bottom) return null; // nằm trên mặt đất
                    if (cells.TryGetValue(c + n, out nb))
                    {
                        if (nb == 1 && f != BoxFace.Top) return null;
                        if (nb == 1 && f == BoxFace.Top && !isSlab) return null;
                        if (nb == 2 && isSlab && f != BoxFace.Top) return null;
                    }
                    return (isSlab && f != BoxFace.Top) ? half : Full;
                });
            }
            var mesh = SaveMesh(b.ToMesh(kind == 1 ? "Platform_Border" : "Platform_Floor"));
            var part = new GameObject(kind == 1 ? "Border" : "Floor");
            part.transform.SetParent(go.transform, false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = part.AddComponent<MeshRenderer>(); mr.sharedMaterial = kind == 1 ? borderMat : planks;
            mr.lightProbeUsage = LightProbeUsage.Off; mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            part.isStatic = true;
        }

        // ghi nền vào heightmap
        foreach (var kv in cells)
        {
            var c = kv.Key;
            int ix = c.x - world.originX, iz = c.z - world.originZ;
            if (ix < 0 || iz < 0 || ix >= world.sizeX || iz >= world.sizeZ) continue;
            int idx = ix + iz * world.sizeX;
            int top = kv.Value == 2 ? c.y * 2 + 1 : (c.y + 1) * 2;
            if (top > world.heights[idx] || world.blocked[idx] != 0) world.heights[idx] = Mathf.Max(top, c.y * 2);
            world.blocked[idx] = 0;
        }

        TrimVegetation(root, new Bounds(new Vector3(x0 + w * 0.5f, y + 1f, z0 + d * 0.5f), new Vector3(w + 0.2f, 2.2f, d + 0.2f)));
    }

    /// <summary>Xoá cỏ/hoa (mesh cutout) nằm trong vùng nền để không xuyên qua mặt gỗ.</summary>
    static void TrimVegetation(Transform root, Bounds area)
    {
        var map = root.Find(MapName);
        if (map == null) return;
        foreach (Transform c in map)
        {
            var r = c.GetComponent<MeshRenderer>(); var mf = c.GetComponent<MeshFilter>();
            if (!r || !mf || !c.gameObject.activeSelf || r.sharedMaterial == null || r.sharedMaterial.name != "Map_Cutout") continue;
            var src = mf.sharedMesh; var v = src.vertices; var tri = src.triangles;
            var keep = new List<int>(tri.Length); int removed = 0;
            for (int i = 0; i < tri.Length; i += 3)
            {
                var ctr = c.TransformPoint((v[tri[i]] + v[tri[i + 1]] + v[tri[i + 2]]) / 3f);
                if (area.Contains(ctr)) { removed++; continue; }
                keep.Add(tri[i]); keep.Add(tri[i + 1]); keep.Add(tri[i + 2]);
            }
            if (removed == 0) continue;
            var m = Object.Instantiate(src); m.name = "Trimmed_" + c.name;
            m.SetTriangles(keep, 0);
            mf.sharedMesh = SaveMesh(m);
            Debug.Log("[GameplaySetup] Xoá " + removed + " tam giác cỏ trong " + c.name);
        }
    }

    // =====================================================================  PLAYER
    static GameObject BuildPlayer(VoxelWorld world)
    {
        var old = GameObject.Find("Player"); if (old) Object.DestroyImmediate(old);
        var skinMat = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/Alex_Skin.mat");

        var root = new GameObject("Player");
        var model = new GameObject("Model"); model.transform.SetParent(root.transform, false);

        System.Func<string, Vector3, Vector3, Vector3, int[], float, Transform> part = (name, pivotPx, minPx, maxPx, uv, inflate) =>
        {
            // uv = { u, v, w, h, d, overlayU, overlayV }
            var go = new GameObject(name);
            go.transform.SetParent(model.transform, false);
            go.transform.localPosition = pivotPx * PX;
            var b = new BlockMeshBuilder();
            Vector3 a = (minPx - pivotPx) * PX, c = (maxPx - pivotPx) * PX;
            b.Box(a, c, f => BlockMeshBuilder.SkinRect(f, uv[0], uv[1], uv[2], uv[3], uv[4]));
            var inf = Vector3.one * inflate * PX;
            b.Box(a - inf, c + inf, f => BlockMeshBuilder.SkinRect(f, uv[5], uv[6], uv[2], uv[3], uv[4]));
            go.AddComponent<MeshFilter>().sharedMesh = SaveMesh(b.ToMesh("Alex_" + name));
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = skinMat;
            mr.lightProbeUsage = LightProbeUsage.Off; mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return go.transform;
        };

        var bc = root.AddComponent<BlockCharacter>();
        bc.rightLeg = part("RightLeg", new Vector3(2, 12, 0), new Vector3(0, 0, -2), new Vector3(4, 12, 2), new[] { 0, 16, 4, 12, 4, 0, 32 }, 0.25f);
        bc.leftLeg = part("LeftLeg", new Vector3(-2, 12, 0), new Vector3(-4, 0, -2), new Vector3(0, 12, 2), new[] { 16, 48, 4, 12, 4, 0, 48 }, 0.25f);
        bc.body = part("Body", new Vector3(0, 12, 0), new Vector3(-4, 12, -2), new Vector3(4, 24, 2), new[] { 16, 16, 8, 12, 4, 16, 32 }, 0.25f);
        bc.rightArm = part("RightArm", new Vector3(5.5f, 22, 0), new Vector3(4, 12, -2), new Vector3(7, 24, 2), new[] { 40, 16, 3, 12, 4, 40, 32 }, 0.25f);
        bc.leftArm = part("LeftArm", new Vector3(-5.5f, 22, 0), new Vector3(-7, 12, -2), new Vector3(-4, 24, 2), new[] { 32, 48, 3, 12, 4, 48, 48 }, 0.25f);
        bc.head = part("Head", new Vector3(0, 24, 0), new Vector3(-4, 24, -4), new Vector3(4, 32, 4), new[] { 0, 0, 8, 8, 8, 32, 0 }, 0.5f);
        var socket = new GameObject("HandSocket").transform;
        socket.SetParent(bc.rightArm, false);
        socket.localPosition = new Vector3(0, -9.5f * PX, 0);
        bc.handSocket = socket;

        var ctrl = root.AddComponent<ThirdPersonController>();
        ctrl.character = bc; ctrl.world = world;

        var spawn = new Vector3(PlatformMin.x + PlatformSize.x * 0.5f, 0, PlatformMin.z + PlatformSize.y * 0.5f);
        spawn.y = world.WalkableAt(spawn.x, spawn.z);
        root.transform.SetPositionAndRotation(spawn, Quaternion.Euler(0, 337f, 0));
        PrefabUtility.SaveAsPrefabAssetAndConnect(root, PrefabDir + "/Alex.prefab", InteractionMode.AutomatedAction);
        return root;
    }

    static Camera SetupCamera(Transform player, VoxelWorld world)
    {
        var cam = Camera.main;
        if (cam == null) { var g = new GameObject("Main Camera"); g.tag = "MainCamera"; cam = g.AddComponent<Camera>(); g.AddComponent<AudioListener>(); }
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(cam.gameObject);
        cam.fieldOfView = 70f; cam.nearClipPlane = 0.05f; cam.farClipPlane = 250f;
        var tpc = cam.GetComponent<ThirdPersonCamera>(); if (!tpc) tpc = cam.gameObject.AddComponent<ThirdPersonCamera>();
        tpc.target = player; tpc.world = world;
        var rot = Quaternion.Euler(tpc.pitch, player.eulerAngles.y, 0);
        cam.transform.SetPositionAndRotation(player.position + tpc.pivotOffset + rot * Vector3.back * tpc.distance, rot);
        return cam;
    }

    // =====================================================================  UI
    static VirtualJoystick BuildUI(ItemDefinition[] items, GameObject player)
    {
        var sp = BuildUISprites();

        var old = GameObject.Find("GameUI"); if (old) Object.DestroyImmediate(old);
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem"); es.AddComponent<EventSystem>(); es.AddComponent<StandaloneInputModule>();
        }
        var canvasGo = new GameObject("GameUI", typeof(RectTransform));
        var canvas = canvasGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        var hud = MakeRect("HUD", canvasGo.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 16), new Vector2(728, 240));
        var hotbarImg = Img("Hotbar", hud, sp["hotbar"], new Vector2(0.5f, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(728, 88));
        hotbarImg.raycastTarget = false;
        var hotbarRt = hotbarImg.rectTransform;
        var bar = hotbarRt.gameObject.AddComponent<Hotbar>();
        bar.items = new ItemDefinition[9];
        for (int i = 0; i < items.Length && i < 9; i++) bar.items[i] = items[i];
        bar.slots = new RectTransform[9]; bar.icons = new Image[9];
        for (int i = 0; i < 9; i++)
        {
            var slot = Img("Slot" + (i + 1), hotbarRt, null, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-320 + 80 * i, 0), new Vector2(80, 80));
            slot.color = new Color(1, 1, 1, 0); // vùng chạm
            var hs = slot.gameObject.AddComponent<HotbarSlot>(); hs.hotbar = bar; hs.index = i;
            var icon = Img("Icon", slot.rectTransform, items.Length > i ? items[i].icon : null, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(64, 64));
            icon.raycastTarget = false; icon.preserveAspect = true; icon.enabled = items.Length > i;
            bar.slots[i] = slot.rectTransform; bar.icons[i] = icon;
        }
        var sel = Img("Selector", hotbarRt, sp["selector"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-320, 0), new Vector2(96, 96));
        sel.raycastTarget = false;
        bar.selector = sel.rectTransform;
        bar.character = player.GetComponent<BlockCharacter>();

        var xpBg = Img("XPBar", hud, sp["xp_bg"], new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 96), new Vector2(728, 20));
        xpBg.raycastTarget = false;
        var xpFill = Img("Fill", xpBg.rectTransform, sp["xp_fill"], Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
        Stretch(xpFill.rectTransform); xpFill.type = Image.Type.Filled; xpFill.fillMethod = Image.FillMethod.Horizontal; xpFill.fillAmount = 0.62f; xpFill.raycastTarget = false;

        var hearts = MakeRect("Hearts", hud, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 124), new Vector2(360, 36));
        for (int i = 0; i < 10; i++) Img("Heart", hearts, sp["heart"], new Vector2(0, 0), new Vector2(0, 0), new Vector2(32 * i, 0), new Vector2(36, 36)).raycastTarget = false;
        var food = MakeRect("Hunger", hud, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0, 124), new Vector2(360, 36));
        for (int i = 0; i < 10; i++) Img("Food", food, sp["food"], new Vector2(1, 0), new Vector2(1, 0), new Vector2(-32 * i, 0), new Vector2(36, 36)).raycastTarget = false;

        var level = Label("Level", hud, "32", 44, Hex("80FF20"), new Vector2(0.5f, 0), new Vector2(0, 112), new Vector2(200, 50));
        var o = level.gameObject.AddComponent<Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(3, -3);
        var nameLabel = Label("ItemName", hud, "", 34, Color.white, new Vector2(0.5f, 0), new Vector2(0, 176), new Vector2(700, 50));
        var sh = nameLabel.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0.25f, 0.25f, 0.25f, 1); sh.effectDistance = new Vector2(3, -3);
        bar.itemNameLabel = nameLabel;

        var joyBg = Img("MoveJoystick", canvasGo.transform, sp["joy_bg"], Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(230, 230), new Vector2(280, 280));
        var knob = Img("Knob", joyBg.rectTransform, sp["joy_knob"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(130, 130));
        knob.raycastTarget = false;
        var joy = joyBg.gameObject.AddComponent<VirtualJoystick>();
        joy.background = joyBg.rectTransform; joy.knob = knob.rectTransform;
        return joy;
    }

    static RectTransform MakeRect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static Image Img(string name, Transform parent, Sprite s, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var rt = MakeRect(name, parent, anchor, pivot, pos, size);
        var img = rt.gameObject.AddComponent<Image>(); img.sprite = s;
        return img;
    }

    static void Stretch(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }

    static Text Label(string name, Transform parent, string text, int size, Color color, Vector2 anchor, Vector2 pos, Vector2 box)
    {
        var rt = MakeRect(name, parent, anchor, new Vector2(0.5f, 0), pos, box);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = GameFont();
        t.text = text; t.fontSize = size; t.fontStyle = FontStyle.Bold; t.color = color;
        t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        return t;
    }

    static Dictionary<string, Sprite> BuildUISprites()
    {
        var paths = new Dictionary<string, string>();
        {
            var t = NewTex(182, 22, new Color(0, 0, 0, 0));
            for (int y = 0; y < 22; y++) for (int x = 0; x < 182; x++)
                {
                    bool outer = x == 0 || y == 0 || x == 181 || y == 21;
                    Color c = outer ? A(Hex("111111"), 0.9f) : A(Hex("2C2C2C"), 0.6f);
                    int sx = (x - 1) % 20; bool inSlotsX = x >= 1 && x <= 180;
                    if (!outer && inSlotsX)
                    {
                        bool frame = sx == 0 || sx == 19 || y == 1 || y == 20;
                        bool frame2 = sx == 1 || sx == 18 || y == 2 || y == 19;
                        if (frame) c = A(Hex("8B8B8B"), 0.95f);
                        else if (frame2) c = (sx == 1 || y == 2) ? A(Hex("373737"), 0.8f) : A(Hex("5A5A5A"), 0.8f);
                    }
                    P(t, x, y, c);
                }
            paths["hotbar"] = Save(t, UiDir + "/hotbar.png", true);
        }
        {
            var t = NewTex(24, 24, new Color(0, 0, 0, 0));
            for (int y = 0; y < 24; y++) for (int x = 0; x < 24; x++)
                {
                    int dd = Mathf.Min(Mathf.Min(x, y), Mathf.Min(23 - x, 23 - y));
                    if (dd == 0) P(t, x, y, A(Hex("000000"), 0.85f));
                    else if (dd == 1) P(t, x, y, Hex("FFFFFF"));
                    else if (dd == 2) P(t, x, y, Hex("C6C6C6"));
                }
            paths["selector"] = Save(t, UiDir + "/selector.png", true);
        }
        var heartPal = new Dictionary<char, Color>(); heartPal['#'] = Hex("1A0505"); heartPal['r'] = Hex("FF1A1A"); heartPal['w'] = Hex("FFC2C2"); heartPal['d'] = Hex("B80000");
        paths["heart"] = Save(Pixel(new[] {
            ".##...##.",
            "#wr#.#rr#",
            "#wrr#rrr#",
            "#rrrrrrr#",
            ".#rrrrd#.",
            "..#rrd#..",
            "...#d#...",
            "....#....",
            "........." }, heartPal), UiDir + "/heart.png", true);
        var foodPal = new Dictionary<char, Color>(); foodPal['#'] = Hex("3A1D0A"); foodPal['m'] = Hex("C0712B"); foodPal['h'] = Hex("EBA866"); foodPal['d'] = Hex("8E4E17"); foodPal['b'] = Hex("F2EAD8");
        paths["food"] = Save(Pixel(new[] {
            "...####..",
            "..#mmmm#.",
            ".#mmhmmm#",
            ".#mmmmmm#",
            ".#mmmmd#.",
            "..#mdd#..",
            ".#b##....",
            "#bb#.....",
            ".##......" }, foodPal), UiDir + "/food.png", true);
        {
            var bg = NewTex(182, 5, A(Hex("1F2A12"), 0.9f));
            var fill = NewTex(182, 5, new Color(0, 0, 0, 0));
            for (int x = 0; x < 182; x++)
                for (int y = 0; y < 5; y++)
                {
                    bool outer = x == 0 || x == 181 || y == 0 || y == 4;
                    if (outer) P(bg, x, y, A(Hex("000000"), 0.95f));
                    else
                    {
                        Color c = y == 1 ? Hex("B6FF5A") : y == 3 ? Hex("4E9E0A") : Hex("80FF20");
                        if (x % 20 == 0) c = Hex("3E7A08");
                        P(fill, x, y, c);
                    }
                }
            paths["xp_bg"] = Save(bg, UiDir + "/xp_bg.png", true);
            paths["xp_fill"] = Save(fill, UiDir + "/xp_fill.png", true);
        }
        paths["joy_bg"] = Save(Circle(256, 0.22f, 0.07f), UiDir + "/joystick_bg.png", true, false);
        paths["joy_knob"] = Save(Circle(128, 0.75f, 0f), UiDir + "/joystick_knob.png", true, false);

        var result = new Dictionary<string, Sprite>();
        foreach (var kv in paths) result[kv.Key] = AssetDatabase.LoadAssetAtPath<Sprite>(kv.Value);
        return result;
    }

    static Texture2D Pixel(string[] rows, Dictionary<char, Color> pal)
    {
        var t = NewTex(rows[0].Length, rows.Length, new Color(0, 0, 0, 0));
        for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) { Color c; if (pal.TryGetValue(rows[y][x], out c)) P(t, x, y, c); }
        return t;
    }

    static Texture2D Circle(int size, float fillAlpha, float ringWidth)
    {
        var t = NewTex(size, size, new Color(0, 0, 0, 0));
        float r = size * 0.5f - 2f, cx = size * 0.5f;
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(cx, cx));
                float edge = Mathf.Clamp01(r - d + 0.5f);
                if (edge <= 0) continue;
                float a = fillAlpha;
                if (ringWidth > 0 && d > r - ringWidth * size) a = 0.6f;
                t.SetPixel(x, y, new Color(1, 1, 1, a * edge));
            }
        return t;
    }

    /// <summary>Font pixel kiểu Minecraft của dự án (fallback font mặc định nếu thiếu).</summary>
    public static Font GameFont()
    {
        var f = AssetDatabase.LoadAssetAtPath<Font>("Assets/Game/Art/Fonts/BlockCraft.ttf");
        return f != null ? f : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }
}
