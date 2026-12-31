using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GardenRumbleEditor
{
    /// <summary>1 vs 1 version: role screen + duel on the playground map. Uses the existing pixel cast, nothing is redrawn.</summary>
    public static partial class GardenRumbleBuilder
    {
        private static readonly string[] DuelPlants = { "DenChuong", "GocLi", "NaMan", "NamBua" };
        private static readonly string[] DuelGhouls = { "MaVuon", "MaThung", "MaTho", "MaDa" };
        private static readonly Color32 Gold = new Color32(0xFF, 0xD8, 0x4A, 0xFF);

        [MenuItem("Tools/Garden Rumble/Duel - Create Scene (overwrites manual layout)")]
        public static void CreateDuelScene()
        {
            LoadSprites();
            _iconRoot = Art + "/icon_";
            _bits = new Object[] { Prefab2D("ManhBui"), Prefab2D("ManhLa"), Prefab2D("ManhMa"), Prefab2D("ManhLua") };
            _musicPath = Root + "/Audio/theme2d.wav";
            _uiRoot = Art + "/ui_";
            _panelColor = new Color32(0x23, 0x28, 0x38, 0xFF);
            try { BuildDuelScene(); }
            finally { ResetConfig(); }
        }

        private static void BuildDuelScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.fog = false;
            LoadUiAssets();

            var cg = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = cg.AddComponent<Camera>();
            cg.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0x4A, 0x3B, 0x3F, 0xFF);
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 30f;
            cg.transform.position = new Vector3(0f, 3f, -10f);

            Object[] spectators = BuildDuelMap(new GameObject("World").transform);
            var game = new GameObject("Game");
            var flow = game.AddComponent<GardenRumble.RumbleFlow>();
            var fx = new GameObject("Fx").AddComponent<GardenRumble.RumbleFx>();
            var arena = new GameObject("Arena").AddComponent<GardenRumble.DuelArena>();
            SetupFx(fx);
            SetupArena(arena, fx, spectators);
            SetupDuelUi(game.AddComponent<GardenRumble.DuelGame>(), flow, arena, fx, cam);
            EditorSceneManager.SaveScene(scene, Root + "/GardenDuel.unity");
        }

        /// <summary>Same tiles and props as the playground map, with a clear lane in the middle.</summary>
        private static Object[] BuildDuelMap(Transform world)
        {
            var wall = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/backdrop.png");
            for (int x = -2; x <= 2; x++)
            for (int y = 0; y < 4; y++)
            {
                var w = new GameObject("Wall" + x + y).AddComponent<SpriteRenderer>();
                w.transform.SetParent(world, false);
                w.transform.localPosition = new Vector3(x * 6f, y * 6f + 2f, 0f);
                w.sprite = wall;
            }

            for (int i = -7; i <= 7; i++) SpriteObj("Ground" + (i + 7), world, "Dat", new Vector3(i * 2f, 0f, 0f), 30);
            foreach (float side in new[] { -1f, 1f })
            {
                bool left = side < 0f;
                // lower deck on posts, upper deck above it
                Blocks(world, left ? "KhoiGo" : "KhoiDa", side * 2.5f, 2.75f, 4, 1, 20, 1f);
                foreach (float x in new[] { 1.9f, 3.1f }) Blocks(world, "KhoiCot", side * x, 2.25f, 1, 5, 12, 0.7f);
                Blocks(world, left ? "KhoiRom" : "KhoiKinh", side * 3.2f, 4.75f, 3, 1, 20, 1f);
                foreach (float x in new[] { 2.9f, 3.6f }) Blocks(world, "KhoiCot", side * x, 4.25f, 1, 3, 12, 0.7f);
            }

            Blocks(world, "KhoiDong", 0f, 5.75f, 5, 1, 20, 1f);
            foreach (float x in new[] { -0.75f, 0.75f }) Blocks(world, "KhoiCot", x, 8.75f, 1, 6, 8, 0.55f);
            SpriteObj("Lantern", world, "DenTreo", new Vector3(-2.35f, 0f, 0f), 40);
            SpriteObj("Flowers", world, "ChauHoa", new Vector3(-3.4f, 0f, 0f), 40);
            SpriteObj("Pumpkin", world, "QuaBi", new Vector3(2.45f, 0f, 0f), 40);
            SpriteObj("PumpkinTop", world, "QuaBi", new Vector3(0.4f, 5.75f, 0f), 40);
            SpriteObj("FlowersTop", world, "ChauHoa", new Vector3(-0.5f, 5.75f, 0f), 40);
            SpriteObj("Sign", world, "BienChi", new Vector3(3.6f, 0f, 0f), 40);
            return new Object[] { Spectator(world, "ThongTuyet", new Vector3(-2.15f, 2.75f, 0f), 1f), Spectator(world, "VuaBi", new Vector3(2.35f, 2.75f, 0f), -1f) };
        }

        private static Object Spectator(Transform world, string name, Vector3 at, float side)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(Prefab2D(name));
            go.transform.SetParent(world, false);
            go.transform.localPosition = at;
            go.transform.localScale = new Vector3(side, 1f, 1f);
            return go.GetComponent<GardenRumble.Puppet2D>();
        }

        private static void SetupArena(GardenRumble.DuelArena arena, GardenRumble.RumbleFx fx, Object[] spectators)
        {
            var so = new SerializedObject(arena);
            string[] f = { "release", "length", "height", "width", "speed" };
            FillFighters(so.FindProperty("plants"), DuelPlants, f, new[] { new[] { 0.35f, 0.8f, 1.3f, 0.4f, 0f }, new[] { 0.3f, 0.7f, 1.1f, 0.48f, 0f }, new[] { 0.42f, 0.95f, 1.4f, 0.35f, 0f }, new[] { 0.28f, 0.45f, 1.2f, 0.5f, 0f } },
                new[] { 1, 0, 1, 2 }, new[] { "Giot", null, "Man", null }, new[] { new Vector2(0.4f, 0.75f), Vector2.zero, new Vector2(0.2f, 1.6f), Vector2.zero });
            FillFighters(so.FindProperty("ghouls"), DuelGhouls, f, new[] { new[] { 0.3f, 0.65f, 1.4f, 0.32f, 0.95f }, new[] { 0.3f, 0.65f, 1.4f, 0.38f, 0.85f }, new[] { 0.26f, 0.6f, 1.6f, 0.34f, 1.2f }, new[] { 0.5f, 1.1f, 1.9f, 0.6f, 0.75f } },
                new int[4], new string[4], new Vector2[4]);
            so.FindProperty("ghouls").GetArrayElementAtIndex(1).FindPropertyRelative("shell").boolValue = true;
            so.FindProperty("ghouls").GetArrayElementAtIndex(2).FindPropertyRelative("hopper").boolValue = true;
            Objects(so, "spectators", spectators);
            so.FindProperty("fx").objectReferenceValue = fx;
            so.FindProperty("shadowPrefab").objectReferenceValue = Prefab2D("Bong").GetComponent<SpriteRenderer>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void FillFighters(SerializedProperty list, string[] names, string[] fields, float[][] values, int[] style, string[] shots, Vector2[] muzzle)
        {
            list.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++)
            {
                SerializedProperty e = list.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("prefab").objectReferenceValue = Prefab2D(names[i]).GetComponent<GardenRumble.Puppet2D>();
                e.FindPropertyRelative("icon").objectReferenceValue = Icon(names[i]);
                e.FindPropertyRelative("style").intValue = style[i];
                e.FindPropertyRelative("shot").objectReferenceValue = shots[i] != null ? Prefab2D(shots[i]).GetComponent<SpriteRenderer>() : null;
                e.FindPropertyRelative("muzzle").vector2Value = muzzle[i];
                e.FindPropertyRelative("shell").boolValue = false;
                e.FindPropertyRelative("hopper").boolValue = false;
                for (int k = 0; k < fields.Length; k++) e.FindPropertyRelative(fields[k]).floatValue = values[i][k];
            }
        }

        // ---------------------------------------------------------------- UI

        private static void SetupDuelUi(Component game, GardenRumble.RumbleFlow flow, Component arena, GardenRumble.RumbleFx fx, Camera cam)
        {
            var canvasGo = new GameObject("Canvas", typeof(RectTransform)) { layer = 5 };
            canvasGo.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            var c = (RectTransform)canvasGo.transform;
            Vector2 mid = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f);

            RectTransform hud = Stretch("Hud", c), safe = Stretch("SafeFrame", hud);
            RectTransform cta = Rect("PlayNow", safe, Vector2.one, new Vector2(-190, -75), new Vector2(330, 112));
            Img(cta, UiSprite("btn_green"), Color.white, true);
            Text(Inset("Label", cta, 22, 14), "PLAY NOW", 44, Color.white);
            RectTransform logo = Rect("Title", safe, new Vector2(0f, 1f), new Vector2(350, -75), new Vector2(640, 110));
            Text(logo, GameTitle, 46, Gold).alignment = TextAlignmentOptions.Left;

            RectTransform pick = Stretch("PickScreen", safe);
            RectTransform pickTitle = Rect("PickTitle", pick, top, new Vector2(0, -200), new Vector2(680, 90));
            TextMeshProUGUI pickText = Text(pickTitle, "PICK YOUR HERO", 64, Color.white);
            GardenRumble.DuelPicker portrait = Picker(pick, true), landscape = Picker(pick, false);

            RectTransform fight = Stretch("FightScreen", safe);
            RectTransform stageP = Stretch("StagePortrait", fight), stageL = Stretch("StageLandscape", fight);
            stageP.offsetMin = new Vector2(0, 520);
            stageP.offsetMax = new Vector2(0, -420);
            stageL.offsetMin = new Vector2(250, 330);
            stageL.offsetMax = new Vector2(-250, -200);
            RectTransform bars = Rect("Bars", fight, top, new Vector2(0, -245), new Vector2(920, 150));
            Image faceP, faceG;
            RectTransform fillP = HealthBar(bars, true, out faceP), fillG = HealthBar(bars, false, out faceG);
            Text(Rect("Versus", bars, mid, Vector2.zero, new Vector2(130, 90)), "VS", 64, Gold);
            RectTransform tap = Rect("TapText", fight, new Vector2(0.5f, 0f), new Vector2(0, 90), new Vector2(900, 100));
            Text(tap, "TAP TO ATTACK!", 72, Color.white);
            RectTransform spotP = Rect("BannerSpotPortrait", fight, new Vector2(0.5f, 0.62f), Vector2.zero, new Vector2(900, 260)), spotL = Rect("BannerSpotLandscape", fight, new Vector2(0.5f, 0f), new Vector2(0, 150), new Vector2(900, 260));
            RectTransform banner = Rect("Banner", spotP, mid, Vector2.zero, new Vector2(900, 260));
            RectTransform plate = Rect("Plate", banner, mid, Vector2.zero, new Vector2(860, 230));
            Img(plate, UiSprite("slot_selected"), Color.white, true);
            TextMeshProUGUI bannerText = Text(Rect("Label", banner, mid, Vector2.zero, new Vector2(740, 170)), "START!", 150, Gold);

            RectTransform end = Stretch("EndCard", c);
            Img(end, null, new Color(0.10f, 0.06f, 0.16f, 0.78f));
            RectTransform endPanel = Rect("Panel", end, mid, Vector2.zero, new Vector2(960, 980));
            Text(Rect("Logo", endPanel, mid, new Vector2(0, 380), new Vector2(900, 170)), GameTitle, 76, Gold);
            TextMeshProUGUI endTitle = Text(Rect("Result", endPanel, mid, new Vector2(0, 215), new Vector2(900, 130)), "YOU WIN!", 110, Color.white);
            Image endP = EndFace(endPanel, "Hero", -210), endG = EndFace(endPanel, "Rival", 210);
            Text(Rect("Versus", endPanel, mid, new Vector2(0, 0), new Vector2(140, 100)), "VS", 72, Gold);
            Text(Rect("Sub", endPanel, mid, new Vector2(0, -190), new Vector2(900, 70)), "MORE FIGHTERS ARE WAITING!", 46, Color.white);
            RectTransform play = Rect("PlayButton", endPanel, mid, new Vector2(0, -340), new Vector2(620, 190));
            Img(play, UiSprite("btn_green"), Color.white, true);
            Text(Inset("Label", play, 40, 26), "PLAY NOW", 84, Color.white);

            RectTransform hand = Rect("Hand", Stretch("HandLayer", c), mid, Vector2.zero, new Vector2(150, 176));
            hand.pivot = new Vector2(0.28f, 0.98f);
            Img(hand, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Texture/UI/icon_hand.png"), Color.white);

            var lay = new SerializedObject(canvasGo.AddComponent<BlockCraft.OrientationLayout>());
            lay.FindProperty("_scaler").objectReferenceValue = scaler;
            lay.FindProperty("_landscapeReference").vector2Value = new Vector2(1920, 1080);
            Objects(lay, "_portraitOnly", portrait.gameObject, logo.gameObject);
            Objects(lay, "_landscapeOnly", landscape.gameObject);
            Objects(lay, "_landscapeLower", pickTitle, bars);
            lay.FindProperty("_landscapeLowerOffset").floatValue = 130f; // no logo row above them in landscape
            lay.ApplyModifiedPropertiesWithoutUndo();
            var sf = new SerializedObject(canvasGo.AddComponent<WallPunch.SafeFrame>());
            sf.FindProperty("_frame").objectReferenceValue = safe;
            sf.ApplyModifiedPropertiesWithoutUndo();

            var so = new SerializedObject(game);
            object[] refs =
            {
                "flow", flow, "arena", arena, "fx", fx, "cam", cam, "canvasRect", c, "portrait", portrait, "landscape", landscape, "pickScreen", pick.gameObject, "pickTitle", pickText,
                "fightScreen", fight.gameObject, "fightStagePortrait", stageP, "fightStageLandscape", stageL, "plantFace", faceP, "ghoulFace", faceG, "plantBar", fillP, "ghoulBar", fillG,
                "tapText", tap.gameObject, "banner", banner, "bannerSpotPortrait", spotP, "bannerSpotLandscape", spotL, "bannerText", bannerText, "hud", hud.gameObject, "ctaButton", cta, "hand", hand, "endCard", end.gameObject, "endPanel", endPanel,
                "endButton", play, "endTitle", endTitle, "endPlantFace", endP, "endGhoulFace", endG,
            };
            for (int i = 0; i < refs.Length; i += 2) so.FindProperty((string)refs[i]).objectReferenceValue = (Object)refs[i + 1];
            so.ApplyModifiedPropertiesWithoutUndo();
            fight.gameObject.SetActive(false);
            end.gameObject.SetActive(false);
            landscape.gameObject.SetActive(false);
        }

        private static GardenRumble.DuelPicker Picker(RectTransform parent, bool portrait)
        {
            RectTransform root = Stretch(portrait ? "PickerPortrait" : "PickerLandscape", parent);
            Vector2 bottom = new Vector2(0.5f, 0f);
            RectTransform heroes = Rect("Heroes", root, portrait ? new Vector2(0.5f, 1f) : new Vector2(0f, 0.5f), portrait ? new Vector2(0, -505) : new Vector2(260, -30), new Vector2(500, 500));
            RectTransform rivals = Rect("Rivals", root, portrait ? bottom : new Vector2(1f, 0.5f), portrait ? new Vector2(0, 345) : new Vector2(-260, -30), portrait ? new Vector2(980, 260) : new Vector2(500, 500));
            Img(heroes, UiSprite("slot"), Color.white, true);
            Img(rivals, UiSprite("slot"), Color.white, true);
            Object[] a = new Object[4], b = new Object[4];
            Vector2 mid = new Vector2(0.5f, 0.5f);
            for (int i = 0; i < 4; i++)
            {
                Vector2 grid = new Vector2(-109 + i % 2 * 218, 109 - i / 2 * 218);
                a[i] = Slot(heroes, DuelPlants[i], mid, grid, 210, UiSprite(i == 0 ? "slot_selected" : "slot"));
                b[i] = Slot(rivals, DuelGhouls[i], mid, portrait ? new Vector2(-339 + i * 226, 0) : grid, 210, UiSprite(i == 0 ? "slot_selected" : "slot"));
            }

            RectTransform select = Rect("SelectButton", root, bottom, new Vector2(0, portrait ? 110 : 120), new Vector2(portrait ? 540 : 480, 160));
            Img(select, UiSprite("btn_green"), Color.white, true);
            Text(Inset("Label", select, 40, 26), "SELECT", 76, Color.white);
            RectTransform stage = Stretch("Stage", root);
            stage.offsetMin = portrait ? new Vector2(40, 500) : new Vector2(530, 290);
            stage.offsetMax = portrait ? new Vector2(-40, -790) : new Vector2(-530, -170);

            var picker = root.gameObject.AddComponent<GardenRumble.DuelPicker>();
            var so = new SerializedObject(picker);
            Objects(so, "plantSlots", a);
            Objects(so, "ghoulSlots", b);
            so.FindProperty("selectButton").objectReferenceValue = select;
            so.FindProperty("stage").objectReferenceValue = stage;
            so.FindProperty("normalSprite").objectReferenceValue = UiSprite("slot");
            so.FindProperty("selectedSprite").objectReferenceValue = UiSprite("slot_selected");
            so.ApplyModifiedPropertiesWithoutUndo();
            return picker;
        }

        private static RectTransform HealthBar(RectTransform parent, bool hero, out Image face)
        {
            float s = hero ? -1f : 1f;
            Vector2 mid = new Vector2(0.5f, 0.5f);
            RectTransform back = Rect(hero ? "HeroBar" : "RivalBar", parent, mid, new Vector2(s * 200, 0), new Vector2(260, 56));
            Img(back, null, new Color32(0x1A, 0x16, 0x22, 0xFF));
            RectTransform fill = Inset("Fill", back, 8, 8);
            fill.pivot = new Vector2(hero ? 0f : 1f, 0.5f);
            fill.offsetMin = new Vector2(8, 8);
            fill.offsetMax = new Vector2(-8, -8);
            Img(fill, null, hero ? new Color32(0x4F, 0xD1, 0x65, 0xFF) : new Color32(0xF2, 0x65, 0x4E, 0xFF));
            face = Slot(parent, hero ? DuelPlants[0] : DuelGhouls[0], mid, new Vector2(s * 392, 0), 136, UiSprite("slot")).transform.GetChild(0).GetComponent<Image>();
            return fill;
        }

        private static Image EndFace(RectTransform parent, string name, float x)
        {
            Image frame = Slot(parent, name == "Hero" ? DuelPlants[0] : DuelGhouls[0], new Vector2(0.5f, 0.5f), new Vector2(x, 0), 250, UiSprite(name == "Hero" ? "slot_selected" : "slot"));
            frame.name = name;
            return frame.transform.GetChild(0).GetComponent<Image>();
        }
    }
}
