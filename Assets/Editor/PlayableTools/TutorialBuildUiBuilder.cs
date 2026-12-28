#if UNITY_EDITOR
// Dựng UI + gắn tham chiếu cho scene CBBW2_TutorialBuildCat và cbbw2_v30 (chỉ chạy trong Editor).
// Menu: Tools/Playable/Build Tutorial UI. Chạy lại sẽ dựng lại toàn bộ UI của scene này.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace PlayableTools
{
    public static class TutorialBuildUiBuilder
    {
        const string UiDir = "Assets/_Playable_/TutorialBuildCat/UI/tbc_";
        const string ScenePath = "Assets/_Playable_/Scenes/CBBW2_TutorialBuildCat.unity";
        const float SlotStep = 117f;
        static readonly string[] Items = { "pink", "door", "tulip", "white", "glass" };   // 5 ô của ảnh items, đúng thứ tự hotbar
        const string BlueUi = "Assets/_Playable_/TutorialBuildHouse/UI/tbh_";
        static bool blue;                                                   // đang dựng cho cbbw2_v30
        static readonly Color Cyan = new Color(0f, 0.88f, 1f, 1f);          // viền chọn của game
        static Font font;
        static readonly List<OrientationLayout.Entry> layout = new List<OrientationLayout.Entry>();

        [MenuItem("Tools/Playable/Build Tutorial UI", false, 41)]
        public static void BuildMenu() { Debug.Log("[TutorialUI] " + Build()); }

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            blue = scene.path == CatHouseBuilder.BlueScene;
            if (!blue && scene.path != ScenePath) return "Mở scene " + ScenePath + " trước.";
            font = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Playable_/Fonts/FFFFORWA.TTF");
            layout.Clear();
            ImportSprites();

            var gm = GameObject.Find("GameManager");
            var canvas = GameObject.Find("Canvas");
            var player = GameObject.Find("Player");
            RemoveOldFlow(gm, canvas, player);

            // ---- world
            var config = Get<TutorialBuildConfig>(gm);
            var flow = Get<TutorialBuildFlow>(gm);
            var camera = Get<CatCamera>(gm);
            var hero = Get<HeroMover>(player);
            var walker = player.GetComponent<CharacterWalker>();
            var cam = Camera.main;
            camera.cam = cam; camera.hero = player.transform; camera.introOffset = new Vector3(2.3f, 1.55f, -4.4f);
            hero.walker = walker; hero.cam = cam; hero.minXZ = new Vector2(27f, -27f); hero.maxXZ = new Vector2(46f, -9f);
            player.transform.SetPositionAndRotation(new Vector3(37f, -7.4f, -25f), Quaternion.Euler(0, 160, 0));
            var skin = blue ? CatHouseBuilder.BlueSkin() : CatHouseBuilder.Mat("TBC_HeroSkin", "Oak_Leaves", "tbc_hero_skin");
            foreach (var r in player.GetComponentsInChildren<MeshRenderer>(true)) r.sharedMaterial = skin;
            var pc = gm.GetComponent<PlayableConfig>();
            pc.npcMinRadius = 3f; pc.npcMaxRadius = 7f;
            flow.idleHint = 6f;
            if (config.freeText == "Finish the cat house!") config.freeText = "Build anything you like!";
            if (blue) { config.pickText = "Choose the blue block"; }
            if (config.bgm == null) config.bgm = pc.bgmClip;
            flow.config = config; flow.cam = cam; flow.catCamera = camera; flow.hero = hero; flow.heroWalker = walker;
            flow.npcs = GameObject.Find("NPCs").GetComponentsInChildren<NpcWander>(true);
            foreach (var n in flow.npcs) { n.gameObject.SetActive(true); n.enabled = true; n.player = player.transform; n.view = cam.transform; n.coneAngle = 85f; EditorUtility.SetDirty(n); }
            var bgm = gm.GetComponent<AudioSource>(); bgm.playOnAwake = false; bgm.volume = pc.bgmVolume; bgm.loop = true;
            flow.bgm = bgm;
            flow.placeFx = GameObject.Find("FX_Place").GetComponent<ParticleSystem>();
            flow.finishFx = GameObject.Find("FX_TreeBurst").GetComponent<ParticleSystem>();
            flow.finishFx.transform.position = new Vector3(34.5f, -1f, -20.5f);
            flow.ghostMaterial = Ghost();
            var house = GameObject.Find(blue ? "BlueHouse" : "CatHouse");
            house.transform.Find("Missing").gameObject.SetActive(true);
            flow.spots = house.GetComponentsInChildren<BuildSpot>(true);

            // ---- UI
            var root = (RectTransform)canvas.transform;
            var hud = Full("HUD", root); flow.hud = hud.gameObject;
            var tap = Full("TapCatcher", hud); Img(tap, null, new Color(0, 0, 0, 0), true);
            flow.tapCatcher = tap.gameObject.AddComponent<TapCatcher>();

            // HUD theo GamePanel.prefab của game (chỉ trang trí, không bắt chạm)
            var pf = Rect("Profile", hud, new Vector2(0, 1), Vector2.zero, Vector2.zero); Both(pf, new Vector2(20, -20), 0.92f, new Vector2(25, -25), 1f);
            var pframe = Rect("Frame", pf, V(0), new Vector2(275, -65), new Vector2(310, 110)); Slice(pframe, "g_frame_tokken", Color.white, false, 0.75f);
            Label("Name", pf, V(0), new Vector2(290, -42), new Vector2(230, 40), "Player", 23, TextAnchor.MiddleLeft);
            var xp = Rect("Xp", pf, V(0), new Vector2(295, -89), new Vector2(230, 31)); Slice(xp, "g_round", new Color(0.28f, 0.27f, 0.46f), false, 2f);
            var fill = Rect("Fill", xp, new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(116, 27)); Slice(fill, "g_round", new Color(0.92f, 0.78f, 0.25f), false, 2f);
            Img(Rect("Cup", xp, new Vector2(0, 0.5f), Vector2.zero, new Vector2(49, 46)), "g_icon_avatar_cup", Color.white, false);
            Label("Progress", xp, V(0.5f), new Vector2(6, 0), new Vector2(160, 30), "50/100", 16, TextAnchor.MiddleCenter);
            var av = Rect("Avatar", pf, V(0), new Vector2(72, -65), new Vector2(145, 145)); Img(av, "g_frame_avatar", Color.white, false);
            Img(Rect("Face", av, V(0.5f), new Vector2(0, 1), new Vector2(104, 104)), "avatar", Color.white, false);
            Label("Level", av, new Vector2(0.5f, 0), new Vector2(0, 16), new Vector2(120, 30), "Lv 10", 23, TextAnchor.MiddleCenter);

            var cur = Rect("Currency", hud, V(1), Vector2.zero, Vector2.zero); Both(cur, new Vector2(-15, -20), 0.92f, new Vector2(-25, -25), 1f);
            for (int i = 0; i < 2; i++)
            {
                var c = Rect(i == 0 ? "Coin" : "Gem", cur, V(0), new Vector2(-312 + i * 217, -34), new Vector2(180, 44)); Slice(c, "g_frame_tokken", Color.white, false, 1f);
                Img(Rect("Icon", c, new Vector2(0, 0.5f), Vector2.zero, new Vector2(57, 57)), i == 0 ? "g_icon_gold" : "g_icon_gem", Color.white, false);
                Img(Rect("Plus", c, new Vector2(1, 0.5f), new Vector2(-20, 0), new Vector2(25, 24)), "g_icon_plus", Color.white, false);
                Label("Amount", c, V(0.5f), new Vector2(0, 0), new Vector2(110, 40), i == 0 ? "1000" : "100", 23, TextAnchor.MiddleCenter);
            }
            Features("LeftFeatures", hud, 0, new[] { "Map", "Camera", "Mission" }, new[] { "g_icon_map", "g_icon_cam", "g_icon_misson" }, new[] { new Vector2(75, 69), new Vector2(76, 55), new Vector2(80, 96) });
            Features("RightFeatures", hud, 1, new[] { "Setting", "Mounts", "Build" }, new[] { "g_icon_setting", "g_icon_riding", "g_icon_build" }, new[] { new Vector2(77, 77), new Vector2(104, 88), new Vector2(84, 81) });

            var joy = Rect("Joystick", hud, Vector2.zero, Vector2.zero, new Vector2(271, 272)); Img(joy, "g_joystick_frame", Color.white, true);
            Both(joy, new Vector2(200, 480), 1f, new Vector2(256, 256), 1f);
            var knob = Rect("Knob", joy, V(0.5f), Vector2.zero, new Vector2(149, 149)); Img(knob, "g_joystick_handle", Color.white, false);
            var vj = joy.gameObject.AddComponent<VirtualJoystick>(); vj.background = joy; vj.knob = knob; hero.joystick = vj;
            var jump = Rect("Jump", hud, new Vector2(1, 0), Vector2.zero, new Vector2(226, 228)); Img(jump, "g_btn_jump", Color.white, true);
            Both(jump, new Vector2(-170, 480), 0.95f, new Vector2(-190, 220), 1f);
            flow.jumpButton = Btn(jump);

            var bar5 = Rect("Hotbar", hud, new Vector2(0.5f, 0), Vector2.zero, new Vector2(732, 137)); Slice(bar5, "g_frame_inventory", Color.white, false, 1f);
            Both(bar5, new Vector2(0, 170), 1.28f, new Vector2(0, 78), 1f);
            flow.slotButtons = new Button[5]; flow.slotIcons = new Image[5]; flow.slotCounts = new Text[5];
            for (int i = 0; i < 5; i++)
            {
                var s = Rect("Slot_" + (blue ? CatHouseBuilder.SlotNames[i] : ((BlockType)i).ToString()), bar5, V(0.5f), new Vector2((i - 2.5f) * SlotStep, 0), new Vector2(107, 107));
                Img(s, "g_frame_hot_bar", Color.white, true); flow.slotButtons[i] = Btn(s);
                flow.slotIcons[i] = Img(Rect("Icon", s, V(0.5f), Vector2.zero, new Vector2(80, 80)), Items[i], Color.white, false);
                flow.slotIcons[i].gameObject.SetActive(false);
                flow.slotCounts[i] = Label("Count", s, new Vector2(0.5f, 0), new Vector2(0, 18), new Vector2(97, 40), "", 25, TextAnchor.MiddleCenter);
            }
            flow.selectFrame = Rect("Select", bar5, V(0.5f), Vector2.zero, new Vector2(113, 113)); Slice(flow.selectFrame, "g_outline", Cyan, false, 1f);

            var dim = Full("Dim", hud); Img(dim, "blank", new Color(0, 0, 0, 0.62f), true); flow.dim = dim.gameObject;
            var dotsRoot = Rect("DotsRoot", hud, new Vector2(0.5f, 0), Vector2.zero, new Vector2(SlotStep * 6, 124));
            Both(dotsRoot, new Vector2(0, 170), 1.28f, new Vector2(0, 78), 1f);
            var dots = Rect("Dots", dotsRoot, V(0.5f), new Vector2(2.5f * SlotStep, 0), new Vector2(107, 107)); Img(dots, "g_btn_inventory", Color.white, true); flow.dotsButton = Btn(dots);

            flow.panel = Panel(root);

            var guide = Full("Guide", root); flow.uiLayer = guide;
            flow.arrow = Rect("Arrow", guide, V(0.5f), Vector2.zero, new Vector2(80, 90)); flow.arrow.pivot = new Vector2(0.5f, 0); Img(flow.arrow, "arrow", Color.white, false);
            flow.flyIcon = Rect("FlyIcon", guide, V(0.5f), Vector2.zero, new Vector2(100, 100)); Img(flow.flyIcon, "pink", Color.white, false);
            flow.hint = Label("Hint", guide, new Vector2(0.5f, 1), Vector2.zero, new Vector2(1060, 90), "Tap to open the inventory", 46, TextAnchor.MiddleCenter);
            Both(flow.hint.rectTransform, new Vector2(0, -330), 1f, new Vector2(0, -84), 1.05f);
            flow.hand = Rect("Hand", guide, V(0.5f), Vector2.zero, new Vector2(131, 154)); flow.hand.pivot = new Vector2(0.22f, 0.97f); Img(flow.hand, "hand", Color.white, false);

            var end = Full("EndCard", root); flow.endCard = end.gameObject;
            var shade = Rect("Shade", end, V(0.5f), Vector2.zero, new Vector2(4000, 160)); Img(shade, "blank", new Color(0.05f, 0.08f, 0.25f, 0.55f), false);
            shade.anchorMin = shade.anchorMax = new Vector2(0.5f, 1);
            Both(shade, new Vector2(0, -285), 1f, new Vector2(0, -92), 1f);
            flow.endTitle = Label("Title", end, new Vector2(0.5f, 1), Vector2.zero, new Vector2(1070, 100), "What will you build next?", 54, TextAnchor.MiddleCenter);
            Both(flow.endTitle.rectTransform, new Vector2(0, -285), 1f, new Vector2(0, -92), 1.25f);
            var btnRoot = Rect("ButtonRoot", end, new Vector2(0.5f, 0), Vector2.zero, new Vector2(520, 160));
            Both(btnRoot, new Vector2(0, 265), 1.15f, new Vector2(0, 150), 1f);
            flow.endButton = Rect("PlayNow", btnRoot, V(0.5f), Vector2.zero, new Vector2(480, 150)); Slice(flow.endButton, "g_button_green_light", Color.white, false, 0.45f);
            flow.endButtonText = Label("Text", flow.endButton, V(0.5f), new Vector2(0, 6), new Vector2(500, 120), "Play Now", 56, TextAnchor.MiddleCenter);

            flow.cta = root.Find("CtaOverlay").GetComponent<CtaOverlay>(); flow.cta.transform.SetAsLastSibling();

            canvas.GetComponent<OrientationLayout>().entries = layout.ToArray();
            canvas.GetComponent<Canvas>().enabled = true;
            foreach (var c in new Component[] { gm.transform, player.transform, canvas.transform }) foreach (var m in c.GetComponents<MonoBehaviour>()) EditorUtility.SetDirty(m);
            EditorSceneManager.MarkSceneDirty(scene);

            var missing = new List<string>();
            foreach (var m in new MonoBehaviour[] { flow, camera, hero, flow.panel, config })
            {
                var it = new SerializedObject(m).GetIterator();
                while (it.NextVisible(true)) if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue == null) missing.Add(m.GetType().Name + "." + it.propertyPath);
            }
            return "xong, " + flow.spots.Length + " spot, thiếu tham chiếu: " + (missing.Count == 0 ? "không" : string.Join(", ", missing));
        }

        // Cột nút hai bên màn hình (Map / Camera / Mission, Setting / Mounts / Build)
        static void Features(string name, RectTransform hud, int side, string[] labels, string[] icons, Vector2[] sizes)
        {
            float x = side == 0 ? 87 : -87;
            var root = Rect(name, hud, new Vector2(side, 1), Vector2.zero, Vector2.zero); Both(root, new Vector2(x * 0.8f, -175), 0.86f, new Vector2(x, -195), 1f);
            for (int i = 0; i < labels.Length; i++)
            {
                var b = Rect(labels[i], root, V(0), new Vector2(0, -55 - i * 127), new Vector2(105, 105)); Img(b, "g_btn_ingame", Color.white, false);
                Img(Rect("Icon", b, V(0.5f), Vector2.zero, sizes[i]), icons[i], Color.white, false);
                Label("Text", b, new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(150, 40), labels[i], 21, TextAnchor.MiddleCenter);
            }
        }

        // Theo InventoryMenuPanel.prefab của game: khung 1270x750, cột tab trái, lưới 6 cột, tab Inventory / Crafting bên phải
        static InventoryPanel Panel(RectTransform root)
        {
            var full = Full("InventoryPanel", root); Img(full, "blank", new Color(0.16f, 0.13f, 0.13f, 0.5f), true);
            var panel = full.gameObject.AddComponent<InventoryPanel>();
            var holder = Rect("WindowRoot", full, V(0.5f), Vector2.zero, new Vector2(1270, 750));
            Both(holder, new Vector2(-48, 60), 0.67f, new Vector2(-70, 0), 1f);
            var win = Rect("Window", holder, V(0.5f), Vector2.zero, new Vector2(1270, 750)); Slice(win, "g_frame_popup", Color.white, true, 1f);
            panel.window = win;

            Label("Title", win, new Vector2(0.5f, 1), new Vector2(0, -78), new Vector2(500, 100), "Colored", 60, TextAnchor.MiddleCenter);
            var close = Rect("Close", win, V(1), new Vector2(-65, -65), new Vector2(100, 100)); Img(close, null, new Color(1, 1, 1, 0), true); panel.closeButton = Btn(close);
            Img(Rect("Icon", close, V(0.5f), Vector2.zero, new Vector2(68, 66)), "g_icon_close", Color.white, false);
            SideTab(win, "Inventory", "g_icon_inventory", 152, 1f); SideTab(win, "Crafting", "g_icon_crafting", -17, 0.82f);

            var body = Rect("Body", win, V(0.5f), new Vector2(0, -60), new Vector2(1120, 480)); Slice(body, "g_frame_popup_inner", Color.white, false, 1f);
            var tabCol = Rect("Tabs", body, new Vector2(0, 0.5f), new Vector2(95, 0), new Vector2(190, 480)); Slice(tabCol, "g_round", new Color(0.13f, 0.13f, 0.18f), false, 1f);
            tabCol.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            string[] tabs = { "g_icon_base_2", "g_icon_base_3", "g_icon_base_1", "g_icon_special", "g_icon_pet" };   // Building, Colored, Nature, Special, Animal
            for (int i = 0; i < tabs.Length; i++)
            {
                bool on = i == 1;
                var t = Rect("Tab_" + i, tabCol, new Vector2(0.5f, 1), new Vector2(0, -62.5f - i * 125), new Vector2(190, 122));
                Img(t, "blank", on ? new Color(0.624f, 0.812f, 0.996f) : new Color(0.373f, 0.365f, 0.545f), false);
                Img(Rect("Icon", t, V(0.5f), Vector2.zero, new Vector2(80, 80)), tabs[i], on ? Color.white : new Color(0.62f, 0.62f, 0.68f), false).preserveAspect = true;
                var bd = Rect("Counter", t, V(0.5f), new Vector2(38, 32), new Vector2(40, 40)); Img(bd, "g_bagde", Color.white, false);
                Plain("Text", bd, V(0.5f), Vector2.zero, new Vector2(40, 30), "99+", 13);
            }

            const int cols = 6; const float step = 150f;
            float w = cols * step + 16, h = 480;
            var view = Rect("Viewport", body, new Vector2(1, 0.5f), new Vector2(-w * 0.5f - 7, 0), new Vector2(w, h));
            Img(view, "blank", Color.white, true);
            view.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var cells = Sheet("blocks");
            int rows = Mathf.CeilToInt(cells.Length / (float)cols);
            var content = Rect("Content", view, new Vector2(0.5f, 1), Vector2.zero, new Vector2(w, rows * step + 16)); content.pivot = new Vector2(0.5f, 1);
            panel.cells = new Button[cells.Length]; panel.pinkIndex = blue ? 27 : 31;       // wool x16, concrete x16 -> light_blue / pink_concrete
            for (int i = 0; i < cells.Length; i++)
            {
                var c = Rect("Cell_" + i, content, new Vector2(0, 1), new Vector2(8 + (i % cols + 0.5f) * step, -8 - (i / cols + 0.5f) * step), Vector2.one * 139);
                Img(c, "g_frame_inventory", Color.white, true); panel.cells[i] = Btn(c);
                var im = Img(Rect("Icon", c, V(0.5f), Vector2.zero, new Vector2(100, 100)), null, Color.white, false); im.sprite = cells[i];
                Plain("Amount", c, new Vector2(0.5f, 0), new Vector2(0, 24), new Vector2(110, 40), "99", 23);
            }
            panel.pinkFrame = Rect("PinkFrame", panel.cells[panel.pinkIndex].transform, V(0.5f), Vector2.zero, Vector2.one * 143); Slice(panel.pinkFrame, "g_outline", Cyan, false, 0.6667f);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = view; sr.horizontal = false; sr.vertical = true; sr.movementType = ScrollRect.MovementType.Clamped; sr.scrollSensitivity = 30;
            panel.scroll = sr; panel.viewport = view; panel.content = content;
            return panel;
        }

        static void SideTab(RectTransform win, string label, string icon, float y, float scale)
        {
            var t = Rect("SideTab_" + label, win, new Vector2(1, 0.5f), new Vector2(86.5f * scale - 16f, y), new Vector2(173, 156)); t.localScale = Vector3.one * scale;
            Slice(t, "g_inventory_tab", scale < 1f ? new Color(0.75f, 0.75f, 0.8f) : Color.white, false, 1f);
            Img(Rect("Icon", t, V(0.5f), new Vector2(-3, 13), new Vector2(85, 82)), icon, Color.white, false).preserveAspect = true;
            Label("Text", t, V(0.5f), new Vector2(-6, -46), new Vector2(190, 40), label, 20, TextAnchor.MiddleCenter);
        }

        // Scene này không dùng luồng chọn màu: gỡ để Luna không gom ảnh / prefab của nó
        static void RemoveOldFlow(GameObject gm, GameObject canvas, GameObject player)
        {
            Kill(gm.GetComponent<LunaController>()); Kill(gm.GetComponent<GameFlow>()); Kill(gm.GetComponent<IntroSequence>());
            Kill(gm.GetComponent<TreeRecolor>()); Kill(gm.GetComponent<BlockPlacer>()); Kill(player.GetComponent<ThirdPersonController>());
            foreach (var n in new[] { "GameplayUI", "ColorChoiceUI", "Flash", "HUD", "InventoryPanel", "Guide", "EndCard" })
            { var t = canvas.transform.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
            foreach (var r in EditorSceneManager.GetActiveScene().GetRootGameObjects())
                if (r.name == "BlockPreview" || r.name == "PlacedBlocks" || r.name == "CameraPoses") Object.DestroyImmediate(r);
        }

        static void Kill(Component c) { if (c != null) Object.DestroyImmediate(c); }
        static T Get<T>(GameObject g) where T : Component { var c = g.GetComponent<T>(); return c != null ? c : g.AddComponent<T>(); }

        // ------------------------------------------------------------------ helper UI

        static Vector2 V(float v) { return new Vector2(v, v); }

        static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)); var r = (RectTransform)go.transform;
            r.SetParent(parent, false); r.anchorMin = r.anchorMax = anchor; r.pivot = V(0.5f); r.sizeDelta = size; r.anchoredPosition = pos; return r;
        }

        static RectTransform Full(string name, Transform parent)
        {
            var r = Rect(name, parent, Vector2.zero, Vector2.zero, Vector2.zero); r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; return r;
        }

        static void Both(RectTransform t, Vector2 portrait, float pScale, Vector2 landscape, float lScale)
        {
            layout.Add(new OrientationLayout.Entry { target = t, portraitPos = portrait, portraitScale = pScale, landscapePos = landscape, landscapeScale = lScale });
            t.anchoredPosition = landscape; t.localScale = Vector3.one * lScale;
        }

        static Image Img(RectTransform r, string sprite, Color c, bool ray)
        {
            var i = r.gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = ray;
            if (sprite != null) i.sprite = Sprite(sprite);
            return i;
        }

        static Image Slice(RectTransform r, string sprite, Color c, bool ray, float ppu)
        {
            var i = Img(r, sprite, c, ray); i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = ppu; return i;
        }

        // Chữ nhỏ không viền (nhiều ô, viền sẽ nhân số Text lên)
        static void Plain(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string text, int fs)
        {
            var t = Rect(name, parent, anchor, pos, size).gameObject.AddComponent<Text>();
            t.font = font; t.fontSize = fs; t.text = text; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        }

        static Button Btn(RectTransform r) { var b = r.gameObject.AddComponent<Button>(); var n = b.navigation; n.mode = Navigation.Mode.None; b.navigation = n; return b; }

        static Text Label(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string text, int fs, TextAnchor align)
        {
            var r = Rect(name, parent, anchor, pos, size); var t = r.gameObject.AddComponent<Text>();
            t.font = font; t.fontSize = fs; t.text = text; t.alignment = align; t.color = Color.white; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            var b = r.gameObject.AddComponent<TextBorder>(); b.size = Mathf.Max(2f, fs * 0.075f); b.eightDirections = fs > 30; b.color = new Color(0.08f, 0.1f, 0.22f, 1f);
            return t;
        }

        // ------------------------------------------------------------------ asset

        static Sprite Sprite(string n)
        {
            if (Items.Contains(n)) return Sheet("items")[System.Array.IndexOf(Items, n)];
            return AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + n + ".png");
        }

        static Sprite[] Sheet(string n)
        {
            return AssetDatabase.LoadAllAssetsAtPath((blue ? BlueUi : UiDir) + n + ".png").OfType<Sprite>().OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();
        }

        static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
        {
            { "g_frame_popup", Vector4.one * 40 }, { "g_frame_popup_inner", Vector4.one * 20 }, { "g_outline", Vector4.one * 16 },
            { "g_frame_tokken", Vector4.one * 10 }, { "g_frame_inventory", Vector4.one * 20 }, { "g_inventory_tab", new Vector4(8, 40, 40, 40) },
            { "g_button_green_light", new Vector4(12, 20, 12, 12) }, { "g_round", Vector4.one * 16 },
        };

        static void ImportSprites()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_Playable_/TutorialBuildCat/UI", "Assets/_Playable_/TutorialBuildHouse/UI" }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var imp = (TextureImporter)AssetImporter.GetAtPath(p);
                if (imp.textureType == TextureImporterType.Sprite && imp.userData == "tbc2") continue;
                string n = System.IO.Path.GetFileNameWithoutExtension(p).Substring(4);
                imp.textureType = TextureImporterType.Sprite; imp.mipmapEnabled = false; imp.alphaIsTransparency = true;
                imp.textureCompression = TextureImporterCompression.Uncompressed; imp.wrapMode = TextureWrapMode.Clamp;
                bool pixel = new[] { "blocks", "items", "arrow", "avatar", "blank" }.Contains(n);
                imp.filterMode = pixel ? FilterMode.Point : FilterMode.Bilinear;
                imp.spriteImportMode = SpriteImportMode.Single;
                var st = new TextureImporterSettings(); imp.ReadTextureSettings(st); st.spriteMeshType = SpriteMeshType.FullRect; imp.SetTextureSettings(st);
                Vector4 border; if (Borders.TryGetValue(n, out border)) imp.spriteBorder = border;   // viền 9-slice lấy từ .meta của game
                if (n == "blocks" || n == "items")
                {
                    int cols = n == "blocks" ? 9 : 5, rows = n == "blocks" ? 8 : 1, count = n == "blocks" ? 66 : 5;
                    imp.spriteImportMode = SpriteImportMode.Multiple;
                    var list = new List<SpriteMetaData>();
                    for (int i = 0; i < count; i++)
                        list.Add(new SpriteMetaData { name = System.IO.Path.GetFileNameWithoutExtension(p) + "_" + i, rect = new Rect(i % cols * 64, (rows - 1 - i / cols) * 64, 64, 64), alignment = 0, pivot = V(0.5f) });
#pragma warning disable 618
                    imp.spritesheet = list.ToArray();
#pragma warning restore 618
                }
                imp.userData = "tbc2";
                imp.SaveAndReimport();
            }
        }

        static Material Ghost()
        {
            const string path = "Assets/_Playable_/TutorialBuildCat/Materials/TBC_Ghost.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Particles/Standard Unlit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetFloat("_Mode", 2); m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_BlendOp", 0); m.SetFloat("_SrcBlend", 5); m.SetFloat("_DstBlend", 10); m.SetFloat("_ZWrite", 0); m.SetFloat("_Cull", 2);
            m.EnableKeyword("_ALPHABLEND_ON"); m.renderQueue = 3000;
            m.color = new Color(0.45f, 1f, 0.4f, 0.55f);
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
#endif
