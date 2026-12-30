using System.Collections.Generic;
using System.IO;
using System.Linq;
using BlockCraft;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BlockCraftEditor
{
    /// <summary>
    /// Builds Assets/_Playable_/BlockCraft/BlockCraft.unity from the reference playable data
    /// (River House, 7317 blocks, built on the open sea) and the provided asset pack.
    /// Run once: Tools/Block Craft/Build Scene. Re-running overwrites the scene (and any manual edits in it).
    /// To swap the building in an existing (hand-tuned) scene use Tools/Block Craft/Apply Building To Open Scene.
    /// </summary>
    public static class BlockCraftSceneBuilder
    {
        private const string Root = "Assets/_Playable_/BlockCraft";
        private const string ScenePath = Root + "/BlockCraft.unity";

        private const string BuildingFile = "river_house.txt";
        private const string BuildingTitle = "RIVER HOUSE";
        // first block of the tutorial (reference playable's tutorialStartBlock)
        // open sea fades into the sky before the far water tiles start to shimmer
        private const float SeaFogStart = 25f;
        private const float SeaFogEnd = 70f;
        private static readonly Vector3Int StartCell = new Vector3Int(1, 0, 5);

        // hotbar order of the reference playable
        private static readonly int[] SlotIds =
        {
            VoxelMesher.Cobblestone, VoxelMesher.Bedrock, VoxelMesher.Sandstone2, VoxelMesher.Trunk,
            VoxelMesher.BlackClay, VoxelMesher.GlassPane, VoxelMesher.Roofing2,
        };

        private static readonly Vector3 CameraDir = new Vector3(-0.45f, 0.42f, 0.79f);
        private static readonly Color Sky = new Color(0.53f, 0.81f, 0.92f);

        private static Font _font;

        [MenuItem("Tools/Block Craft/Build Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            ConfigureImports();
            _font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Font/pixelart.ttf");

            // ---------------- data
            List<int[]> blocks = LoadBuilding();
            Vector3Int grid = new Vector3Int(blocks.Max(b => b[0]) + 1, blocks.Max(b => b[1]) + 1, blocks.Max(b => b[2]) + 1);
            Vector3 center = new Vector3(grid.x * 0.5f, 0f, grid.z * 0.5f);
            blocks = ComputeBuildOrder(blocks, grid, CameraDir, StartCell);

            // ---------------- materials
            Directory.CreateDirectory(Root + "/Materials");
            Texture2D atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Textures/blocks_atlas_hd.png");
            Material blockMat = MakeMaterial("Block", "Legacy Shaders/Transparent/Cutout/Diffuse", atlas, Color.white);
            blockMat.SetFloat("_Cutoff", 0.5f);
            Material ghostMat = MakeMaterial("Ghost", "Legacy Shaders/Transparent/Diffuse", atlas, new Color(0.55f, 0.85f, 1f, 0.45f));
            Material frameMat = MakeMaterial("SelectFrame", "Unlit/Transparent",
                AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Textures/select_frame.png"), Color.white);
            Material fxMat = MakeMaterial("FX_Particle", "Sprites/Default", null, Color.white);

            // ---------------- scene
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.53f, 0.58f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Sky;
            RenderSettings.fogStartDistance = SeaFogStart;
            RenderSettings.fogEndDistance = SeaFogEnd;

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.7f;
            light.color = new Color(1f, 0.97f, 0.9f);
            light.shadows = LightShadows.None;
            lightGo.transform.rotation = Quaternion.Euler(55f, 140f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Sky;
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 160f;
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = center + new Vector3(0, 2, 0) + CameraDir.normalized * 11f;
            camGo.transform.LookAt(center + Vector3.up);

            // ---------------- environment
            var env = new GameObject("Environment");
            // open sea generated at runtime (keeps the playable small) – see WaterWorld
            SetupWaterWorld(env, blockMat, grid);

            // ---------------- building
            var buildingGo = new GameObject("Building");
            var placed = NewMeshObject("PlacedBlocks", buildingGo.transform, blockMat);
            var ghost = NewMeshObject("GhostBlocks", buildingGo.transform, ghostMat);
            var frame = new GameObject("SelectFrame");
            frame.transform.SetParent(buildingGo.transform, false);
            frame.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            frame.AddComponent<MeshRenderer>().sharedMaterial = frameMat;
            frame.transform.localScale = Vector3.one * 1.04f;

            Texture2D thumb = RenderThumbnail(blocks, grid, blockMat);
            RenderBlockIcons(SlotIds, blockMat);

            ParticleSystem firework = MakeFirework(fxMat, buildingGo.transform, new Vector3(grid.x * 0.5f, grid.y + 1.5f, grid.z * 0.5f));
            ParticleSystem dust = MakeDust(fxMat, buildingGo.transform);

            // ---------------- audio
            var audioGo = new GameObject("Audio");
            var music = audioGo.AddComponent<AudioSource>();
            music.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/bgm.mp3");
            music.loop = true;
            music.playOnAwake = false;
            music.volume = 0.6f;
            var sfx = audioGo.AddComponent<AudioSource>();
            sfx.playOnAwake = false;

            // ---------------- UI
            var ui = BuildUi(atlas, thumb);

            // ---------------- game
            var gameGo = new GameObject("BlockCraftGame");
            var game = gameGo.AddComponent<BlockCraftGame>();
            var so = new SerializedObject(game);
            SetInts(so, "_bx", blocks.Select(b => b[0]).ToArray());
            SetInts(so, "_by", blocks.Select(b => b[1]).ToArray());
            SetInts(so, "_bz", blocks.Select(b => b[2]).ToArray());
            SetInts(so, "_bid", blocks.Select(b => b[3]).ToArray());
            SetInts(so, "_slotIds", SlotIds);
            so.FindProperty("_gridSize").vector3IntValue = grid;
            so.FindProperty("_buildingRoot").objectReferenceValue = buildingGo.transform;
            so.FindProperty("_placedMesh").objectReferenceValue = placed;
            so.FindProperty("_ghostMesh").objectReferenceValue = ghost;
            so.FindProperty("_selectFrame").objectReferenceValue = frame.transform;
            so.FindProperty("_blockMaterial").objectReferenceValue = blockMat;
            so.FindProperty("_firework").objectReferenceValue = firework;
            so.FindProperty("_placeDust").objectReferenceValue = dust;
            so.FindProperty("_camera").objectReferenceValue = cam;
            so.FindProperty("_cameraDirection").vector3Value = CameraDir;
            so.FindProperty("_canvasRect").objectReferenceValue = ui.Canvas;
            so.FindProperty("_hand").objectReferenceValue = ui.Hand;
            so.FindProperty("_tip").objectReferenceValue = ui.Tip;
            so.FindProperty("_progressFill").objectReferenceValue = ui.ProgressFill;
            so.FindProperty("_progressText").objectReferenceValue = ui.ProgressText;
            so.FindProperty("_progressTextShadow").objectReferenceValue = ui.ProgressTextShadow;
            SetObjects(so, "_slotSelect", ui.SlotSelect.Cast<Object>().ToArray());
            SetObjects(so, "_slotCounts", ui.SlotCounts.Cast<Object>().ToArray());
            so.FindProperty("_installButton").objectReferenceValue = ui.Install;
            so.FindProperty("_hud").objectReferenceValue = ui.Hud;
            so.FindProperty("_endcard").objectReferenceValue = ui.Endcard;
            SetObjects(so, "_endcardButtons", ui.EndButtons.Cast<Object>().ToArray());
            SetObjects(so, "_endcardRays", ui.EndRays.Cast<Object>().ToArray());
            SetObjects(so, "_endcardHands", ui.EndHands.Cast<Object>().ToArray());
            so.FindProperty("_music").objectReferenceValue = music;
            so.FindProperty("_sfx").objectReferenceValue = sfx;
            so.FindProperty("_placeClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/block_feedback.mp3");
            so.FindProperty("_layerClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/construction_feedback.mp3");
            so.FindProperty("_fireworkClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/firework.mp3");
            so.FindProperty("_winClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/win_fanfare.mp3");
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[BlockCraft] Scene built: " + ScenePath + " (" + blocks.Count + " blocks)");
        }

        private static void SetupWaterWorld(GameObject env, Material blockMat, Vector3Int grid)
        {
            var old = env.GetComponent<VoxelWorld>();
            if (old != null) Object.DestroyImmediate(old);
            for (int i = env.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(env.transform.GetChild(i).gameObject);
            var world = env.GetComponent<WaterWorld>();
            if (world == null) world = env.AddComponent<WaterWorld>();
            var wso = new SerializedObject(world);
            wso.FindProperty("_material").objectReferenceValue = blockMat;
            wso.FindProperty("_center").vector2Value = new Vector2(grid.x / 2, grid.z / 2);
            wso.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Swaps the building (data, hotbar icons, title, thumbnail) and the map (open sea) in the OPEN scene
        /// without rebuilding it: UI layout, game settings and every other hand-tuned value stay as they are.
        /// </summary>
        [MenuItem("Tools/Block Craft/Apply Building To Open Scene")]
        public static void ApplyBuildingToOpenScene()
        {
            var game = Object.FindObjectOfType<BlockCraftGame>();
            if (game == null)
            {
                Debug.LogError("[BlockCraft] No BlockCraftGame in the open scene.");
                return;
            }

            ConfigureAtlas();
            List<int[]> blocks = LoadBuilding();
            Vector3Int grid = new Vector3Int(blocks.Max(b => b[0]) + 1, blocks.Max(b => b[1]) + 1, blocks.Max(b => b[2]) + 1);
            var so = new SerializedObject(game);
            Vector3 camDir = so.FindProperty("_cameraDirection").vector3Value;
            blocks = ComputeBuildOrder(blocks, grid, camDir, StartCell);
            var blockMat = (Material)so.FindProperty("_blockMaterial").objectReferenceValue;

            Undo.RecordObject(game, "Apply Building");
            SetInts(so, "_bx", blocks.Select(b => b[0]).ToArray());
            SetInts(so, "_by", blocks.Select(b => b[1]).ToArray());
            SetInts(so, "_bz", blocks.Select(b => b[2]).ToArray());
            SetInts(so, "_bid", blocks.Select(b => b[3]).ToArray());
            SetInts(so, "_slotIds", SlotIds);
            so.FindProperty("_gridSize").vector3IntValue = grid;
            so.ApplyModifiedProperties();

            // firework above the roof
            var buildingRoot = (Transform)so.FindProperty("_buildingRoot").objectReferenceValue;
            var fw = (ParticleSystem)so.FindProperty("_firework").objectReferenceValue;
            if (fw != null) fw.transform.localPosition = new Vector3(grid.x * 0.5f, grid.y + 1.5f, grid.z * 0.5f);

            // map
            var env = GameObject.Find("Environment");
            if (env != null) SetupWaterWorld(env, blockMat, grid);
            RenderSettings.fogStartDistance = SeaFogStart;
            RenderSettings.fogEndDistance = SeaFogEnd;

            // hotbar: same slot objects, new icons (layout untouched)
            RenderBlockIcons(SlotIds, blockMat);
            var counts = so.FindProperty("_slotCounts");
            for (int i = 0; i < SlotIds.Length && i < counts.arraySize; i++)
            {
                var count = counts.GetArrayElementAtIndex(i).objectReferenceValue as Component;
                if (count == null) continue;
                Transform slot = count.transform.parent;
                slot.name = "Slot_" + SlotIds[i];
                var icon = slot.Find("Icon");
                if (icon != null)
                {
                    var img = icon.GetComponent<Image>();
                    img.sprite = IconSprite(SlotIds[i]);
                    EditorUtility.SetDirty(img);
                }

                EditorUtility.SetDirty(slot.gameObject);
            }

            // title + counter
            var hud = (GameObject)so.FindProperty("_hud").objectReferenceValue;
            if (hud != null)
            {
                foreach (var t in hud.GetComponentsInChildren<TMPro.TMP_Text>(true))
                {
                    if (t.gameObject.name == "Name") t.text = BuildingTitle;
                    else if (t.text.Contains("/")) t.text = "0/" + blocks.Count;
                    EditorUtility.SetDirty(t);
                }
            }

            // thumbnail (HUD + end card reference the same sprite file)
            RenderThumbnail(blocks, grid, blockMat);

            EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
            EditorSceneManager.SaveScene(game.gameObject.scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[BlockCraft] Applied " + BuildingTitle + " (" + blocks.Count + " blocks, grid " + grid + ") to " + game.gameObject.scene.path);
        }

        // ================================================================== data

        private static List<int[]> LoadBuilding()
        {
            var text = AssetDatabase.LoadAssetAtPath<TextAsset>(Root + "/Data/" + BuildingFile);
            var list = new List<int[]>();
            foreach (string line in text.text.Split('\n'))
            {
                string[] p = line.Trim().Split(' ');
                if (p.Length < 4) continue;
                list.Add(new[] { int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2]), int.Parse(p[3]) });
            }

            return list;
        }

        // ================================================================== imports / materials

        private static void ConfigureImports()
        {
            AssetDatabase.Refresh();
            ConfigureAtlas();

            var frame = (TextureImporter)AssetImporter.GetAtPath(Root + "/Textures/select_frame.png");
            frame.textureType = TextureImporterType.Default;
            frame.alphaIsTransparency = true;
            frame.mipmapEnabled = false;
            frame.wrapMode = TextureWrapMode.Clamp;
            frame.SaveAndReimport();

            string[] sprites = { "click_icon", "logo", "logo_realm_builder", "button_green", "FlashBuild", "fly_off", "coin_big", "ui_round", "ui_round_frame", "ui_circle", "ui_ring", "ui_band", "ui_bar_fill" };
            foreach (string s in sprites)
            {
                MakeSprite(Root + "/Textures/" + s + ".png", s.StartsWith("ui_round") ? new Vector4(22, 22, 22, 22) : (s == "button_green" ? new Vector4(40, 40, 40, 40) : Vector4.zero));
            }

            MakeSprite(Root + "/Textures/Background.jpg", Vector4.zero);
        }

        private static void MakeSprite(string path, Vector4 border)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            if (ti == null) return;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.spriteBorder = border;
            ti.SaveAndReimport();
        }

        private static Material MakeMaterial(string name, string shader, Texture tex, Color color)
        {
            string path = Root + "/Materials/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find(shader));
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.shader = Shader.Find(shader);
            if (tex != null) mat.mainTexture = tex;
            mat.color = color;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static MeshFilter NewMeshObject(string name, Transform parent, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var mf = go.AddComponent<MeshFilter>();
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return mf;
        }

        // ================================================================== build order

        /// <summary>
        /// Orderly build sequence: layer by layer (bottom-up); inside a layer first the outer shell
        /// as one continuous loop, then the inside (floor spirals in, furniture piece by piece).
        /// Every next block touches the previous one whenever possible, so the tutorial never jumps.
        /// Blocks are {x, y, z, id}.
        /// </summary>
        public static List<int[]> ComputeBuildOrder(List<int[]> blocks, Vector3Int grid, Vector3 cameraDir, Vector3Int? start = null)
        {
            var cells = new HashSet<Vector3Int>(blocks.Select(b => new Vector3Int(b[0], b[1], b[2])));
            Vector2 dir = new Vector2(cameraDir.x, cameraDir.z).normalized;
            Vector2 center = new Vector2(grid.x * 0.5f, grid.z * 0.5f);
            var result = new List<int[]>(blocks.Count);
            int[] last = null;
            foreach (var layer in blocks.GroupBy(b => b[1]).OrderBy(g => g.Key))
            {
                // outline = blocks with an empty horizontal neighbour (works for any building footprint)
                var shell = layer.Where(b => !cells.Contains(new Vector3Int(b[0] + 1, b[1], b[2])) || !cells.Contains(new Vector3Int(b[0] - 1, b[1], b[2]))
                                             || !cells.Contains(new Vector3Int(b[0], b[1], b[2] + 1)) || !cells.Contains(new Vector3Int(b[0], b[1], b[2] - 1))).ToList();
                var shellSet = new HashSet<int[]>(shell);
                var inside = layer.Where(b => !shellSet.Contains(b)).ToList();
                foreach (var part in new[] { shell, inside })
                {
                    int lastDx = 0, lastDz = 0;
                    while (part.Count > 0)
                    {
                        int[] next;
                        if (last == null && start.HasValue)
                        {
                            Vector3Int st = start.Value;
                            next = part.OrderBy(b => Mathf.Abs(b[0] - st.x) + Mathf.Abs(b[1] - st.y) + Mathf.Abs(b[2] - st.z)).First();
                        }
                        else if (last == null)
                        {
                            // very first block: the corner farthest from the camera (fully visible)
                            next = part.OrderBy(b => Vector2.Dot(new Vector2(b[0] + 0.5f, b[2] + 0.5f) - center, dir)).ThenBy(b => b[0]).ThenBy(b => b[2]).First();
                        }
                        else
                        {
                            int[] from = last;
                            int ldx = lastDx, ldz = lastDz;
                            next = part
                                .OrderBy(b => Mathf.Abs(b[0] - from[0]) + Mathf.Abs(b[2] - from[2]))
                                .ThenBy(b => (b[0] - from[0] == ldx && b[2] - from[2] == ldz) ? 0 : 1) // keep going straight
                                .ThenBy(b => Vector2.Dot(new Vector2(b[0] + 0.5f, b[2] + 0.5f) - center, dir)) // then far side first
                                .ThenBy(b => b[0]).ThenBy(b => b[2])
                                .First();
                        }

                        if (last != null && next[1] == last[1])
                        {
                            lastDx = next[0] - last[0];
                            lastDz = next[2] - last[2];
                        }

                        part.Remove(next);
                        result.Add(next);
                        last = next;
                    }
                }
            }

            return result;
        }

        /// <summary>HD atlas: bilinear + mipmaps (gutters stop bleeding), coverage-preserving mips for cutout leaves/glass.</summary>
        public static void ConfigureAtlas()
        {
            var atlas = (TextureImporter)AssetImporter.GetAtPath(Root + "/Textures/blocks_atlas_hd.png");
            atlas.textureType = TextureImporterType.Default;
            atlas.filterMode = FilterMode.Trilinear;
            atlas.anisoLevel = 4;
            atlas.mipmapEnabled = true;
            atlas.mipmapFilter = TextureImporterMipFilter.BoxFilter;
            atlas.mipMapsPreserveCoverage = false; // BlockCraft/Voxel divides rgb by alpha, so alpha must stay untouched
            atlas.alphaTestReferenceValue = 0.5f;
            atlas.alphaIsTransparency = false; // transparent texels are black on purpose (premultiplied edges)
            atlas.wrapMode = TextureWrapMode.Clamp;
            atlas.textureCompression = TextureImporterCompression.Uncompressed;
            atlas.SaveAndReimport();
        }

        public static Sprite IconSprite(int id)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Textures/Icons/icon_" + id + ".png");
        }

        /// <summary>Renders an isometric cube icon per hotbar block (like the reference hotbar).</summary>
        public static void RenderBlockIcons(int[] ids, Material mat)
        {
            Directory.CreateDirectory(Root + "/Textures/Icons");
            var lightGo = new GameObject("IconLight");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.65f;
            lightGo.transform.rotation = Quaternion.Euler(50f, 150f, 0f);
            var go = new GameObject("IconTemp");
            go.transform.position = new Vector3(0, -300, 0);
            var mf = go.AddComponent<MeshFilter>();
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            var camGo = new GameObject("IconCam");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.orthographic = true;
            cam.orthographicSize = 0.95f;
            Vector3 c = go.transform.position + new Vector3(0.5f, 0.5f, 0.5f);
            camGo.transform.position = c + new Vector3(-1f, 0.82f, -1f).normalized * 10f;
            camGo.transform.LookAt(c);
            bool fog = RenderSettings.fog;
            RenderSettings.fog = false;
            const int size = 128;
            var rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 8;
            cam.targetTexture = rt;
            foreach (int id in ids)
            {
                var b = new VoxelMesher.Builder();
                b.AddCube(Vector3.zero, id);
                mf.sharedMesh = b.ToMesh("Icon");
                Color[] onBlack = RenderPixels(cam, rt, Color.black, size);
                Color[] onWhite = RenderPixels(cam, rt, Color.white, size);
                var px = new Color[onBlack.Length];
                for (int i = 0; i < px.Length; i++)
                {
                    float a = Mathf.Clamp01(1f - (onWhite[i].g - onBlack[i].g));
                    px[i] = a > 0.001f ? new Color(onBlack[i].r / a, onBlack[i].g / a, onBlack[i].b / a, a) : new Color(0, 0, 0, 0);
                }

                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.SetPixels(px);
                tex.Apply();
                string path = Root + "/Textures/Icons/icon_" + id + ".png";
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path);
                MakeSprite(path, Vector4.zero);
            }

            cam.targetTexture = null;
            RenderSettings.fog = fog;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(camGo);
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(lightGo);
        }

        // ================================================================== thumbnail

        private static Texture2D RenderThumbnail(List<int[]> blocks, Vector3Int grid, Material mat)
        {
            var b = new VoxelMesher.Builder();
            var set = new HashSet<Vector3Int>(blocks.Select(v => new Vector3Int(v[0], v[1], v[2])));
            foreach (var v in blocks)
            {
                var p = new Vector3Int(v[0], v[1], v[2]);
                for (int f = 0; f < 6; f++)
                {
                    if (set.Contains(p + VoxelMesher.Dirs[f]) && !VoxelMesher.IsTransparent(v[3])) continue;
                    b.AddFace(p, f, v[3]);
                }
            }

            var go = new GameObject("ThumbTemp");
            var mf = go.AddComponent<MeshFilter>();
            var thumbMesh = new Mesh();
            thumbMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; // editor only: big buildings exceed 65k vertices
            mf.sharedMesh = b.ToMesh("Thumb", thumbMesh);
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            go.transform.position = new Vector3(0, -200, 0);

            var camGo = new GameObject("ThumbCam");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.orthographic = true;
            // frame the whole building (iso view, its diagonal fits the square)
            float extent = Mathf.Max(grid.x, grid.z) * 0.56f + grid.y * 0.24f;
            cam.orthographicSize = extent;
            cam.farClipPlane = extent * 8f;
            Vector3 c = go.transform.position + new Vector3(grid.x * 0.5f, grid.y * 0.5f, grid.z * 0.5f);
            camGo.transform.position = c + new Vector3(1f, 0.8f, 1f).normalized * extent * 4f;
            camGo.transform.LookAt(c);
            bool fog = RenderSettings.fog;
            RenderSettings.fog = false;

            const int size = 512;
            var rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            cam.targetTexture = rt;
            // surface shaders write alpha 0 → render on black and on white, alpha = 1 - (white - black)
            Color[] onBlack = RenderPixels(cam, rt, Color.black, size);
            Color[] onWhite = RenderPixels(cam, rt, Color.white, size);
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var result = new Color[onBlack.Length];
            for (int i = 0; i < result.Length; i++)
            {
                float a = Mathf.Clamp01(1f - (onWhite[i].g - onBlack[i].g));
                result[i] = a > 0.001f ? new Color(onBlack[i].r / a, onBlack[i].g / a, onBlack[i].b / a, a) : new Color(0, 0, 0, 0);
            }

            tex.SetPixels(result);
            tex.Apply();
            cam.targetTexture = null;
            RenderSettings.fog = fog;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(camGo);
            Object.DestroyImmediate(go);

            string path = Root + "/Textures/thumb_building.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            MakeSprite(path, Vector4.zero);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Color[] RenderPixels(Camera cam, RenderTexture rt, Color bg, int size)
        {
            cam.backgroundColor = bg;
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

        // ================================================================== FX

        private static ParticleSystem MakeFirework(Material mat, Transform parent, Vector3 localPos)
        {
            var go = new GameObject("Firework");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 1.5f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(6f, 11f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.45f);
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.3f, 0.3f), 0f), new GradientColorKey(new Color(1f, 0.9f, 0.2f), 0.35f), new GradientColorKey(new Color(0.3f, 0.8f, 1f), 0.7f), new GradientColorKey(new Color(0.5f, 1f, 0.4f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            main.startColor = new ParticleSystem.MinMaxGradient(grad) { mode = ParticleSystemGradientMode.RandomColor };
            main.gravityModifier = 0.6f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 400;
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[]
            {
                new ParticleSystem.Burst(0f, 90), new ParticleSystem.Burst(0.35f, 90), new ParticleSystem.Burst(0.7f, 90),
            });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 3f;
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.1f));
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
            return ps;
        }

        private static ParticleSystem MakeDust(Material mat, Transform parent)
        {
            var go = new GameObject("PlaceDust");
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 0.4f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.25f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 0.85f, 1f), new Color(1f, 0.85f, 0.4f, 1f));
            main.gravityModifier = 0.5f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 80;
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, 24) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 1.2f;
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
            return ps;
        }

        // ================================================================== UI

        private class UiRefs
        {
            public RectTransform Canvas;
            public Button Install;
            public RectTransform TopGroup;
            public GameObject Hud;
            public RectTransform Hand;
            public GameObject Tip;
            public Image ProgressFill;
            public TMPro.TMP_Text ProgressText;
            public TMPro.TMP_Text ProgressTextShadow;
            public List<GameObject> SlotSelect = new List<GameObject>();
            public List<TMPro.TMP_Text> SlotCounts = new List<TMPro.TMP_Text>();
            public GameObject Endcard;
            public List<RectTransform> EndButtons = new List<RectTransform>();
            public List<RectTransform> EndRays = new List<RectTransform>();
            public List<RectTransform> EndHands = new List<RectTransform>();
        }

        private static Sprite HandSprite()
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Texture/UI/icon_hand.png");
        }

        private static Sprite Spr(string name)
        {
            string path = Root + "/Textures/" + name;
            if (!Path.HasExtension(path)) path += ".png";
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private static RectTransform Stretch(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        private static Image Img(RectTransform rt, Sprite s, Color c, bool sliced = false, bool raycast = false)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = s;
            img.color = c;
            img.raycastTarget = raycast;
            if (sliced) img.type = Image.Type.Sliced;
            else img.preserveAspect = s != null;
            return img;
        }

        /// <summary>Gameplay text: TextMeshPro with the FFFFORWA font, auto-shrinks to fit its box.</summary>
        private static TMPro.TextMeshProUGUI Tmp(RectTransform rt, string text, float size, TMPro.TextAlignmentOptions align)
        {
            var t = rt.gameObject.AddComponent<TMPro.TextMeshProUGUI>();
            t.font = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset");
            t.text = text;
            t.fontSize = size;
            t.enableAutoSizing = true;
            t.fontSizeMax = size;
            t.fontSizeMin = 12f;
            t.alignment = align;
            t.color = Color.white;
            t.raycastTarget = false;
            t.enableWordWrapping = false;
            return t;
        }

        private static Text Txt(RectTransform rt, string text, int size, TextAnchor align, Color c, bool outline = true)
        {
            var t = rt.gameObject.AddComponent<Text>();
            t.font = _font;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = c;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            if (outline)
            {
                // faux bold (pixel font has no bold face): same-colour outline first, then the dark outline around it
                var bold = rt.gameObject.AddComponent<UnityEngine.UI.Outline>();
                bold.effectColor = c;
                bold.effectDistance = new Vector2(2.5f, -2.5f);
                var o = rt.gameObject.AddComponent<UnityEngine.UI.Outline>();
                o.effectColor = new Color(0, 0, 0, 0.85f);
                o.effectDistance = new Vector2(3, -3);
            }

            return t;
        }

        private static UiRefs BuildUi(Texture2D atlas, Texture2D thumbTex)
        {
            var r = new UiRefs();
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            var canvasGo = new GameObject("Canvas", typeof(RectTransform));
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            r.Canvas = (RectTransform)canvasGo.transform;

            // ---------------- HUD
            var hud = Stretch("HUD", canvasGo.transform);
            r.Hud = hud.gameObject;

            // top HUD lives in a container that OrientationLayout pushes down in portrait (notch)
            var top = Stretch("TopGroup", hud);
            r.TopGroup = top;
            var logo = Rect("Logo", top, new Vector2(0, 1), new Vector2(20, -24), new Vector2(300, 96), new Vector2(0, 1));
            Img(logo, Spr("logo_realm_builder"), Color.white);
            var install = Rect("InstallButton", top, new Vector2(0, 1), new Vector2(170, -160), new Vector2(200, 66));
            Img(install, Spr("button_green"), Color.white, true, true);
            r.Install = install.gameObject.AddComponent<Button>();
            var installText = Stretch("Text", install).gameObject.AddComponent<TMPro.TextMeshProUGUI>();
            installText.font = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset");
            installText.text = "INSTALL";
            installText.fontSize = 26f;
            installText.alignment = TMPro.TextAlignmentOptions.Center;
            installText.color = Color.white;
            installText.raycastTarget = false;
            installText.enableWordWrapping = false;

            var panel = Rect("ProgressPanel", top, new Vector2(0.5f, 1), new Vector2(45, -36), new Vector2(520, 150), new Vector2(0.5f, 1));
            Img(panel, Spr("ui_round"), new Color(0.08f, 0.08f, 0.1f, 0.78f), true);
            var frameImg = Stretch("Frame", panel);
            Img(frameImg, Spr("ui_round_frame"), new Color(1, 1, 1, 0.35f), true);
            var nameT = Rect("Name", panel, new Vector2(0.5f, 1), new Vector2(0, -16), new Vector2(480, 52), new Vector2(0.5f, 1));
            Tmp(nameT, BuildingTitle, 29, TMPro.TextAlignmentOptions.Center);
            var barBg = Rect("BarBg", panel, new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(476, 50), new Vector2(0.5f, 0));
            Img(barBg, Spr("ui_round"), new Color(0, 0, 0, 0.6f), true);
            var bar = Stretch("Fill", barBg);
            bar.offsetMin = new Vector2(4, 4);
            bar.offsetMax = new Vector2(-4, -4);
            var fill = bar.gameObject.AddComponent<Image>();
            fill.color = new Color(1f, 0.78f, 0.15f);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 0f;
            fill.raycastTarget = false;
            fill.sprite = Spr("ui_bar_fill"); // full-size rounded bar, cropped by the fill
            fill.preserveAspect = false;
            r.ProgressFill = fill;
            var countShadow = Stretch("CountShadow", barBg);
            countShadow.offsetMin = new Vector2(3, -3);
            countShadow.offsetMax = new Vector2(3, -3);
            r.ProgressTextShadow = Tmp(countShadow, "0/0", 27, TMPro.TextAlignmentOptions.Center);
            r.ProgressTextShadow.color = new Color(0, 0, 0, 0.85f);
            r.ProgressText = Tmp(Stretch("Count", barBg), "0/0", 27, TMPro.TextAlignmentOptions.Center);

            var thumbBg = Rect("Thumbnail", top, new Vector2(1, 1), new Vector2(-18, -18), new Vector2(210, 210), new Vector2(1, 1));
            Img(thumbBg, Spr("ui_round"), new Color(0, 0, 0, 0.25f), true);
            var thumb = Stretch("Image", thumbBg);
            thumb.offsetMin = new Vector2(6, 6);
            thumb.offsetMax = new Vector2(-6, -6);
            Img(thumb, AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Textures/thumb_building.png"), Color.white);

            var tip = Rect("Tip", top, new Vector2(0.5f, 1), new Vector2(0, -305), new Vector2(1080, 130));
            tip.anchorMin = new Vector2(0, 1);
            tip.anchorMax = new Vector2(1, 1);
            tip.sizeDelta = new Vector2(0, 130);
            var tipText = Stretch("Text", tip).gameObject.AddComponent<TMPro.TextMeshProUGUI>();
            tipText.font = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset");
            tipText.text = "Tap to build";
            tipText.fontSize = 64f;
            tipText.alignment = TMPro.TextAlignmentOptions.Center;
            tipText.color = Color.white;
            tipText.raycastTarget = false;
            tipText.enableWordWrapping = false;
            r.Tip = tip.gameObject;

            // hotbar
            var hot = Rect("Hotbar", hud, new Vector2(0.5f, 0), new Vector2(0, 16), new Vector2(1060, 150), new Vector2(0.5f, 0));
            for (int i = 0; i < SlotIds.Length; i++)
            {
                float x = (i - (SlotIds.Length - 1) * 0.5f) * 150f;
                var slot = Rect("Slot_" + SlotIds[i], hot, new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(138, 138));
                Img(slot, Spr("ui_round"), new Color(0.1f, 0.1f, 0.12f, 0.7f), true);
                var icon = Rect("Icon", slot, new Vector2(0.5f, 0.5f), new Vector2(0, 6), new Vector2(104, 104));
                Img(icon, IconSprite(SlotIds[i]), Color.white);
                var count = Rect("Count", slot, new Vector2(1, 0), new Vector2(-8, 4), new Vector2(120, 40), new Vector2(1, 0));
                r.SlotCounts.Add(Tmp(count, "0", 24, TMPro.TextAlignmentOptions.BottomRight));
                var sel = Stretch("Selected", slot);
                sel.offsetMin = new Vector2(-6, -6);
                sel.offsetMax = new Vector2(6, 6);
                Img(sel, Spr("ui_round_frame"), Color.white, true);
                sel.gameObject.SetActive(i == 0);
                r.SlotSelect.Add(sel.gameObject);
            }

            // tutorial hand (anchored bottom-left so anchoredPosition = canvas coordinates; pivot = finger tip)
            var hand = Rect("TutorialHand", hud, Vector2.zero, new Vector2(540, 960), new Vector2(150, 176), new Vector2(0.2f, 0.97f));
            Img(hand, HandSprite(), Color.white);
            r.Hand = hand;

            // ---------------- End card
            var end = Stretch("Endcard", canvasGo.transform);
            r.Endcard = end.gameObject;
            var bg = Stretch("Background", end);
            var bgImg = Img(bg, Spr("Background.jpg"), Color.white);
            bgImg.preserveAspect = false;
            var fit = bg.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 1080f / 810f;
            Img(Stretch("Dim", end), null, new Color(0, 0, 0, 0.35f), false, true);

            // portrait / landscape layouts (toggled by OrientationLayout)
            var portrait = Stretch("Portrait", end);
            BuildEndcardLayout(r, portrait, false);
            var landscape = Stretch("Landscape", end);
            BuildEndcardLayout(r, landscape, true);
            landscape.gameObject.SetActive(false);

            var orientation = canvasGo.AddComponent<OrientationLayout>();
            var oso = new SerializedObject(orientation);
            oso.FindProperty("_scaler").objectReferenceValue = scaler;
            oso.FindProperty("_topGroup").objectReferenceValue = r.TopGroup;
            SetObjects(oso, "_portraitOnly", new Object[] { portrait.gameObject });
            SetObjects(oso, "_landscapeOnly", new Object[] { landscape.gameObject });
            // progress panel + "Tap to build" are 1.5x bigger in landscape (canvas fitted to the height there)
            SetObjects(oso, "_landscapeBigger", new Object[] { panel, tip });
            oso.ApplyModifiedPropertiesWithoutUndo();
            end.gameObject.SetActive(false);

            return r;
        }

        // Both layouts are ONE vertical column (logo → house → title → PLAY NOW). Landscape uses the same column
        // fitted into the 1400-high landscape canvas (EndcardLandscape) — never side by side.
        private static void BuildEndcardLayout(UiRefs r, RectTransform parent, bool landscape)
        {
            // both layouts are a vertical stack: logo, house, title, button (landscape = scaled down to fit 1400 high)
            Vector2 c = new Vector2(0.5f, 0.5f);
            var rays = Rect("Rays", parent, c, landscape ? new Vector2(0, 130) : new Vector2(0, 80), landscape ? new Vector2(1050, 1050) : new Vector2(1250, 1250));
            Img(rays, Spr("FlashBuild"), new Color(1f, 0.95f, 0.7f, 0.75f));
            r.EndRays.Add(rays);
            var house = Rect("House", parent, c, landscape ? new Vector2(0, 130) : new Vector2(0, 80), landscape ? new Vector2(540, 540) : new Vector2(640, 640));
            Img(house, AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Textures/thumb_building.png"), Color.white);
            var logo = Rect("Logo", parent, new Vector2(0.5f, 1), landscape ? new Vector2(0, -36) : new Vector2(0, -110), landscape ? new Vector2(660, 212) : new Vector2(820, 263), new Vector2(0.5f, 1));
            Img(logo, Spr("logo_realm_builder"), Color.white);
            var title = Rect("Title", parent, c, landscape ? new Vector2(0, -255) : new Vector2(0, -360), landscape ? new Vector2(1000, 150) : new Vector2(1000, 200));
            Txt(title, "FINISH YOUR\nDREAM HOUSE!", landscape ? 62 : 76, TextAnchor.MiddleCenter, Color.white);
            var btn = Rect("PlayButton", parent, c, landscape ? new Vector2(0, -470) : new Vector2(0, -620), landscape ? new Vector2(540, 165) : new Vector2(620, 190));
            Img(btn, Spr("button_green"), Color.white, true);
            Txt(Stretch("Text", btn), "PLAY NOW", landscape ? 66 : 78, TextAnchor.MiddleCenter, Color.white);
            r.EndButtons.Add(btn);
        }

        // ================================================================== serialization helpers

        private static void SetInts(SerializedObject so, string prop, int[] values)
        {
            var p = so.FindProperty(prop);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).intValue = values[i];
        }

        private static void SetObjects(SerializedObject so, string prop, Object[] values)
        {
            var p = so.FindProperty(prop);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
