using System.Collections.Generic;
using System.IO;
using PlantDefendersEditor;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GardenRumbleEditor
{
    /// <summary>Generates guns, island, icons and (once) the scene of the Garden Rumble playable.</summary>
    public static partial class GardenRumbleBuilder
    {
        private const string Root = "Assets/_Playable_/GardenRumble";
        private const string Units = "Assets/_Playable_/PlantDefenders/Prefabs/";
        private const string ScenePath = Root + "/GardenRumble.unity";
        private const string Ui = "Assets/_Playable_/WallPunch/Art/UI/";
        private static Material _mat, _fontMat;
        private static TMP_FontAsset _font;

        private static readonly string[] UnitNames = { "DenChuong", "GocLi", "NaMan", "NamBua", "ThongTuyet", "SauGai", "OcGiap", "CaoCao", "ChuotDa", "VuaCoc" };
        private static readonly string[] GunNames = { "SungHat", "SungHoa", "SungOng", "SungXoay", "SungPhao" };

        // what the shared scene / UI code uses; the 2D builder swaps these while it runs
        private static string[] _unitNames = UnitNames, _gunNames = GunNames, _faces = { "ThongTuyet", "NaMan", "VuaCoc", "NamBua" };
        private static string _iconRoot = Root + "/Icons/", _musicPath = Root + "/Audio/bgm.mp3";
        private const string GameTitle = "MONSTER GARDEN:\nPLAYGROUND";
        private static Object[] _bits;
        private static string _uiRoot = Ui;
        private static Color32 _panelColor = new Color32(0x3B, 0x2A, 0x4A, 0xFF);

        private static void ResetConfig()
        {
            _unitNames = UnitNames;
            _gunNames = GunNames;
            _faces = new[] { "ThongTuyet", "NaMan", "VuaCoc", "NamBua" };
            _iconRoot = Root + "/Icons/";
            _musicPath = Root + "/Audio/bgm.mp3";
            _bits = null;
            _uiRoot = Ui;
            _panelColor = new Color32(0x3B, 0x2A, 0x4A, 0xFF);
        }

        private static Color32 C(int rgb, float glow = 0f) { return VoxelSculpt.Hex(rgb, glow); }

        [MenuItem("Tools/Garden Rumble/Rebuild Art (keeps the scene)")]
        public static void BuildArt()
        {
            _mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Playable_/PlantDefenders/Materials/VoxelPlant.mat");
            BuildGuns();
            BuildSmallThings();
            BuildIsland();
            BuildIcons();
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Tools/Garden Rumble/Create Scene (overwrites manual layout)")]
        public static void CreateScene()
        {
            _mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Playable_/PlantDefenders/Materials/VoxelPlant.mat");
            BuildSceneObjects();
        }

        // ---------------------------------------------------------------- mesh helpers

        private static Mesh Save(VoxelSculpt s, string name, Vector3 pivot)
        {
            string path = Root + "/Meshes/" + name + ".asset";
            Mesh m = s.ToMesh(name, pivot);
            var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (old == null)
            {
                AssetDatabase.CreateAsset(m, path);
                return m;
            }

            EditorUtility.CopySerialized(m, old);
            EditorUtility.SetDirty(old);
            Object.DestroyImmediate(m);
            return old;
        }

        private static Transform Obj(string name, Transform parent, Mesh mesh, Vector3 pos, float scale = 1f)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one * scale;
            if (mesh == null) return go.transform;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = _mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go.transform;
        }

        private static void SavePrefab(Transform root)
        {
            PrefabUtility.SaveAsPrefabAsset(root.gameObject, Root + "/Prefabs/" + root.name + ".prefab");
            Object.DestroyImmediate(root.gameObject);
        }

        private static GameObject Prefab(string name)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/" + name + ".prefab");
        }

        // ---------------------------------------------------------------- guns (barrel along +Z, pivot on the tripod head)

        private static void BuildGuns()
        {
            Color32 steel = C(0x8FA3B5), dark = C(0x3E4A5C), wood = C(0xB9743A), brass = C(0xF2B84B), red = C(0xE24B3B), mint = C(0x49C5A5), violet = C(0x7D5BD0), cream = C(0xFFF0CF);
            var tripod = new VoxelSculpt().Box(-1, 4, -1, 0, 9, 0, dark).Pair(1, 2, 0, 2, 4, 1, dark).Pair(3, 0, 1, 4, 2, 2, dark).Box(-1, 2, -3, 0, 4, -2, dark).Box(-1, 0, -5, 0, 2, -4, dark)
                .Box(-2, 9, -2, 1, 10, 1, brass);
            Mesh stand = Save(tripod, "ChanSung", Vector3.zero);

            // seed pistol: chunky wooden grip, short mint barrel
            Gun("SungHat", stand, 12, new VoxelSculpt().Box(-1, 0, -4, 0, 4, -2, wood).Box(-2, 4, -5, 1, 7, 3, mint).Box(-1, 5, 4, 0, 6, 9, steel).Box(-2, 4, 8, 1, 7, 9, dark)
                .Box(-1, 8, -4, 0, 8, -3, cream).Box(-1, 2, 0, 0, 3, 1, dark));
            // blossom shotgun: twin barrels and a flared bell
            Gun("SungHoa", stand, 16, new VoxelSculpt().Box(-1, 1, -9, 0, 4, -5, wood).Box(-1, 3, -5, 0, 5, 0, wood).Pair(0, 4, -2, 1, 6, 10, steel).Box(-2, 3, 2, 1, 3, 6, wood)
                .Pair(2, 3, 11, 3, 7, 13, brass).Box(-2, 8, 11, 1, 8, 13, brass).Box(-2, 2, 11, 1, 2, 13, brass).Pair(0, 3, 11, 1, 7, 11, dark));
            // bamboo tube SMG with a drum of seeds
            Gun("SungOng", stand, 15, new VoxelSculpt().Box(-1, 1, -4, 0, 4, -2, dark).Box(-2, 4, -7, 1, 7, 4, C(0x9CCB4B)).Box(-2, 4, -3, 1, 7, -3, C(0x6E9A2E)).Box(-2, 4, 1, 1, 7, 1, C(0x6E9A2E))
                .Box(-1, 5, 5, 0, 6, 12, dark).Blob(new Vector3(0, 2, 1.5f), new Vector3(2.4f, 3f, 3f), red).Box(-1, 8, -5, 0, 8, 0, dark));
            // spinner: six barrels in a violet housing
            var spin = new VoxelSculpt().Box(-3, 2, -7, 2, 8, 0, violet).Box(-2, 1, -5, 1, 1, -1, dark).Box(-1, 9, -6, 0, 10, -2, brass);
            foreach (int y in new[] { 3, 5, 7 }) spin.Pair(1, y, 1, 2, y, 12, steel);
            spin.Box(-3, 3, 5, 2, 7, 5, dark).Box(-3, 3, 11, 2, 7, 11, brass);
            Gun("SungXoay", stand, 15, spin);
            // firework launcher: wide striped tube
            var tube = new VoxelSculpt();
            for (int z = -8; z <= 10; z++)
            for (int x = -3; x <= 2; x++)
            for (int y = 2; y <= 7; y++)
            {
                bool corner = (x == -3 || x == 2) && (y == 2 || y == 7);
                bool bore = z > 6 && x > -3 && x < 2 && y > 2 && y < 7;
                if (!corner && !bore) tube.Box(x, y, z, x, y, z, ((z + 8) / 3) % 2 == 0 ? red : cream);
            }

            tube.Box(-2, 3, 6, 1, 6, 6, dark).Box(-1, 8, -2, 0, 9, 2, dark).Box(-1, 0, -3, 0, 1, -1, wood);
            Gun("SungPhao", stand, 13, tube);
        }

        private static void Gun(string name, Mesh stand, int muzzle, VoxelSculpt s)
        {
            Transform root = Obj(name, null, null, Vector3.zero);
            Obj("Stand", root, stand, Vector3.zero, 0.9f);
            Transform head = Obj("Head", root, null, new Vector3(0f, 0.56f, 0f));
            Obj("Model", head, Save(s, name, new Vector3(0, 3, 0)), Vector3.zero, 0.95f);
            var f = new VoxelSculpt().Box(-1, -1, 0, 0, 0, 5, C(0xFFF3B0, 1f)).Pair(1, -1, 0, 3, 0, 1, C(0xFFB52E, 1f)).Box(-1, 1, 0, 0, 3, 1, C(0xFFB52E, 1f)).Box(-1, -4, 0, 0, -2, 1, C(0xFFB52E, 1f));
            Obj("Flash", head, Save(f, "ChopLua", Vector3.zero), new Vector3(0f, 2.5f / 16f * 0.95f, muzzle / 16f * 0.95f), 0.001f);
            SavePrefab(root);
        }

        private static void BuildSmallThings()
        {
            int[] colours = { 0xD9C08A, 0x86D65B, 0xF07A8C, 0xFFC93C };
            string[] names = { "ManhBui", "ManhLa", "ManhHong", "ManhLua" };
            for (int i = 0; i < 4; i++)
                SavePrefab(Obj(names[i], null, Save(new VoxelSculpt().Box(-1, -1, -1, 0, 0, 0, C(colours[i], i == 3 ? 1f : 0.2f)), names[i], Vector3.zero), Vector3.zero));
            SavePrefab(Obj("DanBay", null, Save(new VoxelSculpt().Box(-1, -1, -5, 0, 0, 2, C(0xFFE066, 1f)).Box(-1, -1, 3, 0, 0, 4, C(0xFFFFFF, 1f)), "DanBay", Vector3.zero), Vector3.zero));
            // flat dark disc just above the grass
            SavePrefab(Obj("Bong", null, Save(new VoxelSculpt().Disc(0, 0, 6.2f, C(0x4E8A45, 1f)), "Bong", new Vector3(0, 0.75f, 0)), Vector3.zero));
        }

        // ---------------------------------------------------------------- island

        private static void BuildIsland()
        {
            // one cell = 0.25 units (mesh scale 4)
            Color32 grass = C(0x79BF5A), grass2 = C(0x6BB04F), sand = C(0xE8CD93), sand2 = C(0xD9BA7C), soil = C(0x8A5B3A), soil2 = C(0x74492D), dirt = C(0xA06A42), rock = C(0x8E8A9A),
                water = C(0x4FB8DE, 0.35f), waterL = C(0x8ADDF2, 0.5f);
            var g = new VoxelSculpt();
            const int hx = 21, z0 = -17, z1 = 18;
            for (int x = -hx; x < hx; x++)
            for (int z = z0; z <= z1; z++)
            {
                float ex = (x + 0.5f) / hx, ez = (z - 0.5f) / 18f;
                float edge = Mathf.Pow(Mathf.Abs(ex), 5f) + Mathf.Pow(Mathf.Abs(ez), 5f) + Mathf.PerlinNoise(x * 0.3f + 9f, z * 0.3f + 4f) * 0.22f;
                if (edge > 1.05f) continue;
                // the marching lane winds from right to left
                float lane = Mathf.Sin(x * 0.18f) * 2.2f + 0.5f;
                bool path = Mathf.Abs(z - lane) < 2.6f;
                bool patch = Mathf.PerlinNoise(x * 0.16f + 3f, z * 0.16f + 7f) > 0.55f;
                g.Box(x, -1, z, x, -1, z, path ? (patch ? sand2 : sand) : (patch ? grass2 : grass));
                int depth = 2 + Mathf.RoundToInt((1f - edge) * 5f);
                g.Box(x, -1 - depth, z, x, -2, z, dirt);
                if (depth > 4) g.Box(x, -1 - depth, z, x, -5, z, rock);
            }

            // vegetable beds on the left, pond at the far right
            foreach (int bz in new[] { -12, 8 })
                for (int x = -15; x <= -6; x++)
                for (int z = bz; z < bz + 5; z++)
                    g.Box(x, -1, z, x, -1, z, (z - bz) % 2 == 0 ? soil : soil2);
            for (int x = 7; x <= 15; x++)
            for (int z = 9; z <= 15; z++)
            {
                float d = new Vector2((x - 11f) / 4.6f, (z - 12f) / 3.4f).sqrMagnitude;
                if (d < 1f) g.Box(x, -1, z, x, -1, z, d < 0.35f ? waterL : water);
            }

            Mesh island = Save(g, "DaoVuon", Vector3.zero);

            // one cell = 0.125 units (mesh scale 2)
            Color32 plank = C(0xC98B52), plankD = C(0xA66C3A), leaf = C(0x4FA84B), leafL = C(0x8ED45C), pump = C(0xF08A33), stone = C(0xA9A6B4), lamp = C(0xFFD873, 1f), post = C(0x5B4636);
            var p = new VoxelSculpt();
            for (int x = -34; x <= 30; x += 8)
            {
                p.Box(x, 0, 31, x + 1, 9, 32, plankD).Box(x, 10, 31, x + 1, 10, 32, plank);
                if (x < 30) p.Box(x + 2, 3, 31, x + 7, 4, 31, plank).Box(x + 2, 7, 31, x + 7, 8, 31, plank);
            }

            for (int z = -26; z <= 24; z += 10) p.Box(-38, 0, z, -37, 9, z + 1, plankD).Box(-38, 4, z + 2, -38, 5, z + 9, plank);
            // crops in the beds
            foreach (int bz in new[] { -22, -14, 18 })
                for (int x = -28; x <= -14; x += 6)
                    p.Box(x, 0, bz, x + 1, 2, bz + 1, leaf).Box(x - 1, 2, bz, x + 2, 2, bz + 1, leafL).Box(x, 3, bz - 1, x + 1, 3, bz + 2, leafL);
            // pumpkins, boulders, lantern posts
            foreach (Vector3 q in new[] { new Vector3(33, 2, -20), new Vector3(-33, 2, 26), new Vector3(27, 2, -26) })
                p.Blob(q, new Vector3(3.4f, 2.6f, 3.4f), pump, 0).Box((int)q.x - 1, 4, (int)q.z - 1, (int)q.x, 6, (int)q.z, leaf);
            p.Blob(new Vector3(31, 1, 14), new Vector3(4f, 3f, 3f), stone, 0).Blob(new Vector3(12, 1, 28), new Vector3(3f, 2f, 2f), stone, 0).Blob(new Vector3(-34, 1, -14), new Vector3(3f, 3f, 4f), stone, 0);
            foreach (Vector2Int q in new[] { new Vector2Int(-12, 28), new Vector2Int(34, 2), new Vector2Int(-35, 4) })
                p.Box(q.x, 0, q.y, q.x + 1, 14, q.y + 1, post).Box(q.x - 1, 15, q.y - 1, q.x + 2, 18, q.y + 2, lamp).Box(q.x - 2, 19, q.y - 2, q.x + 3, 19, q.y + 3, post);
            Mesh props = Save(p, "DoVuon", Vector3.zero);

            var cl = new VoxelSculpt().Blob(new Vector3(0, 2, 0), new Vector3(8, 3, 4), C(0xFFF4E6, 0.7f), 1).Blob(new Vector3(-6, 2, 1), new Vector3(5, 2.4f, 3), C(0xFFF4E6, 0.7f), 1)
                .Blob(new Vector3(5, 4, 0), new Vector3(4, 3, 3), C(0xFFFFFF, 0.8f), 1);
            Mesh cloud = Save(cl, "MayTroi", Vector3.zero);

            Transform root = Obj("Dao", null, null, Vector3.zero);
            Obj("Ground", root, island, Vector3.zero, 4f);
            Obj("Props", root, props, Vector3.zero, 2f);
            Obj("CloudA", root, cloud, new Vector3(-6.5f, -3.5f, 7.5f), 3f);
            Obj("CloudB", root, cloud, new Vector3(7f, -4f, 5f), 3.4f);
            Obj("CloudC", root, cloud, new Vector3(-7.5f, -5f, -2f), 2.6f);
            Obj("CloudD", root, cloud, new Vector3(1.5f, -3f, 10f), 2.8f);
            SavePrefab(root);
        }

        // ---------------------------------------------------------------- icons

        private static void BuildIcons()
        {
            var scene = EditorSceneManager.NewPreviewScene();
            var cg = new GameObject("cam");
            EditorSceneManager.MoveGameObjectToScene(cg, scene);
            var cam = cg.AddComponent<Camera>();
            cam.scene = scene;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.orthographic = true;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 30f;
            const int size = 144;
            var rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            cam.targetTexture = rt;
            for (int i = 0; i < UnitNames.Length + GunNames.Length; i++)
            {
                bool gun = i >= UnitNames.Length;
                string name = gun ? GunNames[i - UnitNames.Length] : UnitNames[i];
                var go = (GameObject)PrefabUtility.InstantiatePrefab(gun ? Prefab(name) : AssetDatabase.LoadAssetAtPath<GameObject>(Units + name + ".prefab"), scene);
                if (gun)
                {
                    go.transform.Find("Stand").gameObject.SetActive(false);
                    go.transform.Find("Head/Flash").gameObject.SetActive(false);
                    go.transform.Find("Head").localRotation = Quaternion.Euler(-24f, 0f, 0f);
                }

                Vector3 dir = gun ? new Vector3(1f, 0.25f, 0.18f) : new Vector3(0.42f, 0.32f, 1f);
                cg.transform.rotation = Quaternion.LookRotation(-dir);
                Vector3 min = Vector3.one * 99f, max = Vector3.one * -99f;
                foreach (MeshFilter mf in go.GetComponentsInChildren<MeshFilter>())
                    foreach (Vector3 v in mf.sharedMesh.vertices)
                    {
                        Vector3 q = Quaternion.Inverse(cg.transform.rotation) * mf.transform.TransformPoint(v);
                        min = Vector3.Min(min, q);
                        max = Vector3.Max(max, q);
                    }

                Vector3 mid = (min + max) * 0.5f;
                cg.transform.position = cg.transform.rotation * new Vector3(mid.x, mid.y, min.z - 2f);
                cam.orthographicSize = Mathf.Max(max.x - min.x, max.y - min.y) * 0.52f;
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, size, size), 0, 0);
                tex.Apply();
                RenderTexture.active = null;
                File.WriteAllBytes(Root + "/Icons/" + name + ".png", tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                Object.DestroyImmediate(go);
            }

            cam.targetTexture = null;
            EditorSceneManager.ClosePreviewScene(scene);
            Object.DestroyImmediate(rt);
            AssetDatabase.Refresh();
            foreach (string f in Directory.GetFiles(Root + "/Icons", "*.png"))
            {
                var ti = (TextureImporter)AssetImporter.GetAtPath(f.Replace('\\', '/'));
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = false;
                ti.maxTextureSize = 256;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.SaveAndReimport();
            }
        }

        private static Sprite Icon(string name) { return AssetDatabase.LoadAssetAtPath<Sprite>(_iconRoot + name + ".png"); }
        private static Sprite UiSprite(string name) { return AssetDatabase.LoadAssetAtPath<Sprite>(_uiRoot + name + ".png"); }

        // ---------------------------------------------------------------- scene

        private static void BuildSceneObjects()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.fog = false;
            LoadUiAssets();

            var cg = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = cg.AddComponent<Camera>();
            cg.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0xFF, 0xB9, 0x8A, 0xFF);
            cam.fieldOfView = 30f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 80f;
            PrefabUtility.InstantiatePrefab(Prefab("Dao"));

            var game = new GameObject("Game");
            var flow = game.AddComponent<GardenRumble.RumbleFlow>();
            var fx = new GameObject("Fx").AddComponent<GardenRumble.RumbleFx>();
            var battle = new GameObject("Battle").AddComponent<GardenRumble.RumbleBattle>();
            SetupFx(fx);
            SetupBattle(battle, fx);
            SetupUi(game.AddComponent<GardenRumble.RumbleGame>(), flow, battle, fx, cam);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static void LoadUiAssets()
        {
            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset");
            _fontMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Playable_/WallPunch/Font/FFFFORWA SDF Outline.mat");
        }

        private static void SetupFx(GardenRumble.RumbleFx fx)
        {
            var so = new SerializedObject(fx);
            Objects(so, "bitTemplates", _bits ?? new Object[] { Prefab("ManhBui"), Prefab("ManhLa"), Prefab("ManhHong"), Prefab("ManhLua") });
            string[] clips = { "drop", "shoot", "death", "win", "boom", "click", "punch", "equip" };
            float[] volume = { 0.8f, 0.35f, 0.5f, 0.9f, 0.4f, 0.9f, 0.45f, 0.8f }, gap = { 0.05f, 0.07f, 0.09f, 0f, 0.16f, 0f, 0.1f, 0f };
            var list = new Object[clips.Length];
            for (int i = 0; i < clips.Length; i++) list[i] = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/" + clips[i] + ".mp3");
            Objects(so, "sounds", list);
            Floats(so, "volumes", volume);
            Floats(so, "minGap", gap);
            var voices = new Object[8];
            for (int i = 0; i < voices.Length; i++) voices[i] = Source(fx.gameObject);
            Objects(so, "voices", voices);
            AudioSource music = Source(fx.gameObject);
            music.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(_musicPath);
            music.loop = true;
            music.volume = 0.35f;
            so.FindProperty("music").objectReferenceValue = music;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static AudioSource Source(GameObject go)
        {
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            return s;
        }

        private static void SetupBattle(GardenRumble.RumbleBattle battle, GardenRumble.RumbleFx fx)
        {
            var so = new SerializedObject(battle);
            // hp, damage, range, cooldown, speed, splash, slow, radius, shadow
            float[][] u =
            {
                new[] { 8f, 3.2f, 3.8f, 1.3f, 0f, 1f, 0f, 0.4f, 1.1f },
                new[] { 20f, 4f, 0.9f, 1f, 0f, 0.6f, 0f, 0.5f, 1.3f },
                new[] { 8f, 4f, 4.8f, 1.3f, 0f, 1f, 0f, 0.4f, 1.1f },
                new[] { 12f, 8f, 3f, 2f, 0f, 1.1f, 0f, 0.45f, 1.3f },
                new[] { 9f, 3.5f, 4.8f, 1.5f, 0f, 1.25f, 2f, 0.4f, 1.1f },
                new[] { 6f, 1f, 0.5f, 1.2f, 0.75f, 0.4f, 0f, 0.35f, 1f },
                new[] { 12f, 1.2f, 0.5f, 1.2f, 0.55f, 0.4f, 0f, 0.4f, 1.1f },
                new[] { 6f, 1.2f, 0.5f, 1.1f, 1f, 0.4f, 0f, 0.35f, 1f },
                new[] { 26f, 5f, 0.8f, 2.2f, 0.4f, 1.1f, 0f, 0.75f, 2.2f },
                new[] { 38f, 3f, 3.4f, 2.4f, 0.4f, 0.9f, 0f, 1f, 2.8f },
            };
            string[] f = { "hp", "damage", "range", "cooldown", "speed", "splash", "slow", "radius", "shadow" };
            SerializedProperty units = so.FindProperty("units");
            units.arraySize = UnitNames.Length;
            for (int i = 0; i < UnitNames.Length; i++)
            {
                SerializedProperty e = units.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("prefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(Units + UnitNames[i] + ".prefab");
                e.FindPropertyRelative("pest").boolValue = i >= 5;
                for (int k = 0; k < f.Length; k++) e.FindPropertyRelative(f[k]).floatValue = u[i][k];
            }

            // interval, damage, pellets, spread, splash, bulletSize, kick
            float[][] g =
            {
                new[] { 0.2f, 1.2f, 1f, 0.06f, 0f, 1.1f, 0.1f },
                new[] { 0.5f, 0.9f, 5f, 0.14f, 0f, 1f, 0.2f },
                new[] { 0.1f, 0.7f, 1f, 0.14f, 0f, 0.9f, 0.06f },
                new[] { 0.07f, 0.6f, 1f, 0.22f, 0f, 0.9f, 0.05f },
                new[] { 0.65f, 3f, 1f, 0.05f, 1.1f, 2.4f, 0.26f },
            };
            string[] gf = { "interval", "damage", "pellets", "spread", "splash", "bulletSize", "kick" };
            SerializedProperty guns = so.FindProperty("guns");
            guns.arraySize = GunNames.Length;
            for (int i = 0; i < GunNames.Length; i++)
            {
                SerializedProperty e = guns.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("prefab").objectReferenceValue = Prefab(GunNames[i]);
                for (int k = 0; k < gf.Length; k++)
                {
                    if (k == 2) e.FindPropertyRelative(gf[k]).intValue = (int)g[i][k];
                    else e.FindPropertyRelative(gf[k]).floatValue = g[i][k];
                }
            }

            so.FindProperty("fx").objectReferenceValue = fx;
            so.FindProperty("shadowPrefab").objectReferenceValue = Prefab("Bong");
            so.FindProperty("bulletPrefab").objectReferenceValue = Prefab("DanBay");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetupUi(Component game, GardenRumble.RumbleFlow flow, Component battle, GardenRumble.RumbleFx fx, Camera cam)
        {
            var canvasGo = new GameObject("Canvas", typeof(RectTransform)) { layer = 5 };
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            var c = (RectTransform)canvasGo.transform;

            RectTransform hud = Stretch("Hud", c);
            GardenRumble.RumblePanel portrait = Panel(hud, true), landscape = Panel(hud, false);
            RectTransform safe = Stretch("SafeFrame", hud);

            // portrait and landscape share the texts: centred on the free garden area through two anchored holders
            RectTransform texts = Stretch("Texts", safe);
            RectTransform hint = Rect("Hint", texts, new Vector2(0.5f, 0.738f), new Vector2(0, 231), new Vector2(940, 110));
            TextMeshProUGUI hintText = Text(hint, "TAP A CHARACTER", 72, Color.white);
            RectTransform count = Rect("Count", texts, new Vector2(0.5f, 0.738f), new Vector2(0, 131), new Vector2(360, 90));
            TextMeshProUGUI countText = Text(count, "0/8", 64, new Color32(0xFF, 0xD8, 0x4A, 0xFF));
            RectTransform cta = Rect("PlayNow", safe, new Vector2(1f, 1f), new Vector2(-190, -75), new Vector2(330, 112));
            Img(cta, UiSprite("btn_green"), Color.white, true);
            Text(Inset("Label", cta, 22, 14), "PLAY NOW", 44, Color.white);
            RectTransform logo = Rect("Title", safe, new Vector2(0f, 1f), new Vector2(350, -75), new Vector2(640, 110));
            Text(logo, GameTitle, 46, new Color32(0xFF, 0xD8, 0x4A, 0xFF)).alignment = TextAlignmentOptions.Left;

            RectTransform end = Stretch("EndCard", c);
            Img(end, null, new Color(0.10f, 0.06f, 0.16f, 0.78f));
            RectTransform endPanel = Rect("Panel", end, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960, 980));
            Text(Rect("Title", endPanel, new Vector2(0.5f, 0.5f), new Vector2(0, 340), new Vector2(940, 260)), GameTitle, 120, new Color32(0xFF, 0xD8, 0x4A, 0xFF));
            string[] row = _faces;
            for (int i = 0; i < row.Length; i++)
                Img(Rect("Face" + i, endPanel, new Vector2(0.5f, 0.5f), new Vector2(-330 + i * 220, 60), new Vector2(210, 210)), Icon(row[i]), Color.white);
            Text(Rect("Sub", endPanel, new Vector2(0.5f, 0.5f), new Vector2(0, -115), new Vector2(900, 80)), "BUILD YOUR OWN BATTLE!", 52, Color.white);
            RectTransform play = Rect("PlayButton", endPanel, new Vector2(0.5f, 0.5f), new Vector2(0, -290), new Vector2(620, 190));
            Img(play, UiSprite("btn_green"), Color.white, true);
            Text(Inset("Label", play, 40, 26), "PLAY NOW", 84, Color.white);

            RectTransform layer = Stretch("HandLayer", c);
            RectTransform hand = Rect("Hand", layer, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 176));
            hand.pivot = new Vector2(0.28f, 0.98f);
            Img(hand, AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Texture/UI/icon_hand.png"), Color.white);

            var lay = new SerializedObject(canvasGo.AddComponent<BlockCraft.OrientationLayout>());
            lay.FindProperty("_scaler").objectReferenceValue = scaler;
            lay.FindProperty("_landscapeReference").vector2Value = new Vector2(1920, 1080);
            Objects(lay, "_portraitOnly", portrait.gameObject, logo.gameObject);
            Objects(lay, "_landscapeOnly", landscape.gameObject);
            Objects(lay, "_landscapeBigger", endPanel.parent);
            lay.FindProperty("_landscapeBiggerScale").floatValue = 1f;
            // portrait: texts drop further below the title on tall phones; landscape: back under the top edge
            Objects(lay, "_landscapeLower", hint, count);
            lay.FindProperty("_landscapeLowerOffset").floatValue = -158f;
            lay.ApplyModifiedPropertiesWithoutUndo();
            var sf = new SerializedObject(canvasGo.AddComponent<WallPunch.SafeFrame>());
            sf.FindProperty("_frame").objectReferenceValue = safe;
            sf.ApplyModifiedPropertiesWithoutUndo();

            var so = new SerializedObject(game);
            so.FindProperty("flow").objectReferenceValue = flow;
            so.FindProperty("battle").objectReferenceValue = battle;
            so.FindProperty("fx").objectReferenceValue = fx;
            so.FindProperty("cam").objectReferenceValue = cam;
            so.FindProperty("canvasRect").objectReferenceValue = c;
            so.FindProperty("portrait").objectReferenceValue = portrait;
            so.FindProperty("landscape").objectReferenceValue = landscape;
            so.FindProperty("hintText").objectReferenceValue = hintText;
            so.FindProperty("countText").objectReferenceValue = countText;
            so.FindProperty("hud").objectReferenceValue = hud.gameObject;
            so.FindProperty("textArea").objectReferenceValue = texts;
            so.FindProperty("ctaButton").objectReferenceValue = cta;
            so.FindProperty("hand").objectReferenceValue = hand;
            so.FindProperty("endCard").objectReferenceValue = end.gameObject;
            so.FindProperty("endPanel").objectReferenceValue = endPanel;
            so.FindProperty("endButton").objectReferenceValue = play;
            so.ApplyModifiedPropertiesWithoutUndo();
            end.gameObject.SetActive(false);
        }

        private static GardenRumble.RumblePanel Panel(RectTransform hud, bool portrait)
        {
            RectTransform area = Rect(portrait ? "PanelPortrait" : "PanelLandscape", hud, Vector2.zero, Vector2.zero, Vector2.zero);
            area.pivot = Vector2.zero;
            area.anchorMin = Vector2.zero;
            area.anchorMax = portrait ? new Vector2(1f, 0f) : new Vector2(0f, 1f);
            area.sizeDelta = portrait ? new Vector2(0f, 640f) : new Vector2(500f, 0f);
            Img(area, null, _panelColor);
            Vector2 anchor = portrait ? new Vector2(0.5f, 1f) : new Vector2(1f, 0.5f);
            Sprite normal = UiSprite("slot"), selected = UiSprite("slot_selected");

            RectTransform unitTab = Rect("TabUnits", area, anchor, portrait ? new Vector2(-405, -80) : new Vector2(-285, 450), new Vector2(portrait ? 130 : 150, portrait ? 130 : 130));
            RectTransform gunTab = Rect("TabGuns", area, anchor, portrait ? new Vector2(-255, -80) : new Vector2(-110, 450), new Vector2(portrait ? 130 : 150, portrait ? 130 : 130));
            Image unitImage = Img(unitTab, selected, Color.white), gunImage = Img(gunTab, normal, Color.white);
            Img(Inset("Icon", unitTab, 24, 20), Icon("GocLi"), Color.white).preserveAspect = true;
            Img(Inset("Icon", gunTab, 20, 20), Icon("SungHat"), Color.white).preserveAspect = true;

            RectTransform unitPage = Stretch("UnitPage", area), gunPage = Stretch("GunPage", area);
            Object[] unitSlots = new Object[_unitNames.Length], gunSlots = new Object[_gunNames.Length];
            for (int i = 0; i < _unitNames.Length; i++)
            {
                Vector2 pos = portrait ? new Vector2(-405 + i % 5 * 202, -262 - i / 5 * 202) : new Vector2(-285 + i / 5 * 175, 285 - i % 5 * 175);
                unitSlots[i] = Slot(unitPage, _unitNames[i], anchor, pos, portrait ? 188 : 164, i == 0 ? selected : normal);
            }

            bool grid = _gunNames.Length > 5; // many guns use the same 5 x 2 grid as the characters
            for (int i = 0; i < _gunNames.Length; i++)
            {
                if (grid)
                {
                    Vector2 cell = portrait ? new Vector2(-405 + i % 5 * 202, -262 - i / 5 * 202) : new Vector2(-285 + i / 5 * 175, 285 - i % 5 * 175);
                    gunSlots[i] = Slot(gunPage, _gunNames[i], anchor, cell, portrait ? 188 : 164, normal);
                    continue;
                }

                Vector2 pos = portrait ? new Vector2(-300 + i % 3 * 300, -262 - i / 3 * 202) : new Vector2(-198, 285 - i * 175);
                if (portrait && i >= 3) pos.x += 150;
                RectTransform r = Slot(gunPage, _gunNames[i], anchor, pos, portrait ? 188 : 164, normal).rectTransform;
                r.sizeDelta = new Vector2(portrait ? 280 : 320, r.sizeDelta.y);
                gunSlots[i] = r.GetComponent<Image>();
            }

            gunPage.gameObject.SetActive(false);
            var panel = area.gameObject.AddComponent<GardenRumble.RumblePanel>();
            var so = new SerializedObject(panel);
            so.FindProperty("area").objectReferenceValue = area;
            so.FindProperty("unitTab").objectReferenceValue = unitImage;
            so.FindProperty("gunTab").objectReferenceValue = gunImage;
            so.FindProperty("unitPage").objectReferenceValue = unitPage.gameObject;
            so.FindProperty("gunPage").objectReferenceValue = gunPage.gameObject;
            Objects(so, "unitSlots", unitSlots);
            Objects(so, "gunSlots", gunSlots);
            so.FindProperty("normalSprite").objectReferenceValue = normal;
            so.FindProperty("selectedSprite").objectReferenceValue = selected;
            so.ApplyModifiedPropertiesWithoutUndo();
            return panel;
        }

        private static Image Slot(RectTransform page, string icon, Vector2 anchor, Vector2 pos, float size, Sprite back)
        {
            RectTransform r = Rect(icon, page, anchor, pos, new Vector2(size, size));
            Image img = Img(r, back, Color.white);
            Img(Inset("Icon", r, 20, 20), Icon(icon), Color.white).preserveAspect = true;
            return img;
        }

        // ---------------------------------------------------------------- UI helpers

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

        private static void Objects(SerializedObject so, string property, params Object[] values)
        {
            SerializedProperty p = so.FindProperty(property);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        private static void Floats(SerializedObject so, string property, float[] values)
        {
            SerializedProperty p = so.FindProperty(property);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).floatValue = values[i];
        }
    }
}
