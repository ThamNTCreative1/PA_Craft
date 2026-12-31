using PlantDefenders;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PlantDefendersEditor
{
    /// <summary>The original garden pests: armoured snail, locust, stone-fisted mole, toad king.</summary>
    public static partial class PlantDefendersBuilder
    {
        private class PestClips
        {
            public AnimationClip Idle, Walk, Attack, Hit, Die, Leap;
        }

        private static void BuildPests()
        {
            BuildSnail(BuildBurst("ManhMai", null, C(0xD08A3C), 10));
            BuildCaterpillar();
            BuildLocust();
            BuildMole();
            BuildToadKing(BuildBurst("CauNhot", new VoxelSculpt().Blob(Vector3.zero, new Vector3(3.3f, 3.3f, 3.3f), C(0xC64FA0, 0.25f))
                .Tint(new Vector3(-1.5f, 2f, 2f), new Vector3(1.6f, 1.6f, 1.6f), C(0xF7A8DC, 0.6f)), C(0xE070BC, 0.25f), 10));
        }

        /// <summary>Projectile with shards; a null shape gives a burst-only effect.</summary>
        private static ArcProjectile BuildBurst(string name, VoxelSculpt shape, Color32 shardColor, int count)
        {
            var root = new GameObject(name);
            Transform body = shape != null ? Part(root.transform, "Body", shape, Vector3.zero) : Marker(root.transform, "Body", Vector3.zero);
            var shards = new Transform[count];
            Mesh bit = Save(new VoxelSculpt().Box(-1, -1, -1, 0, 0, 0, shardColor).ToMesh(name + "_Shard", Vector3.zero));
            for (int i = 0; i < count; i++)
            {
                shards[i] = MeshObject(root.transform, "Shard" + i, bit);
                shards[i].gameObject.SetActive(false);
            }

            return SaveProjectile(root, body, shards, 300f);
        }

        // ---------------------------------------------------------------- shielded: armoured snail

        private static VoxelSculpt SnailHead(bool angry)
        {
            Color32 skin = angry ? C(0xE58AA0) : C(0xC9A9DC), dark = angry ? C(0xB34F6B) : C(0x9A78B5), white = C(0xFFF9EC);
            var s = new VoxelSculpt().Box(-3, 2, 4, 2, 7, 9, skin).Box(-2, 8, 5, 1, 8, 8, skin);
            s.Pair(1, 8, 6, 2, 11, 7, dark).Pair(1, 12, 5, 3, 14, 8, white);
            s.Pair(1, 12, 8, 2, 13, 8, Ink);
            if (angry) s.Pair(1, 14, 8, 3, 14, 8, dark).Pair(1, 15, 5, 3, 15, 8, dark).Front(-2, 3, 1, 4, Ink).FrontPair(1, 4, 1, 4, white);
            else s.Front(-2, 4, 1, 4, Ink).FrontPair(2, 5, 2, 5, C(0xF3B6CF));
            return s;
        }

        private static void BuildSnail(ArcProjectile burst)
        {
            Transform rig = NewPlant("OcGiap");
            Color32 skin = C(0xC9A9DC), sole = C(0x9A78B5), amber = C(0xD08A3C), deep = C(0x8F5423), pale = C(0xF0C070), steel = C(0x9FB0BF), rivet = C(0xE3EDF4);

            Part(rig, "Foot", new VoxelSculpt().Box(-4, 0, -8, 3, 0, 8, sole).Box(-3, 1, -8, 2, 3, 6, skin).Box(-2, 0, -11, 1, 1, -9, sole), Vector3.zero);
            Transform head = Marker(rig, "Head", new Vector3(0, 3, 5));
            Transform calm = Part(head, "Calm", SnailHead(false), new Vector3(0, 3, 5), new Vector3(0, 3, 5));
            Transform angry = Part(head, "Angry", SnailHead(true), new Vector3(0, 3, 5), new Vector3(0, 3, 5));

            var sh = new VoxelSculpt().Blob(new Vector3(0, 9, -3), new Vector3(6.6f, 7f, 7.2f), amber, 3);
            foreach (float x in new[] { -6.5f, 6.5f })
                sh.Tint(new Vector3(x, 9, -3), new Vector3(3.6f, 5.4f, 5.4f), deep).Tint(new Vector3(x, 9, -3), new Vector3(3.6f, 4f, 4f), pale)
                    .Tint(new Vector3(x, 9, -3), new Vector3(3.6f, 2.2f, 2.2f), deep);
            sh.Tint(new Vector3(0, 9, -3), new Vector3(1.4f, 12f, 12f), steel);
            for (int i = 0; i < 3; i++) sh.Front(-1, 7 + i * 3, 0, 7 + i * 3, rivet);
            Transform shell = Part(rig, "Shell", sh, new Vector3(0, 4, -3));
            Transform bare = Part(rig, "Bare", new VoxelSculpt().Box(-3, 4, -6, 2, 5, 1, C(0xE58AA0)).Box(-2, 6, -4, 1, 6, -1, C(0xF3B6CF))
                .Box(-3, 5, -3, 2, 5, -2, C(0xFFF9EC)), new Vector3(0, 4, -3));
            angry.gameObject.SetActive(false);
            bare.gameObject.SetActive(false);

            var k = new PestClips();
            k.Idle = Clip("OcGiap_Idle", 2f, true, rig.parent, c =>
            {
                c.Rot(head, 'z', 0, -5, 1, 5, 2, -5);
                c.Squash(shell, 0, 1, 1, 1.03f, 2, 1);
            });
            k.Walk = Clip("OcGiap_Walk", 1f, true, rig.parent, c =>
            {
                c.ScaleAxis(rig, 'z', 0, 1, 0.35f, 0.86f, 0.75f, 1.1f, 1, 1);
                c.Rot(head, 'x', 0, 0, 0.35f, -8, 0.75f, 8, 1, 0);
                c.Rot(shell, 'x', 0, 0, 0.35f, 6, 0.75f, -6, 1, 0);
            });
            k.Attack = Clip("OcGiap_Attack", 0.7f, false, rig.parent, c =>
            {
                c.Rot(head, 'x', 0, 0, 0.2f, -30, 0.34f, 34, 0.48f, 14, 0.7f, 0);
                c.Pos(rig, 'z', 0, 0, 0.2f, -0.08f, 0.34f, 0.22f, 0.7f, 0);
            });
            k.Hit = HitClip("OcGiap_Hit", rig);
            k.Die = Clip("OcGiap_Die", 1f, false, rig.parent, c =>
            {
                c.Rot(rig, 'z', 0, 0, 0.35f, 100, 0.5f, 88, 0.6f, 92, 1, 90);
                c.Pos(rig, 'y', 0, 0, 0.2f, 0.4f, 0.4f, 0.2f, 1, 0.2f);
                c.Scale(rig, 0, 1, 0.75f, 1, 1, 0.02f);
            });
            FinishPest(rig, k, so =>
            {
                Values(so, 0.35f, 0.34f, 0.7f, 1f);
                SetArray(so.FindProperty("shellParts"), new Object[] { shell.gameObject, calm.gameObject });
                SetArray(so.FindProperty("enragedParts"), new Object[] { bare.gameObject, angry.gameObject });
                so.FindProperty("shellBurst").objectReferenceValue = burst;
            });
        }

        // ---------------------------------------------------------------- basic walker: spiky caterpillar

        private static void BuildCaterpillar()
        {
            Transform rig = NewPlant("SauGai");
            Color32 coral = C(0xE0604F), plum = C(0x9C3550), cream = C(0xFFE3B8), spike = C(0x47C2B8);
            var seg = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                float z = -10 + i * 4;
                float r = i == 0 ? 2.6f : 3.4f;
                int zi = Mathf.RoundToInt(z);
                var s = new VoxelSculpt().Blob(new Vector3(0, 4, z), new Vector3(r, r, 2.7f), i % 2 == 0 ? coral : plum).Tint(new Vector3(0, 1, z), new Vector3(3f, 1.6f, 3f), cream);
                s.Pair(1, 0, zi - 1, 2, 1, zi, plum).Box(-1, 7, zi - 1, 0, 9, zi, spike).Pair(3, 5, zi - 1, 4, 6, zi, spike);
                seg[i] = Part(rig, "Seg" + i, s, new Vector3(0, 0, z));
            }

            var h = new VoxelSculpt().Blob(new Vector3(0, 6, 6), new Vector3(4.6f, 4.6f, 4.2f), coral).Tint(new Vector3(0, 3, 9), new Vector3(3.4f, 1.8f, 3f), cream);
            h.FrontPair(1, 6, 2, 8, Ink).FrontPair(2, 8, 2, 8, Shine).FrontPair(1, 9, 3, 9, plum).Front(-1, 4, 0, 4, Ink).Pair(2, 10, 5, 2, 12, 5, plum).Pair(2, 13, 5, 3, 14, 6, spike);
            Transform head = Part(rig, "Head", h, new Vector3(0, 3, 4));

            var k = new PestClips();
            k.Idle = Clip("SauGai_Idle", 1.6f, true, rig.parent, c =>
            {
                c.Rot(head, 'z', 0, -6, 0.8f, 6, 1.6f, -6);
                c.Squash(rig, 0, 1, 0.8f, 1.05f, 1.6f, 1);
            });
            k.Walk = Clip("SauGai_Walk", 0.8f, true, rig.parent, c =>
            {
                // the hump travels from tail to head
                float[] up = { 0.05f, 0.22f, 0.16f, 0.04f };
                for (int i = 0; i < 4; i++)
                {
                    float t = 0.2f + i * 0.12f;
                    c.Pos(seg[i], 'y', 0, 0, t - 0.15f, 0, t, up[i], t + 0.2f, 0, 0.8f, 0);
                }

                c.ScaleAxis(rig, 'z', 0, 1, 0.35f, 0.82f, 0.7f, 1.05f, 0.8f, 1);
                c.Rot(head, 'x', 0, 0, 0.35f, 10, 0.65f, -10, 0.8f, 0);
            });
            k.Attack = Clip("SauGai_Attack", 0.6f, false, rig.parent, c =>
            {
                c.Rot(head, 'x', 0, 0, 0.18f, -34, 0.3f, 30, 0.42f, 8, 0.6f, 0);
                c.Pos(rig, 'z', 0, 0, 0.18f, -0.08f, 0.3f, 0.24f, 0.6f, 0);
            });
            k.Hit = HitClip("SauGai_Hit", rig);
            k.Die = Clip("SauGai_Die", 0.8f, false, rig.parent, c =>
            {
                c.Pos(rig, 'y', 0, 0, 0.2f, 0.6f, 0.4f, 0.55f, 0.8f, 0.55f);
                c.Rot(rig, 'z', 0, 0, 0.4f, 180, 0.8f, 180);
                c.Scale(rig, 0, 1, 0.55f, 1, 0.8f, 0.02f);
            });
            FinishPest(rig, k, so => Values(so, 0.45f, 0.3f, 0.6f, 0.8f));
        }
        // ---------------------------------------------------------------- jumper: locust

        private static void BuildLocust()
        {
            Transform rig = NewPlant("CaoCao");
            Color32 ochre = C(0xE3AC34), belly = C(0xF6DC8A), rust = C(0xA8521F), wing = C(0xC27A25), eye = C(0x7A1F2B);

            Transform body = Part(rig, "Body", new VoxelSculpt().Box(-2, 5, -8, 1, 9, 3, ochre).Box(-2, 5, -7, 1, 5, 3, belly).Box(-2, 6, -11, 1, 8, -9, ochre)
                .Box(-1, 6, -13, 0, 7, -12, rust).Box(-2, 9, -6, 1, 9, -5, rust).Box(-2, 9, -2, 1, 9, -1, rust).Pair(2, 7, -10, 2, 10, 1, wing).Pair(1, 10, -9, 1, 10, 1, wing),
                new Vector3(0, 6, 0));
            Transform head = Part(body, "Head", new VoxelSculpt().Box(-3, 6, 4, 2, 12, 8, ochre).Box(-2, 5, 5, 1, 6, 9, belly).Pair(2, 9, 5, 3, 11, 8, eye)
                .Pair(3, 11, 7, 3, 11, 8, Shine).Pair(1, 13, 7, 1, 15, 7, rust).Pair(1, 16, 7, 1, 17, 9, rust).Front(-1, 6, 0, 6, Ink).Front(-3, 12, 2, 12, rust),
                new Vector3(0, 8, 4), new Vector3(0, 6, 0));

            var fore = new Transform[2];
            var hind = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                int x = i == 0 ? 2 : -4; // right / left leg column
                string side = i == 0 ? "R" : "L";
                fore[i] = Part(rig, "Fore" + side, new VoxelSculpt().Box(x, 0, 1, x + 1, 5, 2, rust).Box(x, 0, 3, x + 1, 0, 3, rust), new Vector3(x + 1, 5, 2));
                int h = i == 0 ? 3 : -5;
                var leg = new VoxelSculpt();
                for (int s = 0; s < 6; s++) leg.Box(h, 5 + s, -5 - s, h + 1, 8 + s, -3 - s, s < 4 ? ochre : rust);
                leg.Box(h, 1, -11, h + 1, 11, -10, rust).Box(h, 0, -11, h + 1, 0, -7, rust);
                hind[i] = Part(rig, "Hind" + side, leg, new Vector3(h + 1, 6, -4));
            }

            var k = new PestClips();
            k.Idle = Clip("CaoCao_Idle", 1.6f, true, rig.parent, c =>
            {
                c.Squash(body, 0, 1, 0.8f, 1.05f, 1.6f, 1);
                c.Rot(head, 'y', 0, 0, 0.3f, 14, 0.7f, 14, 1f, -14, 1.35f, -14, 1.6f, 0);
            });
            k.Walk = Clip("CaoCao_Walk", 0.6f, true, rig.parent, c =>
            {
                for (int i = 0; i < 2; i++)
                {
                    float a = i == 0 ? 1 : -1;
                    c.Rot(fore[i], 'x', 0, 24 * a, 0.3f, -24 * a, 0.6f, 24 * a);
                    c.Rot(hind[i], 'x', 0, -11 * a, 0.3f, 11 * a, 0.6f, -11 * a);
                }

                c.Pos(rig, 'y', 0, 0, 0.15f, 0.07f, 0.3f, 0, 0.45f, 0.07f, 0.6f, 0);
            });
            k.Attack = Clip("CaoCao_Attack", 0.6f, false, rig.parent, c =>
            {
                c.Rot(head, 'x', 0, 0, 0.15f, -28, 0.27f, 30, 0.36f, 4, 0.45f, 22, 0.6f, 0);
                c.Pos(rig, 'z', 0, 0, 0.15f, -0.07f, 0.27f, 0.2f, 0.45f, 0.16f, 0.6f, 0);
            });
            k.Hit = HitClip("CaoCao_Hit", rig);
            k.Leap = Clip("CaoCao_Leap", 1f, false, rig.parent, c =>
            {
                // crouch, kick off with both hind legs, glide, absorb the landing
                c.Pos(rig, 'y', 0, 0, 0.25f, 0, 0.52f, 1.6f, 0.8f, 0, 1, 0);
                c.Rot(rig, 'x', 0, 0, 0.25f, -10, 0.38f, -26, 0.6f, 8, 0.8f, 12, 1, 0);
                c.Squash(rig, 0, 1, 0.22f, 0.7f, 0.34f, 1.15f, 0.7f, 1, 0.85f, 0.78f, 1, 1);
                for (int i = 0; i < 2; i++)
                {
                    c.Rot(hind[i], 'x', 0, 0, 0.25f, -8, 0.38f, 52, 0.62f, 34, 0.8f, 0, 1, 0);
                    c.Rot(fore[i], 'x', 0, 0, 0.38f, 40, 0.62f, -38, 0.8f, 0, 1, 0);
                }
            });
            k.Die = Clip("CaoCao_Die", 1f, false, rig.parent, c =>
            {
                c.Pos(rig, 'y', 0, 0, 0.2f, 0.8f, 0.42f, 1, 1, 1);
                c.Rot(rig, 'z', 0, 0, 0.42f, 180, 1, 180);
                for (int i = 0; i < 2; i++) c.Rot(hind[i], 'x', 0, 0, 0.45f, 30, 0.55f, 0, 0.65f, 26, 0.75f, 0, 1, 0);
                c.Scale(rig, 0, 1, 0.8f, 1, 1, 0.02f);
            });
            FinishPest(rig, k, so =>
            {
                Values(so, 0.6f, 0.27f, 0.6f, 1f);
                so.FindProperty("canLeap").boolValue = true;
            });
        }

        // ---------------------------------------------------------------- giant: stone-fisted mole

        private static void BuildMole()
        {
            Transform rig = NewPlant("ChuotDa");
            Color32 fur = C(0x5C5470), furL = C(0x8A7F9E), pink = C(0xF598A8), stone = C(0x98A2AC), stoneD = C(0x6B757F), stoneL = C(0xBFC8CF), tooth = C(0xFFF3D6);

            Part(rig, "Feet", new VoxelSculpt().Pair(2, 0, -3, 8, 3, 5, fur).Pair(3, 0, 6, 4, 1, 7, pink).Pair(6, 0, 6, 7, 1, 7, pink), Vector3.zero);
            var b = new VoxelSculpt().Blob(new Vector3(0, 13, 0), new Vector3(11f, 11.5f, 9f), fur, 3).Tint(new Vector3(0, 11, 9), new Vector3(7f, 8f, 5f), furL);
            // rocks grown into the back
            b.Box(-5, 15, -11, -2, 21, -7, stone).Box(0, 12, -12, 4, 17, -8, stoneD).Box(1, 19, -9, 4, 24, -6, stoneL).Box(-7, 10, -10, -4, 13, -7, stoneD);
            Transform body = Part(rig, "Body", b, new Vector3(0, 4, 0));

            var h = new VoxelSculpt().Blob(new Vector3(0, 24, 4), new Vector3(7f, 6f, 6.6f), fur).Tint(new Vector3(0, 21, 10), new Vector3(5f, 3.5f, 4f), furL);
            h.Box(-2, 21, 9, 1, 23, 12, furL).Box(-3, 21, 13, 2, 23, 13, pink).Box(-1, 20, 13, 0, 24, 14, pink).Pair(0, 18, 10, 1, 20, 10, tooth);
            h.FrontPair(3, 24, 4, 25, Ink).FrontPair(3, 25, 3, 25, Shine).FrontPair(2, 26, 5, 26, C(0x3C364B)).Pair(6, 27, 2, 7, 29, 4, pink);
            Transform head = Part(body, "Head", h, new Vector3(0, 21, 2), new Vector3(0, 4, 0));

            var arm = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                int x0 = i == 0 ? 9 : -13, f0 = i == 0 ? 9 : -16;
                var a = new VoxelSculpt().Box(x0, 9, -2, x0 + 3, 19, 2, fur).Box(f0, 1, -4, f0 + 6, 9, 4, stone);
                a.Box(f0 + 1, 9, -3, f0 + 5, 10, 3, stoneD).Box(f0 + 1, 1, 5, f0 + 5, 6, 5, stoneL).Box(f0 + 3, 2, 5, f0 + 3, 5, 5, stoneD).Box(f0, 6, 2, f0 + 2, 8, 4, stoneL);
                arm[i] = Part(body, i == 0 ? "ArmR" : "ArmL", a, new Vector3(x0 + 2, 18, 0), new Vector3(0, 4, 0));
            }

            var k = new PestClips();
            k.Idle = Clip("ChuotDa_Idle", 2.4f, true, rig.parent, c =>
            {
                c.Squash(body, 0, 1, 1.2f, 1.03f, 2.4f, 1);
                c.Rot(head, 'x', 0, 0, 0.6f, 5, 1.2f, 0, 1.8f, 5, 2.4f, 0);
                c.Rot(arm[0], 'z', 0, 0, 1.2f, 5, 2.4f, 0);
                c.Rot(arm[1], 'z', 0, 0, 1.2f, -5, 2.4f, 0);
            });
            k.Walk = Clip("ChuotDa_Walk", 1.4f, true, rig.parent, c =>
            {
                c.Rot(rig, 'z', 0, 0, 0.35f, 6, 0.7f, 0, 1.05f, -6, 1.4f, 0);
                c.Pos(rig, 'y', 0, 0, 0.35f, 0.1f, 0.7f, 0, 1.05f, 0.1f, 1.4f, 0);
                c.Rot(arm[0], 'x', 0, 0, 0.35f, -28, 1.05f, 22, 1.4f, 0);
                c.Rot(arm[1], 'x', 0, 0, 0.35f, 22, 1.05f, -28, 1.4f, 0);
            });
            k.Attack = Clip("ChuotDa_Attack", 1.5f, false, rig.parent, c =>
            {
                // both fists overhead, hold, slam in front
                foreach (Transform a in arm) c.Rot(a, 'x', 0, 0, 0.5f, -165, 0.68f, -172, 0.8f, -68, 1.05f, -66, 1.5f, 0);
                c.Rot(body, 'x', 0, 0, 0.5f, -12, 0.68f, -14, 0.8f, 20, 1.05f, 18, 1.5f, 0);
                c.Squash(rig, 0, 1, 0.5f, 1.05f, 0.8f, 0.9f, 0.95f, 1.02f, 1.1f, 1, 1.5f, 1);
            });
            k.Hit = HitClip("ChuotDa_Hit", rig);
            k.Die = Clip("ChuotDa_Die", 1.6f, false, rig.parent, c =>
            {
                c.Rot(rig, 'x', 0, 0, 0.3f, 8, 0.75f, -84, 0.88f, -78, 1, -84, 1.6f, -84);
                c.Pos(rig, 'y', 0, 0, 0.3f, 0, 0.75f, 0.6f, 1.6f, 0.6f);
                foreach (Transform a in arm) c.Rot(a, 'x', 0, 0, 0.5f, -120, 0.9f, -150, 1.6f, -150);
                c.Scale(rig, 0, 1, 1.3f, 1, 1.6f, 0.02f);
            });
            FinishPest(rig, k, so => Values(so, 0.22f, 0.8f, 1.5f, 1.6f));
        }

        // ---------------------------------------------------------------- boss: toad king

        private static void BuildToadKing(ArcProjectile slime)
        {
            Transform rig = NewPlant("VuaCoc");
            Color32 skin = C(0x4F7F6B), dark = C(0x365C50), wart = C(0x8FBF7A), cream = C(0xE9E2B4), gold = C(0xFFC93C), goldD = C(0xD9942B), sac = C(0xE58AB8),
                mouth = C(0x7A2444), iris = C(0xFFB03A);

            var b = new VoxelSculpt().Blob(new Vector3(0, 9, -2), new Vector3(15f, 9.5f, 13f), skin, 0).Tint(new Vector3(0, 6, 11), new Vector3(10f, 9f, 6f), cream);
            b.Tint(new Vector3(0, 16, 0), new Vector3(12f, 2.6f, 12f), mouth);
            b.Tint(new Vector3(-13, 12, -5), new Vector3(3, 2, 2), wart).Tint(new Vector3(13, 10, 0), new Vector3(3, 2, 2), wart).Tint(new Vector3(5, 14, -13), new Vector3(3, 3, 3), wart)
                .Tint(new Vector3(-6, 9, -14), new Vector3(3, 3, 3), wart);
            b.Pair(11, 0, 5, 15, 7, 9, dark).Pair(10, 0, 10, 11, 1, 12, wart).Pair(13, 0, 10, 14, 1, 13, wart).Pair(16, 0, 10, 17, 1, 12, wart);
            foreach (float x in new[] { -14f, 14f }) b.Blob(new Vector3(x, 5, -8), new Vector3(4.5f, 6f, 7f), dark, 0);
            Transform body = Part(rig, "Body", b, Vector3.zero);
            Transform pouch = Part(body, "Sac", new VoxelSculpt().Blob(new Vector3(0, 9, 11), new Vector3(7f, 4.6f, 4f), sac)
                .Tint(new Vector3(-3, 11, 14), new Vector3(2.2f, 1.6f, 2f), C(0xF9BEDB)), new Vector3(0, 10, 9));

            var h = new VoxelSculpt().Blob(new Vector3(0, 17, 0), new Vector3(14f, 7.5f, 13f), skin, 17);
            h.Box(-9, 16, -6, 8, 16, 8, mouth);
            foreach (float x in new[] { -8f, 8f })
                h.Blob(new Vector3(x, 23, 6), new Vector3(4.3f, 4.3f, 4.3f), skin).Tint(new Vector3(x, 23, 10), new Vector3(3.2f, 3.2f, 2.6f), iris);
            h.FrontPair(7, 21, 8, 24, Ink).FrontPair(8, 24, 8, 24, Shine).FrontPair(5, 25, 10, 26, dark).FrontPair(2, 19, 2, 19, Ink);
            h.Tint(new Vector3(10, 21, -4), new Vector3(3, 2, 3), wart).Tint(new Vector3(-9, 22, -5), new Vector3(3, 2, 2), wart).Tint(new Vector3(-3, 23, 8), new Vector3(1.6f, 2, 2), wart);
            Transform head = Part(body, "Head", h, new Vector3(0, 16, -8));

            var cr = new VoxelSculpt().Disc(24, -1, 5.6f, goldD, 3.6f).Disc(25, -1, 5.6f, gold, 3.6f).Disc(26, -1, 5.6f, gold, 3.6f);
            cr.Pair(0, 27, 3, 0, 30, 4, gold).Pair(4, 27, -2, 5, 29, -1, gold).Pair(2, 27, -6, 3, 29, -6, gold);
            cr.Box(-1, 25, 4, 0, 26, 5, C(0xE23B5A, 0.4f)).Pair(3, 25, 3, 3, 25, 3, C(0x4FC3F7, 0.4f));
            Transform crown = Part(head, "Crown", cr, new Vector3(0, 24, -1), new Vector3(0, 16, -8));
            Transform muzzle = Marker(rig, "Muzzle", new Vector3(0, 18, 12));

            var k = new PestClips();
            k.Idle = Clip("VuaCoc_Idle", 2.2f, true, rig.parent, c =>
            {
                c.Squash(body, 0, 1, 1.1f, 1.03f, 2.2f, 1);
                c.Scale(pouch, 0, 1, 0.5f, 1.25f, 1.1f, 1, 1.6f, 1.25f, 2.2f, 1);
                c.Rot(crown, 'z', 0, -3, 1.1f, 3, 2.2f, -3);
            });
            k.Walk = Clip("VuaCoc_Walk", 1.2f, true, rig.parent, c =>
            {
                c.Pos(rig, 'y', 0, 0, 0.25f, 0, 0.55f, 0.55f, 0.85f, 0, 1.2f, 0);
                c.Squash(rig, 0, 1, 0.22f, 0.82f, 0.42f, 1.12f, 0.7f, 1.04f, 0.92f, 0.84f, 1.2f, 1);
                c.Rot(rig, 'x', 0, 0, 0.4f, -8, 0.8f, 7, 1.2f, 0);
                c.Pos(crown, 'y', 0, 0, 0.55f, 0, 0.7f, 0.12f, 0.92f, 0, 1.2f, 0);
            });
            k.Attack = Clip("VuaCoc_Attack", 1.4f, false, rig.parent, c =>
            {
                // the sac swells, the mouth snaps open and spits
                c.Scale(pouch, 0, 1, 0.55f, 1.6f, 0.62f, 1.65f, 0.72f, 0.7f, 1, 1.05f, 1.4f, 1);
                c.Rot(head, 'x', 0, 0, 0.5f, 5, 0.6f, 5, 0.72f, -34, 0.95f, -26, 1.15f, 3, 1.4f, 0);
                c.Rot(rig, 'x', 0, 0, 0.55f, -9, 0.72f, 7, 0.95f, 2, 1.4f, 0);
                c.Squash(rig, 0, 1, 0.55f, 0.92f, 0.72f, 1.06f, 1, 0.98f, 1.4f, 1);
            });
            k.Hit = HitClip("VuaCoc_Hit", rig);
            k.Die = Clip("VuaCoc_Die", 2f, false, rig.parent, c =>
            {
                // wobble, deflate, the crown pops off last
                c.Rot(rig, 'z', 0, 0, 0.2f, 8, 0.45f, -8, 0.7f, 6, 0.9f, 0, 2, 0);
                c.Squash(body, 0, 1, 0.8f, 1.1f, 1.15f, 0.3f, 1.3f, 0.36f, 2, 0.3f);
                c.Rot(head, 'x', 0, 0, 0.8f, -30, 1.15f, 0, 2, 0);
                c.Pos(crown, 'y', 0, 0, 0.9f, 0, 1.25f, 1.6f, 1.6f, 0, 2, 0);
                c.Scale(rig, 0, 1, 1.75f, 1, 2, 0.02f);
            });
            FinishPest(rig, k, so =>
            {
                Values(so, 0.25f, 0.72f, 1.4f, 2f);
                so.FindProperty("projectile").objectReferenceValue = slime;
                so.FindProperty("muzzle").objectReferenceValue = muzzle;
            });
        }

        // ---------------------------------------------------------------- shared

        private static void Values(SerializedObject so, float speed, float impact, float attack, float die)
        {
            so.FindProperty("speed").floatValue = speed;
            so.FindProperty("impactTime").floatValue = impact;
            so.FindProperty("attackLength").floatValue = attack;
            so.FindProperty("dieLength").floatValue = die;
        }

        private static void FinishPest(Transform rig, PestClips k, System.Action<SerializedObject> setup)
        {
            GameObject root = rig.parent.gameObject;
            string path = Root + "/Animations/" + root.name + ".controller";
            var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (ctrl == null)
            {
                ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
                ctrl.AddParameter("Walking", AnimatorControllerParameterType.Bool);
                foreach (string p in new[] { "Attack", "Hit", "Die" }) ctrl.AddParameter(p, AnimatorControllerParameterType.Trigger);
                AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
                AnimatorState idle = State(sm, "Idle", k.Idle), walk = State(sm, "Walk", k.Walk), attack = State(sm, "Attack", k.Attack),
                    hit = State(sm, "Hit", k.Hit), die = State(sm, "Die", k.Die);
                sm.defaultState = idle;
                AnimatorState leap = null;
                if (k.Leap != null)
                {
                    ctrl.AddParameter("Leap", AnimatorControllerParameterType.Trigger);
                    leap = State(sm, "Leap", k.Leap);
                    Link(leap, idle, null, 0.06f);
                    Link(leap, die, "Die", 0.05f);
                }

                foreach (AnimatorState from in new[] { idle, walk, hit })
                {
                    Link(from, die, "Die", 0.05f);
                    Link(from, attack, "Attack", 0.06f);
                    if (leap != null) Link(from, leap, "Leap", 0.05f);
                    if (from != hit) Link(from, hit, "Hit", 0.03f);
                }

                Link(attack, die, "Die", 0.05f);
                Link(idle, walk, "Walking", 0.12f);
                AnimatorStateTransition stop = walk.AddTransition(idle);
                stop.hasFixedDuration = true;
                stop.duration = 0.12f;
                stop.hasExitTime = false;
                stop.AddCondition(AnimatorConditionMode.IfNot, 0f, "Walking");
                Link(attack, idle, null, 0.06f);
                Link(hit, idle, null, 0.06f);
            }

            var animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = ctrl;
            animator.applyRootMotion = false;
            var so = new SerializedObject(root.AddComponent<GardenPest>());
            so.FindProperty("animator").objectReferenceValue = animator;
            setup(so);
            so.ApplyModifiedPropertiesWithoutUndo();
            SavePrefab(root);
        }

        private static AnimatorState State(AnimatorStateMachine sm, string name, AnimationClip clip)
        {
            AnimatorState s = sm.AddState(name);
            s.motion = clip;
            return s;
        }
    }
}
