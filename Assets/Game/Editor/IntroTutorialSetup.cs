using System.Collections.Generic;
using CherryGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Card mở đầu (bo góc bằng material UIRounded) + tutorial bàn tay + font pixel + SFX đặt khối.
/// Menu: Tools/Cherry Map/Setup Intro Card + Tutorial (cũng được gọi cuối LunaSetup).
/// </summary>
public static class IntroTutorialSetup
{
    const string Art = "Assets/Game/Art";
    const string FontPath = Art + "/Fonts/BlockCraft.ttf";
    const string HousePath = Art + "/UI/house_target.png";
    const string HandPath = Art + "/UI/hand_pointer.png";
    const string ShaderPath = Art + "/Shaders/UIRounded.shader";

    static readonly Vector2 CardSize = new Vector2(560, 570);

    [MenuItem("Tools/Cherry Map/Setup Intro Card + Tutorial")]
    public static void SetupMenu()
    {
        Setup();
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    public static void Setup()
    {
        ImportSettings();
        var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        var house = AssetDatabase.LoadAssetAtPath<Sprite>(HousePath);
        var handSprite = AssetDatabase.LoadAssetAtPath<Sprite>(HandPath);
        var ctaSprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/UI/cta_button.png");
        var white = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/UI/white.png");

        var gameUI = GameObject.Find("GameUI");
        var hotbar = Object.FindFirstObjectByType<Hotbar>();
        var player = GameObject.Find("Player");
        var placer = player.GetComponent<BlockPlacer>();
        var cam = Object.FindFirstObjectByType<ThirdPersonCamera>();
        var luna = Object.FindFirstObjectByType<LunaController>();

        // ---------- âm thanh
        var oldAudio = GameObject.Find("GameAudio"); if (oldAudio) Object.DestroyImmediate(oldAudio);
        var audioGo = new GameObject("GameAudio");
        var src = audioGo.AddComponent<AudioSource>(); src.playOnAwake = false; src.spatialBlend = 0f;
        var ga = audioGo.AddComponent<GameAudio>();
        ga.source = src;
        ga.placeClips = new[] { Clip("place_block"), Clip("place_block_2") };
        ga.clickClip = Clip("ui_click");

        // ---------- vật phẩm: tên tiếng Anh + âm riêng cho kính
        if (hotbar != null)
        {
            foreach (var it in hotbar.items)
            {
                if (it == null) continue;
                string n = it.name;
                if (n == "cherry_planks") it.displayName = "Cherry Planks";
                else if (n == "cherry_door") it.displayName = "Cherry Door";
                else if (n == "glass") { it.displayName = "Glass"; it.placeSound = Clip("place_glass"); }
                else if (n == "cherry_slab") it.displayName = "Cherry Slab";
                else if (n == "white_block") it.displayName = "White Block";
                EditorUtility.SetDirty(it);
            }
            hotbar.selected = -1; // bắt đầu tay không
            EditorUtility.SetDirty(hotbar);
        }

        // ---------- CTA nhỏ chuyển sang góc trên trái (góc phải dành cho card thu nhỏ)
        var igCta = gameUI.transform.Find("InGameCTA") as RectTransform;
        if (igCta != null) { igCta.anchorMin = igCta.anchorMax = new Vector2(0, 1); igCta.anchoredPosition = new Vector2(190, -80); }
        var pbLabel = gameUI.transform.Find("PlaceButton/Label");
        if (pbLabel) pbLabel.GetComponent<Text>().text = "PLACE";

        // ---------- material bo góc
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
        var cardMat = RoundedMat("UI_RoundedCard", shader, CardSize, 44f, 10f, Color.white);
        var shadowMat = RoundedMat("UI_RoundedShadow", shader, CardSize, 48f, 0f, Color.white);

        // ---------- Intro canvas
        Kill("IntroUI");
        var intro = NewCanvas("IntroUI", 40);
        var dim = Img("Dim", intro, white, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Stretch(dim.rectTransform); dim.color = new Color(0.05f, 0.02f, 0.06f, 0.6f);

        var content = MakeRect("Content", intro, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1600, 1000));
        var cg = content.gameObject.AddComponent<CanvasGroup>();
        var title = Label("Title", content, "Let's complete this house!", 64, Color.white, font, new Vector2(0, 375), new Vector2(1500, 100));
        AddOutline(title, new Color(0.45f, 0.12f, 0.3f, 1f), 4);
        var ready = Img("ReadyButton", content, ctaSprite, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -410), new Vector2(440, 140));
        var readyBtn = ready.gameObject.AddComponent<Button>(); readyBtn.transition = Selectable.Transition.None;
        var readyLabel = Label("Label", ready.rectTransform, "READY!", 64, Color.white, font, new Vector2(0, -4), new Vector2(440, 100));
        AddOutline(readyLabel, new Color(0.1f, 0.3f, 0.05f, 1f), 4);
        ready.gameObject.AddComponent<PulseScale>();

        var cardRoot = MakeRect("Card", intro, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), CardSize);
        var shadow = Img("Shadow", cardRoot, white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(10, -14), CardSize);
        shadow.material = shadowMat; shadow.color = new Color(0, 0, 0, 0.45f); shadow.raycastTarget = false;
        var pic = Img("Picture", cardRoot, house, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, CardSize);
        pic.material = cardMat;
        var cardBtn = cardRoot.gameObject.AddComponent<Button>(); cardBtn.transition = Selectable.Transition.None; cardBtn.targetGraphic = pic;
        cardBtn.interactable = false;

