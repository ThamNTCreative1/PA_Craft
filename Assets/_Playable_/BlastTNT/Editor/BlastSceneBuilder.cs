using System.Collections.Generic;
using System.IO;
using BlastTNT;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

namespace BlastTNTEditor
{
    /// <summary>
    /// Builds Assets/_Playable_/BlastTNT/BlastTNT.unity: blocky Minecraft-style field (vanilla textures from the
    /// project packed by D:/tmp/blast_tools/pack.py), TNT stand, cannon, monster pool, FX pools, UI and audio.
    /// Run once: Tools/Blast TNT/Build Scene. Re-running overwrites the scene and any manual edits in it.
    /// </summary>
    public static class BlastSceneBuilder
    {
        private const string Root = "Assets/_Playable_/BlastTNT";
        private const string ScenePath = Root + "/BlastTNT.unity";
        private const string MeshDir = Root + "/Meshes";
        private const float Px = 1f / 16f;
        private const float MobScale = 1.8f;

        private static readonly Vector3 StackPos = new Vector3(0f, 2f, 3f);
        private static readonly Vector3 CannonPos = new Vector3(0f, 0f, -9.5f);
        private static readonly Color SkyTop = new Color(0.33f, 0.6f, 0.98f);
        private static readonly Color SkyHorizon = new Color(0.7f, 0.86f, 1f);

        private static TMP_FontAsset _font;
        private static Mesh _shadowQuad;

        [MenuItem("Tools/Blast TNT/Build Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            ConfigureImports();
            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset");

            // ---------------- generated meshes (one .asset per mesh, rebuilt every time)
            AssetDatabase.DeleteAsset(MeshDir);
            Directory.CreateDirectory(MeshDir);
            Directory.CreateDirectory(Root + "/Materials");
            AssetDatabase.Refresh();
            _shadowQuad = null;

            // ---------------- materials
            Texture2D atlas = Tex("blocks_atlas");
            Material blockMat = Mat("Blocks", "Legacy Shaders/Transparent/Cutout/Diffuse", atlas, Color.white);
            blockMat.SetFloat("_Cutoff", 0.5f);
            Material flashMat = Mat("TntFlash", "Legacy Shaders/Transparent/Cutout/Diffuse", atlas, new Color(2.4f, 2.4f, 2.4f, 1f));
            Material cloudMat = Mat("Cloud", "Unlit/Color", null, new Color(1f, 1f, 1f, 1f));
            Material skyMat = Mat("Sky", "Sprites/Default", null, Color.white);
            Material ballMat = Mat("Ball", "Legacy Shaders/Specular", null, new Color(0.35f, 0.82f, 0.3f));
            ballMat.SetColor("_SpecColor", new Color(0.9f, 1f, 0.9f));
            ballMat.SetFloat("_Shininess", 0.25f);
            Material shadowMat = Mat("Shadow", "Legacy Shaders/Particles/Alpha Blended", Tex("ui_glow"), Color.white);
            shadowMat.SetColor("_TintColor", new Color(0f, 0f, 0f, 0.32f));
            Material fxExplosion = Mat("FX_Explosion", "Legacy Shaders/Particles/Alpha Blended", Tex("fx_explosion"), Color.white);
            fxExplosion.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
            Material fxSmoke = Mat("FX_Smoke", "Legacy Shaders/Particles/Alpha Blended", Tex("fx_smoke"), Color.white);
            fxSmoke.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));

