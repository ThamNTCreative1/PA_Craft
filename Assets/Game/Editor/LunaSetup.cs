using System.Collections.Generic;
using System.IO;
using CherryGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Thêm nút Đặt khối + tâm ngắm + khung viền ô đặt, và LunaController (endcard, CTA, block bay, BGM) vào scene.
/// Menu: Tools/Cherry Map/Setup Place Button + Luna Controller (cũng được gọi cuối Setup Gameplay).
/// </summary>
public static class LunaSetup
{
    const string UiDir = "Assets/Game/Art/UI";
    const string MatDir = "Assets/Game/Art/Materials";
    const string MeshDir = "Assets/Game/Art/Meshes";

    [MenuItem("Tools/Cherry Map/Setup Place Button + Luna Controller")]
    public static void SetupMenu()
    {
        var player = GameObject.Find("Player");
        var hb = Object.FindFirstObjectByType<Hotbar>();
        if (player == null || hb == null) { Debug.LogError("[LunaSetup] Chạy Setup Gameplay trước."); return; }
        var list = new List<ItemDefinition>();
        foreach (var it in hb.items) if (it != null) list.Add(it);
        Setup(player, list.ToArray());
        var mapRoot = GameObject.Find("CherryBlossomMap");
        var world = mapRoot ? mapRoot.GetComponent<VoxelWorld>() : null;
        if (world != null && (world.staticSolids == null || world.staticSolids.Length == 0))
        {
            GameplaySetup.BakeTrees(mapRoot.transform, world);
            EditorUtility.SetDirty(world);
        }
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(player.scene);
        EditorSceneManager.SaveScene(player.scene);
    }

    public static void Setup(GameObject player, ItemDefinition[] items)
    {
        Directory.CreateDirectory(UiDir);
        foreach (var it in items)
        {
            if (it == null) continue;
            string n = it.name.ToLower();
            it.placeable = true;
            it.shape = n.Contains("door") ? PlaceShape.Door : n.Contains("slab") ? PlaceShape.Slab : PlaceShape.Cube;
            EditorUtility.SetDirty(it);
        }

        var sp = BuildSprites();
        var gameUI = GameObject.Find("GameUI");
        var hotbar = Object.FindFirstObjectByType<Hotbar>();
        var world = Object.FindFirstObjectByType<VoxelWorld>();
        var mapRoot = world != null ? world.transform : null;

        // ---------- khung viền ô sẽ đặt
        var oldOutline = GameObject.Find("PlaceOutline"); if (oldOutline) Object.DestroyImmediate(oldOutline);
        var outline = new GameObject("PlaceOutline");
        outline.AddComponent<MeshFilter>().sharedMesh = OutlineMesh();
        var omr = outline.AddComponent<MeshRenderer>();
        omr.sharedMaterial = OutlineMaterial();
        omr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; omr.receiveShadows = false;
        outline.SetActive(false);

        // ---------- nơi chứa khối đã đặt
        var oldPlaced = GameObject.Find("PlacedBlocks"); if (oldPlaced) Object.DestroyImmediate(oldPlaced);
        var placedRoot = new GameObject("PlacedBlocks");
        if (mapRoot != null) placedRoot.transform.SetParent(mapRoot, false);

        // ---------- BlockPlacer
        var placer = player.GetComponent<BlockPlacer>(); if (!placer) placer = player.AddComponent<BlockPlacer>();
        placer.cam = Camera.main; placer.world = world; placer.hotbar = hotbar;
        placer.character = player.GetComponent<BlockCharacter>(); placer.player = player.transform;
        placer.outline = outline.transform; placer.placedRoot = placedRoot.transform;

        // ---------- UI gameplay: tâm ngắm + nút đặt + CTA nhỏ
        foreach (var n in new[] { "Crosshair", "PlaceButton", "InGameCTA" }) { var o = gameUI.transform.Find(n); if (o) Object.DestroyImmediate(o.gameObject); }
        var cross = Img("Crosshair", gameUI.transform, sp["crosshair"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48, 48));
        cross.raycastTarget = false;

        var pbBg = Img("PlaceButton", gameUI.transform, sp["place_bg"], new Vector2(1, 0), new Vector2(0.5f, 0.5f), new Vector2(-230, 260), new Vector2(230, 230));
        var pbIcon = Img("Icon", pbBg.rectTransform, null, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(120, 120));
        pbIcon.raycastTarget = false; pbIcon.preserveAspect = true;
        var pbLabel = Label("Label", pbBg.rectTransform, "PLACE", 30, Color.white, new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(200, 40));
        pbLabel.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.8f);
        var pb = pbBg.gameObject.AddComponent<PlaceButton>();
        pb.placer = placer; pb.hotbar = hotbar; pb.icon = pbIcon; pb.background = pbBg;