        var slot = MakeRect("MinimizedSlot", intro, new Vector2(1, 1), new Vector2(0.5f, 0.5f), new Vector2(-105, -108), new Vector2(150, 153));

        var ic = intro.gameObject.AddComponent<IntroCard>();
        ic.card = cardRoot; ic.minimizedSlot = slot; ic.content = cg; ic.dim = dim;
        ic.readyButton = readyBtn; ic.cardButton = cardBtn; ic.titleLabel = title; ic.readyLabel = readyLabel;
        ic.luna = luna;

        // ---------- Tutorial canvas
        Kill("TutorialUI");
        var tutCanvas = NewCanvas("TutorialUI", 30);
        var tg = MakeRect("Group", tutCanvas, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero); Stretch(tg);
        var tGroup = tg.gameObject.AddComponent<CanvasGroup>(); tGroup.blocksRaycasts = false; tGroup.interactable = false;
        var hint = Label("Hint", tg, "", 54, Color.white, font, new Vector2(0, 0), new Vector2(1600, 90));
        hint.rectTransform.anchorMin = hint.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        hint.rectTransform.anchoredPosition = new Vector2(0, -230);
        AddOutline(hint, new Color(0, 0, 0, 0.85f), 4);
        var hand = Img("Hand", tg, handSprite, new Vector2(0.5f, 0.5f), new Vector2(0.44f, 0.97f), Vector2.zero, new Vector2(112, 119));
        hand.raycastTarget = false;
        var tut = tg.gameObject.AddComponent<Tutorial>();
        tut.hand = hand.rectTransform; tut.handImage = hand; tut.hintLabel = hint; tut.group = tGroup;
        tut.hotbar = hotbar; tut.firstSlot = hotbar != null && hotbar.slots.Length > 0 ? hotbar.slots[0] : null;
        tut.joystick = gameUI.transform.Find("MoveJoystick") as RectTransform;
        tut.placeButton = gameUI.transform.Find("PlaceButton") as RectTransform;
        tut.cam = cam; tut.player = player.transform; tut.placer = placer;
        ic.tutorial = tut;

        // ---------- endcard ẩn luôn intro/tutorial
        if (luna != null)
        {
            var hide = new List<GameObject>();
            if (luna.hideOnEnd != null) foreach (var g in luna.hideOnEnd) if (g != null && g.name != "IntroUI" && g.name != "TutorialUI") hide.Add(g);
            hide.Add(intro.gameObject); hide.Add(tutCanvas.gameObject);
            luna.hideOnEnd = hide.ToArray();
            luna.startTimerAfterReady = true;
            EditorUtility.SetDirty(luna);
        }

