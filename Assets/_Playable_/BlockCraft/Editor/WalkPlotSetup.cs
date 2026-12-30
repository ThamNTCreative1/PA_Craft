using System.Collections.Generic;
using System.IO;
using BlockCraft;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BlockCraftEditor
{
    /// <summary>
    /// Turns the open BlockCraft scene into the "walk to the plot, build the red barn" playable by patching it:
    /// existing HUD / end card objects keep their hand-made layout, only their content changes. Objects that already
    /// exist from a previous run are kept as they are (positions, sizes and tuned values are never reset).
    /// </summary>
    public static class WalkPlotSetup
    {
        private const string Root = "Assets/_Playable_/BlockCraft";
        private static readonly int[] SlotIds =
        {
            VoxelMesher.WhiteClay, VoxelMesher.RedWall, VoxelMesher.WhiteDoor, VoxelMesher.Glass, VoxelMesher.Roofing,
        };

        [MenuItem("Tools/Block Craft/Apply Walk Plot To Open Scene")]
        public static void Apply()
        {
            GameObject canvas = GameObject.Find("Canvas");
            GameObject building = GameObject.Find("Building");
            if (canvas == null || building == null)
            {
                Debug.LogError("[WalkPlot] Open Assets/_Playable_/BlockCraft/BlockCraft.unity first.");
                return;
            }

            AssetDatabase.Refresh();
            BlockCraftSceneBuilder.ConfigureAtlas();
            ConfigureFarmerAtlas();

            // ---------------- materials
            var atlas = Load<Texture2D>("Textures/blocks_atlas_hd.png");
            Material voxel = Mat("Voxel", "BlockCraft/Voxel", atlas);
            Material farmerMat = Mat("Farmer", "BlockCraft/Voxel", Load<Texture2D>("Textures/farmer_atlas.png"));
            Material sky = Mat("Sky", "BlockCraft/Sky", null);
            Material highlight = Mat("Highlight", "BlockCraft/Highlight", Load<Texture2D>("Textures/select_frame.png"));
            Material flashMat = Mat("Flash", "BlockCraft/Flash", null);
            Material flat = Load<Material>("Materials/FX_Particle.mat");
            Material outline = OutlineMaterial();

            // ---------------- icons + goal picture
            var preview = new Material(voxel);
            preview.SetFloat("_HazeDistance", 100000f);
            BlockCraftSceneBuilder.RenderBlockIcons(SlotIds, preview);
            RenderBarn(preview);
            Object.DestroyImmediate(preview);

            // ---------------- world
            RenderSettings.fog = false; // the haze is part of BlockCraft/Voxel
            Camera cam = Camera.main;
            if (cam.transform.Find("Sky") == null)
            {
                var skyGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                skyGo.name = "Sky";
                Object.DestroyImmediate(skyGo.GetComponent<Collider>());
                skyGo.transform.SetParent(cam.transform, false);
                skyGo.transform.localScale = Vector3.one * 100f;
                skyGo.GetComponent<MeshRenderer>().sharedMaterial = sky;
            }

            GameObject env = GameObject.Find("Environment");
            foreach (var old in env.GetComponents<MonoBehaviour>())
                if (!(old is PlotWorld)) Object.DestroyImmediate(old);
            var world = Get<PlotWorld>(env);
            Set(world, "_data", Load<TextAsset>("Data/plot_world.txt"));
            Set(world, "_material", voxel);

            Remove(building.transform, "GhostBlocks");
            Remove(building.transform, "PlaceDust");
            Transform placed = building.transform.Find("PlacedBlocks");
            placed.GetComponent<MeshRenderer>().sharedMaterial = voxel;
            Transform frame = building.transform.Find("SelectFrame");
            frame.GetComponent<MeshRenderer>().sharedMaterial = highlight;
            var firework = building.transform.Find("Firework").GetComponent<ParticleSystem>();
            firework.transform.localPosition = new Vector3(5.5f, 4.5f, 4.5f);

            GameObject farmerGo = GameObject.Find("Farmer");
            if (farmerGo == null)
            {
                farmerGo = new GameObject("Farmer");
                farmerGo.transform.position = new Vector3(-6.5f, 0f, -10.6f);
                var shadow = new GameObject("Shadow").AddComponent<SpriteRenderer>();
                shadow.transform.SetParent(farmerGo.transform, false);
                shadow.transform.localPosition = new Vector3(0f, 0.02f, 0f);
                shadow.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                shadow.sprite = Load<Sprite>("Textures/ui_circle.png");
                shadow.color = new Color(0f, 0f, 0f, 0.35f);
                shadow.transform.localScale = Vector3.one * (0.85f / shadow.sprite.bounds.size.x);
            }

            var farmer = Get<Farmer>(farmerGo);
            Set(farmer, "_material", farmerMat);

            GameObject fxGo = GameObject.Find("BuildFx");
            if (fxGo == null)
            {
                fxGo = new GameObject("BuildFx");
                var glow = new GameObject("PlotGlow").AddComponent<SpriteRenderer>();
                glow.transform.SetParent(fxGo.transform, false);
                glow.transform.localPosition = new Vector3(5.5f, 0.04f, 4.5f);
                glow.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                glow.sprite = Load<Sprite>("Textures/FlashBuild.png");
                glow.color = new Color(1f, 0.827f, 0.239f, 0.3f);
                glow.transform.localScale = Vector3.one * (18f / glow.sprite.bounds.size.x);
            }

            var fx = Get<BuildFx>(fxGo);
            Set(fx, "_blockMaterial", voxel);
            Set(fx, "_flatMaterial", flat);
            Set(fx, "_flashMaterialAsset", flashMat);
            Set(fx, "_camera", cam.transform);
            Set(fx, "_plotGlow", fxGo.transform.Find("PlotGlow").GetComponent<SpriteRenderer>());

            // ---------------- HUD content
            Transform hud = canvas.transform.Find("HUD"), top = hud.Find("TopGroup"), hotbar = hud.Find("Hotbar");
            Transform endcard = canvas.transform.Find("Endcard");
            Sprite barn = Load<Sprite>("Textures/thumb_barn.png");
            top.Find("ProgressPanel/Name").GetComponent<TMPro.TMP_Text>().text = "RED BARN";
            top.Find("ProgressPanel/BarBg/Count").GetComponent<TMPro.TMP_Text>().text = "0/239";
            top.Find("ProgressPanel/BarBg/CountShadow").GetComponent<TMPro.TMP_Text>().text = "0/239";
            top.Find("Thumbnail/Image").GetComponent<Image>().sprite = barn;
            endcard.Find("Portrait/House").GetComponent<Image>().sprite = barn;
            endcard.Find("Landscape/House").GetComponent<Image>().sprite = barn;

            UseHouseFont(endcard, outline);

            var icons = new List<Object>();
            var selects = new List<Object>();
            var counts = new List<Object>();
            for (int i = 0; i < hotbar.childCount; i++)
            {
                Transform slot = hotbar.GetChild(i);
                bool used = i < SlotIds.Length;
                slot.gameObject.SetActive(used);
                if (!used) continue;
                if (slot.name != "Slot_" + SlotIds[i]) // first run: keep the row centred with 5 slots
                    ((RectTransform)slot).anchoredPosition += new Vector2(150f, 0f);
                slot.name = "Slot_" + SlotIds[i];
                slot.Find("Icon").GetComponent<Image>().sprite = BlockCraftSceneBuilder.IconSprite(SlotIds[i]);
                icons.Add(slot.Find("Icon"));
                selects.Add(slot.Find("Selected").gameObject);
                counts.Add(slot.Find("Count").GetComponent<TMPro.TMP_Text>());
            }

            var tip = top.Find("Tip/Text").GetComponent<TMPro.TextMeshProUGUI>();
            tip.text = "WALK TO THE PLOT!";
            tip.fontSharedMaterial = outline;
            tip.color = new Color(1f, 0.85f, 0.25f);
            tip.enableAutoSizing = true;
            tip.fontSizeMax = 64f;
            tip.fontSizeMin = 24f;
            tip.margin = new Vector4(60f, 0f, 60f, 0f);

            Transform big = hud.Find("BigText");
            if (big == null)
            {
                RectTransform rt = NewRect("BigText", hud, new Vector2(0.5f, 1f), new Vector2(0f, -660f), new Vector2(960f, 150f));
                var t = rt.gameObject.AddComponent<TMPro.TextMeshProUGUI>();
                t.font = tip.font;
                t.fontSharedMaterial = outline;
                t.text = "GREAT!";
                t.alignment = TMPro.TextAlignmentOptions.Center;
                t.enableAutoSizing = true;
                t.fontSizeMax = 96f;
                t.fontSizeMin = 24f;
                t.enableWordWrapping = false;
                t.raycastTarget = false;
                t.color = new Color(1f, 0.85f, 0.25f);
                big = rt;
            }

            Transform stickBase = hud.Find("MoveStick");
            if (stickBase == null)
            {
                RectTransform rt = NewRect("MoveStick", hud, Vector2.zero, new Vector2(215f, 420f), new Vector2(290f, 290f));
                rt.gameObject.AddComponent<Image>().sprite = Load<Sprite>("Textures/ui_circle.png");
                rt.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.22f);
                RectTransform ring = NewRect("Ring", rt, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(290f, 290f));
                ring.gameObject.AddComponent<Image>().sprite = Load<Sprite>("Textures/ui_ring.png");
                ring.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.7f);
                RectTransform knob = NewRect("Knob", rt, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(125f, 125f));
                knob.gameObject.AddComponent<Image>().sprite = Load<Sprite>("Textures/ui_circle.png");
                knob.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.95f);
                foreach (var img in rt.GetComponentsInChildren<Image>()) img.raycastTarget = false;
                stickBase = rt;
            }

            var puffs = new List<Object>();
            for (int i = 0; i < 4; i++)
            {
                Transform puff = hud.Find("Puff_" + i);
                if (puff == null)
                {
                    RectTransform rt = NewRect("Puff_" + i, hud, Vector2.zero, Vector2.zero, new Vector2(378f, 378f));
                    var img = rt.gameObject.AddComponent<Image>();
                    img.sprite = Load<Sprite>("Textures/ui_circle.png");
                    img.raycastTarget = false;
                    rt.SetAsFirstSibling(); // behind the HUD
                    rt.gameObject.SetActive(false);
                    puff = rt;
                }

                puffs.Add(puff.GetComponent<Image>());
            }

            FlyPad pad = BuildFlyPad(hud, tip.font, outline);

            Transform hand = hud.Find("TutorialHand");
            hand.SetAsLastSibling();

            // ---------------- game
            GameObject gameGo = GameObject.Find("BlockCraftGame");
            if (gameGo == null) gameGo = GameObject.Find("WalkPlotGame");
            var oldGame = gameGo.GetComponent<BlockCraftGame>();
            if (oldGame != null) Object.DestroyImmediate(oldGame);
            gameGo.name = "WalkPlotGame";
            var flow = Get<WalkPlotFlow>(gameGo);
            var stick = Get<MoveStick>(gameGo);
            Set(stick, "_canvasRect", canvas.transform);
            Set(stick, "_base", stickBase);
            Set(stick, "_knob", stickBase.Find("Knob"));

            var game = Get<WalkPlotGame>(gameGo);
            Set(game, "_flow", flow);
            Set(game, "_blueprint", Load<TextAsset>("Data/red_barn.txt"));
            Set(game, "_placedMesh", placed.GetComponent<MeshFilter>());
            Set(game, "_blockMaterial", voxel);
            Set(game, "_selectFrame", frame);
            Set(game, "_world", world);
            Set(game, "_farmer", farmer);
            Set(game, "_fx", fx);
            Set(game, "_flyPad", pad);
            GameObject trailGo = GameObject.Find("FlyTrail");
            if (trailGo == null) trailGo = new GameObject("FlyTrail");
            var trail = Get<FlyTrail>(trailGo);
            Set(trail, "_material", Mat("FlyTrail", "BlockCraft/VertexGlow", null));
            Set(game, "_flyTrail", trail);
            Set(game, "_firework", firework);
            Set(game, "_camera", cam);
            Set(game, "_canvasRect", canvas.transform);
            Set(game, "_stick", stick);
            Set(game, "_hand", hand);
            Set(game, "_tip", top.Find("Tip").gameObject);
            Set(game, "_tipText", tip);
            Set(game, "_bigText", big.GetComponent<TMPro.TMP_Text>());
            Set(game, "_progressFill", top.Find("ProgressPanel/BarBg/Fill").GetComponent<Image>());
            Set(game, "_progressText", top.Find("ProgressPanel/BarBg/Count").GetComponent<TMPro.TMP_Text>());
            Set(game, "_progressTextShadow", top.Find("ProgressPanel/BarBg/CountShadow").GetComponent<TMPro.TMP_Text>());
            Set(game, "_installButton", top.Find("InstallButton"));
            Set(game, "_hud", hud.gameObject);
            Set(game, "_endcard", endcard.gameObject);
            SetArray(game, "_slotIcons", icons);
            SetArray(game, "_slotSelect", selects);
            SetArray(game, "_slotCounts", counts);
            SetArray(game, "_endcardButtons", new List<Object> { endcard.Find("Portrait/PlayButton"), endcard.Find("Landscape/PlayButton") });
            SetArray(game, "_endcardRays", new List<Object> { endcard.Find("Portrait/Rays"), endcard.Find("Landscape/Rays") });
            var so = new SerializedObject(game);
            var ids = so.FindProperty("_slotIds");
            ids.arraySize = SlotIds.Length;
            for (int i = 0; i < SlotIds.Length; i++) ids.GetArrayElementAtIndex(i).intValue = SlotIds[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject audio = GameObject.Find("Audio");
            while (audio.GetComponents<AudioSource>().Length < 3) audio.AddComponent<AudioSource>().playOnAwake = false;
            AudioSource[] sources = audio.GetComponents<AudioSource>();
            Set(game, "_tick", sources[2]);
            SetArray(game, "_puffs", puffs);
            var chips = new List<Object>();
            for (int i = 1; i <= 3; i++) chips.Add(Load<AudioClip>("Sound/chip_" + i + ".wav"));
            SetArray(game, "_chipClips", chips);
            Set(game, "_music", sources[0]);
            Set(game, "_sfx", sources[1]);
            Set(game, "_placeClip", Load<AudioClip>("Sound/block_feedback.mp3"));
            Set(game, "_rowClip", Load<AudioClip>("Sound/construction_feedback.mp3"));
            Set(game, "_arriveClip", Load<AudioClip>("Sound/wheel_woosh.mp3"));
            Set(game, "_fireworkClip", Load<AudioClip>("Sound/firework.mp3"));
            Set(game, "_winClip", Load<AudioClip>("Sound/win_fanfare.mp3"));
            var steps = new List<Object>();
            for (int i = 1; i <= 5; i++) steps.Add(Load<AudioClip>("Sound/walking_grass_" + i + ".mp3"));
            SetArray(game, "_stepClips", steps);

            // edit-mode view = first frame of the playable
            Vector3 ahead = new Vector3(5.5f, 0f, 4.5f) - farmerGo.transform.position;
            ahead.y = 0f;
            cam.transform.rotation = Quaternion.Euler(34f, 38f, 0f);
            cam.transform.position = farmerGo.transform.position + Vector3.up * 0.9f + ahead.normalized * 3.6f - cam.transform.forward * 12f;

            var layout = new SerializedObject(canvas.GetComponent<OrientationLayout>());
            layout.FindProperty("_landscapeSideInset").floatValue = 160f;
            layout.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(gameGo.scene);
            EditorSceneManager.SaveScene(gameGo.scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[WalkPlot] Scene patched: " + gameGo.scene.path);
        }

        /// <summary>End card texts: legacy Text (pixelart, its Outline is not drawn by Luna) → TextMeshPro FFFFORWA with
        /// the outlined material. Boxes, colours, copy and alignment stay as authored; the text shrinks to fit its box.</summary>
        public static void UseHouseFont(Transform endcard, Material outline)
        {
            var font = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset");
            foreach (Text old in endcard.GetComponentsInChildren<Text>(true))
            {
                GameObject go = old.gameObject;
                string copy = old.text;
                Color color = old.color;
                float size = old.fontSize;
                bool button = go.transform.parent.name == "PlayButton";
                foreach (var effect in go.GetComponents<Shadow>()) Object.DestroyImmediate(effect);
                Object.DestroyImmediate(old);
                var t = go.AddComponent<TMPro.TextMeshProUGUI>();
                t.font = font;
                t.fontSharedMaterial = outline;
                t.text = copy;
                t.color = color;
                t.alignment = TMPro.TextAlignmentOptions.Center;
                t.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
                t.enableAutoSizing = true;
                t.fontSizeMax = size;
                t.fontSizeMin = 20f;
                t.raycastTarget = false;
                if (button) t.margin = new Vector4(50f, 20f, 50f, 20f);
                EditorUtility.SetDirty(go);
            }
        }

        /// <summary>FLY toggle + up / down buttons, bottom right (created once, then left as laid out by hand).</summary>
        private static FlyPad BuildFlyPad(Transform hud, TMPro.TMP_FontAsset font, Material outline)
        {
            Transform existing = hud.Find("FlyPad");
            if (existing != null) return existing.GetComponent<FlyPad>();

            foreach (string s in new[] { "fly_off", "fly_on", "ui_chevron" })
            {
                var ti = (TextureImporter)AssetImporter.GetAtPath(Root + "/Textures/" + s + ".png");
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.filterMode = s == "ui_chevron" ? FilterMode.Bilinear : FilterMode.Point;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.SaveAndReimport();
            }

            RectTransform root = NewRect("FlyPad", hud, Vector2.zero, Vector2.zero, Vector2.zero);
            root.anchorMax = Vector2.one;
            root.SetSiblingIndex(hud.Find("MoveStick").GetSiblingIndex() + 1);
            Vector2 corner = new Vector2(1f, 0f);
            RectTransform button = NewRect("FlyButton", root, corner, new Vector2(-140f, 420f), new Vector2(194f, 194f));
            Image face = Picture(button, "Face", "ui_circle", 194f), ring = Picture(button, "Ring", "ui_ring", 200f), icon = Picture(button, "Icon", "fly_off", 140f);
            RectTransform label = NewRect("Label", button, new Vector2(0.5f, 0f), new Vector2(0f, -28f), new Vector2(200f, 46f));
            var text = label.gameObject.AddComponent<TMPro.TextMeshProUGUI>();
            text.font = font;
            text.fontSharedMaterial = outline;
            text.text = "FLY";
            text.fontSize = 40f;
            text.alignment = TMPro.TextAlignmentOptions.Center;
            text.raycastTarget = false;

            RectTransform altitude = NewRect("Altitude", root, corner, new Vector2(-332f, 420f), new Vector2(140f, 300f));
            var group = altitude.gameObject.AddComponent<CanvasGroup>();
            RectTransform up = NewRect("Up", altitude, new Vector2(0.5f, 0.5f), new Vector2(0f, 81f), new Vector2(136f, 136f));
            RectTransform down = NewRect("Down", altitude, new Vector2(0.5f, 0.5f), new Vector2(0f, -81f), new Vector2(136f, 136f));
            Image upFace = Picture(up, "Face", "ui_circle", 136f), upRing = Picture(up, "Ring", "ui_ring", 140f);
            Picture(up, "Arrow", "ui_chevron", 88f);
            Image downFace = Picture(down, "Face", "ui_circle", 136f), downRing = Picture(down, "Ring", "ui_ring", 140f);
            Picture(down, "Arrow", "ui_chevron", 88f).rectTransform.localRotation = Quaternion.Euler(0f, 0f, 180f);

            var pad = root.gameObject.AddComponent<FlyPad>();
            Set(pad, "_root", root);
            Set(pad, "_button", button);
            Set(pad, "_face", face);
            Set(pad, "_ring", ring);
            Set(pad, "_icon", icon);
            Set(pad, "_iconIdle", Load<Sprite>("Textures/fly_off.png"));
            Set(pad, "_iconFlying", Load<Sprite>("Textures/fly_on.png"));
            Set(pad, "_altitude", group);
            Set(pad, "_upFace", upFace);
            Set(pad, "_upRing", upRing);
            Set(pad, "_downFace", downFace);
            Set(pad, "_downRing", downRing);
            face.color = new Color(0.071f, 0.102f, 0.18f, 0.74f);
            ring.color = new Color(1f, 1f, 1f, 0.38f);
            altitude.gameObject.SetActive(false);
            return pad;
        }

        private static Image Picture(RectTransform parent, string name, string sprite, float size)
        {
            RectTransform rt = NewRect(name, parent, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Load<Sprite>("Textures/" + sprite + ".png");
            img.raycastTarget = false;
            return img;
        }

        // ================================================================== helpers

        private static T Load<T>(string path) where T : Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(Root + "/" + path);
            if (a == null) Debug.LogError("[WalkPlot] Missing " + typeof(T).Name + " " + path);
            return a;
        }

        private static T Get<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }

        private static void Remove(Transform parent, string child)
        {
            Transform t = parent.Find(child);
            if (t != null) Object.DestroyImmediate(t.gameObject);
        }

        private static void Set(Component target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            if (value != null && so.FindProperty(field).objectReferenceValue == null)
                Debug.LogError("[WalkPlot] Wrong type for " + target.GetType().Name + "." + field);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(Component target, string field, List<Object> values)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            p.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RectTransform NewRect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
            return rt;
        }

        private static Material Mat(string name, string shader, Texture texture)
        {
            string path = Root + "/Materials/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find(shader));
                AssetDatabase.CreateAsset(m, path);
            }

            if (texture != null) m.mainTexture = texture;
            EditorUtility.SetDirty(m);
            return m;
        }

        public static Material OutlineMaterial()
        {
            string path = Root + "/Font/FFFFORWA SDF Outline.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) == null)
                AssetDatabase.CopyAsset("Assets/_Playable_/BlockGallery/Font/FFFFORWA SDF Outline.mat", path);
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            m.EnableKeyword("OUTLINE_ON");
            EditorUtility.SetDirty(m);
            return m;
        }

        private static void ConfigureFarmerAtlas()
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(Root + "/Textures/farmer_atlas.png");
            ti.textureType = TextureImporterType.Default;
            ti.filterMode = FilterMode.Point;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }

        /// <summary>Goal picture: the finished barn seen from its front corner, transparent background.</summary>
        private static void RenderBarn(Material mat)
        {
            var b = new VoxelMesher.Builder();
            var cells = new Dictionary<Vector3Int, int>();
            foreach (string line in Load<TextAsset>("Data/red_barn.txt").text.Split('\n'))
            {
                string[] p = line.Trim().Split(' ');
                if (p.Length == 4) cells[new Vector3Int(int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2]))] = int.Parse(p[3]);
            }

            int doorMin = int.MaxValue, doorMax = 0;
            foreach (var c in cells)
            {
                if (c.Value != VoxelMesher.WhiteDoor) continue;
                doorMin = Mathf.Min(doorMin, c.Key.x);
                doorMax = Mathf.Max(doorMax, c.Key.x);
            }

            foreach (var c in cells)
            {
                if (c.Value == VoxelMesher.WhiteDoor)
                {
                    b.AddDoorLeaf(new Vector3(doorMin, c.Key.y, c.Key.z), c.Value, c.Key.x == doorMin ? 0 : 1, (doorMax - doorMin + 1) * 0.5f);
                    continue;
                }

                for (int f = 0; f < 6; f++)
                {
                    int other;
                    if (cells.TryGetValue(c.Key + VoxelMesher.Dirs[f], out other) && !VoxelMesher.IsTransparent(other)) continue;
                    b.AddFace(c.Key, f, c.Value);
                }
            }

            const int size = 512;
            var go = new GameObject("BarnTemp");
            go.transform.position = new Vector3(0f, -300f, 0f);
            go.AddComponent<MeshFilter>().sharedMesh = b.ToMesh("Barn");
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            var cam = new GameObject("BarnCam").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.orthographic = true;
            cam.orthographicSize = 7.4f;
            Vector3 center = go.transform.position + new Vector3(5.5f, 3.6f, 4.5f);
            cam.transform.position = center + new Vector3(-0.55f, 0.55f, -1f).normalized * 40f;
            cam.transform.LookAt(center);
            var rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32) { antiAliasing = 8 };
            cam.targetTexture = rt;
            Color[] black = Shot(cam, rt, Color.black, size), white = Shot(cam, rt, Color.white, size);
            var px = new Color[black.Length];
            for (int i = 0; i < px.Length; i++)
            {
                float a = Mathf.Clamp01(1f - (white[i].g - black[i].g));
                px[i] = a > 0.001f ? new Color(black[i].r / a, black[i].g / a, black[i].b / a, a) : Color.clear;
            }

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.SetPixels(px);
            tex.Apply();
            string path = Root + "/Textures/thumb_barn.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            cam.targetTexture = null;
            Object.DestroyImmediate(tex);
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(cam.gameObject);
            Object.DestroyImmediate(go);
            AssetDatabase.ImportAsset(path);
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.SaveAndReimport();
        }

        private static Color[] Shot(Camera cam, RenderTexture rt, Color background, int size)
        {
            cam.backgroundColor = background;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, size, size), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            Color[] px = tex.GetPixels();
            Object.DestroyImmediate(tex);
            return px;
        }
    }
}
