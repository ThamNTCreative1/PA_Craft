using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BattleHubEditor
{
    /// <summary>Builds art settings, clips, fighters and (once) the scene from battlehub.json, the data decoded from the reference.</summary>
    public static class BattleHubBuilder
    {
        private const string Root = "Assets/_Playable_/BattleHub";

        [System.Serializable] private class Data { public Rig[] rigs; public Clip[] clips; public Page[] pages; public Spr[] sprites; }
        [System.Serializable] private class Rig { public string name; public Node[] nodes; }
        [System.Serializable] private class Node { public string path, sprite; public float x, y, sx, sy, rz; public int order, active; }
        [System.Serializable] private class Clip { public string name; public int loop; public Curve[] curves; }
        [System.Serializable] private class Curve { public string path, prop; public float[] keys; }
        [System.Serializable] private class Page { public Slot[] slots; }
        [System.Serializable] private class Slot { public float x, y, ix, iy, w, h, scale, rz; public string sprite; }
        [System.Serializable] private class Spr { public string name; public float px, py, ppu; }

        private static Data _data;
        private static TMP_FontAsset _font;
        private static Material _fontMat;
        private static readonly Color32 Gold = new Color32(0xFF, 0xD8, 0x4A, 0xFF);
        private static readonly Vector2 Mid = new Vector2(0.5f, 0.5f), Top = new Vector2(0.5f, 1f);

        private static void Load()
        {
            _data = JsonUtility.FromJson<Data>(File.ReadAllText(Root + "/Editor/battlehub.json"));
            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset");
            _fontMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Playable_/WallPunch/Font/FFFFORWA SDF Outline.mat");
        }

        // ---------------------------------------------------------------- assets

        [MenuItem("Tools/Battle Hub/Import Art and Clips (keeps the scene)")]
        public static void ImportArt()
        {
            Load();
            foreach (Spr s in _data.sprites)
            {
                string path = Root + "/Art/" + s.name + ".png";
                var ti = (TextureImporter)AssetImporter.GetAtPath(path);
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.spritePixelsPerUnit = s.ppu;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.wrapMode = s.name == "khung_grid" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.npotScale = TextureImporterNPOTScale.None;
                var set = new TextureImporterSettings();
                ti.ReadTextureSettings(set);
                set.spriteAlignment = (int)SpriteAlignment.Custom;
                set.spritePivot = new Vector2(s.px, s.py);
                set.spriteMeshType = SpriteMeshType.FullRect;
                ti.SetTextureSettings(set);
                ti.spritePivot = new Vector2(s.px, s.py);
                if (s.name == "btn_green_1") ti.spriteBorder = new Vector4(26, 34, 26, 26);
                ti.SaveAndReimport();
            }

            Directory.CreateDirectory(Root + "/Animation");
            AnimationClip idle = Decoded("idle", "idle", true), receive = Decoded("nhanVuKhi", "receive", false), ready = Decoded("idle2", "ready", true);
            AnimationClip run = Make("run", true, "FrontLeg", 0f, 30f, 0.16f, -30f, 0.32f, 30f, "BackLeg", 0f, -30f, 0.16f, 30f, 0.32f, -30f, "Body", 0f, -5f, 0.16f, -7f, 0.32f, -5f,
                "Front Hand", 0f, 52f, 0.16f, 44f, 0.32f, 52f, "Front Hand/Hand 2", 0f, 92f, 0.32f, 92f, "BackHand", 0f, -30f, 0.16f, 25f, 0.32f, -30f, "BackHand/Hand 2", 0f, 30f, 0.32f, 30f);
            AnimationClip slash = Make("slash", false, "Front Hand", 0f, 52f, 0.12f, 95f, 0.26f, 30f, 0.4f, 24f, "Front Hand/Hand 2", 0f, 92f, 0.12f, 95f, 0.26f, 22f, 0.4f, 14f,
                "Body", 0f, -5f, 0.12f, 5f, 0.26f, -8f, "FrontLeg", 0f, 10f, 0.2f, 24f, "BackLeg", 0f, -10f, 0.2f, -24f, "BackHand", 0f, 10f, 0.2f, -35f);
            AnimationClip shoot = Make("shoot", false, "Front Hand", 0f, 22f, 0.05f, 30f, 0.2f, 22f, "Front Hand/Hand 2", 0f, 68f, 0.05f, 96f, 0.2f, 68f, "Body", 0f, 2f, 0.05f, 6f, 0.2f, 2f,
                "BackHand", 0f, -5f, 0.2f, -5f, "FrontLeg", 0f, 8f, 0.2f, 8f, "BackLeg", 0f, -8f, 0.2f, -8f);

            string cp = Root + "/Animation/Fighter.controller";
            AssetDatabase.DeleteAsset(cp);
            AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(cp);
            foreach (AnimationClip c in new[] { idle, receive, ready, run, slash, shoot }) ctrl.layers[0].stateMachine.AddState(c.name).motion = c;
            AssetDatabase.SaveAssets();
        }

        private static AnimationClip Decoded(string source, string name, bool loop)
        {
            var clip = new AnimationClip { name = name, frameRate = 60f };
            Clip src = System.Array.Find(_data.clips, x => x.name == source);
            foreach (Curve c in src.curves)
            {
                var keys = new Keyframe[c.keys.Length / 4];
                for (int i = 0; i < keys.Length; i++) keys[i] = new Keyframe(c.keys[i * 4], c.keys[i * 4 + 1], c.keys[i * 4 + 2], c.keys[i * 4 + 3]);
                Put(clip, c.path, c.prop, keys);
            }

            return SaveClip(clip, loop);
        }

        /// <summary>path, then time/angle pairs, repeated.</summary>
        private static AnimationClip Make(string name, bool loop, params object[] v)
        {
            var clip = new AnimationClip { name = name, frameRate = 60f };
            for (int i = 0; i < v.Length;)
            {
                string path = (string)v[i++];
                var keys = new List<Keyframe>();
                for (; i < v.Length && v[i] is float; i += 2) keys.Add(new Keyframe((float)v[i], (float)v[i + 1], 0f, 0f));
                Put(clip, path, "localEulerAnglesRaw.z", keys.ToArray());
            }

            return SaveClip(clip, loop);
        }

        private static void Put(AnimationClip clip, string path, string prop, Keyframe[] keys)
        {
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), prop), new AnimationCurve(keys));
            if (!prop.EndsWith("Raw.z")) return;
            float end = keys[keys.Length - 1].time;
            foreach (string axis in new[] { "x", "y" })
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), "localEulerAnglesRaw." + axis), AnimationCurve.Constant(0f, end, 0f));
        }

        private static AnimationClip SaveClip(AnimationClip clip, bool loop)
        {
            AnimationClipSettings s = AnimationUtility.GetAnimationClipSettings(clip);
            s.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, s);
            string path = Root + "/Animation/" + clip.name + ".anim";
            var old = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (old == null)
            {
                AssetDatabase.CreateAsset(clip, path);
                return clip;
            }

            EditorUtility.CopySerialized(clip, old);
            EditorUtility.SetDirty(old);
            return old;
        }

        private static Sprite S(string name) { return AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/" + name + ".png"); }

        // ---------------------------------------------------------------- scene

        [MenuItem("Tools/Battle Hub/Create Scene (overwrites manual layout)")]
        public static void CreateScene()
        {
            Load();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.fog = false;
            var cg = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = cg.AddComponent<Camera>();
            cg.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.231f, 0.243f, 0.275f);
            cam.orthographic = true;
            cam.orthographicSize = 10.67f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 30f;
            cg.transform.position = new Vector3(0f, 5f, -10f);

            Transform world = new GameObject("Field").transform;
            Box(world, "GreenSide", new Vector2(-30f, 20f), new Vector2(60f, 60f), new Color(0.439f, 0.573f, 0.427f), -4);
            Box(world, "RedSide", new Vector2(30f, 20f), new Vector2(60f, 60f), new Color(0.553f, 0.459f, 0.459f), -4);
            var grid = new GameObject("Grid").AddComponent<SpriteRenderer>();
            grid.transform.SetParent(world, false);
            grid.sprite = S("khung_grid");
            grid.drawMode = SpriteDrawMode.Tiled;
            grid.size = new Vector2(1.54f * 40f, 1.54f * 40f);
            grid.sortingOrder = -3;
            Box(world, "GroundEdge", new Vector2(0f, -15f), new Vector2(120f, 30f), new Color(0.519f, 0.519f, 0.519f), -1);
            Box(world, "Ground", new Vector2(0f, -15.6f), new Vector2(120f, 30f), new Color(0.231f, 0.243f, 0.275f), 0);
            GameObject targetG = Target(world, true), targetR = Target(world, false);

            var game = new GameObject("Game");
            var flow = game.AddComponent<GardenRumble.RumbleFlow>();
            BattleHub.HubFx fx = Fx();
            BattleHub.HubFighter green = Fighter(_data.rigs[0], -4f, "Baseball", new Vector3(1.3f, 0.6f)), red = Fighter(_data.rigs[1], 4f, "Pistol", new Vector3(0.505f, 0.17f));
            Ui(game.AddComponent<BattleHub.HubGame>(), flow, fx, cam, green, red, targetG, targetR);
            EditorSceneManager.SaveScene(scene, Root + "/BattleHub.unity");
        }

        private static SpriteRenderer Box(Transform parent, string name, Vector2 at, Vector2 size, Color color, int order)
        {
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.transform.SetParent(parent, false);
            r.transform.localPosition = at;
            r.sprite = S("Square");
            r.transform.localScale = new Vector3(size.x / 2.56f, size.y / 2.56f, 1f) * (256f / 100f / r.sprite.bounds.size.x);
            r.color = color;
            r.sortingOrder = order;
            return r;
        }

        private static GameObject Target(Transform parent, bool left)
        {
            float s = left ? -1f : 1f;
            var g = new GameObject(left ? "GreenTarget" : "RedTarget");
            g.transform.SetParent(parent, false);
            Box(g.transform, "Shade", new Vector2(s * 30f, 30f), new Vector2(60f, 60f), new Color(0.231f, 0.243f, 0.275f, 0.553f), -2);
            Box(g.transform, "Spot", new Vector2(s * 4f, 4.6f), new Vector2(2f, 2f), left ? new Color(0.63f, 1f, 0.6f) : new Color(0.94f, 0.80f, 0.80f), -1);
            g.SetActive(false);
            return g;
        }

        private static BattleHub.HubFighter Fighter(Rig rig, float x, string weaponName, Vector3 tipAt)
        {
            var root = new GameObject(rig.name + "Fighter").transform;
            root.position = new Vector3(x, 0f, 0f);
            Transform squash = new GameObject("Squash").transform;
            squash.SetParent(root, false);
            Transform body = new GameObject("Rig").transform;
            body.SetParent(squash, false);
            body.localPosition = new Vector3(0f, 2.572f, 0f);
            root.localScale = new Vector3(x < 0f ? 1f : -1f, 1f, 1f);
            Transform weapon = null;
            var made = new Dictionary<string, Transform> { { "", body } };
            SpriteRenderer blade = null;
            foreach (Node n in rig.nodes)
            {
                int cut = n.path.LastIndexOf('/');
                var t = new GameObject(n.path.Substring(cut + 1)).transform;
                t.SetParent(made[cut < 0 ? "" : n.path.Substring(0, cut)], false);
                t.localPosition = new Vector3(n.x, n.y, 0f);
                t.localScale = new Vector3(n.sx, n.sy, 1f);
                t.localRotation = Quaternion.Euler(0f, 0f, n.rz);
                made[n.path] = t;
                if (t.name == weaponName) weapon = t;
                if (n.sprite.Length == 0) continue;
                var r = t.gameObject.AddComponent<SpriteRenderer>();
                r.sprite = S(n.sprite);
                r.sortingOrder = n.order * 2;
                if (weapon == null || !t.IsChildOf(weapon)) continue;
                r.sortingOrder++; // in front of the body, behind the hand
                blade = r;
            }

            Transform tip = new GameObject("Tip").transform;
            tip.SetParent(blade.transform, false);
            tip.localPosition = tipAt;
            var anim = body.gameObject.AddComponent<Animator>();
            anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Root + "/Animation/Fighter.controller");
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var f = root.gameObject.AddComponent<BattleHub.HubFighter>();
            Fill(f, "animator", anim, "body", squash, "weapon", weapon.gameObject, "tip", tip);
            return f;
        }

        private static BattleHub.HubFx Fx()
        {
            var go = new GameObject("Fx");
            SpriteRenderer bit = Box(go.transform, "Bit", Vector2.zero, Vector2.one, Color.white, 20);
            var fx = go.AddComponent<BattleHub.HubFx>();
            var so = new SerializedObject(fx);
            so.FindProperty("bitTemplate").objectReferenceValue = bit;
            string[] names = { "click", "drop", "equip", "start", "pistol", "slash", "punch" };
            float[] vol = { 0.8f, 0.8f, 0.8f, 0.7f, 0.5f, 0.7f, 0.9f };
            var clips = new Object[names.Length];
            SerializedProperty v = so.FindProperty("volumes");
            v.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++)
            {
                clips[i] = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/" + names[i] + ".mp3");
                v.GetArrayElementAtIndex(i).floatValue = vol[i];
            }

            Objects(so, "sounds", clips);
            var voices = new Object[4];
            for (int i = 0; i < voices.Length; i++)
            {
                var a = go.AddComponent<AudioSource>();
                a.playOnAwake = false;
                voices[i] = a;
            }

            Objects(so, "voices", voices);
            var music = new GameObject("Music").AddComponent<AudioSource>();
            music.transform.SetParent(go.transform, false);
            music.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/bgm.mp3");
            music.loop = true;
            music.playOnAwake = false;
            music.volume = 0.35f;
            so.FindProperty("music").objectReferenceValue = music;
            so.ApplyModifiedPropertiesWithoutUndo();
            return fx;
        }

        // ---------------------------------------------------------------- UI

        private static void Ui(Component game, Component flow, Component fx, Camera cam, Component green, Component red, GameObject targetG, GameObject targetR)
        {
            var canvasGo = new GameObject("Canvas", typeof(RectTransform)) { layer = 5 };
            canvasGo.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            var c = (RectTransform)canvasGo.transform;

            RectTransform hud = Stretch("Hud", c), safe = Stretch("SafeFrame", hud);
            RectTransform cta = Rect("PlayNow", safe, Vector2.one, new Vector2(-185, -75), new Vector2(320, 112));
            Img(cta, S("btn_green_1"), Color.white, true);
            Text(Inset("Label", cta, 24, 18), "PLAY NOW", 44, Color.white);

            RectTransform score = Rect("Score", safe, Top, new Vector2(0, -250), new Vector2(560, 200));
            TextMeshProUGUI countG = Counter(score, "Green", "green_head", -193), countR = Counter(score, "Red", "red_head", 193);
            RectTransform hint = Rect("Hint", safe, Top, new Vector2(0, -440), new Vector2(880, 110));
            TextMeshProUGUI hintText = Text(hint, "TAP TO CHOOSE", 66, Color.white);

            RectTransform stage = Stretch("Stage", safe);
            stage.anchorMin = new Vector2(0f, 0.25f);
            stage.offsetMax = new Vector2(0f, -170f);
            BattleHub.HubPicker picker = Picker(safe);

            RectTransform battle = Rect("BattleButton", safe, new Vector2(0.5f, 0.6f), Vector2.zero, new Vector2(290, 360));
            Img(Rect("Swords", battle, Mid, new Vector2(0, 40), new Vector2(280, 280)), S("kiem"), Color.white);
            RectTransform plate = Rect("Plate", battle, Mid, new Vector2(0, -130), new Vector2(256, 94));
            Img(plate, S("battle"), Color.white);
            Text(Rect("Label", plate, Mid, new Vector2(0, 6), new Vector2(216, 66)), "BATTLE", 48, Gold);
            RectTransform handSpot = Rect("HandSpot", battle, Mid, new Vector2(95, 125), new Vector2(10, 10));

            Image flash = Img(Stretch("Flash", c), null, new Color(1f, 1f, 1f, 0f));
            RectTransform end = Stretch("EndCard", c);
            Img(end, null, new Color(0.08f, 0.09f, 0.13f, 0.8f));
            RectTransform endPanel = Rect("Panel", end, Mid, Vector2.zero, new Vector2(960, 980));
            Face(endPanel, "Green", "head_28", -245, 2.3f, new Color32(0x70, 0x92, 0x6D, 0xFF));
            Face(endPanel, "Red", "head_30", 245, 2.0f, new Color32(0x8D, 0x75, 0x75, 0xFF));
            Img(Rect("Swords", endPanel, Mid, new Vector2(0, 90), new Vector2(190, 190)), S("kiem"), Color.white);
            Text(Rect("Sub", endPanel, Mid, new Vector2(0, -130), new Vector2(900, 90)), "WHO WILL WIN?", 66, Color.white);
            RectTransform play = Rect("PlayButton", endPanel, Mid, new Vector2(0, -325), new Vector2(620, 190));
            Img(play, S("btn_green_1"), Color.white, true).pixelsPerUnitMultiplier = 0.6f;
            Text(Inset("Label", play, 50, 34), "PLAY NOW", 84, Color.white);

            RectTransform hand = Rect("Hand", Stretch("HandLayer", c), Mid, Vector2.zero, new Vector2(150, 176));
            hand.pivot = new Vector2(0.28f, 0.98f);
            Img(hand, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Texture/UI/icon_hand.png"), Color.white);

            var lay = new SerializedObject(canvasGo.AddComponent<BlockCraft.OrientationLayout>());
            lay.FindProperty("_scaler").objectReferenceValue = scaler;
            lay.FindProperty("_landscapeReference").vector2Value = new Vector2(1920, 1080);
            Objects(lay, "_landscapeLower", score, hint);
            lay.FindProperty("_landscapeLowerOffset").floatValue = 135f; // level with the CTA in landscape
            lay.ApplyModifiedPropertiesWithoutUndo();
            Fill(canvasGo.AddComponent<WallPunch.SafeFrame>(), "_frame", safe);

            Fill(game, "flow", flow, "fx", fx, "picker", picker, "green", green, "red", red, "cam", cam, "canvasRect", c, "stage", stage, "greenTarget", targetG, "redTarget", targetR, "greenSpot", targetG.transform.Find("Spot"), "redSpot", targetR.transform.Find("Spot"),
                "hud", hud.gameObject, "ctaButton", cta, "hint", hintText, "greenCount", countG, "redCount", countR, "battleButton", battle, "battleHandSpot", handSpot, "hand", hand, "flash", flash,
                "endCard", end.gameObject, "endPanel", endPanel, "endButton", play);
            battle.gameObject.SetActive(false);
            flash.gameObject.SetActive(false);
            end.gameObject.SetActive(false);
        }

        private static TextMeshProUGUI Counter(RectTransform parent, string name, string sprite, float x)
        {
            Img(Rect(name + "Head", parent, Mid, new Vector2(x, 30), new Vector2(110, 116)), S(sprite), Color.white);
            return Text(Rect(name + "Count", parent, Mid, new Vector2(x, -62), new Vector2(120, 64)), "0", 50, Color.white);
        }

        private static void Face(RectTransform parent, string name, string sprite, float x, float scale, Color32 color)
        {
            RectTransform tile = Rect(name, parent, Mid, new Vector2(x, 90), new Vector2(320, 307));
            Img(tile, S("tab_pick"), color);
            Sprite s = S(sprite);
            RectTransform face = Rect("Face", tile, Mid, Vector2.zero, s.rect.size * scale);
            Img(face, s, Color.white);
            if (x > 0f) face.localScale = new Vector3(-1f, 1f, 1f);
        }

        private static BattleHub.HubPicker Picker(RectTransform safe)
        {
            // authored at the reference's size (101x97 slots), scaled as a block
            RectTransform bar = Rect("Picker", safe, new Vector2(0.5f, 0.25f), Vector2.zero, new Vector2(830, 260));
            bar.localScale = Vector3.one * 1.27f;
            var pages = new List<GameObject>();
            var slots = new List<Object[]>();
            string[] names = { "Fighters", "Melee", "Guns", "Skins" };
            for (int p = 0; p < 4; p++)
            {
                RectTransform page = Rect(names[p], bar, Mid, new Vector2(0, -92), new Vector2(830, 100));
                Slot[] list = _data.pages[p + 1].slots;
                var made = new Object[list.Length];
                for (int i = 0; i < list.Length; i++) made[i] = Cell(page, list[i], (i - (list.Length - 1) * 0.5f) * 103f, "Slot" + (i + 1) + "_" + list[i].sprite, "tab_2");
                pages.Add(page.gameObject);
                slots.Add(made);
                page.gameObject.SetActive(p == 0);
            }

            var tabs = new Object[4];
            for (int i = 0; i < 4; i++)
            {
                RectTransform t = Cell(bar, _data.pages[0].slots[i], (i - 1.5f) * 102f, "Tab_" + names[i], i == 0 ? "tab_pick" : "tab_2");
                t.anchoredPosition += new Vector2(0f, 7f);
                tabs[i] = t.GetComponent<Image>();
            }

            RectTransform frame = Rect("Frame", bar, Mid, Vector2.zero, new Vector2(101, 97));
            Img(frame, S("tab_2_pick"), Color.white);
            frame.gameObject.SetActive(false);

            var picker = bar.gameObject.AddComponent<BattleHub.HubPicker>();
            var so = new SerializedObject(picker);
            Objects(so, "tabs", tabs);
            SerializedProperty pp = so.FindProperty("pages");
            pp.arraySize = 4;
            for (int i = 0; i < 4; i++)
            {
                SerializedProperty e = pp.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("root").objectReferenceValue = pages[i];
                Fill(e.FindPropertyRelative("slots"), slots[i]);
            }

            so.FindProperty("frame").objectReferenceValue = frame;
            so.FindProperty("tabNormal").objectReferenceValue = S("tab_2");
            so.FindProperty("tabSelected").objectReferenceValue = S("tab_pick");
            so.ApplyModifiedPropertiesWithoutUndo();
            return picker;
        }

        private static RectTransform Cell(RectTransform parent, Slot s, float x, string name, string back)
        {
            RectTransform cell = Rect(name, parent, Mid, new Vector2(x, 0), new Vector2(101, 97));
            Img(cell, S(back), Color.white);
            bool tab = s.y == 0f;
            RectTransform icon = Rect("Icon", cell, Mid, new Vector2(s.ix, tab ? s.iy - 48.6f : s.iy), new Vector2(s.w, s.h) * s.scale);
            icon.localRotation = Quaternion.Euler(0f, 0f, s.rz);
            Img(icon, S(s.sprite), Color.white);
            return cell;
        }

        // ---------------------------------------------------------------- helpers

        private static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var r = (RectTransform)new GameObject(name, typeof(RectTransform)) { layer = 5 }.transform;
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = anchor;
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            return r;
        }

        private static RectTransform Stretch(string name, Transform parent) { return Inset(name, parent, 0, 0); }

        private static RectTransform Inset(string name, Transform parent, float x, float y)
        {
            RectTransform r = Rect(name, parent, Vector2.zero, Vector2.zero, Vector2.zero);
            r.anchorMax = Vector2.one;
            r.offsetMin = new Vector2(x, y);
            r.offsetMax = new Vector2(-x, -y);
            return r;
        }

        private static Image Img(RectTransform r, Sprite s, Color color, bool sliced = false)
        {
            var i = r.gameObject.AddComponent<Image>();
            i.sprite = s;
            i.color = color;
            i.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            i.raycastTarget = false;
            return i;
        }

        private static TextMeshProUGUI Text(RectTransform r, string text, float size, Color color)
        {
            var t = r.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = _font;
            t.fontSharedMaterial = _fontMat;
            t.text = text;
            t.color = color;
            t.enableAutoSizing = true;
            t.fontSizeMin = 16;
            t.fontSizeMax = size;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.raycastTarget = false;
            return t;
        }

        private static void Fill(Object target, params object[] refs)
        {
            var so = new SerializedObject(target);
            for (int i = 0; i < refs.Length; i += 2) so.FindProperty((string)refs[i]).objectReferenceValue = (Object)refs[i + 1];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Objects(SerializedObject so, string name, params Object[] items) { Fill(so.FindProperty(name), items); }

        private static void Fill(SerializedProperty list, Object[] items)
        {
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
