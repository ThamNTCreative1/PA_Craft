using System.Collections.Generic;
using System.IO;
using PlantDefenders;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PlantDefendersEditor
{
    /// <summary>Generates the five original voxel plants (meshes, clips, controllers, prefabs). Never touches a scene.</summary>
    public static partial class PlantDefendersBuilder
    {
        private const string Root = "Assets/_Playable_/PlantDefenders";
        private const float V = VoxelSculpt.Voxel;
        private static Material _mat;

        private static Color32 C(int rgb, float glow = 0f) { return VoxelSculpt.Hex(rgb, glow); }

        private static readonly Color32 Ink = C(0x1E2433), Shine = C(0xFFFFFF, 0.6f), Leaf = C(0x4CAF50), LeafDark = C(0x2F8543),
            LeafLight = C(0x86D65B);

        [MenuItem("Tools/Plant Defenders/Rebuild Assets")]
        public static void Build()
        {
            foreach (string d in new[] { "Meshes", "Materials", "Animations", "Prefabs" }) Directory.CreateDirectory(Root + "/" + d);
            AssetDatabase.Refresh();
            string matPath = Root + "/Materials/VoxelPlant.mat";
            _mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (_mat == null)
            {
                _mat = new Material(Shader.Find("PlantDefenders/VoxelPlant"));
                AssetDatabase.CreateAsset(_mat, matPath);
            }

            ArcProjectile drop = BuildDrop();
            ArcProjectile plum = BuildPlum();
            BuildBellLamp(drop);
            BuildStump();
            BuildSlingshot(plum);
            BuildHammerShroom();
            BuildSnowFir(BuildIceCrystal());
            BuildPests();
            AssetDatabase.SaveAssets();
        }

        // ---------------------------------------------------------------- projectiles

        private static VoxelSculpt PlumShape(Vector3 c)
        {
            return new VoxelSculpt()
                .Blob(c, new Vector3(2.6f, 2.6f, 2.6f), C(0x8E3FB8))
                .Tint(c + new Vector3(-1.5f, 1.5f, 1.5f), new Vector3(1.3f, 1.3f, 1.3f), C(0xC77BE8))
                .Box(-1, Mathf.RoundToInt(c.y) + 3, Mathf.RoundToInt(c.z) - 1, -1, Mathf.RoundToInt(c.y) + 3, Mathf.RoundToInt(c.z) - 1, C(0x6B4423))
                .Box(0, Mathf.RoundToInt(c.y) + 3, Mathf.RoundToInt(c.z) - 1, 1, Mathf.RoundToInt(c.y) + 3, Mathf.RoundToInt(c.z) - 1, LeafLight);
        }

        private static ArcProjectile BuildPlum()
        {
            var root = new GameObject("QuaMan");
            Transform body = Part(root.transform, "Body", PlumShape(Vector3.zero), Vector3.zero);
            var shards = new Transform[8];
            Mesh bit = Save(new VoxelSculpt().Box(-1, -1, -1, 0, 0, 0, C(0xD9508F)).ToMesh("QuaMan_Shard", Vector3.zero));
            for (int i = 0; i < shards.Length; i++)
            {
                shards[i] = MeshObject(root.transform, "Shard" + i, bit);
                shards[i].gameObject.SetActive(false);
            }

            return SaveProjectile(root, body, shards, 540f);
        }

        private static ArcProjectile BuildDrop()
        {
            var root = new GameObject("GiotNangLuong");
            Color32 g = C(0x7CF5D8, 1f), w = C(0xF2FFE0, 1f);
            var s = new VoxelSculpt()
                .Blob(new Vector3(0, 2.5f, 0), new Vector3(2.6f, 2.6f, 2.6f), g)
                .Box(-1, 5, -1, 0, 6, 0, g)
                .Tint(new Vector3(-1f, 3f, 1.5f), new Vector3(1.3f, 1.6f, 1.6f), w);
            Transform body = Part(root.transform, "Body", s, Vector3.zero);
            return SaveProjectile(root, body, new Transform[0], 0f);
        }

        private static ArcProjectile SaveProjectile(GameObject root, Transform body, Transform[] shards, float spin)
        {
            var so = new SerializedObject(root.AddComponent<ArcProjectile>());
            so.FindProperty("body").objectReferenceValue = body;
            so.FindProperty("spin").floatValue = spin;
            SetArray(so.FindProperty("shards"), shards);
            so.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab(root).GetComponent<ArcProjectile>();
        }

        // ---------------------------------------------------------------- producer: hanging bell lantern

        private static void BuildBellLamp(ArcProjectile drop)
        {
            Transform rig = NewPlant("DenChuong");
            Color32 stem = C(0x2E8F7A), teal = C(0x2FB9B0), deep = C(0x1E8C92), rim = C(0x9BF2DC);

            Part(rig, "Base", new VoxelSculpt()
                .Pair(1, 0, -5, 5, 0, -3, Leaf).Pair(5, 1, -5, 7, 1, -3, LeafLight)
                .Box(-1, 0, -2, 0, 0, 3, Leaf).Box(-1, 1, 3, 0, 1, 5, LeafLight)
                .Box(-1, 0, -8, 0, 0, -6, LeafDark)
                .Box(-2, 0, -6, 1, 1, -3, LeafDark), Vector3.zero);

            Transform st = Part(rig, "Stem", new VoxelSculpt()
                .Box(-1, 1, -5, 0, 16, -4, stem)
                .Box(-1, 16, -4, 0, 18, -3, stem).Box(-1, 18, -3, 0, 19, 1, stem).Box(-1, 17, 1, 0, 18, 2, stem)
                .Pair(1, 7, -5, 3, 7, -4, Leaf).Pair(3, 8, -5, 5, 8, -4, LeafLight), new Vector3(0, 1, -4));

            var b = new VoxelSculpt();
            b.Disc(16, 2, 1.6f, LeafDark).Disc(15, 2, 2.6f, Leaf);
            b.Disc(14, 2, 3.6f, teal).Disc(13, 2, 4.6f, teal);
            for (int y = 8; y <= 12; y++) b.Disc(y, 2, 5.1f, teal, y < 10 ? 3.6f : 0f);
            b.Disc(7, 2, 6.1f, rim, 4f);
            // five-ish scalloped petal tips below the rim
            b.Pair(4, 6, 0, 5, 6, 3, rim).Box(-2, 6, 7, 1, 6, 7, rim).Box(-2, 6, -4, 1, 6, -4, rim);
            b.Tint(new Vector3(0, 11, -4), new Vector3(6, 4, 2.5f), deep);
            b.FrontPair(1, 10, 2, 12, Ink).FrontPair(2, 12, 2, 12, Shine).FrontPair(3, 9, 3, 9, C(0xFF9FB0)).Front(-1, 9, 0, 9, Ink);
            Transform bell = Part(st, "Bell", b, new Vector3(0, 17, 2), new Vector3(0, 1, -4));
            Transform core = Part(bell, "Core", new VoxelSculpt()
                .Blob(new Vector3(0, 6.5f, 2), new Vector3(3.1f, 3.1f, 3.1f), C(0xFFD54A, 1f))
                .Tint(new Vector3(0, 5.5f, 4), new Vector3(1.6f, 1.6f, 1.6f), C(0xFFF7C2, 1f)), new Vector3(0, 6.5f, 2), new Vector3(0, 17, 2));
            Transform muzzle = Marker(rig, "Muzzle", new Vector3(0, 3, 3));

            AnimationClip idle = Clip("DenChuong_Idle", 2.4f, true, rig.parent, c =>
            {
                c.Rot(st, 'z', 0, -3, 1.2f, 3, 2.4f, -3);
                c.Rot(bell, 'z', 0, 7, 0.3f, 4, 1.2f, -7, 1.5f, -4, 2.4f, 7);
                c.Rot(bell, 'x', 0, 0, 0.6f, 4, 1.2f, 0, 1.8f, -4, 2.4f, 0);
                c.Scale(core, 0, 1, 0.6f, 1.12f, 1.2f, 1, 1.8f, 1.12f, 2.4f, 1);
            });
            AnimationClip act = Clip("DenChuong_Attack", 1.1f, false, rig.parent, c =>
            {
                c.Rot(st, 'x', 0, 0, 0.35f, -12, 0.55f, 14, 0.8f, -4, 1.1f, 0);
                c.Rot(bell, 'x', 0, 0, 0.35f, 14, 0.55f, -24, 0.8f, 9, 1.1f, 0);
                c.Scale(core, 0, 1, 0.4f, 1.18f, 0.55f, 0.55f, 0.8f, 0.85f, 1.1f, 1);
                c.Squash(rig, 0, 1, 0.35f, 0.9f, 0.55f, 1.1f, 0.8f, 0.97f, 1.1f, 1);
            });
            Finish(rig, idle, act, HitClip("DenChuong_Hit", rig), so =>
            {
                so.FindProperty("releaseTime").floatValue = 0.55f;
                so.FindProperty("projectile").objectReferenceValue = drop;
                so.FindProperty("muzzle").objectReferenceValue = muzzle;
                so.FindProperty("flightTime").floatValue = 0.55f;
                so.FindProperty("arcHeight").floatValue = 0.6f;
            });
        }

        // ---------------------------------------------------------------- blocker: mossy square stump

        private static VoxelSculpt Trunk(int damage)
        {
            Color32 bark = C(0x8C5B36), dark = C(0x6A4127), wood = C(0xE0B070), ring = C(0xB98247), moss = C(0x79B93C), mossL = C(0xA5DB55);
            var s = new VoxelSculpt().Box(-7, 2, -6, 6, 13, 5, bark).Box(-6, 3, -5, 5, 13, 4, wood);
            // bark grooves on all four sides
            foreach (int x in new[] { -6, -2, 2, 5 }) s.Box(x, 3, 5, x, 10, 5, dark).Box(x, 2, -6, x, 9, -6, dark);
            foreach (int z in new[] { -4, -1, 3 }) s.Pair(6, 3, z, 6, 9, z, dark);
            // cut top with square growth rings
            s.Box(-6, 14, -5, 5, 14, 4, wood).Box(-5, 14, -4, 4, 14, 3, ring).Box(-4, 14, -3, 3, 14, 2, wood)
                .Box(-2, 14, -2, 1, 14, 1, ring).Box(-1, 14, -1, 0, 14, 0, wood);
            // moss collar with uneven drips
            s.Box(-7, 12, 5, 6, 13, 5, moss).Box(-7, 12, -6, 6, 13, -6, moss).Pair(6, 12, -6, 6, 13, 5, moss);
            s.Box(-7, 10, 5, -5, 11, 5, moss).Box(3, 11, 5, 6, 11, 5, moss).Box(6, 9, 2, 6, 11, 5, moss).Box(-7, 9, -3, -7, 11, 1, moss);
            s.Box(-3, 10, -6, 2, 11, -6, moss).Box(-7, 14, -6, -4, 14, -3, mossL).Box(-7, 14, 3, -5, 14, 5, mossL).Box(4, 14, -6, 6, 14, -2, mossL);
            // side twig
            s.Box(7, 7, -1, 8, 8, 0, dark).Box(9, 8, -1, 9, 10, 0, Leaf).Box(10, 10, -1, 10, 11, 0, LeafLight);
            // stubborn face: heavy lids and a flat mouth
            s.FrontPair(1, 6, 4, 9, C(0xFFF6E3)).FrontPair(1, 9, 4, 9, dark).FrontPair(1, 6, 2, 8, Ink).FrontPair(2, 8, 2, 8, Shine);
            s.Front(-3, 4, 2, 4, Ink);
            Color32 crack = C(0x3B2214);
            if (damage >= 1)
            {
                s.Carve(new Vector3(7, 14, 6), new Vector3(4.6f, 4.6f, 4.6f));
                s.Front(-6, 8, -6, 11, crack).Front(-7, 6, -6, 7, crack).Front(-6, 3, -6, 5, crack);
                s.Box(6, 4, -3, 6, 8, -3, crack).Box(6, 4, -2, 6, 5, -1, crack);
            }

            if (damage >= 2)
            {
                s.Carve(new Vector3(-7, 14, -3), new Vector3(6.5f, 5.5f, 6f));
                s.Carve(new Vector3(7, 3, 6), new Vector3(3.4f, 3f, 3.4f));
                s.Carve(new Vector3(-7, 5, 6), new Vector3(2.4f, 3f, 2.4f));
                s.Front(0, 10, 0, 13, crack).Front(-1, 9, -1, 11, crack).Front(3, 4, 4, 5, crack).Front(-5, 3, -4, 4, crack);
                s.Front(-3, 4, -3, 4, bark).Front(2, 4, 2, 4, bark).Front(-1, 3, 0, 4, Ink); // mouth opens
            }

            return s;
        }

        private static void BuildStump()
        {
            Transform rig = NewPlant("GocLi");
            Color32 root = C(0x7A4C2C), tip = C(0x9C6A41);
            var feet = new VoxelSculpt().Box(2, 0, -4, 5, 1, 6, root).Box(3, 0, 7, 5, 0, 8, tip).Box(6, 0, -2, 7, 0, 2, tip);
            var feetL = new VoxelSculpt().Box(-6, 0, -4, -3, 1, 6, root).Box(-6, 0, 7, -4, 0, 8, tip).Box(-8, 0, -2, -7, 0, 2, tip);
            Part(rig, "RootR", feet, Vector3.zero);
            Part(rig, "RootL", feetL, Vector3.zero);
            Transform body = Marker(rig, "Body", new Vector3(0, 2, 0));
            var stages = new Object[3];
            for (int i = 0; i < 3; i++)
            {
                Transform t = Part(body, "Stage" + i, Trunk(i), new Vector3(0, 2, 0), new Vector3(0, 2, 0));
                t.gameObject.SetActive(i == 0);
                stages[i] = t.gameObject;
            }

            AnimationClip idle = Clip("GocLi_Idle", 2f, true, rig.parent, c =>
            {
                c.Squash(body, 0, 1, 1f, 1.045f, 2f, 1);
                c.Rot(body, 'z', 0, 0, 0.5f, 1.5f, 1.5f, -1.5f, 2f, 0);
            });
            // headbutt: lean back, ram forward, settle
            AnimationClip act = Clip("GocLi_Attack", 0.8f, false, rig.parent, c =>
            {
                c.Pos(rig, 'z', 0, 0, 0.22f, -0.14f, 0.36f, 0.5f, 0.44f, 0.42f, 0.8f, 0);
                c.Pos(rig, 'y', 0, 0, 0.22f, 0.1f, 0.3f, 0.16f, 0.36f, 0.17f, 0.5f, 0.09f, 0.66f, 0.02f, 0.8f, 0);
                c.Rot(rig, 'x', 0, 0, 0.22f, -14, 0.36f, 18, 0.5f, 9, 0.66f, -2, 0.8f, 0);
                c.Squash(rig, 0, 1, 0.22f, 0.9f, 0.32f, 1.08f, 0.38f, 0.86f, 0.55f, 1.04f, 0.8f, 1);
            });
            AnimationClip hit = Clip("GocLi_Hit", 0.4f, false, rig.parent, c =>
            {
                c.Rot(body, 'x', 0, 0, 0.07f, -9, 0.18f, 5, 0.28f, -2, 0.4f, 0);
                c.Pos(body, 'x', 0, 0, 0.05f, 0.05f, 0.12f, -0.05f, 0.2f, 0.03f, 0.28f, -0.02f, 0.4f, 0);
            });
            Finish(rig, idle, act, hit, so => { so.FindProperty("releaseTime").floatValue = 0.36f; SetArray(so.FindProperty("damageStages"), stages); });
        }

        // ---------------------------------------------------------------- lobber: forked branch slingshot

        private static void BuildSlingshot(ArcProjectile plum)
        {
            Transform rig = NewPlant("NaMan");
            Color32 bark = C(0xB98550), dark = C(0x8B5E35), cut = C(0xF0CF98), band = C(0xE4573D), pouchC = C(0x5B3A2A);

            Part(rig, "Base", new VoxelSculpt()
                .Pair(3, 0, -2, 6, 0, 1, dark).Box(-2, 0, 3, 1, 0, 5, dark).Box(-2, 0, -6, 1, 0, -4, dark), Vector3.zero);
            var t = new VoxelSculpt().Box(-4, 0, -3, 3, 8, 2, bark).Box(-3, 1, 3, 2, 7, 3, bark);
            t.Pair(3, 1, -2, 3, 4, -2, dark).Box(-2, 2, -3, -2, 7, -3, dark).Box(1, 1, -3, 1, 5, -3, dark);
            for (int i = 0; i < 4; i++) t.Pair(2 + i, 8 + i, -2, 5 + i, 9 + i, 1, bark);
            t.Pair(6, 12, -2, 8, 16, 1, bark).Pair(6, 17, -2, 8, 17, 1, cut).Pair(6, 14, -2, 8, 15, 1, band);
            t.Box(9, 12, -1, 10, 12, 0, Leaf).Box(11, 13, -1, 12, 13, 0, LeafLight);
            // cheeky face: one brow up
            t.FrontPair(1, 4, 2, 6, Ink).FrontPair(2, 6, 2, 6, Shine).Front(-3, 7, -1, 7, dark).Front(1, 8, 2, 8, dark);
            t.Front(-1, 2, 1, 2, Ink).Front(2, 3, 2, 3, Ink);
            Transform trunk = Part(rig, "Trunk", t, Vector3.zero);

            var leafR = new VoxelSculpt().Box(4, 4, -1, 6, 4, 0, Leaf).Box(6, 5, -2, 8, 5, 1, Leaf).Box(8, 6, -1, 9, 6, 0, LeafLight);
            var leafL = new VoxelSculpt().Box(-7, 4, -1, -5, 4, 0, Leaf).Box(-9, 5, -2, -7, 5, 1, Leaf).Box(-10, 6, -1, -9, 6, 0, LeafLight);
            Transform lr = Part(trunk, "LeafR", leafR, new Vector3(4, 4, 0));
            Transform ll = Part(trunk, "LeafL", leafL, new Vector3(-4, 4, 0));

            const float half = 6f; // band anchor distance from the centre, in voxels
            Transform br = Part(trunk, "BandR", new VoxelSculpt().Box(0, 14, 0, 5, 14, 0, band), new Vector3(half, 14.5f, 0.5f));
            Transform bl = Part(trunk, "BandL", new VoxelSculpt().Box(-6, 14, 0, -1, 14, 0, band), new Vector3(-half, 14.5f, 0.5f));
            Transform pouch = Part(trunk, "Pouch", new VoxelSculpt().Box(-2, 13, -1, 1, 15, 0, pouchC), new Vector3(0, 14.5f, 0.5f));
            Transform ammo = Part(pouch, "Plum", PlumShape(new Vector3(0, 14, 3)), new Vector3(0, 14, 0), new Vector3(0, 14.5f, 0.5f));
            Transform muzzle = Marker(rig, "Muzzle", new Vector3(0, 15, 4));

            AnimationClip idle = Clip("NaMan_Idle", 2f, true, rig.parent, c =>
            {
                c.Rot(trunk, 'z', 0, -2.5f, 1f, 2.5f, 2f, -2.5f);
                c.Rot(lr, 'z', 0, 0, 0.5f, 10, 1f, 0, 1.5f, 10, 2f, 0);
                c.Rot(ll, 'z', 0, 0, 0.5f, -10, 1f, 0, 1.5f, -10, 2f, 0);
                c.Squash(rig, 0, 1, 1f, 1.03f, 2f, 1);
            });
            AnimationClip act = Clip("NaMan_Attack", 1.2f, false, rig.parent, c =>
            {
                c.Rot(trunk, 'x', 0, 0, 0.4f, -13, 0.5f, 16, 0.65f, -5, 0.8f, 2, 1.2f, 0);
                // pull distance in voxels; bands aim at the pouch and stretch with it
                float[] time = { 0f, 0.1f, 0.2f, 0.3f, 0.42f, 0.46f, 0.5f, 0.56f, 0.64f, 0.72f, 0.82f, 1.2f };
                float[] pull = { 0f, 2f, 5f, 7.5f, 8.5f, 4f, -3f, 1.8f, -1f, 0.5f, 0f, 0f };
                var z = new List<float>();
                var yawR = new List<float>();
                var yawL = new List<float>();
                var len = new List<float>();
                for (int i = 0; i < time.Length; i++)
                {
                    float yaw = Mathf.Atan2(pull[i], half) * Mathf.Rad2Deg;
                    z.AddRange(new[] { time[i], -pull[i] * V });
                    yawR.AddRange(new[] { time[i], -yaw });
                    yawL.AddRange(new[] { time[i], yaw });
                    len.AddRange(new[] { time[i], Mathf.Sqrt(half * half + pull[i] * pull[i]) / half });
                }

                c.Pos(pouch, 'z', z.ToArray());
                c.Rot(br, 'y', yawR.ToArray());
                c.Rot(bl, 'y', yawL.ToArray());
                c.ScaleAxis(br, 'x', len.ToArray());
                c.ScaleAxis(bl, 'x', len.ToArray());
                // the plum leaves with the shot, a new one grows back
                c.Scale(ammo, 0, 1, 0.49f, 1, 0.5f, 0, 0.8f, 0, 1.05f, 1.2f, 1.2f, 1);
            });
            Finish(rig, idle, act, HitClip("NaMan_Hit", rig), so =>
            {
                so.FindProperty("releaseTime").floatValue = 0.5f;
                so.FindProperty("projectile").objectReferenceValue = plum;
                so.FindProperty("muzzle").objectReferenceValue = muzzle;
            });
        }

        // ---------------------------------------------------------------- smasher: heavy mushroom

        private static void BuildHammerShroom()
        {
            Transform rig = NewPlant("NamBua");
            Color32 cream = C(0xF5E3C3), shade = C(0xD9BE94), red = C(0xE9552B), deep = C(0xB5341F), spot = C(0xFFE0A3);

            var s = new VoxelSculpt();
            for (int y = 1; y <= 7; y++) s.Disc(y, 0, y < 3 ? 5.1f : 4.6f, cream);
            s.Pair(1, 0, -2, 4, 0, 5, shade);
            s.FrontPair(1, 3, 2, 5, Ink).FrontPair(2, 5, 2, 5, Shine).FrontPair(3, 6, 3, 6, deep).FrontPair(1, 6, 2, 6, deep);
            s.Front(-1, 2, 0, 2, Ink).FrontPair(3, 2, 3, 2, C(0xFF9E80));
            Transform stem = Part(rig, "Stem", s, Vector3.zero);

            var cap = new VoxelSculpt().Disc(7, 0, 8f, shade, 3f);
            cap.Disc(8, 0, 9.1f, deep).Disc(9, 0, 9.1f, deep);
            cap.Blob(new Vector3(0, 10, 0), new Vector3(9f, 7.2f, 9f), red, 10);
            cap.Tint(new Vector3(-4, 15, 4), new Vector3(2.4f, 2.6f, 2.4f), spot).Tint(new Vector3(4, 13, 7), new Vector3(2f, 2f, 2.4f), spot)
                .Tint(new Vector3(4, 16, -2), new Vector3(2.2f, 2.4f, 2.2f), spot).Tint(new Vector3(-8, 12, -2), new Vector3(2.2f, 1.8f, 2f), spot)
                .Tint(new Vector3(8, 12, 0), new Vector3(2.2f, 1.6f, 1.8f), spot).Tint(new Vector3(-2, 13, -8), new Vector3(2.4f, 2f, 2.4f), spot);
            Transform cp = Part(stem, "Cap", cap, new Vector3(0, 7, 0));

            AnimationClip idle = Clip("NamBua_Idle", 1.8f, true, rig.parent, c =>
            {
                c.Squash(rig, 0, 1, 0.9f, 0.95f, 1.8f, 1);
                c.Rot(cp, 'z', 0, -3, 0.9f, 3, 1.8f, -3);
            });
            AnimationClip act = Clip("NamBua_Attack", 1.4f, false, rig.parent, c =>
            {
                // aim, crouch, leap, hang, slam, stay flat for a beat, spring back
                c.Rot(rig, 'x', 0, 0, 0.2f, 10, 0.35f, 12, 0.5f, -14, 0.68f, 8, 0.75f, 0, 1.4f, 0);
                c.Pos(rig, 'y', 0, 0, 0.35f, 0, 0.55f, 1.45f, 0.64f, 1.5f, 0.75f, 0, 1.4f, 0);
                c.Squash(rig, 0, 1, 0.2f, 0.95f, 0.35f, 0.68f, 0.5f, 1.22f, 0.64f, 1.08f, 0.74f, 1.15f, 0.79f, 0.42f, 0.95f, 0.5f, 1.12f, 1.16f, 1.26f, 0.95f, 1.4f, 1);
                c.Pos(cp, 'y', 0, 0, 0.5f, 0, 0.6f, 0.08f, 0.75f, 0.1f, 0.8f, 0, 1.4f, 0);
            });
            Finish(rig, idle, act, HitClip("NamBua_Hit", rig), so =>
            {
                so.FindProperty("releaseTime").floatValue = 0.75f;
                so.FindProperty("leaps").boolValue = true;
                so.FindProperty("leapStart").floatValue = 0.35f;
            });
        }

        // ---------------------------------------------------------------- frost lobber: snowy fir with a whipping treetop

        private static VoxelSculpt CrystalShape(int y)
        {
            Color32 ice = C(0x8FDCFF, 0.55f), core = C(0xE6FAFF, 0.9f), edge = C(0x4FA8EE, 0.35f);
            var s = new VoxelSculpt().Disc(y, 0, 0.9f, edge).Disc(y + 1, 0, 1.6f, edge).Disc(y + 2, 0, 2.3f, ice)
                .Disc(y + 3, 0, 2.3f, ice).Disc(y + 4, 0, 1.6f, ice).Disc(y + 5, 0, 0.9f, core).Disc(y + 6, 0, 0.9f, core);
            return s.Tint(new Vector3(-1f, y + 3.5f, 2f), new Vector3(1.1f, 1.6f, 1.3f), core);
        }

        private static ArcProjectile BuildIceCrystal()
        {
            var root = new GameObject("TinhTheBang");
            Transform body = Part(root.transform, "Body", CrystalShape(-3), Vector3.zero);
            var shards = new Transform[10];
            Mesh bit = Save(new VoxelSculpt().Box(-1, -1, -1, 0, 1, 0, C(0xA8E6FF, 0.6f)).ToMesh("TinhTheBang_Shard", Vector3.zero));
            for (int i = 0; i < shards.Length; i++)
            {
                shards[i] = MeshObject(root.transform, "Shard" + i, bit);
                shards[i].gameObject.SetActive(false);
            }

            return SaveProjectile(root, body, shards, 420f);
        }

        private static void BuildSnowFir(ArcProjectile crystal)
        {
            Transform rig = NewPlant("ThongTuyet");
            Color32 fir = C(0x2C7A5B), firDark = C(0x1F5C48), snow = C(0xF4FAFF), snowShade = C(0xC9DFF2), bark = C(0x74492F),
                scarf = C(0xF08A2C), scarfDark = C(0xC9651B);

            Part(rig, "Base", new VoxelSculpt().Disc(0, 0, 3.1f, bark).Disc(1, 0, 2.3f, bark).Disc(2, 0, 2.3f, bark)
                .Pair(1, 0, 2, 3, 0, 5, bark).Pair(3, 0, -4, 4, 0, -2, bark), Vector3.zero);

            // lower skirt carries the face
            var low = new VoxelSculpt().Disc(2, 0, 7.1f, firDark, 2.4f).Disc(3, 0, 7.1f, fir).Disc(4, 0, 6.6f, fir);
            for (int y = 5; y <= 8; y++) low.Disc(y, 0, y < 7 ? 6.1f : 5.6f, fir);
            low.Pair(5, 3, 2, 6, 3, 4, snow).Pair(5, 2, -3, 6, 3, -1, snow).Box(-2, 3, -7, 1, 3, -6, snow);
            low.Front(-4, 4, 3, 7, C(0xBFE8C8)).Front(-3, 3, 2, 3, C(0xBFE8C8)).FrontPair(1, 5, 2, 7, Ink).FrontPair(2, 7, 2, 7, Shine).FrontPair(1, 8, 3, 8, snow).FrontPair(3, 4, 3, 4, C(0xFF9FB0)).Front(-1, 4, 0, 4, Ink);
            Transform body = Part(rig, "Body", low, new Vector3(0, 2, 0));

            // scarf ring with a hanging tail
            Part(body, "Scarf", new VoxelSculpt().Disc(9, 0, 5.1f, scarf).Box(5, 6, 3, 6, 8, 4, scarf).Box(5, 5, 3, 6, 5, 4, scarfDark)
                .Box(4, 9, 2, 6, 9, 4, scarfDark), new Vector3(0, 9, 0), new Vector3(0, 2, 0));

            var mid = new VoxelSculpt().Disc(10, 0, 5.6f, firDark).Disc(11, 0, 5.1f, fir).Disc(12, 0, 4.6f, fir).Disc(13, 0, 3.6f, fir);
            mid.Pair(3, 10, 2, 4, 11, 3, snow).Pair(4, 10, -2, 5, 10, 0, snow).Box(-2, 11, 4, 0, 11, 4, snow).Box(-1, 11, -5, 1, 11, -5, snow);
            Transform m = Part(body, "Mid", mid, new Vector3(0, 10, 0), new Vector3(0, 2, 0));

            var top = new VoxelSculpt().Disc(14, 0, 4.1f, firDark).Disc(15, 0, 3.6f, fir).Disc(16, 0, 2.6f, snowShade).Disc(17, 0, 2.3f, snow).Disc(18, 0, 1.6f, snow);
            top.Pair(2, 15, 1, 3, 15, 2, snow).Pair(2, 15, -3, 2, 15, -2, snow);
            Transform tp = Part(m, "Top", top, new Vector3(0, 14, 0), new Vector3(0, 10, 0));
            Transform ammo = Part(tp, "Crystal", CrystalShape(19), new Vector3(0, 19, 0), new Vector3(0, 14, 0));
            Transform muzzle = Marker(rig, "Muzzle", new Vector3(0, 21, 8));

            AnimationClip idle = Clip("ThongTuyet_Idle", 2.2f, true, rig.parent, c =>
            {
                c.Squash(rig, 0, 1, 1.1f, 1.035f, 2.2f, 1);
                c.Rot(m, 'z', 0, -3, 1.1f, 3, 2.2f, -3);
                c.Rot(tp, 'z', 0, -4, 0.2f, -5, 1.3f, 5, 2.2f, -4);
                c.Rot(ammo, 'y', 0, 0, 0.55f, 22, 1.65f, -22, 2.2f, 0);
            });
            AnimationClip act = Clip("ThongTuyet_Attack", 1.2f, false, rig.parent, c =>
            {
                // each tier follows the one below: the bend rolls up to the tip and snaps forward
                c.Rot(body, 'x', 0, 0, 0.36f, -8, 0.5f, 9, 0.68f, -3, 0.9f, 0, 1.2f, 0);
                c.Rot(m, 'x', 0, 0, 0.38f, -20, 0.5f, 20, 0.7f, -8, 0.9f, 3, 1.2f, 0);
                c.Rot(tp, 'x', 0, 0, 0.42f, -30, 0.52f, 32, 0.72f, -12, 0.92f, 4, 1.2f, 0);
                c.Squash(rig, 0, 1, 0.36f, 0.9f, 0.5f, 1.08f, 0.7f, 0.97f, 1.2f, 1);
                c.Scale(ammo, 0, 1, 0.3f, 1.15f, 0.49f, 1.1f, 0.5f, 0, 0.8f, 0, 1.05f, 1.2f, 1.2f, 1);
            });
            Finish(rig, idle, act, HitClip("ThongTuyet_Hit", rig), so =>
            {
                so.FindProperty("releaseTime").floatValue = 0.5f;
                so.FindProperty("projectile").objectReferenceValue = crystal;
                so.FindProperty("muzzle").objectReferenceValue = muzzle;
                so.FindProperty("flightTime").floatValue = 0.85f;
                so.FindProperty("arcHeight").floatValue = 1.6f;
            });
        }
        // ---------------------------------------------------------------- hierarchy helpers

        private static Transform NewPlant(string name)
        {
            var root = new GameObject(name);
            var rig = new GameObject("Rig").transform;
            rig.SetParent(root.transform, false);
            return rig;
        }

        private static Transform Marker(Transform parent, string name, Vector3 voxels)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = voxels * V;
            return t;
        }

        /// <summary>pivot and parentPivot are in the plant's voxel space.</summary>
        private static Transform Part(Transform parent, string name, VoxelSculpt sculpt, Vector3 pivot, Vector3 parentPivot = default(Vector3))
        {
            Mesh mesh = Save(sculpt.ToMesh(parent.root.name + "_" + name, pivot));
            Transform t = MeshObject(parent, name, mesh);
            t.localPosition = (pivot - parentPivot) * V;
            return t;
        }

        private static Transform MeshObject(Transform parent, string name, Mesh mesh)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = _mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go.transform;
        }

        private static Mesh Save(Mesh mesh)
        {
            return SaveAsset(mesh, Root + "/Meshes/" + mesh.name + ".asset");
        }

        /// <summary>Overwrites in place so the guid (and every reference to it) survives a rebuild.</summary>
        private static T SaveAsset<T>(T asset, string path) where T : Object
        {
            var old = AssetDatabase.LoadAssetAtPath<T>(path);
            if (old == null)
            {
                AssetDatabase.CreateAsset(asset, path);
                return asset;
            }

            EditorUtility.CopySerialized(asset, old);
            Object.DestroyImmediate(asset);
            EditorUtility.SetDirty(old);
            return old;
        }

        private static GameObject SavePrefab(GameObject root)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, Root + "/Prefabs/" + root.name + ".prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void SetArray(SerializedProperty p, Object[] values)
        {
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        // ---------------------------------------------------------------- animation helpers

        private class Curves
        {
            public AnimationClip Clip;
            public Transform Root;

            private void Set(Transform t, string property, float[] keys, float offset)
            {
                var curve = new AnimationCurve();
                for (int i = 0; i < keys.Length; i += 2) curve.AddKey(new Keyframe(keys[i], keys[i + 1] + offset));
                for (int i = 0; i < curve.length; i++)
                {
                    AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
                    AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
                }

                string path = AnimationUtility.CalculateTransformPath(t, Root);
                AnimationUtility.SetEditorCurve(Clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), property), curve);
            }

            // all three axes are always written: partial vector curves are not safe across runtimes
            private void SetAxis(Transform t, string property, char axis, float[] keys, Vector3 rest)
            {
                for (int i = 0; i < 3; i++)
                {
                    char a = "xyz"[i];
                    var b = EditorCurveBinding.FloatCurve(AnimationUtility.CalculateTransformPath(t, Root), typeof(Transform), property + a);
                    if (a == axis) Set(t, property + a, keys, rest[i]);
                    else if (AnimationUtility.GetEditorCurve(Clip, b) == null)
                        Set(t, property + a, new[] { 0f, 0f, keys[keys.Length - 2], 0f }, rest[i]);
                }
            }

            public void Rot(Transform t, char axis, params float[] keys) { SetAxis(t, "localEulerAnglesRaw.", axis, keys, Vector3.zero); }

            public void Pos(Transform t, char axis, params float[] keys) { SetAxis(t, "m_LocalPosition.", axis, keys, t.localPosition); }

            public void ScaleAxis(Transform t, char axis, params float[] keys)
            {
                float[] one = { 0f, 1f, keys[keys.Length - 2], 1f };
                foreach (char a in "xyz") Set(t, "m_LocalScale." + a, a == axis ? keys : one, 0f);
            }

            public void Scale(Transform t, params float[] keys)
            {
                foreach (char a in "xyz") Set(t, "m_LocalScale." + a, keys, 0f);
            }

            /// <summary>Height scale with volume kept: width = 1 / sqrt(height).</summary>
            public void Squash(Transform t, params float[] keys)
            {
                var wide = (float[])keys.Clone();
                for (int i = 1; i < wide.Length; i += 2) wide[i] = 1f / Mathf.Sqrt(keys[i]);
                Set(t, "m_LocalScale.x", wide, 0f);
                Set(t, "m_LocalScale.y", keys, 0f);
                Set(t, "m_LocalScale.z", wide, 0f);
            }
        }

        private static AnimationClip Clip(string name, float length, bool loop, Transform root, System.Action<Curves> write)
        {
            var clip = new AnimationClip { name = name, frameRate = 60f };
            write(new Curves { Clip = clip, Root = root });
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            settings.stopTime = length;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            return SaveAsset(clip, Root + "/Animations/" + name + ".anim");
        }

        private static AnimationClip HitClip(string name, Transform rig)
        {
            return Clip(name, 0.4f, false, rig.parent, c =>
            {
                c.Rot(rig, 'x', 0, 0, 0.08f, -12, 0.2f, 6, 0.4f, 0);
                c.Squash(rig, 0, 1, 0.08f, 0.88f, 0.2f, 1.06f, 0.4f, 1);
            });
        }

        private static void Finish(Transform rig, AnimationClip idle, AnimationClip act, AnimationClip hit, System.Action<SerializedObject> setup)
        {
            GameObject root = rig.parent.gameObject;
            string path = Root + "/Animations/" + root.name + ".controller";
            var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (ctrl == null)
            {
                ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
                ctrl.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
                ctrl.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
                AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
                AnimatorState i = sm.AddState("Idle"), a = sm.AddState("Attack"), h = sm.AddState("Hit");
                sm.defaultState = i;
                i.motion = idle;
                a.motion = act;
                h.motion = hit;
                Link(i, a, "Attack", 0.05f);
                Link(i, h, "Hit", 0.03f);
                Link(h, a, "Attack", 0.05f);
                Link(a, i, null, 0.1f);
                Link(h, i, null, 0.08f);
            }

            var animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = ctrl;
            animator.applyRootMotion = false;
            var so = new SerializedObject(root.AddComponent<PlantDefender>());
            so.FindProperty("animator").objectReferenceValue = animator;
            setup(so);
            so.ApplyModifiedPropertiesWithoutUndo();
            SavePrefab(root);
        }

        private static void Link(AnimatorState from, AnimatorState to, string trigger, float blend)
        {
            AnimatorStateTransition t = from.AddTransition(to);
            t.hasFixedDuration = true;
            t.duration = blend;
            t.hasExitTime = trigger == null;
            if (trigger == null) t.exitTime = 0.92f;
            else t.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        }
    }
}