            // ---------------- scene
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.fog = false;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.58f, 0.6f, 0.66f);

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.8f;
            light.color = new Color(1f, 0.97f, 0.9f);
            light.shadows = LightShadows.None;
            lightGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = SkyHorizon;
            cam.fieldOfView = 64f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 260f;
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0f, 3.6f, -14f);
            camGo.transform.rotation = Quaternion.Euler(4f, 0f, 0f);

            // ---------------- environment
            var env = new GameObject("Environment");
            BuildWorld(env.transform, blockMat);
            BuildSky(env.transform, skyMat, cloudMat);

            // ---------------- stand + TNT stack
            var standGo = new GameObject("Stand");
            var standB = new BlastMesher();
            standB.Block(new Vector3(-0.3f, 0f, StackPos.z - 0.3f), new Vector3(0.3f, StackPos.y - 0.55f, StackPos.z + 0.3f), BlastMesher.OakLogTop, BlastMesher.OakLogTop, BlastMesher.OakLog);
            standB.TiledAlongX(new Vector3(-1.2f, StackPos.y - 0.55f, StackPos.z - 0.25f), new Vector3(1.2f, StackPos.y - 0.3f, StackPos.z + 0.25f), BlastMesher.SprucePlanks, BlastMesher.SprucePlanks, BlastMesher.SprucePlanks);
            MeshObject("StandPost", standGo.transform, SaveMesh(standB.ToMesh("StandPost")), blockMat);
            Shadow(standGo.transform, new Vector3(0f, 0.02f, StackPos.z), 2.2f, shadowMat);

            var stackGo = new GameObject("TntStack");
            stackGo.transform.position = StackPos;
            var stack = stackGo.AddComponent<TntStack>();
            var tntB = new BlastMesher();
            tntB.Block(new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(0.5f, 0.5f, 0.5f), BlastMesher.TntTop, BlastMesher.TntBottom, BlastMesher.TntSide);
            Mesh tntMesh = SaveMesh(tntB.ToMesh("TNT"));
            var tntTemplate = MeshObject("TNT_Template", stackGo.transform, tntMesh, blockMat);
            tntTemplate.SetActive(false);
            var boardMeshes = new Mesh[7];
            for (int w = 1; w < boardMeshes.Length; w++)
            {
                var bb = new BlastMesher();
                float half = w * 0.5f + 0.2f;
                bb.TiledAlongX(new Vector3(-half, -0.3f, -0.62f), new Vector3(half, 0f, 0.62f), BlastMesher.OakPlanks, BlastMesher.OakPlanks, BlastMesher.OakPlanks);
                boardMeshes[w] = SaveMesh(bb.ToMesh("Board_" + w));
            }

            var board = MeshObject("Board", stackGo.transform, boardMeshes[3], blockMat);

            // ---------------- cannon
            Cannon cannon = BuildCannon(blockMat, shadowMat);

            // balls
            var ballsGo = new GameObject("Balls");
            var balls = new List<Transform>();
            Mesh sphere = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            for (int i = 0; i < 6; i++)
            {
                var b = MeshObject("Ball_" + i, ballsGo.transform, sphere, ballMat);
                b.transform.localScale = Vector3.one * 0.4f;
                b.SetActive(false);
                balls.Add(b.transform);
            }

            // ---------------- monsters
            var mobsGo = new GameObject("Monsters");
            var mobs = new List<Mob>();
            Material zombieMat = Mat("Zombie", "Legacy Shaders/Transparent/Cutout/Diffuse", Tex("skin_zombie"), Color.white);
            Material zombieHurt = Mat("Zombie_Hurt", "Legacy Shaders/Transparent/Cutout/Diffuse", Tex("skin_zombie"), new Color(1f, 0.35f, 0.35f));
            Material creeperMat = Mat("Creeper", "Legacy Shaders/Transparent/Cutout/Diffuse", Tex("skin_creeper"), Color.white);
            Material creeperHurt = Mat("Creeper_Hurt", "Legacy Shaders/Transparent/Cutout/Diffuse", Tex("skin_creeper"), new Color(1f, 0.35f, 0.35f));
            Material skeletonMat = Mat("Skeleton", "Legacy Shaders/Transparent/Cutout/Diffuse", Tex("skin_skeleton"), Color.white);
            Material skeletonHurt = Mat("Skeleton_Hurt", "Legacy Shaders/Transparent/Cutout/Diffuse", Tex("skin_skeleton"), new Color(1f, 0.35f, 0.35f));
            var mobParts = new Dictionary<MobKind, Mesh[]>
            {
                { MobKind.Zombie, MobMeshes(MobKind.Zombie) },
                { MobKind.Creeper, MobMeshes(MobKind.Creeper) },
                { MobKind.Skeleton, MobMeshes(MobKind.Skeleton) },
            };
            int[] counts = { 7, 4, 4 };
            for (int k = 0; k < 3; k++)
            {
                MobKind kind = (MobKind)k;
                Material m = kind == MobKind.Zombie ? zombieMat : (kind == MobKind.Creeper ? creeperMat : skeletonMat);
                Material h = kind == MobKind.Zombie ? zombieHurt : (kind == MobKind.Creeper ? creeperHurt : skeletonHurt);
                for (int i = 0; i < counts[k]; i++)
                {
                    Mob mob = BuildMob(kind, mobParts[kind], m, h, shadowMat, mobsGo.transform, kind + "_" + i);
                    mob.transform.localScale = Vector3.one * MobScale;
                    mob.gameObject.SetActive(false);
                    mobs.Add(mob);
                }
            }

            Mob towerSkeleton = BuildMob(MobKind.Skeleton, mobParts[MobKind.Skeleton], skeletonMat, skeletonHurt, null, env.transform, "TowerSkeleton");
            towerSkeleton.transform.position = new Vector3(-7.5f, 8f, 16.5f);
            towerSkeleton.transform.rotation = Quaternion.Euler(0f, 160f, 0f);

            // ---------------- FX
            var fxRoot = new GameObject("FX");
            Material fxFlash = Mat("FX_Flash", "Legacy Shaders/Particles/Additive", Tex("ui_glow"), Color.white);
            fxFlash.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
            FxPool explosions = MakePool("Explosions", fxRoot.transform, 6, t => MakeExplosion(t, fxExplosion, fxSmoke, fxFlash));
            FxPool puffs = MakePool("Puffs", fxRoot.transform, 8, t => MakePuff(t, fxSmoke, new Color(1f, 1f, 1f, 0.95f), 10, 0.5f, 1.0f));
            FxPool smoke = MakePool("MuzzleSmoke", fxRoot.transform, 3, t => MakePuff(t, fxSmoke, new Color(0.85f, 0.85f, 0.85f, 0.9f), 8, 0.45f, 0.9f));

            // ---------------- audio
            var audioGo = new GameObject("Audio");
            var music = audioGo.AddComponent<AudioSource>();
            music.clip = Clip("bgm");
            music.loop = true;
            music.playOnAwake = false;
            music.volume = 0.7f;
            var sfx = audioGo.AddComponent<AudioSource>();
            sfx.playOnAwake = false;

            // ---------------- UI
            UiRefs ui = BuildUi();

            // ---------------- flow + game
            var flowGo = new GameObject("BlastFlow");
            var flow = flowGo.AddComponent<BlastFlow>();

            var layout = ui.Canvas.gameObject.AddComponent<BlastLayout>();
            var lso = new SerializedObject(layout);
            lso.FindProperty("_scaler").objectReferenceValue = ui.Scaler;
            lso.FindProperty("_safeRoot").objectReferenceValue = ui.SafeRoot;
            lso.FindProperty("_camera").objectReferenceValue = cam;
            lso.FindProperty("_endPanel").objectReferenceValue = ui.EndPanel;
            lso.FindProperty("_endButton").objectReferenceValue = ui.EndButton;
            lso.ApplyModifiedPropertiesWithoutUndo();

            var sso = new SerializedObject(stack);
            sso.FindProperty("_blockTemplate").objectReferenceValue = tntTemplate.transform;
            sso.FindProperty("_board").objectReferenceValue = board.GetComponent<MeshFilter>();
            SetObjects(sso, "_boardMeshes", boardMeshes);
            sso.FindProperty("_tntMaterial").objectReferenceValue = blockMat;
            sso.FindProperty("_flashMaterial").objectReferenceValue = flashMat;
            sso.ApplyModifiedPropertiesWithoutUndo();

            var gameGo = new GameObject("BlastGame");
            var game = gameGo.AddComponent<BlastGame>();
            var so = new SerializedObject(game);
            so.FindProperty("_flow").objectReferenceValue = flow;
            so.FindProperty("_layout").objectReferenceValue = layout;
            so.FindProperty("_stack").objectReferenceValue = stack;
            so.FindProperty("_cannon").objectReferenceValue = cannon;
            so.FindProperty("_camera").objectReferenceValue = cam;
            SetObjects(so, "_ballPool", balls.ToArray());
            SetObjects(so, "_mobPool", mobs.ToArray());
            so.FindProperty("_towerSkeleton").objectReferenceValue = towerSkeleton;
            so.FindProperty("_explosionFx").objectReferenceValue = explosions;
            so.FindProperty("_puffFx").objectReferenceValue = puffs;
            so.FindProperty("_smokeFx").objectReferenceValue = smoke;
            so.FindProperty("_canvasRect").objectReferenceValue = ui.Canvas;
            so.FindProperty("_hand").objectReferenceValue = ui.Hand;
            so.FindProperty("_tip").objectReferenceValue = ui.Tip;
            so.FindProperty("_hud").objectReferenceValue = ui.Hud;
            so.FindProperty("_ballText").objectReferenceValue = ui.BallText;
            so.FindProperty("_ballCounter").objectReferenceValue = ui.BallCounter;
            so.FindProperty("_roundText").objectReferenceValue = ui.RoundText;
            so.FindProperty("_banner").objectReferenceValue = ui.Banner;
            so.FindProperty("_bannerText").objectReferenceValue = ui.BannerText;
            so.FindProperty("_ctaButton").objectReferenceValue = ui.Cta;
            so.FindProperty("_dangerOverlay").objectReferenceValue = ui.Danger;
            so.FindProperty("_endcard").objectReferenceValue = ui.Endcard;
            so.FindProperty("_winLogo").objectReferenceValue = ui.WinLogo;
            so.FindProperty("_failLogo").objectReferenceValue = ui.FailLogo;
            so.FindProperty("_timeLogo").objectReferenceValue = ui.TimeLogo;
            so.FindProperty("_endButton").objectReferenceValue = ui.EndButton;
            so.FindProperty("_endKillsText").objectReferenceValue = ui.EndKills;
            so.FindProperty("_endRoundText").objectReferenceValue = ui.EndRound;
            so.FindProperty("_endBallsText").objectReferenceValue = ui.EndBalls;
            so.FindProperty("_music").objectReferenceValue = music;
            so.FindProperty("_sfx").objectReferenceValue = sfx;
            so.FindProperty("_shootClip").objectReferenceValue = Clip("shoot");
            so.FindProperty("_hitClip").objectReferenceValue = Clip("hit");
            so.FindProperty("_boomClip").objectReferenceValue = Clip("explosion");
            so.FindProperty("_mobDeathClip").objectReferenceValue = Clip("mob_death");
            so.FindProperty("_roundClip").objectReferenceValue = Clip("round");
            so.FindProperty("_winClip").objectReferenceValue = Clip("win");
            so.FindProperty("_failClip").objectReferenceValue = Clip("fail");
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[BlastTNT] Scene built: " + ScenePath);
        }

        // ================================================================== world

        private static void BuildWorld(Transform parent, Material mat)
        {
            var w = new VoxelWorld();
            var rnd = new System.Random(7);

            // flat field (top layer only)
            for (int x = -44; x <= 44; x++)
            for (int z = -16; z <= 70; z++)
            {
                int h = HillHeight(x, z);
                for (int y = -1; y < h; y++) w.Set(x, y, z, y == h - 1 ? BlastMesher.GrassTop : BlastMesher.Dirt);
            }

            Castle(w, rnd);
            WatchTower(w);

            int[][] trees =
            {
                new[] { -16, 21 }, new[] { -23, 30 }, new[] { -13, 37 }, new[] { -5, 44 }, new[] { 4, 41 }, new[] { 25, 40 },
                new[] { 29, 20 }, new[] { 33, 9 }, new[] { -29, 14 }, new[] { -19, 7 }, new[] { 19, 9 }, new[] { -32, 40 },
                new[] { 37, 30 }, new[] { -37, 25 }, new[] { 22, 50 }, new[] { -7, 27 }, new[] { 6, 31 }, new[] { -26, 50 },
                new[] { 12, 55 }, new[] { -14, 58 },
            };
            foreach (int[] t in trees) Tree(w, t[0], HillHeight(t[0], t[1]), t[1], 4 + rnd.Next(2), rnd);

            // grass tufts and flowers
            int[] flowers = { BlastMesher.Poppy, BlastMesher.Dandelion, BlastMesher.Cornflower, BlastMesher.Oxeye };
            for (int i = 0; i < 260; i++)
            {
                int x = rnd.Next(-26, 27);
                int z = rnd.Next(-12, 36);
                if (Mathf.Abs(x) <= 1 && Mathf.Abs(z - 3) <= 1) continue;      // stand
                if (Mathf.Abs(x) <= 2 && z >= -12 && z <= -7) continue;        // cannon
                int h = HillHeight(x, z);
                if (w.Get(x, h, z) >= 0) continue;
                int tile = rnd.NextDouble() < 0.72 ? BlastMesher.ShortGrass : flowers[rnd.Next(flowers.Length)];
                w.Plant(x, h, z, tile);
            }

            // the camera never sees +Z faces (all geometry is in front of it) nor bottoms below eye height
            List<Mesh> meshes = w.Bake("World", (face, p) => face != 4 && !(face == 3 && p.y < 4));
            for (int i = 0; i < meshes.Count; i++) MeshObject("World_" + i, parent, SaveMesh(meshes[i]), mat);
        }

        private static int HillHeight(int x, int z)
        {
            if (z < 38) return 0;
            float h = (z - 38) * 0.33f + 2.2f * Mathf.Sin(x * 0.21f) + 1.6f * Mathf.Cos(x * 0.11f + z * 0.17f);
            return Mathf.Clamp(Mathf.RoundToInt(h), 0, 12);
        }

        private static void Castle(VoxelWorld w, System.Random rnd)
        {
            int x0 = 9, x1 = 21, z0 = 22, z1 = 32;
            for (int x = x0; x <= x1; x++)
            for (int z = z0; z <= z1; z++)
            {
                bool wall = x == x0 || x == x1 || z == z0 || z == z1;
                if (!wall) continue;
                for (int y = 0; y < 7; y++) w.Set(x, y, z, rnd.NextDouble() < 0.22 ? BlastMesher.MossyStoneBricks : BlastMesher.StoneBricks);
                if ((x + z) % 2 == 0) w.Set(x, 7, z, BlastMesher.StoneBricks);
            }

            int[][] towers = { new[] { x0, z0 }, new[] { x1, z0 }, new[] { x0, z1 }, new[] { x1, z1 } };
            foreach (int[] t in towers)
            {
                for (int x = t[0] - 1; x <= t[0] + 1; x++)
                for (int z = t[1] - 1; z <= t[1] + 1; z++)
                {
                    for (int y = 0; y < 11; y++) w.Set(x, y, z, BlastMesher.Cobblestone);
                    if ((x + z) % 2 == 0) w.Set(x, 11, z, BlastMesher.Cobblestone);
                }

                w.Plant(t[0], 11, t[1], BlastMesher.Torch);
            }

            // keep
            for (int x = 13; x <= 17; x++)
            for (int z = 26; z <= 30; z++)
            {
                for (int y = 0; y < 12; y++) w.Set(x, y, z, BlastMesher.StoneBricks);
                if ((x + z) % 2 == 0) w.Set(x, 12, z, BlastMesher.StoneBricks);
            }

            w.Set(14, 8, 25, BlastMesher.CoalBlock);
            w.Set(16, 8, 25, BlastMesher.CoalBlock);
            w.Remove(14, 8, 26);
            w.Remove(16, 8, 26);
            w.Set(14, 8, 26, BlastMesher.CoalBlock);
            w.Set(16, 8, 26, BlastMesher.CoalBlock);

            // nether portal in the front wall
            for (int x = 13; x <= 16; x++)
            for (int y = 0; y <= 4; y++)
            {
                bool frame = x == 13 || x == 16 || y == 0 || y == 4;
                w.Set(x, y, z0, frame ? BlastMesher.Obsidian : BlastMesher.NetherPortal);
            }

            w.Plant(12, 3, z0 - 1, BlastMesher.Torch);
            w.Plant(17, 3, z0 - 1, BlastMesher.Torch);
        }

        private static void WatchTower(VoxelWorld w)
        {
            int x0 = -9, x1 = -6, z0 = 15, z1 = 18;
            int[][] corners = { new[] { x0, z0 }, new[] { x1, z0 }, new[] { x0, z1 }, new[] { x1, z1 } };
            foreach (int[] c in corners)
                for (int y = 0; y < 7; y++) w.Set(c[0], y, c[1], BlastMesher.OakLog);
            // cross braces
            for (int y = 2; y <= 4; y += 2)
            {
                for (int x = x0 + 1; x < x1; x++) w.Set(x, y, z0, BlastMesher.SprucePlanks);
            }

            for (int x = x0 - 1; x <= x1 + 1; x++)
            for (int z = z0 - 1; z <= z1 + 1; z++)
            {
                w.Set(x, 7, z, BlastMesher.OakPlanks);
                bool edge = x == x0 - 1 || x == x1 + 1 || z == z0 - 1 || z == z1 + 1;
                if (edge && (x + z) % 2 == 0) w.Set(x, 8, z, BlastMesher.SprucePlanks);
            }

            w.Plant(x0 - 1, 9, z0 - 1, BlastMesher.Torch);
            w.Plant(x1 + 1, 9, z0 - 1, BlastMesher.Torch);
        }

        private static void Tree(VoxelWorld w, int x, int y0, int z, int h, System.Random rnd)
        {
            for (int y = 0; y < h; y++) w.Set(x, y0 + y, z, BlastMesher.OakLog);
            for (int dy = h - 2; dy <= h + 1; dy++)
            {
                int r = dy >= h ? 1 : 2;
                for (int dx = -r; dx <= r; dx++)
                for (int dz = -r; dz <= r; dz++)
                {
                    if (dx == 0 && dz == 0 && dy < h) continue;
                    bool corner = Mathf.Abs(dx) == r && Mathf.Abs(dz) == r;
                    if (corner && (dy == h + 1 || rnd.NextDouble() < 0.5)) continue;
                    w.Set(x + dx, y0 + dy, z + dz, BlastMesher.OakLeaves);
                }
            }
        }

        private static void BuildSky(Transform parent, Material skyMat, Material cloudMat)
        {
            // vertical gradient backdrop
            var m = new Mesh();
            m.name = "Sky";
            float z = 220f;
            m.vertices = new[]
            {
                new Vector3(-400f, -20f, z), new Vector3(-400f, 14f, z), new Vector3(400f, 14f, z), new Vector3(400f, -20f, z),
                new Vector3(-400f, 200f, z), new Vector3(400f, 200f, z),
            };
            m.colors = new[] { SkyHorizon, SkyHorizon, SkyHorizon, SkyHorizon, SkyTop, SkyTop };
            m.uv = new Vector2[6];
            m.triangles = new[] { 0, 1, 2, 0, 2, 3, 1, 4, 5, 1, 5, 2 };
            m.RecalculateBounds();
            var sky = MeshObject("Sky", parent, SaveMesh(m), skyMat);
            sky.GetComponent<MeshRenderer>().sortingOrder = -100;

            var b = new BlastMesher();
            var rnd = new System.Random(3);
            for (int i = 0; i < 22; i++)
            {
                float cx = rnd.Next(-90, 90), cz = rnd.Next(45, 170), cy = 30 + rnd.Next(0, 6);
                float sx = 6 + rnd.Next(0, 12), sz = 4 + rnd.Next(0, 8);
                b.Block(new Vector3(cx, cy, cz), new Vector3(cx + sx, cy + 1.2f, cz + sz), BlastMesher.White, BlastMesher.White, BlastMesher.White, 1 | 2 | 4 | 8 | 32);
            }

            MeshObject("Clouds", parent, SaveMesh(b.ToMesh("Clouds")), cloudMat);
        }

        // ================================================================== cannon

        private static Cannon BuildCannon(Material mat, Material shadowMat)
        {
            var root = new GameObject("Cannon");
            root.transform.position = CannonPos;
            var yaw = new GameObject("Yaw").transform;
            yaw.SetParent(root.transform, false);

            var carriage = new BlastMesher();
            carriage.Block(new Vector3(-0.72f, 0.3f, -0.95f), new Vector3(0.72f, 0.95f, 0.85f), BlastMesher.SprucePlanks, BlastMesher.SprucePlanks, BlastMesher.SprucePlanks);
            carriage.Block(new Vector3(-0.62f, 0.95f, -0.5f), new Vector3(-0.32f, 1.45f, 0.35f), BlastMesher.SprucePlanks, BlastMesher.SprucePlanks, BlastMesher.SprucePlanks);
            carriage.Block(new Vector3(0.32f, 0.95f, -0.5f), new Vector3(0.62f, 1.45f, 0.35f), BlastMesher.SprucePlanks, BlastMesher.SprucePlanks, BlastMesher.SprucePlanks);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int k = -1; k <= 1; k += 2)
                {
                    float x = s * 0.8f;
                    float zc = k * 0.5f;
                    carriage.Block(new Vector3(x - 0.13f, 0f, zc - 0.36f), new Vector3(x + 0.13f, 0.72f, zc + 0.36f), BlastMesher.SpruceLog, BlastMesher.SpruceLog, BlastMesher.OakLogTop);
                }
            }

            MeshObject("Carriage", yaw, SaveMesh(carriage.ToMesh("CannonCarriage")), mat);

            var pitch = new GameObject("Pitch").transform;
            pitch.SetParent(yaw, false);
            pitch.localPosition = new Vector3(0f, 1.3f, -0.05f);
            var recoil = new GameObject("Recoil").transform;
            recoil.SetParent(pitch, false);

            var barrel = new BlastMesher();
            barrel.Block(new Vector3(-0.31f, -0.31f, -0.9f), new Vector3(0.31f, 0.31f, 1.45f), BlastMesher.Andesite, BlastMesher.Andesite, BlastMesher.Andesite);
            float[][] rings = { new[] { -0.95f, -0.7f }, new[] { 0.3f, 0.48f }, new[] { 1.2f, 1.5f } };
            foreach (float[] r in rings)
                barrel.Block(new Vector3(-0.38f, -0.38f, r[0]), new Vector3(0.38f, 0.38f, r[1]), BlastMesher.CoalBlock, BlastMesher.CoalBlock, BlastMesher.CoalBlock);
            barrel.Block(new Vector3(-0.13f, -0.13f, -1.2f), new Vector3(0.13f, 0.13f, -0.95f), BlastMesher.CoalBlock, BlastMesher.CoalBlock, BlastMesher.CoalBlock);
            MeshObject("Barrel", recoil, SaveMesh(barrel.ToMesh("CannonBarrel")), mat);

            var muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(recoil, false);
            muzzle.localPosition = new Vector3(0f, 0f, 1.6f);
            Shadow(root.transform, new Vector3(0f, 0.02f, 0f), 2.6f, shadowMat);

            var cannon = root.AddComponent<Cannon>();
            var so = new SerializedObject(cannon);
            so.FindProperty("_yaw").objectReferenceValue = yaw;
            so.FindProperty("_pitch").objectReferenceValue = pitch;
            so.FindProperty("_recoil").objectReferenceValue = recoil;
            so.FindProperty("_muzzle").objectReferenceValue = muzzle;
            so.ApplyModifiedPropertiesWithoutUndo();
            return cannon;
        }

        // ================================================================== monsters

        // parts: 0 body, 1 head, 2 armR, 3 armL, 4 legR, 5 legL, 6 legR2, 7 legL2 (creeper)
        private static Mesh[] MobMeshes(MobKind kind)
        {
            var meshes = new Mesh[8];
            var b = new BlastMesher();
            float tw = 64f, th = kind == MobKind.Zombie ? 64f : 32f;
            if (kind == MobKind.Creeper)
            {
                b.SkinBox(new Vector3(-4, 6, -2) * Px, new Vector3(8, 12, 4), Px, 16, 16, tw, th);
                meshes[0] = SaveMesh(b.ToMesh("Creeper_Body"));
                b.Clear();
                b.SkinBox(new Vector3(-4, 0, -4) * Px, new Vector3(8, 8, 8), Px, 0, 0, tw, th);
                meshes[1] = SaveMesh(b.ToMesh("Creeper_Head"));
                b.Clear();
                b.SkinBox(new Vector3(-2, -6, -2) * Px, new Vector3(4, 6, 4), Px, 0, 16, tw, th);
                Mesh leg = SaveMesh(b.ToMesh("Creeper_Leg"));
                meshes[4] = meshes[5] = meshes[6] = meshes[7] = leg;
                return meshes;
            }

            bool skeleton = kind == MobKind.Skeleton;
            string n = kind.ToString();
            b.SkinBox(new Vector3(-4, 12, -2) * Px, new Vector3(8, 12, 4), Px, 16, 16, tw, th);
            meshes[0] = SaveMesh(b.ToMesh(n + "_Body"));
            b.Clear();
            b.SkinBox(new Vector3(-4, 0, -4) * Px, new Vector3(8, 8, 8), Px, 0, 0, tw, th);
            meshes[1] = SaveMesh(b.ToMesh(n + "_Head"));
            b.Clear();
            float limb = skeleton ? 2 : 4;
            b.SkinBox(new Vector3(-limb / 2, -10, -limb / 2) * Px, new Vector3(limb, 12, limb), Px, 40, 16, tw, th);
            meshes[2] = SaveMesh(b.ToMesh(n + "_ArmR"));
            b.Clear();
            if (skeleton) b.SkinBox(new Vector3(-limb / 2, -10, -limb / 2) * Px, new Vector3(limb, 12, limb), Px, 40, 16, tw, th, true);
            else b.SkinBox(new Vector3(-limb / 2, -10, -limb / 2) * Px, new Vector3(limb, 12, limb), Px, 32, 48, tw, th);
            meshes[3] = SaveMesh(b.ToMesh(n + "_ArmL"));
            b.Clear();
            b.SkinBox(new Vector3(-limb / 2, -12, -limb / 2) * Px, new Vector3(limb, 12, limb), Px, 0, 16, tw, th);
            meshes[4] = SaveMesh(b.ToMesh(n + "_LegR"));
            b.Clear();
            if (skeleton) b.SkinBox(new Vector3(-limb / 2, -12, -limb / 2) * Px, new Vector3(limb, 12, limb), Px, 0, 16, tw, th, true);
            else b.SkinBox(new Vector3(-limb / 2, -12, -limb / 2) * Px, new Vector3(limb, 12, limb), Px, 16, 48, tw, th);
            meshes[5] = SaveMesh(b.ToMesh(n + "_LegL"));
            return meshes;
        }

        private static Mob BuildMob(MobKind kind, Mesh[] parts, Material mat, Material hurt, Material shadowMat, Transform parent, string name)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            var visual = new GameObject("Visual").transform;
            visual.SetParent(root.transform, false);
            var renderers = new List<Renderer>();

            System.Func<string, Mesh, Vector3, Transform> part = (pn, mesh, pivot) =>
            {
                var go = MeshObject(pn, visual, mesh, mat);
                go.transform.localPosition = pivot;
                renderers.Add(go.GetComponent<Renderer>());
                return go.transform;
            };

            Transform head, armR = null, armL = null, legR, legL, legR2 = null, legL2 = null;
            if (kind == MobKind.Creeper)
            {
                part("Body", parts[0], Vector3.zero);
                head = part("Head", parts[1], new Vector3(0, 18, 0) * Px);
                legR = part("LegFR", parts[4], new Vector3(2, 6, 4) * Px);
                legL = part("LegFL", parts[5], new Vector3(-2, 6, 4) * Px);
                legR2 = part("LegBR", parts[6], new Vector3(2, 6, -4) * Px);
                legL2 = part("LegBL", parts[7], new Vector3(-2, 6, -4) * Px);
            }
            else
            {
                bool skeleton = kind == MobKind.Skeleton;
                part("Body", parts[0], Vector3.zero);
                head = part("Head", parts[1], new Vector3(0, 24, 0) * Px);
                float armX = skeleton ? 5 : 6;
                armR = part("ArmR", parts[2], new Vector3(armX, 22, 0) * Px);
                armL = part("ArmL", parts[3], new Vector3(-armX, 22, 0) * Px);
                legR = part("LegR", parts[4], new Vector3(2, 12, 0) * Px);
                legL = part("LegL", parts[5], new Vector3(-2, 12, 0) * Px);
            }

            if (shadowMat != null) Shadow(root.transform, new Vector3(0f, 0.03f, 0f), 1.3f, shadowMat);

            var mob = root.AddComponent<Mob>();
            var so = new SerializedObject(mob);
            so.FindProperty("_kind").enumValueIndex = (int)kind;
            so.FindProperty("_visual").objectReferenceValue = visual;
            so.FindProperty("_head").objectReferenceValue = head;
            so.FindProperty("_armL").objectReferenceValue = armL;
            so.FindProperty("_armR").objectReferenceValue = armR;
            so.FindProperty("_legL").objectReferenceValue = legL;
            so.FindProperty("_legR").objectReferenceValue = legR;
            so.FindProperty("_legL2").objectReferenceValue = legL2;
            so.FindProperty("_legR2").objectReferenceValue = legR2;
            SetObjects(so, "_renderers", renderers.ToArray());
            so.FindProperty("_normal").objectReferenceValue = mat;
            so.FindProperty("_hurt").objectReferenceValue = hurt;
            so.ApplyModifiedPropertiesWithoutUndo();
            return mob;
        }

        // ================================================================== FX

        private static FxPool MakePool(string name, Transform parent, int count, System.Func<Transform, ParticleSystem> make)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var items = new ParticleSystem[count];
            for (int i = 0; i < count; i++)
            {
                var item = new GameObject(name + "_" + i);
                item.transform.SetParent(go.transform, false);
                items[i] = make(item.transform);
            }

            var pool = go.AddComponent<FxPool>();
            var so = new SerializedObject(pool);
            SetObjects(so, "_items", items);
            so.ApplyModifiedPropertiesWithoutUndo();
            return pool;
        }

        private static ParticleSystem MakeExplosion(Transform t, Material fireMat, Material smokeMat, Material flashMat)
        {
            // Minecraft explosion puffs, tinted fire → smoke
            ParticleSystem ps = NewParticles(t.gameObject, fireMat, 0.5f, 0.8f, 0.8f, 2.6f, 1.8f, 3.2f, Color.white, 16, 1.1f, 1f);
            var main0 = ps.main;
            main0.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.92f, 0.45f), new Color(1f, 0.6f, 0.2f));
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(1f, 0.75f, 0.5f), 0.35f), new GradientColorKey(new Color(0.45f, 0.45f, 0.45f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(grad);

            var flash = new GameObject("Flash");
            flash.transform.SetParent(t, false);
            ParticleSystem f = NewParticles(flash, flashMat, 0.16f, 0.2f, 0f, 0f, 7f, 8f, new Color(1f, 0.8f, 0.4f, 1f), 1, 0.01f, 0f);
            var fs = f.textureSheetAnimation;
            fs.enabled = false;

            var smoke = new GameObject("Smoke");
            smoke.transform.SetParent(t, false);
            ParticleSystem s = NewParticles(smoke, smokeMat, 0.9f, 1.4f, 0.4f, 1.6f, 1.0f, 1.8f, new Color(0.55f, 0.55f, 0.55f, 0.85f), 10, 1.3f, 0.75f);
            var main = s.main;
            main.gravityModifier = -0.15f;
            return ps;
        }

        private static ParticleSystem MakePuff(Transform t, Material mat, Color c, int count, float size0, float size1)
        {
            ParticleSystem ps = NewParticles(t.gameObject, mat, 0.45f, 0.8f, 0.6f, 1.8f, size0, size1, c, count, 0.5f, 0.75f);
            var main = ps.main;
            main.gravityModifier = -0.2f;
            return ps;
        }

        private static ParticleSystem NewParticles(GameObject go, Material mat, float life0, float life1, float speed0, float speed1,
            float size0, float size1, Color color, int burst, float radius, float frames)
        {
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 1f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life0, life1);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed0, speed1);
            main.startSize = new ParticleSystem.MinMaxCurve(size0, size1);
            main.startColor = color;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 0f);
            main.maxParticles = 40;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burst) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius;
            var sheet = ps.textureSheetAnimation;
            sheet.enabled = true;
            sheet.numTilesX = 4;
            sheet.numTilesY = 4;
            sheet.animation = ParticleSystemAnimationType.WholeSheet;
            sheet.frameOverTime = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0f, 1f, frames));
            sheet.cycleCount = 1;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        private static void Shadow(Transform parent, Vector3 localPos, float size, Material mat)
        {
            Mesh quad = _shadowQuad;
            if (quad == null)
            {
                quad = new Mesh();
                quad.name = "ShadowQuad";
                quad.vertices = new[] { new Vector3(-0.5f, 0, -0.5f), new Vector3(-0.5f, 0, 0.5f), new Vector3(0.5f, 0, 0.5f), new Vector3(0.5f, 0, -0.5f) };
                quad.uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) };
                quad.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
                quad.triangles = new[] { 0, 1, 2, 0, 2, 3 };
                quad.RecalculateBounds();
                _shadowQuad = SaveMesh(quad);
            }

            var go = MeshObject("Shadow", parent, quad, mat);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(size, 1f, size);
        }

        // ================================================================== UI

        private class UiRefs
        {
            public RectTransform Canvas;
            public CanvasScaler Scaler;
            public RectTransform SafeRoot;
            public RectTransform Hand;
            public GameObject Tip;
            public GameObject Hud;
            public TextMeshProUGUI BallText;
            public RectTransform BallCounter;
            public TextMeshProUGUI RoundText;
            public RectTransform Banner;
            public TextMeshProUGUI BannerText;
            public RectTransform Cta;
            public GameObject Danger;
            public GameObject Endcard;
            public GameObject WinLogo;
            public GameObject FailLogo;
            public GameObject TimeLogo;
            public RectTransform EndButton;
            public RectTransform EndPanel;
            public TextMeshProUGUI EndKills;
            public TextMeshProUGUI EndRound;
            public TextMeshProUGUI EndBalls;
        }

        private static UiRefs BuildUi()
        {
            var r = new UiRefs();
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            r.Scaler = canvasGo.AddComponent<CanvasScaler>();
            r.Scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            r.Scaler.referenceResolution = new Vector2(1080, 1920);
            r.Scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            r.Scaler.matchWidthOrHeight = 0f;
            r.Canvas = canvasGo.GetComponent<RectTransform>();

            var gold = new Color(1f, 0.79f, 0.24f);
            var grey = new Color(0.72f, 0.69f, 0.85f);
            var ice = new Color(0.94f, 0.93f, 1f);
            // tutorial hand (pixel-art pointer), pivot on the fingertip
            Sprite hand = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Texture/UI/icon_hand.png");
            Vector2 handPivot = new Vector2(0.29f, 0.97f);

            // danger vignette (under everything)
            var danger = Stretch("Danger", r.Canvas);
            Img(danger, Spr("ui_danger", Vector4.zero), Color.white);
            r.Danger = danger.gameObject;

            r.SafeRoot = Stretch("SafeRoot", r.Canvas);
            var hud = Stretch("HUD", r.SafeRoot);
            r.Hud = hud.gameObject;

            // ball counter (top right)
            r.BallCounter = Craft("BallCounter", hud, "panel_hud", new Vector2(-30, -30), new Vector2(344, 152), new Vector2(1, 1));
            RectTransform ballIcon = Craft("Ball", r.BallCounter, "icon_ball", new Vector2(78, 8), new Vector2(104, 104));
            ballIcon.anchorMin = ballIcon.anchorMax = new Vector2(0, 0.5f);
            ballIcon.anchoredPosition = new Vector2(78, 8);
            Txt(Rect("Label", r.BallCounter, new Vector2(0, 1), new Vector2(236, -36), new Vector2(200, 50)), "BALLS", 22, TextAlignmentOptions.Center, grey);
            r.BallText = Txt(Rect("Count", r.BallCounter, new Vector2(0, 0), new Vector2(236, 62), new Vector2(200, 80)), "20", 45, TextAlignmentOptions.Center, gold);

            // round (top left)
            RectTransform roundPanel = Craft("Round", hud, "panel_round", new Vector2(30, -30), new Vector2(336, 112), new Vector2(0, 1));
            RectTransform roundText = Stretch("Text", roundPanel);
            roundText.anchoredPosition = new Vector2(0, 8);
            roundText.sizeDelta = new Vector2(0, -16);
            r.RoundText = Txt(roundText, "ROUND 1/3", 28, TextAlignmentOptions.Center, ice);

            // tutorial tip
            var tip = Rect("Tip", hud, new Vector2(0.5f, 0.5f), new Vector2(0, -280), new Vector2(700, 200));
            TextMeshProUGUI tipText = Txt(Stretch("Text", tip), "TAP THE TNT\nTO SHOOT!", 52, TextAlignmentOptions.Center, new Color(1f, 0.95f, 0.35f));
            tipText.lineSpacing = 8f;
            r.Tip = tip.gameObject;

            // banner
            r.Banner = Rect("Banner", r.SafeRoot, new Vector2(0.5f, 0.5f), new Vector2(0, 90), new Vector2(1000, 150));
            r.BannerText = Txt(Stretch("Text", r.Banner), "ROUND 1/3", 72, TextAlignmentOptions.Center, Color.white);
            r.Banner.gameObject.SetActive(false);

            // small DOWNLOAD button (bottom right): outside the HUD and above the end card,
            // so the same button stays visible in gameplay and on the win / lose screens
            r.Cta = Craft("DownloadButton", r.SafeRoot, "btn_download", new Vector2(-20, 20), new Vector2(228, 96), new Vector2(1, 0));

            // tutorial hand (follows the hinted TNT, anchored bottom-left of the canvas)
            r.Hand = Rect("Hand", r.Canvas, Vector2.zero, Vector2.zero, new Vector2(170, 200), handPivot);
            Img(r.Hand, hand, Color.white);

            // end card
            var end = Stretch("EndCard", r.Canvas);
            Img(end, null, new Color(0.11f, 0.09f, 0.13f, 0.82f));
            r.Endcard = end.gameObject;
            var glow = Rect("Glow", end, new Vector2(0.5f, 0.5f), new Vector2(0, 160), new Vector2(1100, 1100));
            Img(glow, Spr("ui_glow", Vector4.zero), new Color(1f, 1f, 1f, 0.55f));
            r.EndPanel = Craft("Panel", end, "panel_result", new Vector2(0, 64), new Vector2(944, 688));
            r.EndKills = EndSlot(r.EndPanel, "SlotEnemies", -268, "icon_monster", new Vector2(112, 112), "ENEMIES", "0", grey, gold);
            r.EndRound = EndSlot(r.EndPanel, "SlotRound", 0, "icon_flag", new Vector2(104, 112), "ROUND", "1/3", grey, gold);
            r.EndBalls = EndSlot(r.EndPanel, "SlotBalls", 268, "icon_ball", new Vector2(104, 104), "BALLS", "0", grey, gold);
            Txt(Rect("Sub", r.EndPanel, new Vector2(0.5f, 0.5f), new Vector2(0, -232), new Vector2(860, 60)), "BLAST ALL THE MONSTERS!", 26, TextAlignmentOptions.Center, grey);
            r.WinLogo = EndTitle(r.EndPanel, "WinTitle", "star_on", "ribbon_win", "title_victory", new Vector2(436, 92));
            r.FailLogo = EndTitle(r.EndPanel, "FailTitle", "star_off", "ribbon_lose", "title_defeated", new Vector2(480, 92));
            r.TimeLogo = EndTitle(r.EndPanel, "TimeTitle", "star_off", "ribbon_time", "title_timeup", new Vector2(404, 92));
            r.EndButton = Craft("PlayButton", end, "btn_playnow", new Vector2(0, -524), new Vector2(624, 200));
            end.SetSiblingIndex(r.SafeRoot.GetSiblingIndex()); // under SafeRoot, keeps DOWNLOAD on top
            end.gameObject.SetActive(false);
            return r;
        }

        /// <summary>Pixel-art sprite from Textures/UI/Craft; anchor == pivot (centre by default).</summary>
        private static RectTransform Craft(string name, Transform parent, string sprite, Vector2 pos, Vector2 size, Vector2? corner = null)
        {
            Vector2 c = corner ?? new Vector2(0.5f, 0.5f);
            RectTransform rt = Rect(name, parent, c, pos, size, c);
            Img(rt, Spr("UI/Craft/" + sprite, Vector4.zero), Color.white, true);
            return rt;
        }

        private static GameObject EndTitle(Transform parent, string name, string star, string ribbon, string title, Vector2 titleSize)
        {
            RectTransform g = Rect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0, 334), new Vector2(840, 196));
            Craft("StarLeft", g, star + "_left", new Vector2(-232, 186), new Vector2(208, 224));
            Craft("StarRight", g, star + "_right", new Vector2(232, 186), new Vector2(208, 224));
            Craft("StarMid", g, star, new Vector2(0, 234), new Vector2(224, 240));
            Craft("Ribbon", g, ribbon, Vector2.zero, new Vector2(840, 196));
            Craft("Title", g, title, new Vector2(0, 32), titleSize);
            return g.gameObject;
        }

        private static TextMeshProUGUI EndSlot(Transform parent, string name, float x, string icon, Vector2 iconSize, string label, string value, Color labelColor, Color valueColor)
        {
            RectTransform s = Craft(name, parent, "slot_9slice", new Vector2(x, 76), new Vector2(248, 264));
            Craft("Icon", s, icon, new Vector2(0, 56), iconSize);
            Txt(Rect("Label", s, new Vector2(0.5f, 0.5f), new Vector2(0, -30), new Vector2(228, 44)), label, 22, TextAlignmentOptions.Center, labelColor);
            return Txt(Rect("Value", s, new Vector2(0.5f, 0.5f), new Vector2(0, -84), new Vector2(228, 60)), value, 37, TextAlignmentOptions.Center, valueColor);
        }

        private static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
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
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        private static Image Img(RectTransform rt, Sprite s, Color c, bool sliced = false)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = s;
            img.color = c;
            img.raycastTarget = false;
            if (sliced && s != null && s.border != Vector4.zero) img.type = Image.Type.Sliced;
            return img;
        }

        private static TextMeshProUGUI Txt(RectTransform rt, string text, float size, TextAlignmentOptions align, Color c)
        {
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = _font;
            t.fontSharedMaterial = _font.material; // shared atlas material: black outline baked in (TMP_SDF)
            t.text = text;
            t.fontSize = size;
            t.enableAutoSizing = true;
            t.fontSizeMax = size;
            t.fontSizeMin = 12f;
            t.alignment = align;
            t.color = c;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.richText = false;
            return t;
        }

        // ================================================================== assets

        private static void ConfigureImports()
        {
            AssetDatabase.Refresh();
            string tex = Root + "/Textures/";
            Import(tex + "blocks_atlas.png", TextureImporterType.Default, FilterMode.Point, true, TextureWrapMode.Clamp);
            foreach (string s in new[] { "skin_zombie", "skin_creeper", "skin_skeleton", "fx_explosion", "fx_smoke" })
                Import(tex + s + ".png", TextureImporterType.Default, FilterMode.Point, false, TextureWrapMode.Clamp);
            Import(tex + "ui_glow.png", TextureImporterType.Sprite, FilterMode.Bilinear, false, TextureWrapMode.Clamp);
            foreach (string s in new[] { "ui_panel", "ui_round", "ui_ball", "ui_danger", "UI/button_fallback" })
                Import(tex + s + ".png", TextureImporterType.Sprite, FilterMode.Bilinear, false, TextureWrapMode.Clamp);
            foreach (string s in new[]
                     {
                         "btn_download", "btn_playnow", "panel_result", "panel_hud", "panel_round",
                         "slot_9slice", "ribbon_win", "ribbon_lose", "ribbon_time", "title_victory",
                         "title_defeated", "title_timeup", "star_on", "star_on_left", "star_on_right",
                         "star_off", "star_off_left", "star_off_right", "icon_ball", "icon_monster",
                         "icon_flag"
                     })
                Import(tex + "UI/Craft/" + s + ".png", TextureImporterType.Sprite, FilterMode.Bilinear, false, TextureWrapMode.Clamp);
            SetBorder(tex + "UI/Craft/slot_9slice.png", new Vector4(16, 16, 16, 16));
            SetBorder(tex + "ui_panel.png", new Vector4(32, 32, 32, 32));
            SetBorder(tex + "ui_round.png", new Vector4(32, 32, 32, 32));
            SetBorder(tex + "UI/button_fallback.png", new Vector4(60, 60, 60, 60));
        }

        private static void Import(string path, TextureImporterType type, FilterMode filter, bool mips, TextureWrapMode wrap)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return;
            ti.textureType = type;
            if (type == TextureImporterType.Sprite) ti.spriteImportMode = SpriteImportMode.Single;
            ti.filterMode = filter;
            ti.mipmapEnabled = mips;
            ti.wrapMode = wrap;
            ti.alphaIsTransparency = true;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.SaveAndReimport();
        }

        private static void SetBorder(string path, Vector4 border)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null || ti.spriteBorder == border) return;
            ti.spriteBorder = border;
            ti.SaveAndReimport();
        }

        private static Texture2D Tex(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Textures/" + name + ".png");
        }

        private static Sprite Spr(string name, Vector4 border)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Textures/" + name + ".png");
        }

        private static AudioClip Clip(string name)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/" + name + ".mp3");
        }

        private static Material Mat(string name, string shader, Texture tex, Color color)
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
            if (mat.HasProperty("_Color")) mat.color = color;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Mesh SaveMesh(Mesh m)
        {
            string path = AssetDatabase.GenerateUniqueAssetPath(MeshDir + "/" + m.name + ".asset");
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static GameObject MeshObject(string name, Transform parent, Mesh mesh, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            return go;
        }

        private static void SetObjects(SerializedObject so, string prop, Object[] values)
        {
            var p = so.FindProperty(prop);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