        var igCta = Img("InGameCTA", gameUI.transform, sp["cta"], new Vector2(1, 1), new Vector2(0.5f, 0.5f), new Vector2(-190, -80), new Vector2(300, 96));
        var igBtn = igCta.gameObject.AddComponent<Button>(); igBtn.transition = Selectable.Transition.None;
        var igLabel = Label("Label", igCta.rectTransform, "PLAY NOW", 38, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, -22), new Vector2(300, 60));
        igLabel.gameObject.AddComponent<Outline>().effectColor = new Color(0.1f, 0.3f, 0.05f, 1f);

        // ---------- End card canvas
        var oldEc = GameObject.Find("EndCardUI"); if (oldEc) Object.DestroyImmediate(oldEc);
        var ecCanvasGo = new GameObject("EndCardUI", typeof(RectTransform));
        var ecCanvas = ecCanvasGo.AddComponent<Canvas>(); ecCanvas.renderMode = RenderMode.ScreenSpaceOverlay; ecCanvas.sortingOrder = 50;
        var sc = ecCanvasGo.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;
        ecCanvasGo.AddComponent<GraphicRaycaster>();

        var root = MakeRect("EndCard", ecCanvasGo.transform, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero); Stretch(root);
        var group = root.gameObject.AddComponent<CanvasGroup>();
        var bg = Img("Background", root, sp["white"], Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero); Stretch(bg.rectTransform);
        bg.color = new Color(0.08f, 0.02f, 0.08f, 0.62f);
        var bgBtn = bg.gameObject.AddComponent<Button>(); bgBtn.transition = Selectable.Transition.None;

        var title = Label("Title", root, "BUILD YOUR DREAM WORLD!", 96, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, 170), new Vector2(1700, 140));
        title.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        var tOut = title.gameObject.AddComponent<Outline>(); tOut.effectColor = new Color(0.55f, 0.15f, 0.35f, 1f); tOut.effectDistance = new Vector2(5, -5);
        var tSh = title.gameObject.AddComponent<Shadow>(); tSh.effectColor = new Color(0, 0, 0, 0.6f); tSh.effectDistance = new Vector2(8, -8);


        var cta = Img("CTA", root, sp["cta"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -170), new Vector2(600, 190));
        var ctaBtn = cta.gameObject.AddComponent<Button>(); ctaBtn.transition = Selectable.Transition.None;
        var ctaLabel = Label("Label", cta.rectTransform, "PLAY NOW", 84, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, -46), new Vector2(600, 110));
        var cOut = ctaLabel.gameObject.AddComponent<Outline>(); cOut.effectColor = new Color(0.1f, 0.3f, 0.05f, 1f); cOut.effectDistance = new Vector2(4, -4);
        root.gameObject.SetActive(false);

        // ---------- LunaController
        var oldLc = GameObject.Find("LunaController"); if (oldLc) Object.DestroyImmediate(oldLc);
        var lcGo = new GameObject("LunaController");
        var audio = lcGo.AddComponent<AudioSource>(); audio.playOnAwake = false; audio.loop = true; audio.spatialBlend = 0f;
        var lc = lcGo.AddComponent<LunaController>();
        lc.bgmSource = audio;
        lc.endCardRoot = root.gameObject; lc.endCardGroup = group;
        lc.titleLabel = title; lc.ctaLabel = ctaLabel; lc.ctaButton = ctaBtn; lc.backgroundButton = bgBtn;
        lc.ctaRect = cta.rectTransform;
        lc.inGameCta = igBtn; lc.inGameCtaLabel = igLabel;
        lc.placer = placer; lc.playerController = player.GetComponent<ThirdPersonController>();
        var hide = new List<GameObject>();
        foreach (var n in new[] { "MoveJoystick", "HUD", "PlaceButton", "Crosshair" }) { var t = gameUI.transform.Find(n); if (t) hide.Add(t.gameObject); }
        hide.Add(outline);
        lc.hideOnEnd = hide.ToArray();

        Debug.Log("[LunaSetup] Đã thêm nút Đặt khối, tâm ngắm, endcard và LunaController.");
        IntroTutorialSetup.Setup();
    }

    // ===================================================================== assets
    static Mesh OutlineMesh()
    {
        string path = MeshDir + "/PlaceOutline.asset";
        var b = new BlockMeshBuilder();
        float h = 0.505f, w = 0.018f;
        System.Func<BoxFace, Rect?> full = f => new Rect(0, 0, 1, 1);
        // 12 cạnh của khối
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            {
                b.Box(new Vector3(-h, sy * h - w, sx * h - w), new Vector3(h, sy * h + w, sx * h + w), full); // song song X
                b.Box(new Vector3(sx * h - w, -h, sy * h - w), new Vector3(sx * h + w, h, sy * h + w), full); // song song Y
                b.Box(new Vector3(sx * h - w, sy * h - w, -h), new Vector3(sx * h + w, sy * h + w, h), full); // song song Z
            }
        var m = b.ToMesh("PlaceOutline");
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null) { existing.Clear(); EditorUtility.CopySerialized(m, existing); Object.DestroyImmediate(m); return existing; }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static Material OutlineMaterial()
    {
        string path = MatDir + "/PlaceOutline.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Sprites/Default")); AssetDatabase.CreateAsset(m, path); }
        m.shader = Shader.Find("Sprites/Default"); // unlit + trong suốt theo alpha của màu
        m.color = new Color(0.55f, 0.55f, 0.55f, 0.55f); // xám, trong hơn
        m.renderQueue = 3000;
        EditorUtility.SetDirty(m);
        return m;
    }

    static Dictionary<string, Sprite> BuildSprites()
    {
        var paths = new Dictionary<string, string>();
        // tâm ngắm kiểu Minecraft (dấu + trắng viền tối)
        {
            var t = NewTex(15, 15, new Color(0, 0, 0, 0));
            for (int i = 0; i < 15; i++)
            {
                SetPx(t, 7, i, Color.white); SetPx(t, i, 7, Color.white);
            }
            var dark = new Color(0, 0, 0, 0.55f);
            for (int i = 0; i < 15; i++)
            {
                if (t.GetPixel(6, i).a == 0) SetPx(t, 6, i, dark);
                if (t.GetPixel(8, i).a == 0) SetPx(t, 8, i, dark);
                if (t.GetPixel(i, 6).a == 0) SetPx(t, i, 6, dark);
                if (t.GetPixel(i, 8).a == 0) SetPx(t, i, 8, dark);
            }
            paths["crosshair"] = Save(t, UiDir + "/crosshair.png", true);
        }
        // nền nút đặt: tròn tối + viền trắng
        {
            int s = 256; var t = NewTex(s, s, new Color(0, 0, 0, 0)); float r = s * 0.5f - 2f, c = s * 0.5f;
            for (int y = 0; y < s; y++) for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(c, c));
                    float e = Mathf.Clamp01(r - d + 0.5f); if (e <= 0) continue;
                    Color col = d > r - 12f ? new Color(1, 1, 1, 0.9f) : new Color(0.12f, 0.12f, 0.12f, 0.55f);
                    col.a *= e; t.SetPixel(x, y, col);
                }
            paths["place_bg"] = Save(t, UiDir + "/place_button.png", true, false);
        }
        // nút CTA kiểu pixel Minecraft (xanh lá)
        {
            int w = 60, h = 19; var t = NewTex(w, h, new Color(0, 0, 0, 0));
            Color border = new Color32(20, 30, 15, 255), hi = new Color32(150, 230, 90, 255), body = new Color32(92, 181, 49, 255), lo = new Color32(46, 122, 22, 255);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    bool edge = x == 0 || y == 0 || x == w - 1 || y == h - 1;
                    bool corner = (x == 0 || x == w - 1) && (y == 0 || y == h - 1);
                    if (corner) continue;
                    Color c = edge ? border : (y == 1 || x == 1) ? hi : (y >= h - 3 || x == w - 2) ? lo : body;
                    SetPx(t, x, y, c);
                }
            paths["cta"] = Save(t, UiDir + "/cta_button.png", true);
        }
        {
            var t = NewTex(4, 4, Color.white);
            paths["white"] = Save(t, UiDir + "/white.png", true);
        }
        var result = new Dictionary<string, Sprite>();
        foreach (var kv in paths) result[kv.Key] = AssetDatabase.LoadAssetAtPath<Sprite>(kv.Value);
        return result;
    }

    static Texture2D NewTex(int w, int h, Color fill)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var px = new Color[w * h]; for (int i = 0; i < px.Length; i++) px[i] = fill; t.SetPixels(px); return t;
    }
    static void SetPx(Texture2D t, int x, int y, Color c) { t.SetPixel(x, t.height - 1 - y, c); }

    static string Save(Texture2D t, string path, bool sprite, bool point = true)
    {
        t.Apply(); File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single;
        imp.filterMode = point ? FilterMode.Point : FilterMode.Bilinear; imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true; imp.wrapMode = TextureWrapMode.Clamp; imp.npotScale = TextureImporterNPOTScale.None;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();
        return path;
    }

    // ===================================================================== UI helpers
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
        var img = rt.gameObject.AddComponent<Image>(); img.sprite = s; return img;
    }
    static void Stretch(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }
    static Text Label(string name, Transform parent, string text, int size, Color color, Vector2 anchor, Vector2 pos, Vector2 box)
    {
        var rt = MakeRect(name, parent, anchor, new Vector2(0.5f, 0), pos, box);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = GameFont();
        t.text = text; t.fontSize = size; t.fontStyle = FontStyle.Bold; t.color = color;
        t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    /// <summary>Font pixel kiểu Minecraft của dự án (fallback font mặc định nếu thiếu).</summary>
    public static Font GameFont()
    {
        var f = AssetDatabase.LoadAssetAtPath<Font>("Assets/Game/Art/Fonts/BlockCraft.ttf");
        return f != null ? f : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }
}
