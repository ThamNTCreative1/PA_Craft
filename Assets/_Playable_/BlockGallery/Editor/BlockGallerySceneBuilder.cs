using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BlockGallery.EditorTools
{
    /// <summary>
    /// Builds Assets/_Playable_/BlockGallery/BlockGallery.unity (gallery → choose a building → tap paint bombs).
    /// Run once to create the scene; after hand edits, patch the scene instead of rebuilding.
    /// </summary>
    public static class BlockGallerySceneBuilder
    {
        private const string Root = "Assets/_Playable_/BlockGallery";
        private const string ScenePath = Root + "/BlockGallery.unity";
        private const string FontAssetPath = "Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset";
        private const string FontMaterialPath = Root + "/Font/FFFFORWA SDF Outline.mat";
        private const string HandPath = "Assets/Texture/UI/icon_hand.png";
        // fingertip of icon_hand.png (109x128, pointing up)
        private static readonly Vector2 HandPivot = new Vector2(0.28f, 0.98f);
        private const int MaskSize = 32;

        // gallery order (as in the reference gallery)
        private static readonly string[] Buildings =
        {
            "big_ben", "pisa_tower", "red_bridge", "lighthouse", "ship", "sphere_station", "desert_temple",
            "playground", "parthenon", "castle", "windmill", "ruins_garden", "palace", "colosseum",
        };

        private const int SpotCount = 24;
        private const int FxCount = 5;
        private static readonly Color OutlineColor = new Color32(22, 44, 66, 255);

        private static TMPro.TMP_FontAsset _font;
        private static Material _fontMat;

        [MenuItem("Tools/Block Gallery/Build Scene")]
        public static void Build()
        {
            if (File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog("Block Gallery", "Rebuild BlockGallery.unity? Manual scene edits will be lost.", "Rebuild", "Cancel"))
                return;
            BuildNoPrompt();
        }

        public static void BuildNoPrompt()
        {
            ConfigureImports();
            _font = MakeFontAsset();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.fog = false;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Color.white;

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(14, 120, 140, 255);
            cam.orthographic = true;
            cam.cullingMask = 0;
            camGo.AddComponent<AudioListener>();

            var gameGo = new GameObject("Game");
            var flow = gameGo.AddComponent<GalleryPlayableFlow>();
            var game = gameGo.AddComponent<GalleryGame>();
            var sfx = gameGo.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            var music = MakeMusic(gameGo.transform);

            // ---------------------------------------------------------------- canvas
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;
            var canvasRect = (RectTransform)canvasGo.transform;

            var bg = Rect("Background", canvasRect, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2600, 2400));
            Img(bg, Spr("UI/background.png"), Color.white);

            // gallery
            var gallery = Stretch("Gallery", canvasRect);
            var content = Rect("Content", gallery, new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 1f));
            var cells = new List<RectTransform>();
            var grey = new List<Sprite>();
            var color = new List<Sprite>();
            var masks = new List<string>();
            for (int i = 0; i < Buildings.Length; i++)
            {
                var cell = Rect("Cell_" + Buildings[i], content, new Vector2(0.5f, 1f), new Vector2(0, -300 - i * 520), new Vector2(480, 480));
                Img(cell, Spr("UI/gallery_frame.png"), Color.white, true);
                var thumb = Stretch("Thumb", cell, 34f);
                var g = Spr("Grey/" + Buildings[i] + ".png");
                var ti = Img(thumb, g, Color.white);
                ti.preserveAspect = true;
                cells.Add(cell);
                grey.Add(g);
                color.Add(Spr("Color/" + Buildings[i] + ".png"));
                masks.Add(OpaqueMask(Root + "/Art/Grey/" + Buildings[i] + ".png"));
            }

            var dimRt = Stretch("Dim", canvasRect);
            var dim = Img(dimRt, null, new Color(0f, 0f, 0f, 0f));

            // popup
            var popup = Stretch("Popup", canvasRect);
            var panelScaler = Rect("PanelScaler", popup, new Vector2(0.5f, 0f), new Vector2(0, -40), new Vector2(1020, 1400), new Vector2(0.5f, 0f));
            var panel = Stretch("Panel", panelScaler);
            Img(panel, Spr("UI/popup_panel.png"), Color.white, true);
            var picture = Rect("Picture", panel, new Vector2(0.5f, 0f), new Vector2(0, 900), new Vector2(860, 860));
            var pictureGrey = Img(Stretch("Grey", picture), grey[0], Color.white);
            var spotsRoot = Stretch("Spots", picture);
            var spots = new List<RectTransform>();
            var spotColors = new List<Image>();
            for (int i = 0; i < SpotCount; i++)
            {
                var spot = Rect("Spot_" + i, spotsRoot, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                Img(spot, Spr("UI/circle.png"), Color.white);
                var mask = spot.gameObject.AddComponent<Mask>();
                mask.showMaskGraphic = false;
                var c = Rect("Color", spot, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860, 860));
                spotColors.Add(Img(c, color[0], Color.white));
                spot.gameObject.SetActive(false);
                spots.Add(spot);
            }

            var fxRoot = Stretch("FX", picture);
            var explosions = new List<Image>();
            var smokes = new List<Image>();
            for (int i = 0; i < FxCount; i++)
            {
                var e = Rect("Explosion_" + i, fxRoot, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300, 300));
                explosions.Add(Img(e, Spr("FX/explosion_00.png"), Color.white));
                e.gameObject.SetActive(false);
                var s = Rect("Smoke_" + i, fxRoot, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300, 300));
                smokes.Add(Img(s, Spr("FX/smoke_00.png"), Color.white));
                s.gameObject.SetActive(false);
            }

            var tapText = Rect("TapText", panel, new Vector2(0.5f, 0f), new Vector2(0, 330), new Vector2(900, 150));
            Tmp(tapText, "TAP TO BUILD", 76);
            var buttons = new List<RectTransform>();
            buttons.Add(MakeButton("Continue", panel, new Vector2(0, 420), "CONTINUE"));
            buttons.Add(MakeButton("Download", panel, new Vector2(0, 250), "DOWNLOAD"));
            popup.gameObject.SetActive(false);

            // top bar (pushed down in portrait by OrientationLayout for the notch)
            var topGroup = Stretch("TopGroup", canvasRect);
            var topBar = Rect("TopBar", topGroup, new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 1f));
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.offsetMin = new Vector2(-20f, -140f);
            topBar.offsetMax = new Vector2(20f, 300f); // extends above the screen top
            Img(topBar, Spr("UI/top_bar.png"), Color.white, true);
            var title = Rect("GalleryTitle", topGroup, new Vector2(0f, 1f), new Vector2(100, -72), new Vector2(380, 110), new Vector2(0f, 0.5f));
            var titleText = Tmp(title, "GALLERY", 58);
            titleText.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
            var logo = Rect("Logo", topGroup, new Vector2(1f, 1f), new Vector2(-90, -70), new Vector2(400, 129), new Vector2(1f, 0.5f));
            Img(logo, Spr("UI/logo_realm_builder.png"), Color.white).preserveAspect = true;
            var swipe = Rect("SwipeText", topGroup, new Vector2(0.5f, 1f), new Vector2(0, -380), new Vector2(940, 150));
            Tmp(swipe, "SWIPE TO CHOOSE", 72);

            // hand
            var handLayer = Stretch("HandLayer", canvasRect);
            var hand = Rect("Hand", handLayer, new Vector2(0.5f, 0.5f), new Vector2(60, -120), new Vector2(190, 223), HandPivot);
            var handImg = Img(hand, AssetDatabase.LoadAssetAtPath<Sprite>(HandPath), Color.white);
            hand.gameObject.SetActive(false);

            var layout = canvasGo.AddComponent<BlockCraft.OrientationLayout>();
            var lso = new SerializedObject(layout);
            lso.FindProperty("_scaler").objectReferenceValue = scaler;
            lso.FindProperty("_portraitReference").vector2Value = new Vector2(1080, 1920);
            lso.FindProperty("_landscapeReference").vector2Value = new Vector2(1920, 1080);
            SetObjects(lso, "_landscapeBigger", new Object[] { panelScaler });
            lso.FindProperty("_landscapeBiggerScale").floatValue = 0.7f;
            lso.FindProperty("_topGroup").objectReferenceValue = topGroup;
            lso.FindProperty("_portraitTopInset").floatValue = 130f;
            lso.ApplyModifiedPropertiesWithoutUndo();

            // ---------------------------------------------------------------- wire game
            var so = new SerializedObject(game);
            so.FindProperty("_flow").objectReferenceValue = flow;
            so.FindProperty("_canvasRect").objectReferenceValue = canvasRect;
            so.FindProperty("_galleryContent").objectReferenceValue = content;
            so.FindProperty("_topBar").objectReferenceValue = topBar;
            SetObjects(so, "_cells", cells.ToArray());
            SetObjects(so, "_greySprites", grey.ToArray());
            SetObjects(so, "_colorSprites", color.ToArray());
            var mp = so.FindProperty("_opaqueMasks");
            mp.arraySize = masks.Count;
            for (int i = 0; i < masks.Count; i++) mp.GetArrayElementAtIndex(i).stringValue = masks[i];
            so.FindProperty("_maskSize").intValue = MaskSize;
            so.FindProperty("_swipeText").objectReferenceValue = swipe.gameObject;
            so.FindProperty("_dim").objectReferenceValue = dim;
            so.FindProperty("_popup").objectReferenceValue = popup;
            so.FindProperty("_panel").objectReferenceValue = panel;
            so.FindProperty("_picture").objectReferenceValue = picture;
            so.FindProperty("_pictureGrey").objectReferenceValue = pictureGrey;
            SetObjects(so, "_spots", spots.ToArray());
            SetObjects(so, "_spotColors", spotColors.ToArray());
            SetObjects(so, "_explosions", explosions.ToArray());
            SetObjects(so, "_smokes", smokes.ToArray());
            SetObjects(so, "_explosionFrames", Frames("FX/explosion_", 10));
            SetObjects(so, "_smokeFrames", Frames("FX/smoke_", 6));
            so.FindProperty("_tapText").objectReferenceValue = tapText.gameObject;
            SetObjects(so, "_choiceButtons", buttons.ToArray());
            so.FindProperty("_hand").objectReferenceValue = hand;
            so.FindProperty("_handImage").objectReferenceValue = handImg;
            SetObjects(so, "_handFrames", new Object[] { AssetDatabase.LoadAssetAtPath<Sprite>(HandPath) });
            so.FindProperty("_sfx").objectReferenceValue = sfx;
            so.FindProperty("_music").objectReferenceValue = music;
            so.FindProperty("_paintClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/paint.mp3");
            so.FindProperty("_selectClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/block_feedback.mp3");
            so.FindProperty("_finishClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/win_fanfare.mp3");
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings();
            Debug.Log("[BlockGallery] Scene built: " + ScenePath);
        }

        // ------------------------------------------------------------------ assets

        private static void ConfigureImports()
        {
            foreach (var b in Buildings)
            {
                Sprite("Grey/" + b + ".png", Vector4.zero, 512, FilterMode.Bilinear);
                Sprite("Color/" + b + ".png", Vector4.zero, 512, FilterMode.Bilinear);
            }

            Sprite("UI/background.png", Vector4.zero, 1024, FilterMode.Bilinear);
            Sprite("UI/top_bar.png", new Vector4(10, 10, 10, 10), 2048, FilterMode.Bilinear);
            Sprite("UI/gallery_frame.png", new Vector4(56, 56, 56, 56), 256, FilterMode.Bilinear);
            Sprite("UI/popup_panel.png", new Vector4(64, 64, 64, 64), 256, FilterMode.Bilinear);
            Sprite("UI/button_green.png", new Vector4(24, 24, 24, 24), 512, FilterMode.Bilinear);
            Sprite("UI/circle.png", Vector4.zero, 256, FilterMode.Bilinear);
            Sprite("UI/logo_realm_builder.png", Vector4.zero, 512, FilterMode.Bilinear);
            for (int i = 0; i < 10; i++) Sprite("FX/explosion_" + i.ToString("00") + ".png", Vector4.zero, 256, FilterMode.Point);
            for (int i = 0; i < 6; i++) Sprite("FX/smoke_" + i.ToString("00") + ".png", Vector4.zero, 256, FilterMode.Bilinear);

            foreach (var a in new[] { "paint.mp3", "block_feedback.mp3", "win_fanfare.mp3", "bgm.mp3" })
            {
                var ai = AssetImporter.GetAtPath(Root + "/Audio/" + a) as AudioImporter;
                if (ai == null) continue;
                var s = ai.defaultSampleSettings;
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                ai.defaultSampleSettings = s;
                ai.forceToMono = true;
                ai.SaveAndReimport();
            }
        }

        private static void Sprite(string rel, Vector4 border, int maxSize, FilterMode filter)
        {
            string path = Root + "/Art/" + rel;
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null)
            {
                Debug.LogWarning("[BlockGallery] missing " + path);
                return;
            }

            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spriteBorder = border;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.filterMode = filter;
            ti.maxTextureSize = maxSize;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.SaveAndReimport();
        }

        private static Sprite Spr(string rel)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/" + rel);
            if (s == null) Debug.LogWarning("[BlockGallery] sprite not found " + rel);
            return s;
        }

        private static Object[] Frames(string prefix, int count)
        {
            var list = new Object[count];
            for (int i = 0; i < count; i++) list[i] = Spr(prefix + i.ToString("00") + ".png");
            return list;
        }

        /// <summary>MaskSize² chars, '1' where at least half of the cell's pixels are opaque (row 0 = top).</summary>
        private static string OpaqueMask(string path)
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(File.ReadAllBytes(path));
            int w = tex.width, h = tex.height;
            Color32[] px = tex.GetPixels32();
            Object.DestroyImmediate(tex);
            var sb = new System.Text.StringBuilder(MaskSize * MaskSize);
            for (int row = 0; row < MaskSize; row++)
            {
                for (int x = 0; x < MaskSize; x++)
                {
                    int x0 = x * w / MaskSize, x1 = (x + 1) * w / MaskSize;
                    // texture rows start at the bottom
                    int y1 = h - row * h / MaskSize, y0 = h - (row + 1) * h / MaskSize;
                    int opaque = 0, total = 0;
                    for (int y = y0; y < y1; y++)
                    for (int xx = x0; xx < x1; xx++)
                    {
                        total++;
                        if (px[y * w + xx].a > 128) opaque++;
                    }

                    sb.Append(total > 0 && opaque * 2 >= total ? '1' : '0');
                }
            }

            return sb.ToString();
        }

        /// <summary>FFFFORWA SDF + an outlined material preset (white face, dark outline) for the playable texts.</summary>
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

        /// <summary>Looping background music (bgm.mp3), started by GalleryGame.Start.</summary>
        public static AudioSource MakeMusic(Transform parent)
        {
            var go = new GameObject("Music");
            go.transform.SetParent(parent, false);
            var music = go.AddComponent<AudioSource>();
            music.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/bgm.mp3");
            music.loop = true;
            music.playOnAwake = false;
            music.volume = 0.5f;
            return music;
        }

        private static void AddToBuildSettings()
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var s in list)
                if (s.path == ScenePath) return;
            list.Add(new EditorBuildSettingsScene(ScenePath, false));
            EditorBuildSettings.scenes = list.ToArray();
        }

        // ------------------------------------------------------------------ UI helpers

        private static RectTransform MakeButton(string name, RectTransform parent, Vector2 pos, string label)
        {
            var b = Rect(name, parent, new Vector2(0.5f, 0f), pos, new Vector2(735, 150));
            Img(b, Spr("UI/button_green.png"), Color.white, true);
            var t = Stretch("Label", b);
            t.offsetMin = new Vector2(40, 10);
            t.offsetMax = new Vector2(-40, -10);
            Tmp(t, label, 66);
            b.gameObject.SetActive(false);
            return b;
        }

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
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