        // ---------- đổi toàn bộ chữ sang font pixel
        int n2 = 0;
        if (font != null)
            foreach (var t in Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { t.font = font; EditorUtility.SetDirty(t); n2++; }
        Debug.Log("[IntroTutorialSetup] Xong. Đổi font cho " + n2 + " Text.");
        ResponsiveSetup.Setup();
        TextStyleSetup.Apply();
    }

    // ===================================================================== helpers
    static void ImportSettings()
    {
        var fi = AssetImporter.GetAtPath(FontPath) as TrueTypeFontImporter;
        if (fi != null) { fi.fontRenderingMode = FontRenderingMode.HintedRaster; fi.fontSize = 32; fi.SaveAndReimport(); }

        var hi = AssetImporter.GetAtPath(HousePath) as TextureImporter;
        if (hi != null)
        {
            hi.textureType = TextureImporterType.Sprite; hi.spriteImportMode = SpriteImportMode.Single;
            hi.mipmapEnabled = false; hi.filterMode = FilterMode.Bilinear; hi.wrapMode = TextureWrapMode.Clamp;
            hi.npotScale = TextureImporterNPOTScale.None; hi.maxTextureSize = 1024;
            hi.SaveAndReimport();
        }
        var ha = AssetImporter.GetAtPath(HandPath) as TextureImporter;
        if (ha != null)
        {
            ha.textureType = TextureImporterType.Sprite; ha.spriteImportMode = SpriteImportMode.Single;
            ha.mipmapEnabled = false; ha.filterMode = FilterMode.Point; ha.alphaIsTransparency = true;
            ha.npotScale = TextureImporterNPOTScale.None; ha.textureCompression = TextureImporterCompression.Uncompressed;
            var st = new TextureImporterSettings(); ha.ReadTextureSettings(st);
            st.spriteAlignment = (int)SpriteAlignment.Custom; st.spritePivot = new Vector2(0.44f, 0.97f);
            ha.SetTextureSettings(st);
            ha.SaveAndReimport();
        }
        foreach (var name in new[] { "place_block", "place_block_2", "place_glass", "ui_click" })
        {
            var ai = AssetImporter.GetAtPath(Art + "/Audio/" + name + ".wav") as AudioImporter;
            if (ai == null) continue;
            ai.forceToMono = true;
            var s = ai.defaultSampleSettings; s.loadType = AudioClipLoadType.DecompressOnLoad; ai.defaultSampleSettings = s;
            ai.SaveAndReimport();
        }
    }

    static AudioClip Clip(string name) { return AssetDatabase.LoadAssetAtPath<AudioClip>(Art + "/Audio/" + name + ".wav"); }

    static Material RoundedMat(string name, Shader shader, Vector2 size, float radius, float border, Color borderColor)
    {
        string path = Art + "/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
        m.shader = shader;
        m.SetVector("_RectSize", new Vector4(size.x, size.y, 0, 0));
        m.SetFloat("_Radius", radius);
        m.SetFloat("_BorderWidth", border);
        m.SetColor("_BorderColor", borderColor);
        EditorUtility.SetDirty(m);
        return m;
    }

    static void Kill(string name) { var o = GameObject.Find(name); if (o) Object.DestroyImmediate(o); }

    static RectTransform NewCanvas(string name, int order)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order;
        var sc = go.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return (RectTransform)go.transform;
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
        var img = rt.gameObject.AddComponent<Image>(); img.sprite = s; return img;
    }

    static void Stretch(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }

    static Text Label(string name, Transform parent, string text, int size, Color color, Font font, Vector2 pos, Vector2 box)
    {
        var rt = MakeRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, box);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text; t.fontSize = size; t.color = color;
        t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    static void AddOutline(Text t, Color c, float d)
    {
        var o = t.gameObject.AddComponent<Outline>(); o.effectColor = c; o.effectDistance = new Vector2(d, -d);
    }
}
