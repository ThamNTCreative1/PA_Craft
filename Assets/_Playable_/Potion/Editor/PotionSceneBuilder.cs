using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PotionPlayable;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PotionPlayable.EditorTools
{
    /// <summary>
    /// One-shot builder: recreates the reference playable's level (decoded from its Luna bundle into
    /// Data/potion_scene.json) as Potion.unity and wires the gameplay scripts.
    /// Refuses to overwrite an existing Potion.unity so manual edits are never lost.
    /// </summary>
    public static class PotionSceneBuilder
    {
        private const string Root = "Assets/_Playable_/Potion";
        private const string ScenePath = Root + "/Potion.unity";

        [Serializable] private class SData { public SSprite[] sprites; public SNode[] nodes; public SMat[] mats; public float camSize; public float[] camColor; }
        [Serializable] private class SSprite { public int id; public string name; public string tex; public int x, y, w, h; public float pivX, pivY, ppu; }
        [Serializable] private class SNode { public int id; public string name; public int parent; public int active; public int layer; public float[] pos, rot, scl; public SComp[] comps; }
        [Serializable] private class SComp { public string k; public float[] f; public int[] i; public string s; }
        [Serializable] private class SMat { public int id; public string name; public float friction, bounce; }

        private static readonly Dictionary<string, string> TextImages = new Dictionary<string, string>
        {
            { "TRY THE POTION", "Text_TryThePotion" },
            { "DESTROY THE ROOM", "Text_DestroyTheRoom" },
            { "CREATE YOUR OWN CHAOS", "Text_CreateYourOwnChaos" },
            { "PLAY NOW", "Text_PlayNow" },
        };

        private static readonly HashSet<string> SkipNodes = new HashSet<string>
        {
            "EventSystem", "GameManager", "LunaManager", "AudioManager", "VFXManager", "Footer", "Mask", "MonitorPixels", "Effect", "view", "Top", "Bottom"
        };

        [MenuItem("Tools/Potion Playable/Build Scene")]
        public static void Build()
        {
            if (File.Exists(ScenePath))
            {
                Debug.LogError("[PotionBuilder] " + ScenePath + " already exists - delete it first if you really want to rebuild (manual edits would be lost).");
                return;
            }

            Scene current = SceneManager.GetActiveScene();
            if (current.isDirty)
            {
                Debug.LogError("[PotionBuilder] Save the currently open scene first.");
                return;
            }

            SData data = JsonUtility.FromJson<SData>(File.ReadAllText(Root + "/Data/potion_scene.json"));

            Dictionary<int, Sprite> sprites = ImportSprites(data);
            ImportUiSprites();
            Dictionary<int, PhysicsMaterial2D> mats = CreatePhysicsMaterials(data);
            ParticleSystem blood = CreateParticlePrefab("FX_Blood", new Color(0.75f, 0f, 0f), new Color(0.45f, 0f, 0f), 24, 3f, 8f, 0.08f, 0.2f, 1.5f);
            ParticleSystem power = CreateParticlePrefab("FX_Power", new Color(1f, 0.3f, 0.8f), new Color(1f, 0.9f, 0.2f), 40, 2f, 6f, 0.1f, 0.25f, -0.2f);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject[] gos = BuildNodes(data, sprites, mats);
            Wire(data, gos, sprites, blood, power);
            UnmirrorCharactersInOpenScene();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings();
            Debug.Log("[PotionBuilder] Built " + ScenePath);
        }

        // ------------------------------------------------------------------ assets

        private static Dictionary<int, Sprite> ImportSprites(SData data)
        {
            var result = new Dictionary<int, Sprite>();
            var factory = new SpriteDataProviderFactories();
            factory.Init();

            foreach (IGrouping<string, SSprite> group in data.sprites.GroupBy(s => s.tex))
            {
                string path = Root + "/Textures/" + group.Key;
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer == null)
                {
                    Debug.LogWarning("[PotionBuilder] Missing texture " + path);
                    continue;
                }

                List<SSprite> list = group.ToList();
                bool tiled = group.Key.Contains("ground") || group.Key.Contains("brick");
                bool pixel = !group.Key.Contains("unnamed") && !group.Key.Contains("bg");

                importer.textureType = TextureImporterType.Sprite;
                importer.mipmapEnabled = false;
                importer.filterMode = pixel ? FilterMode.Point : FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.wrapMode = tiled ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                importer.spritePixelsPerUnit = list[0].ppu;

                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(list[0].pivX, list[0].pivY);
                settings.spriteMode = list.Count == 1 ? (int)SpriteImportMode.Single : (int)SpriteImportMode.Multiple;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();

                if (list.Count > 1)
                {
                    ISpriteEditorDataProvider dp = factory.GetSpriteEditorDataProviderFromObject(importer);
                    dp.InitSpriteEditorDataProvider();
                    SpriteRect[] rects = list.Select(s => new SpriteRect
                    {
                        name = s.name,
                        rect = new Rect(s.x, s.y, s.w, s.h),
                        alignment = SpriteAlignment.Custom,
                        pivot = new Vector2(s.pivX, s.pivY),
                        spriteID = GUID.Generate()
                    }).ToArray();
                    dp.SetSpriteRects(rects);
                    var names = dp.GetDataProvider<ISpriteNameFileIdDataProvider>();
                    if (names != null) names.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)).ToList());
                    dp.Apply();
                    importer.SaveAndReimport();
                }

                Sprite[] loaded = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                foreach (SSprite s in list)
                {
                    Sprite sp = list.Count == 1 ? loaded.FirstOrDefault() : loaded.FirstOrDefault(x => x.name == s.name);
                    if (sp != null) result[s.id] = sp;
                    else Debug.LogWarning("[PotionBuilder] Sprite not found " + s.name + " in " + path);
                }
            }

            return result;
        }

        private static void ImportUiSprites()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "/Textures/UI" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }

            var bg = (TextureImporter)AssetImporter.GetAtPath(Root + "/Textures/Ref_bg.jpg");
            if (bg != null)
            {
                bg.textureType = TextureImporterType.Default;
                bg.mipmapEnabled = false;
                bg.wrapMode = TextureWrapMode.Clamp;
                bg.SaveAndReimport();
            }
        }

        private static Dictionary<int, PhysicsMaterial2D> CreatePhysicsMaterials(SData data)
        {
            var result = new Dictionary<int, PhysicsMaterial2D>();
            Directory.CreateDirectory(Root + "/Physics");
            foreach (SMat m in data.mats)
            {
                string path = Root + "/Physics/" + m.name + ".physicsMaterial2D";
                var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
                if (mat == null)
                {
                    mat = new PhysicsMaterial2D(m.name);
                    AssetDatabase.CreateAsset(mat, path);
                }

                mat.friction = m.friction;
                mat.bounciness = m.bounce;
                EditorUtility.SetDirty(mat);
                result[m.id] = mat;
            }

            AssetDatabase.SaveAssets();
            return result;
        }

        private static ParticleSystem CreateParticlePrefab(string name, Color a, Color b, int count, float speedMin,
            float speedMax, float sizeMin, float sizeMax, float gravity)
        {
            Directory.CreateDirectory(Root + "/Prefabs");
            string matPath = Root + "/Prefabs/FX_Particle.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Sprites/Default"));
                AssetDatabase.CreateAsset(mat, matPath);
            }

            var go = new GameObject(name);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = ps.main;
            main.duration = 1f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
            main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startColor = new ParticleSystem.MinMaxGradient(a, b);
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = count * 2;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.15f;

            ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = mat;
            renderer.sortingOrder = 3000;

            string path = Root + "/Prefabs/" + name + ".prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
            return prefab.GetComponent<ParticleSystem>();
        }

        // ------------------------------------------------------------------ scene

        private static SComp Get(SNode n, string k) => n.comps.FirstOrDefault(c => c.k == k);

        private static bool IsSkipped(SData data, int index)
        {
            for (int i = index; i >= 0; i = data.nodes[i].parent)
            {
                SNode n = data.nodes[i];
                if (SkipNodes.Contains(n.name) || n.name.StartsWith("Blood")) return true;
                if (n.name == "Head" && n.parent >= 0 && data.nodes[n.parent].name == "Hip") return true;
            }

            return false;
        }

        private static GameObject[] BuildNodes(SData data, Dictionary<int, Sprite> sprites, Dictionary<int, PhysicsMaterial2D> mats)
        {
            var gos = new GameObject[data.nodes.Length];
            Texture bgTex = AssetDatabase.LoadAssetAtPath<Texture>(Root + "/Textures/Ref_bg.jpg");
            Font arial = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            for (int idx = 0; idx < data.nodes.Length; idx++)
            {
                SNode n = data.nodes[idx];
                if (IsSkipped(data, idx)) continue;

                bool isUI = Get(n, "rect") != null;
                var go = isUI ? new GameObject(n.name, typeof(RectTransform)) : new GameObject(n.name);
                gos[idx] = go;
                if (n.parent >= 0 && gos[n.parent] != null) go.transform.SetParent(gos[n.parent].transform, false);

                if (!isUI)
                {
                    go.transform.localPosition = new Vector3(n.pos[0], n.pos[1], n.pos[2]);
                    go.transform.localRotation = new Quaternion(n.rot[0], n.rot[1], n.rot[2], n.rot[3]);
                    go.transform.localScale = new Vector3(n.scl[0], n.scl[1], n.scl[2] == 0 ? 1 : n.scl[2]);
                }

                bool isCharacterRoot = n.name.StartsWith("Sprunky");
                bool isHip = n.name == "Hip";
                bool hasButton = Get(n, "button") != null;

                foreach (SComp c in n.comps)
                {
                    switch (c.k)
                    {
                        case "sr":
                        {
                            var sr = go.AddComponent<SpriteRenderer>();
                            Sprite sp;
                            if (c.i[0] != 0 && sprites.TryGetValue(c.i[0], out sp)) sr.sprite = sp;
                            sr.color = new Color(c.f[0], c.f[1], c.f[2], c.f[3]);
                            sr.flipX = c.f[4] > 0.5f;
                            sr.flipY = c.f[5] > 0.5f;
                            int mode = (int)c.f[6];
                            if (mode != 0)
                            {
                                sr.drawMode = mode == 1 ? SpriteDrawMode.Sliced : SpriteDrawMode.Tiled;
                                sr.tileMode = SpriteTileMode.Continuous;
                                sr.size = new Vector2(c.f[7], c.f[8]);
                            }

                            sr.sortingOrder = (int)c.f[9];
                            break;
                        }
                        case "box":
                        {
                            if (c.f[4] > 0.5f || isHip) break; // triggers (hit areas) are not needed
                            var box = go.AddComponent<BoxCollider2D>();
                            box.size = new Vector2(c.f[0], c.f[1]);
                            box.offset = new Vector2(c.f[2], c.f[3]);
                            PhysicsMaterial2D m;
                            if (c.i[0] != 0 && mats.TryGetValue(c.i[0], out m)) box.sharedMaterial = m;
                            break;
                        }
                        case "circle":
                        {
                            var circle = go.AddComponent<CircleCollider2D>();
                            circle.radius = c.f[0];
                            PhysicsMaterial2D m;
                            if (c.i[0] != 0 && mats.TryGetValue(c.i[0], out m)) circle.sharedMaterial = m;
                            break;
                        }
                        case "rb":
                        {
                            if (isCharacterRoot) break;
                            var rb = go.AddComponent<Rigidbody2D>();
                            int type = (int)c.f[0];
                            rb.bodyType = type == 0 ? RigidbodyType2D.Dynamic : type == 1 ? RigidbodyType2D.Kinematic : RigidbodyType2D.Static;
                            if (rb.bodyType == RigidbodyType2D.Dynamic) rb.mass = c.f[3];
                            rb.linearDamping = c.f[4];
                            rb.angularDamping = c.f[5];
                            rb.gravityScale = c.f[6];
                            rb.interpolation = c.f[7] > 0.5f ? RigidbodyInterpolation2D.Interpolate : RigidbodyInterpolation2D.None;
                            rb.constraints = (RigidbodyConstraints2D)(int)c.f[9];
                            break;
                        }
                        case "target":
                        {
                            if (n.name != "Potion") break;
                            var tj = go.AddComponent<TargetJoint2D>();
                            tj.autoConfigureTarget = false;
                            tj.maxForce = 400f;
                            tj.frequency = 6f;
                            tj.dampingRatio = 1f;
                            tj.enabled = false;
                            break;
                        }
                        case "rect":
                        {
                            if (n.parent < 0) break; // root canvas is driven by Canvas
                            var rt = (RectTransform)go.transform;
                            float[] f = c.f;
                            rt.pivot = new Vector2(f[0], f[1]);
                            rt.anchorMin = new Vector2(f[2], f[3]);
                            rt.anchorMax = new Vector2(f[4], f[5]);
                            rt.sizeDelta = new Vector2(f[6], f[7]);
                            rt.anchoredPosition3D = new Vector3(f[8], f[9], f[10]);
                            rt.localRotation = new Quaternion(f[11], f[12], f[13], f[14]);
                            rt.localScale = new Vector3(f[15], f[16], f[17]);
                            break;
                        }
                        case "canvas":
                        {
                            var canvas = go.AddComponent<Canvas>();
                            bool cameraSpace = c.f[0] > 0.5f;
                            canvas.renderMode = cameraSpace ? RenderMode.ScreenSpaceCamera : RenderMode.ScreenSpaceOverlay;
                            canvas.sortingOrder = (int)c.f[1];
                            if (cameraSpace) canvas.planeDistance = 50f;
                            if (!cameraSpace) go.AddComponent<GraphicRaycaster>();
                            go.name = cameraSpace ? "Canvas_BG" : "Canvas_UI";
                            break;
                        }
                        case "scaler":
                        {
                            var scaler = go.AddComponent<CanvasScaler>();
                            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                            scaler.referenceResolution = new Vector2(c.f[0], c.f[1]);
                            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
                            break;
                        }
                        case "image":
                        {
                            var img = go.AddComponent<Image>();
                            Sprite sp;
                            if (c.i[0] != 0 && sprites.TryGetValue(c.i[0], out sp)) img.sprite = sp;
                            img.color = new Color(c.f[0], c.f[1], c.f[2], c.f[3]);
                            img.raycastTarget = hasButton;
                            break;
                        }
                        case "rawimage":
                        {
                            var raw = go.AddComponent<RawImage>();
                            raw.texture = bgTex;
                            raw.raycastTarget = false;
                            break;
                        }
                        case "aspect":
                        {
                            var fitter = go.AddComponent<AspectRatioFitter>();
                            fitter.aspectMode = (AspectRatioFitter.AspectMode)(int)c.f[0];
                            fitter.aspectRatio = c.f[1];
                            break;
                        }
                        case "text":
                        {
                            Color color = new Color(c.f[5], c.f[6], c.f[7], c.f[8]);
                            string spriteName;
                            if (TextImages.TryGetValue(c.s, out spriteName))
                            {
                                var img = go.AddComponent<Image>();
                                img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Textures/UI/" + spriteName + ".png");
                                img.color = color;
                                img.preserveAspect = true;
                                img.raycastTarget = false;
                            }
                            else
                            {
                                var text = go.AddComponent<Text>();
                                text.text = c.s;
                                text.font = arial;
                                text.fontSize = 56;
                                text.color = color;
                                text.alignment = TextAnchor.MiddleLeft;
                                text.horizontalOverflow = HorizontalWrapMode.Overflow;
                                text.raycastTarget = false;
                            }

                            break;
                        }
                    }
                }

                if (hasButton)
                {
                    var button = go.AddComponent<Button>();
                    button.transition = Selectable.Transition.None;
                    button.targetGraphic = go.GetComponent<Graphic>();
                }
            }

            // joints need every rigidbody to exist first
            for (int idx = 0; idx < data.nodes.Length; idx++)
            {
                if (gos[idx] == null) continue;
                SNode n = data.nodes[idx];
                SComp c = Get(n, "hinge");
                if (c == null) continue;
                var rb = gos[idx].GetComponent<Rigidbody2D>();
                int other = c.i[0];
                if (rb == null || other < 0 || other == idx || gos[other] == null) continue;
                var connected = gos[other].GetComponent<Rigidbody2D>();
                if (connected == null) continue;

                var hinge = gos[idx].AddComponent<HingeJoint2D>();
                hinge.connectedBody = connected;
                hinge.autoConfigureConnectedAnchor = false;
                hinge.enableCollision = false;

                if (n.name == "Hip")
                {
                    // pin: hip_mid hangs on the kinematic Hip body, torso kept roughly upright
                    hinge.anchor = Vector2.zero;
                    hinge.connectedAnchor = connected.transform.InverseTransformPoint(gos[idx].transform.position);
                    hinge.useLimits = true;
                    hinge.limits = new JointAngleLimits2D { min = -12f, max = 12f };
                }
                else
                {
                    hinge.anchor = new Vector2(c.f[2], c.f[3]);
                    hinge.connectedAnchor = new Vector2(c.f[4], c.f[5]);
                    hinge.useLimits = c.f[9] > 0.5f;
                    hinge.limits = new JointAngleLimits2D { min = c.f[0], max = c.f[1] };
                }
            }

            // EventSystem
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            es.transform.SetSiblingIndex(1);

            return gos;
        }

        // ------------------------------------------------------------------ wiring

        private static GameObject Find(SData data, GameObject[] gos, string name, string parentName = null)
        {
            for (int i = 0; i < data.nodes.Length; i++)
            {
                if (gos[i] == null || gos[i].name != name) continue;
                if (parentName != null && (data.nodes[i].parent < 0 || data.nodes[data.nodes[i].parent].name != parentName)) continue;
                return gos[i];
            }

            return null;
        }

        private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null)
            {
                Debug.LogError("[PotionBuilder] Field not found " + field + " on " + target);
                return;
            }

            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(UnityEngine.Object target, string field, bool value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray<T>(UnityEngine.Object target, string field, IList<T> values) where T : UnityEngine.Object
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            p.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Wire(SData data, GameObject[] gos, Dictionary<int, Sprite> sprites, ParticleSystem blood, ParticleSystem power)
        {
            // camera
            GameObject camGo = Find(data, gos, "Main Camera");
            var cam = camGo.AddComponent<Camera>();
            camGo.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();
            cam.orthographic = true;
            cam.orthographicSize = data.camSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(data.camColor[0], data.camColor[1], data.camColor[2], 1f);
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 1000f;
            var follow = camGo.AddComponent<CameraFollow2D>();

            GameObject bgCanvas = Find(data, gos, "Canvas_BG");
            if (bgCanvas != null) bgCanvas.GetComponent<Canvas>().worldCamera = cam;

            // characters
            RagdollCharacter player = null;
            var enemies = new List<RagdollCharacter>();
            for (int idx = 0; idx < data.nodes.Length; idx++)
            {
                if (gos[idx] == null || !data.nodes[idx].name.StartsWith("Sprunky")) continue;
                GameObject root = gos[idx];
                SNode node = data.nodes[idx];
                SComp powerComp = Get(node, "power");
                bool isPlayer = powerComp != null;

                var character = root.AddComponent<RagdollCharacter>();
                SetBool(character, "_isPlayer", isPlayer);

                Transform parts = root.transform.Find("Parts");
                Transform hip = root.transform.Find("Hip");
                Transform head = parts.Find("head_mid");
                Set(character, "_hip", hip.GetComponent<Rigidbody2D>());
                Set(character, "_pin", hip.GetComponent<HingeJoint2D>());
                Set(character, "_head", head);
                Transform hint = head.Find("Hint");
                if (hint != null)
                {
                    hint.gameObject.AddComponent<BobTween>();
                    hint.gameObject.SetActive(false);
                    Set(character, "_hint", hint.gameObject);
                }

                var rbs = new List<Rigidbody2D>();
                foreach (Transform part in parts)
                {
                    var rb = part.GetComponent<Rigidbody2D>();
                    if (rb == null) continue;
                    rbs.Add(rb);
                    var rp = part.gameObject.AddComponent<RagdollPart>();
                    Set(rp, "_owner", character);
                    Transform skin = part.Find("Skin");
                    Transform meat = part.Find("Meat");
                    if (skin != null) Set(rp, "_skin", skin.gameObject);
                    if (meat != null) Set(rp, "_meat", meat.gameObject);
                }

                SetArray(character, "_parts", rbs);
                string[] upright = { "hip_mid", "abdomen_mid", "chest_mid", "head_mid", "thigh_front", "shin_front", "thigh_back", "shin_back" };
                SetArray(character, "_torso", rbs.Where(r => upright.Contains(r.name)).ToList());

                if (isPlayer)
                {
                    player = character;
                    var skins = new List<SpriteRenderer>();
                    var powerSkins = new List<Sprite>();
                    for (int j = 0; j + 1 < powerComp.i.Length; j += 2)
                    {
                        int rendNode = powerComp.i[j];
                        Sprite sp;
                        if (rendNode < 0 || gos[rendNode] == null || !sprites.TryGetValue(powerComp.i[j + 1], out sp)) continue;
                        skins.Add(gos[rendNode].GetComponent<SpriteRenderer>());
                        powerSkins.Add(sp);
                    }

                    SetArray(character, "_skins", skins);
                    SetArray(character, "_powerSkins", powerSkins);

                    Transform followPoint = head.Find("CameraFollow");
                    Set(follow, "_target", followPoint != null ? followPoint : head);
                }
                else
                {
                    enemies.Add(character);
                }
            }

            // potion
            GameObject potionGo = Find(data, gos, "Potion");
            var potion = potionGo.AddComponent<PotionItem>();
            Set(potion, "_rb", potionGo.GetComponent<Rigidbody2D>());
            Set(potion, "_joint", potionGo.GetComponent<TargetJoint2D>());
            Transform potionHint = potionGo.transform.Find("Hint");
            if (potionHint != null)
            {
                potionHint.gameObject.AddComponent<BobTween>();
                potionHint.gameObject.SetActive(true);
                Set(potion, "_hint", potionHint.gameObject);
            }

            // audio
            var audioGo = new GameObject("AudioManager");
            var music = audioGo.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;
            music.volume = 0.6f;
            music.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/bgm.mp3");
            var sfx = audioGo.AddComponent<AudioSource>();
            sfx.playOnAwake = false;

            // UI
            GameObject endUI = Find(data, gos, "EndUI");
            if (endUI != null) endUI.AddComponent<CanvasGroup>();

            // game manager
            var gm = new GameObject("GameManager");
            var game = gm.AddComponent<PotionGame>();
            var drag = gm.AddComponent<DragInput>();
            Set(drag, "_camera", cam);

            // touch marker (translucent circle under the finger, like the reference)
            GameObject uiCanvas = Find(data, gos, "Canvas_UI");
            if (uiCanvas != null)
            {
                var circle = new GameObject("TouchCircle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                circle.transform.SetParent(uiCanvas.transform, false);
                GameObject endUiGo = Find(data, gos, "EndUI");
                if (endUiGo != null) circle.transform.SetSiblingIndex(endUiGo.transform.GetSiblingIndex());
                var crt = (RectTransform)circle.transform;
                crt.sizeDelta = new Vector2(90f, 90f);
                var cimg = circle.GetComponent<Image>();
                cimg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Textures/UI/TouchCircle.png");
                cimg.raycastTarget = false;
                circle.SetActive(false);
                Set(drag, "_touchCircle", crt);

                // single target arrow (edge indicator / points at the head when on screen)
                var arrowGo = new GameObject("TargetArrow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                arrowGo.transform.SetParent(uiCanvas.transform, false);
                if (endUiGo != null) arrowGo.transform.SetSiblingIndex(endUiGo.transform.GetSiblingIndex());
                var art = (RectTransform)arrowGo.transform;
                art.sizeDelta = new Vector2(110f, 110f);
                var aimg = arrowGo.GetComponent<Image>();
                aimg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Textures/Game_arrow_100x100.png");
                aimg.color = new Color(0f, 1f, 0.827f, 1f);
                aimg.preserveAspect = true;
                aimg.raycastTarget = false;
                arrowGo.SetActive(false);
                var indicator = gm.AddComponent<TargetIndicator>();
                Set(indicator, "_arrow", art);
                Set(indicator, "_camera", cam);

                // tutorial hand: drag from the player to the current target
                var handGo = new GameObject("DragHand", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                handGo.transform.SetParent(uiCanvas.transform, false);
                if (endUiGo != null) handGo.transform.SetSiblingIndex(endUiGo.transform.GetSiblingIndex());
                var hrt = (RectTransform)handGo.transform;
                hrt.pivot = new Vector2(0.25f, 0.96f);
                hrt.sizeDelta = new Vector2(109f, 128f);
                hrt.localScale = new Vector3(1.8f, 1.8f, 1f);
                var himg = handGo.GetComponent<Image>();
                himg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Texture/UI/icon_hand.png");
                himg.preserveAspect = true;
                himg.raycastTarget = false;
                handGo.SetActive(false);
                var dragHand = gm.AddComponent<TutorialDragHand>();
                Set(dragHand, "_hand", hrt);
                Set(dragHand, "_camera", cam);
                Set(game, "_dragHand", dragHand);
            }

            Set(game, "_player", player);
            SetArray(game, "_enemies", enemies);
            Set(game, "_potion", potion);
            Set(game, "_cameraFollow", follow);
            Set(game, "_tut", Find(data, gos, "Tut"));
            GameObject hand = Find(data, gos, "Hand", "Tut");
            if (hand != null)
            {
                var handImage = hand.GetComponent<Image>();
                Sprite handSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Texture/UI/icon_hand.png");
                if (handImage != null && handSprite != null)
                {
                    handImage.sprite = handSprite;
                    handImage.preserveAspect = true;
                }
            }

            Set(game, "_tutHand", hand != null ? hand.transform : null);
            Set(game, "_tut2", Find(data, gos, "Tut2"));
            Set(game, "_endUI", endUI);
            GameObject endTitle = Find(data, gos, "Text", "EndUI");
            Set(game, "_endTitle", endTitle != null ? endTitle.GetComponent<Graphic>() : null);
            GameObject cta = Find(data, gos, "CTA", "EndUI");
            Set(game, "_cta", cta != null ? cta.transform : null);
            GameObject endCard = Find(data, gos, "EndCard");
            Set(game, "_endCard", endCard != null ? endCard.GetComponent<Button>() : null);
            GameObject footer = Find(data, gos, "Footer");
            Set(game, "_footer", footer != null ? footer.GetComponent<Button>() : null);
            Set(game, "_bloodPrefab", blood);
            Set(game, "_powerFxPrefab", power);
            Set(game, "_music", music);
            Set(game, "_sfx", sfx);
            Set(game, "_bgm", music.clip);
            Set(game, "_deathClip", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/death.mp3"));
            Set(game, "_hitClip", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/ugh.mp3"));
            Set(game, "_potionClip", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/potion_magic.wav"));
            Set(game, "_powerClip", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/power_roar.mp3"));

            // the dark tutorial overlay in the reference is lighter than its stored alpha suggests
            GameObject mask = Find(data, gos, "Mask", "Tut");
            if (mask != null)
            {
                var img = mask.GetComponent<Image>();
                img.color = new Color(0f, 0f, 0f, 0.45f);
            }

            // apply authored active flags last
            for (int idx = 0; idx < data.nodes.Length; idx++)
            {
                if (gos[idx] == null || data.nodes[idx].name == "Hint") continue;
                gos[idx].SetActive(data.nodes[idx].active == 1);
            }
        }

        /// <summary>
        /// 2D joints misbehave under negative scale (mirrored ragdolls spin forever). Replace the root mirror
        /// by mirroring every child (position, rotation, sprite flip, collider offsets, joint anchors/limits):
        /// same look, positive scale.
        /// </summary>
        [MenuItem("Tools/Potion Playable/Unmirror Characters In Open Scene")]
        public static void UnmirrorCharactersInOpenScene()
        {
            int count = 0;
            foreach (RagdollCharacter character in UnityEngine.Object.FindObjectsByType<RagdollCharacter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (UnmirrorCharacter(character.transform)) count++;
            }

            if (count > 0) EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[PotionBuilder] Unmirrored " + count + " character(s).");
        }

        private static bool UnmirrorCharacter(Transform root)
        {
            Vector3 s = root.localScale;
            if (s.x >= 0f) return false;

            Undo.RegisterFullObjectHierarchyUndo(root.gameObject, "Unmirror character");
            root.localScale = new Vector3(-s.x, s.y, s.z);

            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t == root) continue;
                Vector3 p = t.localPosition;
                t.localPosition = new Vector3(-p.x, p.y, p.z);
                Vector3 e = t.localEulerAngles;
                t.localEulerAngles = new Vector3(e.x, e.y, -e.z);

                foreach (SpriteRenderer sr in t.GetComponents<SpriteRenderer>()) sr.flipX = !sr.flipX;
                foreach (BoxCollider2D box in t.GetComponents<BoxCollider2D>()) box.offset = new Vector2(-box.offset.x, box.offset.y);
                foreach (CircleCollider2D circle in t.GetComponents<CircleCollider2D>()) circle.offset = new Vector2(-circle.offset.x, circle.offset.y);
                foreach (HingeJoint2D hinge in t.GetComponents<HingeJoint2D>())
                {
                    hinge.anchor = new Vector2(-hinge.anchor.x, hinge.anchor.y);
                    hinge.connectedAnchor = new Vector2(-hinge.connectedAnchor.x, hinge.connectedAnchor.y);
                    JointAngleLimits2D lim = hinge.limits;
                    hinge.limits = new JointAngleLimits2D { min = -lim.max, max = -lim.min };
                }
            }

            return true;
        }

        private static void AddToBuildSettings()
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            scenes.RemoveAll(s => s.path == ScenePath);
            foreach (EditorBuildSettingsScene s in scenes) s.enabled = false;
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
