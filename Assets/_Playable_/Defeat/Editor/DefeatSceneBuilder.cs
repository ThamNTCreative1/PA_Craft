using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DefeatPlayable.EditorTools
{
    /// <summary>
    /// One-shot builder: recreates the DEFEAT reference level (decoded from its Luna bundle into
    /// Data/defeat_scene.json) as Defeat.unity and wires the gameplay scripts.
    /// Refuses to overwrite an existing Defeat.unity so manual edits are never lost.
    /// </summary>
    public static class DefeatSceneBuilder
    {
        private const string Root = "Assets/_Playable_/Defeat";
        private const string ScenePath = Root + "/Defeat.unity";
        private const string AnchoredMonster = "Sprunky_1";

        [Serializable] private class SData { public SSprite[] sprites; public SNode[] nodes; public SMat[] mats; public float camSize; public float[] camColor; }
        [Serializable] private class SSprite { public int id; public string name; public string tex; public int x, y, w, h; public float pivX, pivY, ppu; }
        [Serializable] private class SNode { public int id; public string name; public int parent; public int active; public int layer; public float[] pos, rot, scl; public SComp[] comps; }
        [Serializable] private class SComp { public string k; public float[] f; public int[] i; public string s; }
        [Serializable] private class SMat { public int id; public string name; public float friction, bounce; }

        private static readonly Dictionary<string, string> TextImages = new Dictionary<string, string>
        {
            { "CAN YOU DEFEAT\nTHEM ALL?", "Text_CanYouDefeat" },
            { "ROTATE The PLATFORM", "Text_PushThem" },
            { "TAP To DROP BOMB", "Text_TapBomb" },
            { "YOU LOSE", "Text_YouLose" },
            { "YOU WIN", "Text_YouWin" },
            { "TRY AGAIN", "Text_TryAgain" },
            { "NEXT LEVEL", "Text_NextLevel" },
        };

        private static readonly HashSet<string> SkipNodes = new HashSet<string>
        {
            "EventSystem", "GameManager", "LunaManager", "AudioManager", "DragController", "DropController", "MonitorPixels", "view", "Info"
        };

        [MenuItem("Tools/Defeat Playable/Build Scene")]
        public static void Build()
        {
            if (File.Exists(ScenePath))
            {
                Debug.LogError("[DefeatBuilder] " + ScenePath + " already exists - delete it first if you really want to rebuild (manual edits would be lost).");
                return;
            }

            if (SceneManager.GetActiveScene().isDirty)
            {
                Debug.LogError("[DefeatBuilder] Save the currently open scene first.");
                return;
            }

            SData data = JsonUtility.FromJson<SData>(File.ReadAllText(Root + "/Data/defeat_scene.json"));
            Dictionary<int, Sprite> sprites = ImportSprites(data);
            ImportUiSprites();
            Dictionary<int, PhysicsMaterial2D> mats = CreatePhysicsMaterials(data);
            ParticleSystem acidFx = CreateParticlePrefab("FX_AcidSplash", new Color(0.75f, 1f, 0.3f), Color.white, 26, 2f, 5f, 0.08f, 0.2f, 1.2f);
            ParticleSystem hitFx = CreateParticlePrefab("FX_Hit", Color.white, new Color(1f, 0.9f, 0.4f), 14, 2f, 5f, 0.06f, 0.14f, 0.5f);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject[] gos = BuildNodes(data, sprites, mats);
            Wire(data, gos, sprites, acidFx, hitFx);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings();
            Debug.Log("[DefeatBuilder] Built " + ScenePath);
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
                    Debug.LogWarning("[DefeatBuilder] Missing texture " + path);
                    continue;
                }

                List<SSprite> list = group.ToList();
                string k = group.Key;
                int texW, texH;
                importer.GetSourceTextureWidthAndHeight(out texW, out texH);
                // a lone sprite that does not cover the whole texture still needs a sprite rect
                bool single = list.Count == 1 && list[0].x == 0 && list[0].y == 0 && list[0].w == texW && list[0].h == texH;
                bool tiled = k.Contains("wall") || k.Contains("ground") || k.Contains("platform") || k.Contains("axit");
                bool pixel = !k.Contains("unnamed") && !k.Contains("bg");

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
                settings.spriteMode = single ? (int)SpriteImportMode.Single : (int)SpriteImportMode.Multiple;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();

                if (!single)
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
                    Sprite sp = single ? loaded.FirstOrDefault() : loaded.FirstOrDefault(x => x.name == s.name);
                    if (sp != null) result[s.id] = sp;
                    else Debug.LogWarning("[DefeatBuilder] Sprite not found " + s.name + " in " + path);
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
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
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
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.1f;
            go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);

            ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = mat;
            renderer.sortingOrder = 9500;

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
                // kinematic animation puppet of the reference characters - replaced by Monster balance + pin
                if (n.name == "Hip" && n.parent >= 0 && data.nodes[n.parent].name.StartsWith("Sprunky")) return true;
            }

            return false;
        }

        private static int MonsterIndex(SData data, int index)
        {
            for (int i = index; i >= 0; i = data.nodes[i].parent)
            {
                SNode n = data.nodes[i];
                if (n.name.StartsWith("Sprunky"))
                {
                    int c = 0;
                    for (int j = 0; j < i; j++)
                    {
                        if (data.nodes[j].name.StartsWith("Sprunky")) c++;
                    }

                    return c;
                }
            }

            return -1;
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
                bool hasButton = Get(n, "button") != null && n.name != "StartScene";
                int monster = MonsterIndex(data, idx);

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

                            sr.sortingOrder = (int)c.f[9] + (monster >= 0 ? 1000 + monster * 1000 : 0);
                            break;
                        }
                        case "box":
                        {
                            bool trigger = c.f[4] > 0.5f;
                            if (trigger && n.name != "Acid") break; // limb hit areas are not needed
                            var box = go.AddComponent<BoxCollider2D>();
                            box.size = new Vector2(c.f[0], c.f[1]);
                            box.offset = new Vector2(c.f[2], c.f[3]);
                            box.isTrigger = trigger;
                            PhysicsMaterial2D m;
                            if (c.i[0] != 0 && mats.TryGetValue(c.i[0], out m)) box.sharedMaterial = m;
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
                            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
                            rb.constraints = (RigidbodyConstraints2D)(int)c.f[9];
                            break;
                        }
                        case "rect":
                        {
                            if (n.parent < 0) break;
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
                            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                            scaler.matchWidthOrHeight = 0f;
                            break;
                        }
                        case "image":
                        {
                            var img = go.AddComponent<Image>();
                            Sprite sp;
                            if (c.i[0] != 0 && sprites.TryGetValue(c.i[0], out sp)) img.sprite = sp;
                            img.color = new Color(c.f[0], c.f[1], c.f[2], c.f[3]);
                            img.raycastTarget = hasButton;
                            img.preserveAspect = img.sprite != null;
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
                                text.fontSize = 52;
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
                if (rb == null) continue;
                int other = c.i[0];
                Rigidbody2D connected = other >= 0 && other != idx && gos[other] != null ? gos[other].GetComponent<Rigidbody2D>() : null;
                if (other >= 0 && connected == null) continue;

                var hinge = gos[idx].AddComponent<HingeJoint2D>();
                hinge.connectedBody = connected;
                hinge.autoConfigureConnectedAnchor = false;
                hinge.enableCollision = false;
                hinge.anchor = new Vector2(c.f[2], c.f[3]);
                hinge.connectedAnchor = new Vector2(c.f[4], c.f[5]);
                hinge.useLimits = c.f[9] > 0.5f;
                hinge.limits = new JointAngleLimits2D { min = c.f[0], max = c.f[1] };
            }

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
                Debug.LogError("[DefeatBuilder] Field not found " + field + " on " + target);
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

        private static void SetFloats(UnityEngine.Object target, string field, IList<float> values)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            p.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) p.GetArrayElementAtIndex(i).floatValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Sprite LoadUi(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Textures/UI/" + name + ".png");

        private static void Wire(SData data, GameObject[] gos, Dictionary<int, Sprite> sprites, ParticleSystem acidFx, ParticleSystem hitFx)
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

            GameObject bgCanvas = Find(data, gos, "Canvas_BG");
            GameObject uiCanvas = Find(data, gos, "Canvas_UI");
            if (bgCanvas != null) bgCanvas.GetComponent<Canvas>().worldCamera = cam;

            var view = camGo.AddComponent<DefeatPlayable.ResponsiveView>();
            Set(view, "_camera", cam);
            SetArray(view, "_scalers", new[] { bgCanvas, uiCanvas }.Where(g => g != null).Select(g => g.GetComponent<CanvasScaler>()).Where(s => s != null).ToList());

            // plank
            GameObject plankGo = Find(data, gos, "Platform");
            var plankRb = plankGo.GetComponent<Rigidbody2D>();
            plankRb.bodyType = RigidbodyType2D.Kinematic;
            plankRb.constraints = RigidbodyConstraints2D.None;
            UnityEngine.Object.DestroyImmediate(plankGo.GetComponent<HingeJoint2D>());
            var plank = plankGo.AddComponent<DefeatPlayable.PlankBalance>();
            Set(plank, "_rb", plankRb);

            // acid
            GameObject acidGo = Find(data, gos, "Acid");
            acidGo.AddComponent<DefeatPlayable.AcidPool>();
            var acidBox = acidGo.GetComponent<BoxCollider2D>();
            acidBox.isTrigger = true;

            // monsters
            var monsters = new List<DefeatPlayable.Monster>();
            for (int idx = 0; idx < data.nodes.Length; idx++)
            {
                if (gos[idx] == null || !data.nodes[idx].name.StartsWith("Sprunky")) continue;
                GameObject root = gos[idx];
                var monster = root.AddComponent<DefeatPlayable.Monster>();
                SetBool(monster, "_anchored", root.name == AnchoredMonster);

                Transform parts = root.transform.Find("Parts");
                var rbs = new List<Rigidbody2D>();
                var forces = new List<float>();
                var angles = new List<float>();
                var skins = new List<GameObject>();
                var meats = new List<GameObject>();
                foreach (Transform part in parts)
                {
                    var rb = part.GetComponent<Rigidbody2D>();
                    if (rb == null) continue;
                    rbs.Add(rb);
                    int nodeIdx = Array.IndexOf(gos, part.gameObject);
                    SComp bal = nodeIdx >= 0 ? Get(data.nodes[nodeIdx], "balance") : null;
                    forces.Add(bal != null ? bal.f[1] : 100f);
                    angles.Add(0f); // stand upright (user request) - reference lean was bal.f[0]

                    var mp = part.gameObject.AddComponent<DefeatPlayable.MonsterPart>();
                    Set(mp, "_owner", monster);
                    Set(mp, "_rb", rb);
                    Transform skin = part.Find("Skin");
                    Transform meat = part.Find("Meat");
                    if (skin != null) skins.Add(skin.gameObject);
                    if (meat != null) meats.Add(meat.gameObject);
                }

                SetArray(monster, "_parts", rbs);
                SetFloats(monster, "_balanceForce", forces);
                SetFloats(monster, "_balanceAngle", angles);
                SetArray(monster, "_skins", skins);
                SetArray(monster, "_meats", meats);

                Transform hip = parts.Find("hip_mid");
                var pin = hip.gameObject.AddComponent<HingeJoint2D>();
                pin.connectedBody = plankRb;
                pin.autoConfigureConnectedAnchor = false;
                pin.anchor = Vector2.zero;
                pin.connectedAnchor = plankGo.transform.InverseTransformPoint(hip.position);
                pin.useLimits = false;
                pin.enableCollision = false;
                Set(monster, "_pin", pin);
                monsters.Add(monster);
            }

            GameObject lv1 = Find(data, gos, "LV1");

            // weapon (sword): handle at the finger, blade pointing down
            var weaponGo = new GameObject("Weapon");
            weaponGo.transform.SetParent(lv1.transform.parent, false);
            weaponGo.transform.position = new Vector3(-50f, 2f, 0f);
            var wrb = weaponGo.AddComponent<Rigidbody2D>();
            wrb.bodyType = RigidbodyType2D.Kinematic;
            wrb.interpolation = RigidbodyInterpolation2D.Interpolate;
            wrb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var swordGo = new GameObject("Sprite");
            swordGo.transform.SetParent(weaponGo.transform, false);
            swordGo.transform.localScale = Vector3.one * 2.6f;
            swordGo.transform.localPosition = new Vector3(0.26f, 0.26f, 0f) * 2.6f;
            var swordSr = swordGo.AddComponent<SpriteRenderer>();
            swordSr.sprite = sprites[38090];
            swordSr.sortingOrder = 8000;
            var blade = new GameObject("Blade");
            blade.transform.SetParent(swordGo.transform, false);
            blade.transform.localPosition = Vector3.zero;
            blade.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            var bladeBox = blade.AddComponent<BoxCollider2D>();
            bladeBox.size = new Vector2(0.84f, 0.09f); // blade + hilt
            var weapon = weaponGo.AddComponent<DefeatPlayable.Weapon>();
            Set(weapon, "_rb", wrb);
            Set(weapon, "_blade", bladeBox);
            Set(plank, "_weapon", weapon);
            foreach (DefeatPlayable.Monster m in monsters) Set(m, "_weapon", weapon);

            // bomb
            var bombGo = new GameObject("Bomb");
            bombGo.transform.SetParent(lv1.transform.parent, false);
            var bomb = bombGo.AddComponent<DefeatPlayable.Bomb>();
            var nadeGo = new GameObject("Grenade");
            nadeGo.transform.SetParent(bombGo.transform, false);
            nadeGo.transform.localScale = Vector3.one * 2.2f;
            var nadeSr = nadeGo.AddComponent<SpriteRenderer>();
            nadeSr.sprite = sprites[38258];
            nadeSr.sortingOrder = 9000;
            var exGo = new GameObject("Explosion");
            exGo.transform.SetParent(bombGo.transform, false);
            exGo.transform.localScale = Vector3.one * 3.2f;
            var exSr = exGo.AddComponent<SpriteRenderer>();
            exSr.sortingOrder = 9100;
            var frames = new List<Sprite>();
            for (int id = 38320; id <= 38360; id += 2)
            {
                Sprite sp;
                if (sprites.TryGetValue(id, out sp)) frames.Add(sp);
            }

            exSr.sprite = frames.Count > 0 ? frames[0] : null;
            exGo.SetActive(false);
            Set(bomb, "_grenade", nadeSr);
            Set(bomb, "_explosion", exSr);
            SetArray(bomb, "_frames", frames);

            // audio
            var audioGo = new GameObject("AudioManager");
            var music = audioGo.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;
            music.volume = 0.5f;
            music.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/bgm.mp3");
            var sfx = audioGo.AddComponent<AudioSource>();
            sfx.playOnAwake = false;

            // UI tweaks
            GameObject startScene = Find(data, gos, "StartScene");
            if (startScene != null)
            {
                var img = startScene.GetComponent<Image>();
                if (img != null)
                {
                    img.color = new Color(0f, 0f, 0f, 0f);
                    img.raycastTarget = false;
                }

                Transform start = startScene.transform.Find("Start");
                if (start != null) start.gameObject.SetActive(false);
            }

            GameObject tut4Hand = Find(data, gos, "Hand", "Tut4");
            if (tut4Hand != null) UnityEngine.Object.DestroyImmediate(tut4Hand);

            // tutorial hands use the project's hand icon instead of the reference pixel hand
            Sprite handIcon = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Texture/UI/icon_hand.png");
            if (handIcon != null && uiCanvas != null)
            {
                foreach (Image img in uiCanvas.GetComponentsInChildren<Image>(true))
                {
                    if (img.sprite == null || AssetDatabase.GetAssetPath(img.sprite) != Root + "/Textures/Ref_hand.png") continue;
                    img.sprite = handIcon;
                    img.preserveAspect = true;
                }
            }

            // the drag-tutorial hand holds an upright sword, like the in-game one
            GameObject dragHandGo = Find(data, gos, "Hand", "Tut2");
            if (dragHandGo != null)
            {
                var tutSword = new GameObject("Sword", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                tutSword.transform.SetParent(dragHandGo.transform, false);
                var srt = (RectTransform)tutSword.transform;
                srt.anchorMin = srt.anchorMax = new Vector2(0.5f, 0.5f);
                srt.pivot = new Vector2(0.12f, 0.12f);
                srt.sizeDelta = new Vector2(110f, 110f);
                srt.anchoredPosition = new Vector2(-22f, 50f);
                srt.localRotation = Quaternion.Euler(0f, 0f, 45f);
                var simg = tutSword.GetComponent<Image>();
                simg.sprite = sprites[38090];
                simg.preserveAspect = true;
                simg.raycastTarget = false;

                // sweep the hand + sword across the monsters' bodies (world-space path, any orientation)
                var sweep = dragHandGo.AddComponent<DefeatPlayable.TutorialSweep>();
                Set(sweep, "_camera", cam);
                Set(sweep, "_anchor", plankGo.transform);
                Set(sweep, "_canvas", uiCanvas.transform);
                var sweepSo = new SerializedObject(sweep);
                sweepSo.FindProperty("_fromOffset").vector2Value = new Vector2(-2.2f, 1.15f);
                sweepSo.FindProperty("_toOffset").vector2Value = new Vector2(2.2f, 1.15f);
                sweepSo.ApplyModifiedPropertiesWithoutUndo();
            }

            GameObject winText = Find(data, gos, "Text", "WinScene");
            if (winText != null) winText.GetComponent<Image>().color = new Color(0f, 1f, 0.72f, 1f);
            foreach (string end in new[] { "WinScene", "FailScene" })
            {
                GameObject endGo = Find(data, gos, end);
                Transform title = endGo != null ? endGo.transform.Find("Text") : null;
                if (title != null) ((RectTransform)title).sizeDelta = new Vector2(760f, 120f);
                Transform ctaText = endGo != null ? endGo.transform.Find("CTA/Text") : null;
                if (ctaText != null) ((RectTransform)ctaText).sizeDelta = new Vector2(250f, 70f);
            }

            GameObject info = Find(data, gos, "Info");
            Button footer = null;
            if (info != null)
            {
                info.GetComponent<Image>().raycastTarget = true;
                footer = info.AddComponent<Button>();
                footer.transition = Selectable.Transition.None;
            }

            // game manager
            var gm = new GameObject("GameManager");
            var game = gm.AddComponent<DefeatPlayable.DefeatGame>();
            Set(game, "_camera", cam);
            SetArray(game, "_monsters", monsters);
            Set(game, "_plank", plank);
            Set(game, "_weapon", weapon);
            Set(game, "_bomb", bomb);

            Set(game, "_header", startScene != null ? startScene.transform.Find("Header").gameObject : null);
            GameObject buttons = Find(data, gos, "Button", "Canvas");
            Set(game, "_buttons", buttons);
            GameObject left = Find(data, gos, "Left", "Button");
            GameObject right = Find(data, gos, "Right", "Button");
            Set(game, "_swordButton", left.GetComponent<Button>());
            Set(game, "_swordSelected", left.transform.Find("BG").gameObject);
            Set(game, "_swordHand", Find(data, gos, "Tut1"));
            Set(game, "_bombButton", right.GetComponent<Button>());
            Set(game, "_bombHand", Find(data, gos, "Tut3"));
            Set(game, "_bombHint", Find(data, gos, "Tut4"));
            Set(game, "_dragHint", Find(data, gos, "Tut2"));
            GameObject tut2Hand = Find(data, gos, "Hand", "Tut2");
            Set(game, "_dragHand", tut2Hand != null ? tut2Hand.GetComponent<RectTransform>() : null);

            GameObject winScene = Find(data, gos, "WinScene");
            GameObject failScene = Find(data, gos, "FailScene");
            Set(game, "_winScene", winScene);
            Set(game, "_failScene", failScene);
            Set(game, "_winStore", winScene.GetComponent<Button>());
            Set(game, "_failStore", failScene.GetComponent<Button>());
            Set(game, "_footer", footer);

            Set(game, "_acidSplashPrefab", acidFx);
            Set(game, "_hitPrefab", hitFx);
            Set(game, "_music", music);
            Set(game, "_sfx", sfx);
            Set(game, "_clickClip", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/click.mp3"));
            Set(game, "_acidClip", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/acid_jar.mp3"));
            Set(game, "_bombStartClip", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/grenade_start.mp3"));
            Set(game, "_bombBoomClip", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/grenade_boom.mp3"));
            Set(game, "_slashClip", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/slash.mp3"));

            // authored active flags (the UI groups are switched by DefeatGame at runtime)
            for (int idx = 0; idx < data.nodes.Length; idx++)
            {
                if (gos[idx] == null) continue;
                if (data.nodes[idx].name == "Start" && data.nodes[idx].parent >= 0 && data.nodes[data.nodes[idx].parent].name == "StartScene") continue;
                gos[idx].SetActive(data.nodes[idx].active == 1);
            }

            if (buttons != null) buttons.SetActive(true);
            if (startScene != null) startScene.SetActive(true);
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
