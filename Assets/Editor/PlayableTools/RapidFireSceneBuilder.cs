#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RapidFire.Editor
{
    public static class RapidFireSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/SampleScene.unity";
        private const string SpriteFolder = "Assets/Outsources/Sprites/";
        private static Font font;

        [MenuItem("Tools/Playable/Rapid Fire/1 - Bake supplied models")]
        public static void BakeModels()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode first.");
            AssetDatabase.Refresh();
            RapidFireModelBaker.Bake("AK47", 0.95f, true);
            RapidFireModelBaker.Bake("LeftHand", 0.5f, false);
            RapidFireModelBaker.Bake("RightHand", 0.5f, false);
            RapidFireModelBaker.Bake("Drowned", 2.1f, false);
            RapidFireModelBaker.BakeDrowned();
            AssetDatabase.SaveAssets();
            Debug.Log("[RapidFire] Supplied models baked into native Unity mesh assets and prefabs.");
        }

        [MenuItem("Tools/Playable/Rapid Fire/2 - Assemble draft in SampleScene")]
        public static void Assemble()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode first.");
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != ScenePath)
                throw new InvalidOperationException("Open " + ScenePath + " before assembling. Current scene is left untouched.");
            if (GameObject.Find("RapidFire") != null)
                throw new InvalidOperationException("RapidFire already exists. Adjust the existing scene instead of duplicating it.");
            GameObject mapAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameAsset/Model/Map/CityMap.fbx");
            if (mapAsset == null) throw new InvalidOperationException("CityMap.fbx has not imported yet.");
            BakeModels();
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Assemble Rapid Fire draft");
            GameObject root = new GameObject("RapidFire");
            Undo.RegisterCreatedObjectUndo(root, "Create Rapid Fire");
            try
            {
                RapidFireGame game = root.AddComponent<RapidFireGame>();
                GameObject mapSource = (GameObject)PrefabUtility.InstantiatePrefab(mapAsset);
                try { CreateMapSlice(mapSource, root.transform); }
                finally { Object.DestroyImmediate(mapSource); }
                Transform stage = Child("GameplayStage", root.transform).transform;
                stage.SetPositionAndRotation(new Vector3(-14.6f, 13.46f, 36f), Quaternion.Euler(0f, 180f, 0f));
                CreateStreetVan(stage);
                ConnectShotAudio(game);
                foreach (Camera oldCamera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
                {
                    Undo.RecordObject(oldCamera, "Disable previous camera"); oldCamera.enabled = false;
                    AudioListener listener = oldCamera.GetComponent<AudioListener>();
                    if (listener != null) { Undo.RecordObject(listener, "Disable previous listener"); listener.enabled = false; }
                }
                Camera camera = Child("RapidFireCamera", stage).AddComponent<Camera>();
                camera.tag = "MainCamera";
                camera.transform.localPosition = new Vector3(0f, 1.65f, 0f);
                camera.transform.localEulerAngles = new Vector3(4f, 0f, 0f);
                camera.fieldOfView = 60f; camera.nearClipPlane = 0.03f; camera.farClipPlane = 300f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.45f, 0.81f, 0.94f);
                camera.gameObject.AddComponent<AudioListener>();
                Transform weaponMount = Child("WeaponMount", camera.transform).transform;
                weaponMount.localPosition = new Vector3(0.1856f, -0.25f, 0.95f);
                Transform weapon = Child("WeaponRig", weaponMount).transform;
                weapon.localScale = Vector3.one * 0.71f;
                Model("AK47", weapon, Vector3.zero, Vector3.zero);
                Transform rightHand = Model("RightHand", weapon, new Vector3(0.023f, -0.15f, -0.21f), new Vector3(-73f, 0f, 3f));
                rightHand.localScale = Vector3.one * 0.60f;
                Transform leftHand = Model("LeftHand", weapon, new Vector3(-0.07f, -0.12f, 0.085f), new Vector3(-83f, 0f, -6f));
                leftHand.localScale = Vector3.one * 0.55f;
                Material flashMaterial = SolidMaterial("MuzzleGold", new Color(1f, 0.75f, 0.13f));
                GameObject flash = Burst("MuzzleFlash", weapon, new Vector3(0f, 0.06f, 0.51f), 0.23f, flashMaterial);
                Material hitMaterial = SolidMaterial("ImpactLime", new Color(0.79f, 1f, 0.42f));
                RapidFireZombie[] zombies = new RapidFireZombie[3];
                for (int i = 0; i < zombies.Length; i++)
                {
                    GameObject slot = Child("ZombieSlot_" + (i + 1), stage);
                    float x = (i - 1) * 1.12f + 0.32f;
                    slot.transform.localPosition = new Vector3(x, 0f, 11f + i * 0.85f);
                    Transform visual = Model("DrownedStreet", slot.transform, Vector3.zero, new Vector3(0f, 180f, 0f));
                    zombies[i] = slot.AddComponent<RapidFireZombie>();
                    Set(zombies[i], "visual", visual);
                    Set(zombies[i], "leftArm", visual.Find("LeftArm"));
                    Set(zombies[i], "rightArm", visual.Find("RightArm"));
                    Set(zombies[i], "leftLeg", visual.Find("LeftLeg"));
                    Set(zombies[i], "rightLeg", visual.Find("RightLeg"));
                    Set(zombies[i], "impact", Burst("Impact", slot.transform, new Vector3(0f, 1.29f, -0.33f), 0.50f, hitMaterial).transform);
                }
                SerializedObject controller = new SerializedObject(game);
                SerializedProperty pool = controller.FindProperty("zombies"); pool.arraySize = 3;
                for (int i = 0; i < 3; i++) pool.GetArrayElementAtIndex(i).objectReferenceValue = zombies[i];
                controller.ApplyModifiedPropertiesWithoutUndo();
                Set(game, "weapon", weapon); Set(game, "muzzleFlash", flash);
                CreateUI(root.transform, camera, weaponMount, game);
                Selection.activeGameObject = stage.gameObject;
                EditorSceneManager.MarkSceneDirty(root.scene);
                AssetDatabase.SaveAssets();
                Undo.CollapseUndoOperations(undoGroup);
                Debug.LogWarning("[RapidFire] Draft assembled, NOT saved. Review gameplay framing with Tools/Playable/Capture All before saving.");
            }
            catch
            {
                Undo.RevertAllDownToGroup(undoGroup);
                throw;
            }
        }

        private static void CreateUI(Transform root, Camera camera, Transform weaponMount, RapidFireGame game)
        {
            GameObject ui = new GameObject("RapidFireUI", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            ui.transform.SetParent(root, false);
            Canvas canvas = ui.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            CanvasScaler scaler = ui.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            RapidFireCanvasFit fit = ui.AddComponent<RapidFireCanvasFit>();
            Set(fit, "renderCamera", camera);
            Set(fit, "weaponMount", weaponMount);
            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject events = Child("EventSystem", root);
                events.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
                events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                events.AddComponent<StandaloneInputModule>();
#endif
            }

            Color navy = new Color(0.07f, 0.13f, 0.21f, 0.92f);
            Color green = new Color(0.62f, 0.99f, 0.30f);
            Image ammoPanel = ImageUI("HoldAmmoBar", ui.transform, navy, 0.045f, 0.965f, 415f, 104f);
            ammoPanel.rectTransform.pivot = new Vector2(0f, 1f);
            ammoPanel.raycastTarget = true;
            Set(ammoPanel.gameObject.AddComponent<RapidFireHoldButton>(), "game", game);
            SpriteImage("Rifle", ammoPanel.transform, "03_Rifle_Icon", 0.29f, 0.50f, 190f, 79f, Vector2.one * 0.5f);
            Text ammo = Label("Ammo", ammoPanel.transform, "90/90", 0.75f, 0.52f, 195f, 76f, 48);
            ammo.color = green;

            Image killPanel = ImageUI("ZombieCounter", ui.transform, navy, 0.955f, 0.965f, 172f, 96f);
            killPanel.rectTransform.pivot = new Vector2(1f, 1f);
            SpriteImage("Zombie", killPanel.transform, "04_Zombie_Counter", 0.29f, 0.50f, 73f, 69f, Vector2.one * 0.5f);
            Text kills = Label("Kills", killPanel.transform, "0", 0.72f, 0.51f, 84f, 62f, 43);

            Image fire = SpriteImage("HoldFire", ui.transform, "09_Ammo_Button", 0.865f, 0.165f, 165f, 165f, Vector2.one * 0.5f);
            fire.raycastTarget = true;
            Set(fire.gameObject.AddComponent<RapidFireHoldButton>(), "game", game);
            Text crosshair = Label("Crosshair", ui.transform, "+", 0.5f, 0.5f, 56f, 56f, 42);
            crosshair.color = new Color(1f, 1f, 1f, 0.70f);

            RectTransform tutorial = Rect("Tutorial", ui.transform, 0.045f, 0.965f, 415f, 104f);
            tutorial.pivot = new Vector2(0f, 1f);
            SpriteImage("PointToAmmo", tutorial, "14_RapidFire_TutorialHand", 0.83f, -0.33f,
                128f, 128f, Vector2.one * 0.5f);
            Text prompt = Label("Prompt", tutorial, "HOLD TO FIRE", 0.45f, -0.55f, 340f, 60f, 40);
            prompt.color = new Color(1f, 0.94f, 0.41f);
            TextShade(prompt, new Color(0.08f, 0.13f, 0.19f), 3f);

            Image end = ImageUI("EndCard", ui.transform, new Color(0.025f, 0.04f, 0.06f, 0.77f), 0.5f, 0.5f, 0f, 0f);
            RectTransform er = end.rectTransform;
            er.anchorMin = Vector2.zero;
            er.anchorMax = Vector2.one;
            er.offsetMin = Vector2.zero;
            er.offsetMax = Vector2.zero;
            end.raycastTarget = true;
            Text title = Label("Title", end.transform, "ZOMBIES WIN", 0.5f, 0.605f, 875f, 140f, 99);
            title.color = green;
            TextShade(title, new Color(0.07f, 0.16f, 0.10f), 8f);
            Text result = Label("Result", end.transform, "0 ZOMBIES  /  90 SHOTS", 0.5f, 0.505f, 730f, 79f, 43);
            ImageUI("ButtonBase", end.transform, new Color(0.15f, 0.36f, 0.06f), 0.5f, 0.388f, 488f, 124f);
            Image cta = ImageUI("PlayNow", end.transform, new Color(0.51f, 0.88f, 0.12f), 0.5f, 0.4f, 488f, 124f);
            cta.raycastTarget = true;
            Button button = cta.gameObject.AddComponent<Button>();
            button.targetGraphic = cta;
            UnityEventTools.AddPersistentListener(button.onClick, game.Install);
            Text ctaLabel = Label("Caption", cta.transform, "PLAY NOW", 0.5f, 0.5f, 420f, 100f, 58);
            ctaLabel.color = new Color(0.09f, 0.18f, 0.08f);

            Set(game, "ammunitionLabel", ammo);
            Set(game, "killsLabel", kills);
            Set(game, "resultLabel", result);
            Set(game, "tutorial", tutorial.gameObject);
            Set(game, "endCard", end.gameObject);
            end.gameObject.SetActive(false);
        }

        private static void TextShade(Text text, Color color, float distance)
        {
            RectTransform rt = text.rectTransform;
            Text shade = Label(text.name + "Shade", rt.parent, text.text,
                rt.anchorMin.x, rt.anchorMin.y, rt.sizeDelta.x, rt.sizeDelta.y, text.fontSize);
            shade.rectTransform.anchoredPosition = new Vector2(distance * 0.45f, -distance);
            shade.rectTransform.SetSiblingIndex(rt.GetSiblingIndex());
            shade.color = color;
        }

        private static void CreateStreetVan(Transform stage)
        {
            Transform van = Child("ParkedVan", stage).transform;
            van.localPosition = new Vector3(-2.03f, 0f, 6.9f);
            Material pearl = SolidMaterial("VanPearl", new Color(0.83f, 0.86f, 0.88f));
            Material bumper = SolidMaterial("VanBumper", new Color(0.45f, 0.49f, 0.54f));
            Material rubber = SolidMaterial("VanTires", new Color(0.14f, 0.15f, 0.18f));
            Material glass = SolidMaterial("VanGlass", new Color(0.31f, 0.57f, 0.69f));
            Material glassLight = SolidMaterial("VanGlassLight", new Color(0.56f, 0.77f, 0.83f));
            Material light = SolidMaterial("VanHeadlight", new Color(1f, 0.86f, 0.51f));
            Block("Body", van, new Vector3(0f, 0.75f, 0f), new Vector3(2.0f, 0.91f, 3.55f), pearl);
            Block("Cabin", van, new Vector3(0f, 1.47f, 0.33f), new Vector3(1.82f, 0.65f, 2.67f), pearl);
            Block("Roof", van, new Vector3(0f, 1.81f, 0.41f), new Vector3(1.88f, 0.13f, 2.58f), pearl);
            Block("FrontBumper", van, new Vector3(0f, 0.43f, -1.81f), new Vector3(2.04f, 0.23f, 0.16f), bumper);
            Block("Grille", van, new Vector3(0f, 0.78f, -1.79f), new Vector3(0.62f, 0.31f, 0.05f), bumper);
            foreach (float side in new[] { -1f, 1f })
            {
                Block("Windscreen", van, new Vector3(side * 0.43f, 1.48f, -1.02f), new Vector3(0.77f, 0.44f, 0.07f), glass);
                Block("Headlight", van, new Vector3(side * 0.72f, 0.79f, -1.79f), new Vector3(0.32f, 0.28f, 0.07f), light);
                Block("SideWindow", van, new Vector3(side * 0.92f, 1.48f, -0.42f), new Vector3(0.05f, 0.43f, 0.86f), glassLight);
                foreach (float z in new[] { -1.07f, 1.07f })
                    Block("Tire", van, new Vector3(side * 0.92f, 0.30f, z), new Vector3(0.29f, 0.60f, 0.61f), rubber);
            }
        }

        private static GameObject Burst(string name, Transform parent, Vector3 position, float size, Material material)
        {
            GameObject burst = Child(name, parent);
            burst.transform.localPosition = position;
            for (int i = 0; i < 3; i++)
            {
                GameObject ray = Block("Ray", burst.transform, Vector3.zero, new Vector3(size, size * 0.21f, size * 0.13f), material);
                ray.transform.localEulerAngles = new Vector3(0f, 0f, i * 60f);
            }
            burst.SetActive(false);
            return burst;
        }

        private static GameObject Block(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.SetParent(parent, false);
            block.transform.localPosition = position;
            block.transform.localScale = size;
            Object.DestroyImmediate(block.GetComponent<Collider>());
            Renderer renderer = block.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return block;
        }

        private static void ConnectShotAudio(RapidFireGame game)
        {
            const string path = "Assets/Playable/Models/RapidFireShot.wav";
            var importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null) throw new InvalidOperationException("Missing rapid fire shot audio.");
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.70f;
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.preloadAudioData = true;
            importer.forceToMono = true;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();

            AudioSource source = game.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            source.volume = 0.55f;
            Set(game, "shotAudio", source);
        }


        private static GameObject Child(string name, Transform parent)
        {
            GameObject go = new GameObject(name); go.transform.SetParent(parent, false); return go;
        }
        private static Transform Model(string name, Transform parent, Vector3 position, Vector3 angles)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Playable/Generated/" + name + ".prefab");
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.SetParent(parent, false); go.transform.localPosition = position; go.transform.localEulerAngles = angles; return go.transform;
        }
        private static RectTransform Rect(string name, Transform parent, float x, float y, float w, float h)
        {
            RectTransform rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false); rt.anchorMin = rt.anchorMax = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h); rt.anchoredPosition = Vector2.zero; return rt;
        }
        private static Image ImageUI(string name, Transform parent, Color color, float x, float y, float w, float h)
        {
            Image image = Rect(name, parent, x, y, w, h).gameObject.AddComponent<Image>();
            image.color = color; image.raycastTarget = false; return image;
        }
        private static Image SpriteImage(string name, Transform parent, string file, float x, float y, float w, float h, Vector2 pivot)
        {
            string path = SpriteFolder + file + ".png";
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Missing UI asset: " + path);
            importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false; importer.alphaIsTransparency = true; importer.SaveAndReimport();
            Image image = ImageUI(name, parent, Color.white, x, y, w, h);
            image.rectTransform.pivot = pivot; image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path); image.preserveAspect = true; return image;
        }
        private static Text Label(string name, Transform parent, string content, float x, float y, float w, float h, int size)
        {
            Text text = Rect(name, parent, x, y, w, h).gameObject.AddComponent<Text>();
            text.font = font; text.text = content; text.fontSize = size; text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter; text.color = Color.white; text.raycastTarget = false; return text;
        }
        private static void Set(Object owner, string field, Object value)
        {
            SerializedObject serialized = new SerializedObject(owner);
            serialized.FindProperty(field).objectReferenceValue = value; serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        private static Material SolidMaterial(string name, Color color)
        {
            string path = "Assets/Playable/Generated/" + name + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;
            mat = new Material(Shader.Find("Playable/BlockUnlit")); mat.color = color; AssetDatabase.CreateAsset(mat, path); return mat;
        }
        private static void CreateMapSlice(GameObject source, Transform root)
        {
            GameObject map = Child("CityMap", root);
            Bounds playableBounds = new Bounds(new Vector3(-15f, 18f, 9f), new Vector3(73f, 65f, 106f));
            foreach (MeshFilter filter in source.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.name == "Water" || filter.sharedMesh == null) continue;
                MeshRenderer renderer = filter.GetComponent<MeshRenderer>();
                if (renderer == null || !renderer.bounds.Intersects(playableBounds)) continue;

                Mesh input = filter.sharedMesh;
                Vector3[] positions = input.vertices;
                Vector2[] inputUv = input.uv;
                var vertices = new List<Vector3>();
                var uv = new List<Vector2>();
                var indices = new Dictionary<int, int>();
                var sections = new List<List<int>>();
                var materials = new List<Material>();
                Material[] supplied = renderer.sharedMaterials;
                Matrix4x4 toWorld = filter.transform.localToWorldMatrix;
                var world = new Vector3[positions.Length];
                for (int i = 0; i < positions.Length; i++) world[i] = toWorld.MultiplyPoint3x4(positions[i]);
                Vector3 min = playableBounds.min;
                Vector3 max = playableBounds.max;

                for (int sub = 0; sub < input.subMeshCount && sub < supplied.Length; sub++)
                {
                    if (supplied[sub] == null) continue;
                    int[] sourceTriangles = input.GetTriangles(sub);
                    var triangles = new List<int>();
                    for (int t = 0; t < sourceTriangles.Length; t += 3)
                    {
                        Vector3 a = world[sourceTriangles[t]];
                        Vector3 b = world[sourceTriangles[t + 1]];
                        Vector3 c = world[sourceTriangles[t + 2]];
                        Vector3 triMin = Vector3.Min(a, Vector3.Min(b, c));
                        Vector3 triMax = Vector3.Max(a, Vector3.Max(b, c));
                        if (triMax.x < min.x || triMin.x > max.x || triMax.z < min.z || triMin.z > max.z) continue;
                        for (int corner = 0; corner < 3; corner++)
                        {
                            int original = sourceTriangles[t + corner];
                            if (!indices.TryGetValue(original, out int index))
                            {
                                index = vertices.Count;
                                indices.Add(original, index);
                                vertices.Add(world[original]);
                                uv.Add(inputUv.Length == positions.Length ? inputUv[original] : Vector2.zero);
                            }
                            triangles.Add(index);
                        }
                    }
                    if (triangles.Count == 0) continue;
                    sections.Add(triangles);
                    materials.Add(supplied[sub]);
                }
                if (sections.Count == 0) continue;

                Mesh slice = new Mesh { name = "Street " + filter.name };
                if (vertices.Count > 65535) slice.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                slice.SetVertices(vertices);
                slice.SetUVs(0, uv);
                slice.subMeshCount = sections.Count;
                for (int i = 0; i < sections.Count; i++) slice.SetTriangles(sections[i], i, false);
                slice.RecalculateBounds();
                string path = "Assets/Playable/Generated/Street_" + filter.name + ".asset";
                Mesh cached = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (cached == null) AssetDatabase.CreateAsset(slice, path);
                else
                {
                    EditorUtility.CopySerialized(slice, cached);
                    Object.DestroyImmediate(slice);
                    slice = cached;
                }

                GameObject section = Child(filter.name, map.transform);
                section.AddComponent<MeshFilter>().sharedMesh = slice;
                section.AddComponent<MeshRenderer>().sharedMaterials = materials.ToArray();
            }
            ConvertMapMaterials(map);
        }


        private static void ConvertMapMaterials(GameObject map)
        {
            foreach (Renderer renderer in map.GetComponentsInChildren<Renderer>())
            {
                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    Material source = materials[i]; if (source == null) continue;
                    string name = source.name.Replace(" (Instance)", "");
                    string path = "Assets/Playable/Generated/Map_" + name + ".mat";
                    Material replacement = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (replacement == null)
                    {
                        replacement = new Material(Shader.Find("Playable/BlockUnlit"));
                        Material supplied = AssetDatabase.LoadAssetAtPath<Material>("Assets/GameAsset/Model/Map/Materials/" + name + ".mat");
                        SerializedObject data = new SerializedObject(supplied != null ? supplied : source);
                        SerializedProperty textures = data.FindProperty("m_SavedProperties.m_TexEnvs");
                        for (int t = 0; textures != null && t < textures.arraySize; t++)
                        {
                            SerializedProperty item = textures.GetArrayElementAtIndex(t);
                            string key = item.FindPropertyRelative("first").stringValue;
                            if (key != "_BaseMap" && key != "_MainTex") continue;
                            SerializedProperty value = item.FindPropertyRelative("second");
                            Texture texture = value.FindPropertyRelative("m_Texture").objectReferenceValue as Texture;
                            if (texture == null) continue;
                            replacement.mainTexture = texture;
                            replacement.mainTextureScale = value.FindPropertyRelative("m_Scale").vector2Value;
                            replacement.mainTextureOffset = value.FindPropertyRelative("m_Offset").vector2Value;
                            break;
                        }
                        AssetDatabase.CreateAsset(replacement, path);
                    }
                    if (replacement.mainTexture == null && name.Contains("stained_glass") && !name.Contains("_top"))
                    {
                        replacement.color = name.StartsWith("white") ? new Color(0.42f, 0.63f, 0.73f) :
                            new Color(0.29f, 0.45f, 0.57f);
                        EditorUtility.SetDirty(replacement);
                    }
                    materials[i] = replacement;
                }
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

    }
}
#endif

