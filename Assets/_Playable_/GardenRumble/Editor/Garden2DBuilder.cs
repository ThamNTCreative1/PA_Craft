using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GardenRumbleEditor
{
    /// <summary>2D version: slices the hand-made atlas, builds cut-out puppets, guns and (once) the scene.</summary>
    public static partial class GardenRumbleBuilder
    {
        private const string Art = Root + "/ArtPixel", PrefabDir = Root + "/PrefabsPixel/";
        private const float Ppu = 110f, TexPpu = 44f; // design units and art pixels per world unit

        [System.Serializable] private class RigFile { public int[] size; public SpriteRow[] sprites; public CastRow[] cast; public GunRow[] guns; }
        [System.Serializable] private class SpriteRow { public string name; public int x, y, w, h; public float px, py; }
        [System.Serializable] private class CastRow { public string name; public PartRow[] parts; }
        [System.Serializable] private class PartRow { public string name, sprite, parent, flag; public float x, y, sway, phase, walk, back, fwd; public int z; }
        [System.Serializable] private class GunRow { public string name; public float mx, my; }

        private static readonly string[] Units2D = { "DenChuong", "GocLi", "NaMan", "NamBua", "ThongTuyet", "MaVuon", "MaThung", "MaTho", "MaDa", "VuaBi" };
        private static readonly string[] Guns2D = { "SungHat", "SungHoa", "SungOng", "SungXoay", "SungPhao", "SungBang", "SungLua", "SungNo", "SungLaser", "SungDien" };
        private static Dictionary<string, Sprite> _sprites;

        [MenuItem("Tools/Garden Rumble/2D - Rebuild Art (keeps the scene)")]
        public static void BuildArt2D()
        {
            RigFile rig = ReadRig();
            ImportArt(rig);
            LoadSprites();
            Directory.CreateDirectory(PrefabDir);
            foreach (CastRow c in rig.cast) BuildPuppet(c);
            foreach (GunRow g in rig.guns) BuildGun2D(g);
            foreach (string s in new[] { "Man", "Giot", "Bang", "HatBi" }) Single(s, 6000);
            Single("DanBay", 6100);
            Single("PhaoBay", 6100);
            foreach (string s in new[] { "DanBang", "DanLua", "TenNo", "DanLaser", "DanDien" }) Single(s, 6100);
            foreach (string s in new[] { "ManhBui", "ManhLa", "ManhMa", "ManhLua" }) Single(s, 7000);
            GameObject shadow = Single("Bong", 50);
            shadow.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.3f);
            EditorUtility.SetDirty(shadow);
            AssetDatabase.SaveAssets();
        }

        private static RigFile ReadRig() { return JsonUtility.FromJson<RigFile>(File.ReadAllText(Art + "/rig.json")); }

        private static void ImportArt(RigFile rig)
        {
            foreach (string f in Directory.GetFiles(Art, "*.png"))
            {
                string path = f.Replace('\\', '/');
                bool atlas = path.EndsWith("/atlas.png"), back = path.EndsWith("/backdrop.png");
                var ti = (TextureImporter)AssetImporter.GetAtPath(path);
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = atlas ? SpriteImportMode.Multiple : SpriteImportMode.Single;
                ti.spritePixelsPerUnit = atlas || back ? TexPpu : 100f;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Point;
                if (path.Contains("/ui_")) ti.spriteBorder = new Vector4(24, 24, 24, 24);
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.maxTextureSize = 2048;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                if (atlas)
                {
#pragma warning disable 618
                    var metas = new SpriteMetaData[rig.sprites.Length];
                    for (int i = 0; i < metas.Length; i++)
                    {
                        SpriteRow s = rig.sprites[i];
                        metas[i] = new SpriteMetaData { name = s.name, rect = new Rect(s.x, s.y, s.w, s.h), alignment = (int)SpriteAlignment.Custom, pivot = new Vector2(s.px, s.py) };
                    }

                    ti.spritesheet = metas;
#pragma warning restore 618
                }

                EditorUtility.SetDirty(ti);
                ti.SaveAndReimport();
            }
        }

        private static void LoadSprites()
        {
            _sprites = new Dictionary<string, Sprite>();
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(Art + "/atlas.png"))
                if (o is Sprite) _sprites[o.name] = (Sprite)o;
        }

        private static SpriteRenderer SpriteObj(string name, Transform parent, string sprite, Vector3 pos, int order)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = _sprites[sprite];
            r.sortingOrder = order;
            return r;
        }

        private static GameObject Save2D(GameObject go)
        {
            GameObject p = PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + go.name + ".prefab");
            Object.DestroyImmediate(go);
            return p;
        }

        private static GameObject Single(string name, int order) { return Save2D(SpriteObj(name, null, name, Vector3.zero, order).gameObject); }
        private static GameObject Prefab2D(string name) { return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + name + ".prefab"); }

        private static void BuildPuppet(CastRow c)
        {
            var root = new GameObject(c.name);
            Transform rig = new GameObject("Rig").transform;
            rig.SetParent(root.transform, false);
            var made = new Dictionary<string, SpriteRenderer>();
            var row = new Dictionary<string, PartRow>();
            foreach (PartRow p in c.parts) row[p.name] = p;
            // parents first, whatever the draw order is
            while (made.Count < c.parts.Length)
                foreach (PartRow p in c.parts)
                {
                    if (made.ContainsKey(p.name) || (p.parent != "" && !made.ContainsKey(p.parent))) continue;
                    Vector3 at = new Vector3(p.x, p.y, 0f);
                    if (p.parent != "") at -= new Vector3(row[p.parent].x, row[p.parent].y, 0f);
                    made[p.name] = SpriteObj(p.name, p.parent == "" ? rig : made[p.parent].transform, p.sprite, at / Ppu, p.z);
                }

            int n = c.parts.Length;
            Object[] bones = new Object[n], sprites = new Object[n];
            int[] layers = new int[n], kinds = new int[n];
            float[] sway = new float[n], phase = new float[n], walk = new float[n], back = new float[n], fwd = new float[n];
            for (int i = 0; i < n; i++)
            {
                PartRow p = c.parts[i];
                bones[i] = made[p.name].transform;
                sprites[i] = made[p.name];
                layers[i] = p.z;
                kinds[i] = p.flag == "ammo" ? 1 : p.flag == "shell" ? 2 : p.flag == "pull" ? 3 : 0;
                sway[i] = p.sway;
                phase[i] = p.phase;
                walk[i] = p.walk;
                back[i] = p.back;
                fwd[i] = p.fwd;
            }

            var so = new SerializedObject(root.AddComponent<GardenRumble.Puppet2D>());
            so.FindProperty("rig").objectReferenceValue = rig;
            Objects(so, "bones", bones);
            Objects(so, "sprites", sprites);
            Ints(so, "layers", layers);
            Ints(so, "kinds", kinds);
            Floats(so, "sway", sway);
            Floats(so, "phase", phase);
            Floats(so, "walk", walk);
            Floats(so, "windUp", back);
            Floats(so, "strike", fwd);
            so.FindProperty("lunge").floatValue = c.name == "GocLi" ? 0.45f : c.name == "MaDa" ? 0.25f : 0.14f;
            so.ApplyModifiedPropertiesWithoutUndo();
            Save2D(root);
        }

        private static void BuildGun2D(GunRow g)
        {
            var root = new GameObject(g.name);
            SpriteObj("Stand", root.transform, "ChanSung", Vector3.zero, 4000);
            SpriteRenderer head = SpriteObj("Head", root.transform, g.name, new Vector3(0f, 42f / Ppu, 0f), 4001);
            SpriteObj("Flash", head.transform, "ChopLua", new Vector3(g.mx / Ppu, g.my / Ppu, 0f), 4002);
            Save2D(root);
        }

        private static void Ints(SerializedObject so, string property, int[] values)
        {
            SerializedProperty p = so.FindProperty(property);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).intValue = values[i];
        }

        // ---------------------------------------------------------------- scene

        [MenuItem("Tools/Garden Rumble/2D - Create Scene (overwrites manual layout)")]
        public static void CreateScene2D()
        {
            LoadSprites();
            _unitNames = Units2D;
            _gunNames = Guns2D;
            _iconRoot = Art + "/icon_";
            _faces = new[] { "ThongTuyet", "MaTho", "VuaBi", "NamBua" };
            _bits = new Object[] { Prefab2D("ManhBui"), Prefab2D("ManhLa"), Prefab2D("ManhMa"), Prefab2D("ManhLua") };
            _musicPath = Root + "/Audio/theme2d.wav";
            _uiRoot = Art + "/ui_";
            _panelColor = new Color32(0x23, 0x28, 0x38, 0xFF);
            try { Build2DScene(); }
            finally { ResetConfig(); }
        }

        private static void Build2DScene()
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
            cam.orthographicSize = 7f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 30f;
            cg.transform.position = new Vector3(0f, 4f, -10f);

            Transform world = new GameObject("World").transform;
            var wall = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/backdrop.png");
            for (int x = -2; x <= 2; x++)
            for (int y = 0; y < 5; y++)
            {
                var w = new GameObject("Wall" + x + y).AddComponent<SpriteRenderer>();
                w.transform.SetParent(world, false);
                w.transform.localPosition = new Vector3(x * 6f, y * 6f + 2f, 0f);
                w.sprite = wall;
            }

            for (int i = -7; i <= 7; i++) SpriteObj("Ground" + (i + 7), world, "Dat", new Vector3(i * 2f, 0f, 0f), 30);
            // x centre, top y, half width
            Vector3[] shelves =
            {
                new Vector3(-3f, 1.75f, 1.25f), new Vector3(-3.15f, 3.6f, 0.75f), new Vector3(0f, 1f, 0.75f),
                new Vector3(-0.1f, 4.9f, 1.25f), new Vector3(3.15f, 2.5f, 1.25f), new Vector3(3.15f, 4.4f, 0.75f),
            };
            string[] art = { "KhoiGo", "KhoiRom", "KhoiDa", "KhoiDong", "KhoiDa", "KhoiKinh" };
            for (int i = 0; i < shelves.Length; i++) Blocks(world, art[i], shelves[i].x, shelves[i].y, Mathf.RoundToInt(shelves[i].z * 4f), 1, 20, 1f);
            Blocks(world, "KhoiDa", 0f, 0.5f, 3, 1, 20, 1f);
            // supports and back walls: scenery only, darker
            foreach (float x in new[] { -4f, -2f }) Blocks(world, "KhoiCot", x, 1.25f, 1, 3, 12, 0.75f);
            foreach (float x in new[] { -3.65f, -2.65f }) Blocks(world, "KhoiCot", x, 3.1f, 1, 3, 12, 0.75f);
            foreach (float x in new[] { -1.1f, 0.9f }) Blocks(world, "KhoiCot", x, 4.4f, 1, 9, 8, 0.55f);
            Blocks(world, "KhoiDa", 3.15f, 2f, 5, 4, 10, 0.5f);
            Blocks(world, "KhoiKinh", 3.15f, 1.5f, 3, 2, 11, 0.8f);
            foreach (float x in new[] { 2.65f, 3.65f }) Blocks(world, "KhoiCot", x, 3.9f, 1, 3, 12, 0.75f);
            SpriteObj("Lantern", world, "DenTreo", new Vector3(-1.75f, 0f, 0f), 40);
            SpriteObj("FlowersA", world, "ChauHoa", new Vector3(1.35f, 0f, 0f), 40);
            SpriteObj("FlowersB", world, "ChauHoa", new Vector3(0.8f, 4.9f, 0f), 40);
            SpriteObj("PumpkinA", world, "QuaBi", new Vector3(-3.95f, 1.75f, 0f), 40);
            SpriteObj("PumpkinB", world, "QuaBi", new Vector3(5.6f, 0f, 0f), 40);
            SpriteObj("Sign", world, "BienChi", new Vector3(-5.2f, 0f, 0f), 40);
            var game = new GameObject("Game");
            var flow = game.AddComponent<GardenRumble.RumbleFlow>();
            var fx = new GameObject("Fx").AddComponent<GardenRumble.RumbleFx>();
            var battle = new GameObject("Battle").AddComponent<GardenRumble.Rumble2DBattle>();
            SetupFx(fx);
            SetupBattle2D(battle, fx, shelves);
            var main = game.AddComponent<GardenRumble.Rumble2DGame>();
            SetupUi(main, flow, battle, fx, cam);
            SetupOpening(main);
            EditorSceneManager.SaveScene(scene, Root + "/GardenRumblePixel.unity");
        }

        /// <summary>Grid of half-unit blocks hanging down from topY, centred on x.</summary>
        private static void Blocks(Transform parent, string sprite, float x, float topY, int columns, int rows, int order, float light)
        {
            for (int c = 0; c < columns; c++)
            for (int r = 0; r < rows; r++)
            {
                SpriteRenderer s = SpriteObj(sprite, parent, sprite, new Vector3(x + (c - (columns - 1) * 0.5f) * 0.5f, topY - r * 0.5f, 0f), order);
                s.color = new Color(light, light, light, 1f);
            }
        }

        private static void SetupOpening(Component game)
        {
            Vector3[] line =
            {
                new Vector3(0, -2.4f, 1.75f), new Vector3(2, -3.3f, 1.75f), new Vector3(4, -3.15f, 3.6f), new Vector3(1, -2.6f, 0f), new Vector3(3, -3.5f, 0f),
                new Vector3(5, 1.9f, 0f), new Vector3(6, 2.8f, 0f), new Vector3(8, 3.8f, 0f), new Vector3(7, 2.6f, 2.5f), new Vector3(5, 3.5f, 2.5f), new Vector3(6, 3.1f, 4.4f), new Vector3(7, 0.1f, 4.9f),
            };
            var so = new SerializedObject(game);
            SerializedProperty p = so.FindProperty("opening");
            p.arraySize = line.Length;
            for (int i = 0; i < line.Length; i++) p.GetArrayElementAtIndex(i).vector3Value = line[i];
            so.FindProperty("viewWidth").floatValue = 8.8f;
            so.FindProperty("viewHeight").floatValue = 8f;
            so.FindProperty("handSpot").vector2Value = new Vector2(-0.4f, 3f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetupBattle2D(GardenRumble.Rumble2DBattle battle, GardenRumble.RumbleFx fx, Vector3[] shelves)
        {
            var so = new SerializedObject(battle);
            string[] f = { "hp", "damage", "range", "cooldown", "speed", "splash", "slow", "width", "height", "release", "length" };
            float[][] u =
            {
                new[] { 9f, 3f, 4.5f, 1.2f, 0f, 0.6f, 0f, 0.4f, 1.3f, 0.35f, 0.8f },
                new[] { 22f, 4f, 0.8f, 0.9f, 0f, 0.7f, 0f, 0.48f, 1.1f, 0.3f, 0.7f },
                new[] { 9f, 3.6f, 5.5f, 1.2f, 0f, 0.6f, 0f, 0.35f, 1.4f, 0.42f, 0.95f },
                new[] { 13f, 8f, 3.2f, 1.9f, 0f, 1.1f, 0f, 0.5f, 1.2f, 0.28f, 0.45f },
                new[] { 10f, 3f, 5.5f, 1.4f, 0f, 1f, 2f, 0.42f, 1.7f, 0.42f, 0.95f },
                new[] { 6f, 1f, 0.55f, 1.1f, 0.85f, 0.45f, 0f, 0.32f, 1.4f, 0.3f, 0.65f },
                new[] { 11f, 1.2f, 0.5f, 1.1f, 0.65f, 0.45f, 0f, 0.38f, 1.4f, 0.3f, 0.65f },
                new[] { 6f, 1.2f, 0.5f, 1f, 1.15f, 0.45f, 0f, 0.34f, 1.6f, 0.26f, 0.6f },
                new[] { 26f, 5f, 0.8f, 1.8f, 0.45f, 1f, 0f, 0.6f, 1.9f, 0.5f, 1.1f },
                new[] { 40f, 3f, 3.6f, 1.8f, 0.45f, 0.8f, 0f, 0.6f, 2.3f, 0.45f, 1f },
            };
            string[] shots = { "Giot", null, "Man", null, "Bang", null, null, null, null, "HatBi" };
            Vector2[] muzzle = { new Vector2(0.4f, 0.75f), Vector2.zero, new Vector2(0.2f, 1.6f), Vector2.zero, new Vector2(0.2f, 1.9f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(0.45f, 1.2f) };
            SerializedProperty units = so.FindProperty("units");
            units.arraySize = Units2D.Length;
            for (int i = 0; i < Units2D.Length; i++)
            {
                SerializedProperty e = units.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("prefab").objectReferenceValue = Prefab2D(Units2D[i]).GetComponent<GardenRumble.Puppet2D>();
                e.FindPropertyRelative("ghoul").boolValue = i >= 5;
                for (int k = 0; k < f.Length; k++) e.FindPropertyRelative(f[k]).floatValue = u[i][k];
                e.FindPropertyRelative("shot").objectReferenceValue = shots[i] != null ? Prefab2D(shots[i]).GetComponent<SpriteRenderer>() : null;
                e.FindPropertyRelative("muzzle").vector2Value = muzzle[i];
                e.FindPropertyRelative("smash").boolValue = i == 3;
                e.FindPropertyRelative("shell").boolValue = i == 6;
                e.FindPropertyRelative("hopper").boolValue = i == 7;
            }

            string[] gf = { "interval", "damage", "pellets", "spread", "splash", "kick" };
            float[][] g =
            {
                new[] { 0.2f, 1.2f, 1f, 0.05f, 0f, 0.1f },
                new[] { 0.5f, 0.9f, 5f, 0.1f, 0f, 0.2f },
                new[] { 0.1f, 0.7f, 1f, 0.1f, 0f, 0.06f },
                new[] { 0.07f, 0.6f, 1f, 0.16f, 0f, 0.05f },
                new[] { 0.65f, 3f, 1f, 0.04f, 0.9f, 0.26f },
                new[] { 0.22f, 1f, 1f, 0.08f, 0f, 0.12f },
                new[] { 0.06f, 0.45f, 1f, 0.3f, 0f, 0.03f },
                new[] { 0.55f, 4f, 1f, 0.02f, 0f, 0.2f },
                new[] { 0.12f, 0.9f, 1f, 0.02f, 0f, 0.05f },
                new[] { 0.5f, 2f, 1f, 0.06f, 0.8f, 0.14f },
            };
            SerializedProperty guns = so.FindProperty("guns");
            guns.arraySize = Guns2D.Length;
            for (int i = 0; i < Guns2D.Length; i++)
            {
                SerializedProperty e = guns.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("prefab").objectReferenceValue = Prefab2D(Guns2D[i]);
                // own ammunition: speed, life, slow, growth
                string ammo = i < 5 ? null : new[] { "DanBang", "DanLua", "TenNo", "DanLaser", "DanDien" }[i - 5];
                float[] shot = i < 5 ? new[] { 13f, 0.75f, 0f, 0f } : new[] { new[] { 11f, 0.8f, 2f, 0f }, new[] { 6.5f, 0.38f, 0f, 1.3f }, new[] { 16f, 0.7f, 0f, 0f }, new[] { 24f, 0.45f, 0f, 0f }, new[] { 8f, 1f, 0f, 0.3f } }[i - 5];
                e.FindPropertyRelative("ammo").objectReferenceValue = ammo != null ? Prefab2D(ammo).GetComponent<SpriteRenderer>() : null;
                e.FindPropertyRelative("bulletSpeed").floatValue = shot[0];
                e.FindPropertyRelative("bulletLife").floatValue = shot[1];
                e.FindPropertyRelative("slow").floatValue = shot[2];
                e.FindPropertyRelative("grow").floatValue = shot[3];
                e.FindPropertyRelative("pierce").boolValue = i == 6 || i == 7;
                e.FindPropertyRelative("flash").boolValue = i < 5;
                for (int k = 0; k < gf.Length; k++)
                {
                    if (k == 2) e.FindPropertyRelative(gf[k]).intValue = (int)g[i][k];
                    else e.FindPropertyRelative(gf[k]).floatValue = g[i][k];
                }
            }

            SerializedProperty p = so.FindProperty("platforms");
            p.arraySize = shelves.Length;
            for (int i = 0; i < shelves.Length; i++) p.GetArrayElementAtIndex(i).vector3Value = shelves[i];
            so.FindProperty("halfWidth").floatValue = 4.1f;
            so.FindProperty("entryX").floatValue = 5.8f;
            so.FindProperty("maxPerSide").intValue = 14;
            so.FindProperty("calmCrowd").intValue = 8;
            so.FindProperty("frenzyCrowd").intValue = 12;
            so.FindProperty("shelfX").floatValue = 3.15f;
            so.FindProperty("fx").objectReferenceValue = fx;
            so.FindProperty("shadowPrefab").objectReferenceValue = Prefab2D("Bong").GetComponent<SpriteRenderer>();
            so.FindProperty("bulletPrefab").objectReferenceValue = Prefab2D("DanBay").GetComponent<SpriteRenderer>();
            so.FindProperty("rocketPrefab").objectReferenceValue = Prefab2D("PhaoBay").GetComponent<SpriteRenderer>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
