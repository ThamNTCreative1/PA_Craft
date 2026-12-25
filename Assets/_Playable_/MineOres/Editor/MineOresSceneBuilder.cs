using System.Collections.Generic;
using System.IO;
using System.Linq;
using MineOres;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MineOresEditor
{
    /// <summary>
    /// Builds Assets/_Playable_/MineOres/MineOres.unity (cave + HUD + end card).
    /// Run once: Tools/Mine Ores/Build Scene. Re-running overwrites the scene (and any manual edits in it).
    /// </summary>
    public static class MineOresSceneBuilder
    {
        private const string Root = "Assets/_Playable_/MineOres";
        private const string BcRoot = "Assets/_Playable_/BlockCraft";
        private const string ScenePath = Root + "/MineOres.unity";
        private const int PickaxeLayer = 30;

        private const int SX = 44, SY = 14, SZ = 36;
        private const int Floor = 3;
        private static readonly Vector3 Spawn = new Vector3(11.5f, Floor, 18.5f);
        private const float SpawnYaw = 50f;
        private const float SpawnPitch = 6f;
        private const float EyeHeight = 1.55f;

        private static readonly Color CaveFog = new Color(0.09f, 0.1f, 0.13f);
        private static readonly string[] OreNames = { "SILVER", "GOLD", "EMERALD", "RUBY" };
        private static readonly string[] OreIcons = { "icon_silver", "icon_gold", "icon_emerald", "icon_ruby" };

        // ================================================================== build

        [MenuItem("Tools/Mine Ores/Build Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            ConfigureImports();

            // ---------------- cave data
            Vector3Int tutorialCell;
            int[] cells = GenerateCave(out tutorialCell);

            // ---------------- materials
            Directory.CreateDirectory(Root + "/Materials");
            Texture2D atlas = Tex("mine_atlas.png");
            Material blockMat = MakeMaterial("MineBlock", "Legacy Shaders/Diffuse", atlas, Color.white);
            Material crackMat = MakeMaterial("Crack", "Legacy Shaders/Transparent/Diffuse", atlas, Color.white);
            Material glowMat = MakeMaterial("OreGlow", "Legacy Shaders/Particles/Additive", Tex("fx_face_glow.png"), Color.white);
            glowMat.SetColor("_TintColor", new Color(0.4f, 0.4f, 0.4f, 0.5f));
            Material sparkleMat = MakeMaterial("Sparkle", "Legacy Shaders/Particles/Additive", Tex("fx_sparkle.png"), Color.white);
            sparkleMat.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
            Material flashMat = MakeMaterial("BreakFlash", "Legacy Shaders/Particles/Additive", Tex("fx_glow.png"), Color.white);
            Material fireMat = MakeMaterial("FX_Fire", "Legacy Shaders/Particles/Additive", Tex("fx_glow.png"), Color.white);
            fireMat.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
            Material smokeMat = MakeMaterial("FX_Smoke", "Legacy Shaders/Particles/Alpha Blended", Tex("fx_glow.png"), Color.white);
            smokeMat.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
            Material chunkMat = MakeMaterial("FX_Chunk", "Legacy Shaders/Particles/Alpha Blended", Tex("fx_square.png"), Color.white);
            chunkMat.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
            Material bombMat = MakeMaterial("Bomb", "Unlit/Transparent", Tex("icon_bomb_mega.png"), Color.white);
            Material frameMat = AssetDatabase.LoadAssetAtPath<Material>(BcRoot + "/Materials/SelectFrame.mat");

            // ---------------- scene
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.6f, 0.62f, 0.68f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = CaveFog;
            RenderSettings.fogStartDistance = 9f;
            RenderSettings.fogEndDistance = 30f;

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.55f;
            light.color = new Color(1f, 0.96f, 0.9f);
            light.shadows = LightShadows.None;
            lightGo.transform.rotation = Quaternion.Euler(45f, 250f, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = CaveFog;
            cam.fieldOfView = 72f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 60f;
            cam.cullingMask = ~(1 << PickaxeLayer);
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = Spawn + Vector3.up * EyeHeight;
            camGo.transform.rotation = Quaternion.Euler(SpawnPitch, SpawnYaw, 0f);

            var vmGo = new GameObject("PickaxeCamera");
            vmGo.transform.SetParent(camGo.transform, false);
            var vmCam = vmGo.AddComponent<Camera>();
            vmCam.clearFlags = CameraClearFlags.Depth;
            vmCam.cullingMask = 1 << PickaxeLayer;
            vmCam.depth = 1;
            vmCam.fieldOfView = 72f;
            vmCam.nearClipPlane = 0.02f;
            vmCam.farClipPlane = 5f;

            // ---------------- cave
            var caveGo = new GameObject("Cave");
            var cave = caveGo.AddComponent<MineCave>();
            var cso = new SerializedObject(cave);
            cso.FindProperty("_sizeX").intValue = SX;
            cso.FindProperty("_sizeY").intValue = SY;
            cso.FindProperty("_sizeZ").intValue = SZ;
            cso.FindProperty("_cells").stringValue = new string(cells.Select(c => (char)('0' + c)).ToArray());
            cso.FindProperty("_blockMaterial").objectReferenceValue = blockMat;
            cso.FindProperty("_glowMaterial").objectReferenceValue = glowMat;
            cso.ApplyModifiedPropertiesWithoutUndo();

            // ---------------- world helpers
            var fxRoot = new GameObject("FX").transform;
            var frame = new GameObject("SelectFrame");
            frame.transform.SetParent(fxRoot, false);
            frame.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            frame.AddComponent<MeshRenderer>().sharedMaterial = frameMat;
            frame.transform.localScale = Vector3.one * 1.04f;

            var crack = new GameObject("Crack");
            crack.transform.SetParent(fxRoot, false);
            var crackMf = crack.AddComponent<MeshFilter>();
            crack.AddComponent<MeshRenderer>().sharedMaterial = crackMat;

            var flash = Quad("BreakFlash", fxRoot, flashMat);
            var bomb = Quad("Bomb", fxRoot, bombMat);

            var breakFx = new ParticleSystem[8];
            Color[] blockColors =
            {
                Color.clear, new Color(0.55f, 0.58f, 0.6f), new Color(0.6f, 0.36f, 0.18f), new Color(0.95f, 0.97f, 1f),
                new Color(1f, 0.82f, 0.2f), new Color(0.25f, 1f, 0.5f), new Color(1f, 0.22f, 0.25f), new Color(0.3f, 0.15f, 0.4f),
            };
            for (int i = 1; i < 8; i++) breakFx[i] = MakeChunks("Break_" + i, fxRoot, chunkMat, blockColors[i], MineCave.IsOre(i));
            var explosion = new[]
            {
                MakeExplosionFire(fxRoot, fireMat), MakeExplosionSmoke(fxRoot, smokeMat), MakeExplosionDebris(fxRoot, chunkMat),
            };

            GameObject pickaxe = MakePickaxe(camGo.transform);

            // ---------------- audio
            var audioGo = new GameObject("Audio");
            var music = audioGo.AddComponent<AudioSource>();
            music.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(BcRoot + "/Sound/bgm.mp3");
            music.loop = true;
            music.playOnAwake = false;
            music.volume = 0.5f;
            var sfx = audioGo.AddComponent<AudioSource>();
            sfx.playOnAwake = false;

            // ---------------- UI
            UiRefs ui = BuildUi();

            // ---------------- game
            var gameGo = new GameObject("MineOresGame");
            var game = gameGo.AddComponent<MineOresGame>();
            var so = new SerializedObject(game);
            so.FindProperty("_cave").objectReferenceValue = cave;
            so.FindProperty("_camera").objectReferenceValue = cam;
            so.FindProperty("_viewModelCamera").objectReferenceValue = vmCam;
            so.FindProperty("_spawn").vector3Value = Spawn;
            so.FindProperty("_spawnYaw").floatValue = SpawnYaw;
            so.FindProperty("_spawnPitch").floatValue = SpawnPitch;
            so.FindProperty("_tutorialCellXZ").vector2Value = new Vector2(tutorialCell.x, tutorialCell.z);
            so.FindProperty("_tutorialCellY").intValue = tutorialCell.y;
            so.FindProperty("_pickaxe").objectReferenceValue = pickaxe != null ? pickaxe.transform : null;
            so.FindProperty("_selectFrame").objectReferenceValue = frame.transform;
            so.FindProperty("_crack").objectReferenceValue = crackMf;
            so.FindProperty("_glowMaterial").objectReferenceValue = glowMat;
            so.FindProperty("_sparkleMaterial").objectReferenceValue = sparkleMat;
            so.FindProperty("_breakFlash").objectReferenceValue = flash;
            so.FindProperty("_bombObject").objectReferenceValue = bomb;
            SetObjects(so, "_breakFx", breakFx.Cast<Object>().ToArray());
            SetObjects(so, "_explosionFx", explosion.Cast<Object>().ToArray());

            so.FindProperty("_canvasRect").objectReferenceValue = ui.Canvas;
            so.FindProperty("_hud").objectReferenceValue = ui.Hud;
            so.FindProperty("_hand").objectReferenceValue = ui.Hand;
            so.FindProperty("_crosshair").objectReferenceValue = ui.Crosshair;
            so.FindProperty("_tutorialLabel").objectReferenceValue = ui.TutorialLabel;
            so.FindProperty("_mineBar").objectReferenceValue = ui.MineBar;
            so.FindProperty("_mineBarFill").objectReferenceValue = ui.MineBarFill;
            so.FindProperty("_objectiveText").objectReferenceValue = ui.Objective;
            so.FindProperty("_timerText").objectReferenceValue = ui.Timer;
            SetObjects(so, "_slots", ui.Slots.Cast<Object>().ToArray());
            SetObjects(so, "_slotIcons", ui.SlotIcons.Cast<Object>().ToArray());
            SetObjects(so, "_slotCounts", ui.SlotCounts.Cast<Object>().ToArray());
            SetObjects(so, "_slotChecks", ui.SlotChecks.Cast<Object>().ToArray());
            SetObjects(so, "_slotGlows", ui.SlotGlows.Cast<Object>().ToArray());
            so.FindProperty("_joystickBase").objectReferenceValue = ui.JoyBase;
            so.FindProperty("_joystickKnob").objectReferenceValue = ui.JoyKnob;
            so.FindProperty("_flyRoot").objectReferenceValue = ui.FlyRoot;
            so.FindProperty("_flyIconTemplate").objectReferenceValue = ui.FlyIcon;
            so.FindProperty("_floatTextTemplate").objectReferenceValue = ui.FloatText;
            SetObjects(so, "_oreSprites", OreIcons.Select(n => (Object)Spr(n)).ToArray());
            so.FindProperty("_newOrePopup").objectReferenceValue = ui.Popup;
            so.FindProperty("_newOreRays").objectReferenceValue = ui.PopupRays;
            so.FindProperty("_newOreIcon").objectReferenceValue = ui.PopupIcon;
            so.FindProperty("_newOreName").objectReferenceValue = ui.PopupName;
            so.FindProperty("_screenFlash").objectReferenceValue = ui.ScreenFlash;
            so.FindProperty("_bombButton").objectReferenceValue = ui.BombButton;
            so.FindProperty("_bombRays").objectReferenceValue = ui.BombRays;
            so.FindProperty("_bombHand").objectReferenceValue = ui.BombHand;
            so.FindProperty("_installButton").objectReferenceValue = ui.Install;
            so.FindProperty("_endcard").objectReferenceValue = ui.Endcard;
            SetObjects(so, "_endcardButtons", ui.EndButtons.Cast<Object>().ToArray());
            SetObjects(so, "_endcardRays", ui.EndRays.Cast<Object>().ToArray());
            SetObjects(so, "_endcardHands", ui.EndHands.Cast<Object>().ToArray());
            SetObjects(so, "_endcardCounts", ui.EndCounts.Cast<Object>().ToArray());

            so.FindProperty("_music").objectReferenceValue = music;
            so.FindProperty("_sfx").objectReferenceValue = sfx;
            so.FindProperty("_swingClip").objectReferenceValue = Clip("swing.mp3");
            so.FindProperty("_hitStoneClip").objectReferenceValue = Clip("mine_stone.mp3");
            so.FindProperty("_hitDirtClip").objectReferenceValue = Clip("mine_dirt.mp3");
            so.FindProperty("_hitMetalClip").objectReferenceValue = Clip("mine_metal.mp3");
            so.FindProperty("_hitGemClip").objectReferenceValue = Clip("mine_gem.mp3");
            so.FindProperty("_cantMineClip").objectReferenceValue = Clip("obsidian_hit.mp3");
            so.FindProperty("_collectClip").objectReferenceValue = Clip("collect.mp3");
            so.FindProperty("_newOreClip").objectReferenceValue = Clip("level_up.mp3");
            so.FindProperty("_bombReadyClip").objectReferenceValue = Clip("upgrade.mp3");
            so.FindProperty("_beepClip").objectReferenceValue = Clip("beep.mp3");
            so.FindProperty("_explodeClip").objectReferenceValue = Clip("explode.mp3");
            so.FindProperty("_winClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(BcRoot + "/Sound/win_fanfare.mp3");
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[MineOres] Scene built: " + ScenePath + " tutorial ore " + tutorialCell);
        }

        // ================================================================== cave generation

        private static int Idx(int x, int y, int z)
        {
            return x + SX * (z + SZ * y);
        }

        private static bool In(int x, int y, int z)
        {
            return x >= 0 && y >= 0 && z >= 0 && x < SX && y < SY && z < SZ;
        }

        /// <summary>
        /// Stone cave with an obsidian shell: a domed spawn chamber, a winding tunnel to a second chamber,
        /// a side pocket, dirt blobs and ore veins (~5 % of the rock near the air). Four guaranteed glowing
        /// veins (silver = tutorial, gold, emerald, ruby) sit on the spawn chamber walls in reach.
        /// </summary>
        private static int[] GenerateCave(out Vector3Int tutorialCell)
        {
            var rnd = new System.Random(5);
            var g = new int[SX * SY * SZ];
            for (int y = 0; y < SY; y++)
            for (int z = 0; z < SZ; z++)
            for (int x = 0; x < SX; x++)
            {
                bool shell = x == 0 || z == 0 || y == 0 || x == SX - 1 || z == SZ - 1 || y == SY - 1;
                g[Idx(x, y, z)] = shell ? MineCave.Obsidian : MineCave.Stone;
            }

            // chambers + tunnels
            Carve(g, new Vector3(9.5f, Floor, 18.5f), 6.2f, 5.2f, rnd);
            CarvePath(g, rnd, 2.3f, 3.6f, new Vector2(14, 18), new Vector2(20, 16), new Vector2(26, 13), new Vector2(31, 14));
            Carve(g, new Vector3(33.5f, Floor, 14.5f), 6.5f, 6f, rnd);
            CarvePath(g, rnd, 2.1f, 3.3f, new Vector2(23, 15), new Vector2(25, 22), new Vector2(29, 27));
            Carve(g, new Vector3(31.5f, Floor, 28.5f), 4.2f, 4.2f, rnd);
            CarvePath(g, rnd, 2f, 3.2f, new Vector2(6, 18), new Vector2(5, 10), new Vector2(9, 5));
            Carve(g, new Vector3(9.5f, Floor, 5.5f), 3.8f, 3.8f, rnd);

            // dirt blobs (rock walls + floor patches like the reference)
            for (int i = 0; i < 46; i++)
            {
                var c = new Vector3(rnd.Next(1, SX - 1), rnd.Next(1, SY - 3), rnd.Next(1, SZ - 1));
                if (i < 18) c.y = Floor - 1;
                float r = 1.2f + (float)rnd.NextDouble() * 1.6f;
                Fill(g, c, r, MineCave.Dirt, rnd);
            }

            // random veins near the air (some exposed, most buried → the bomb reveals them)
            int[] veinCounts = { 13, 10, 8, 6 };
            for (int ore = 0; ore < 4; ore++)
            {
                for (int v = 0; v < veinCounts[ore]; v++)
                {
                    Vector3Int s;
                    if (!FindRockNearAir(g, rnd, 3, out s)) continue;
                    GrowVein(g, rnd, s, MineCave.Silver + ore, 3 + rnd.Next(4), false);
                }
            }

            // extra buried veins around the spawn chamber (bomb payout)
            for (int v = 0; v < 16; v++)
            {
                var s = new Vector3Int(rnd.Next(2, 20), rnd.Next(Floor, Floor + 6), rnd.Next(10, 28));
                if (g[Idx(s.x, s.y, s.z)] != MineCave.Stone && g[Idx(s.x, s.y, s.z)] != MineCave.Dirt) continue;
                GrowVein(g, rnd, s, MineCave.Silver + (v % 4), 3 + rnd.Next(3), false);
            }

            // guaranteed glowing veins in view of the spawn: (yaw offset, pitch) per ore
            Vector3 eye = Spawn + Vector3.up * EyeHeight;
            float[][] aims = { new[] { 0f, 4f }, new[] { 30f, -12f }, new[] { -28f, 10f }, new[] { 58f, 22f } };
            tutorialCell = Vector3Int.zero;
            for (int ore = 0; ore < 4; ore++)
            {
                Vector3Int hit;
                if (!AimCell(g, eye, SpawnYaw + aims[ore][0], SpawnPitch + aims[ore][1], out hit))
                {
                    Debug.LogWarning("[MineOres] no wall for guaranteed ore " + OreNames[ore]);
                    continue;
                }

                g[Idx(hit.x, hit.y, hit.z)] = MineCave.Silver + ore;
                GrowVein(g, rnd, hit, MineCave.Silver + ore, 4, true);
                if (ore == 0) tutorialCell = hit;
                Debug.Log("[MineOres] " + OreNames[ore] + " vein at " + hit + " dist " + (new Vector3(hit.x + 0.5f, hit.y + 0.5f, hit.z + 0.5f) - eye).magnitude.ToString("0.0"));
            }

            return g;
        }

        private static void Carve(int[] g, Vector3 c, float rxz, float ry, System.Random rnd)
        {
            for (int y = Floor; y < SY - 1; y++)
            for (int z = 1; z < SZ - 1; z++)
            for (int x = 1; x < SX - 1; x++)
            {
                float dx = (x + 0.5f - c.x) / rxz, dz = (z + 0.5f - c.z) / rxz, dy = (y + 0.5f - c.y) / ry;
                float wobble = 1f + ((float)rnd.NextDouble() - 0.5f) * 0.12f;
                if (dx * dx + dy * dy + dz * dz < wobble) g[Idx(x, y, z)] = MineCave.Air;
            }
        }

        private static void CarvePath(int[] g, System.Random rnd, float r, float h, params Vector2[] pts)
        {
            for (int i = 0; i < pts.Length - 1; i++)
            {
                float len = (pts[i + 1] - pts[i]).magnitude;
                for (float t = 0; t <= len; t += 0.6f)
                {
                    Vector2 p = Vector2.Lerp(pts[i], pts[i + 1], t / len);
                    float rr = r * (0.9f + (float)rnd.NextDouble() * 0.25f);
                    Carve(g, new Vector3(p.x + 0.5f, Floor, p.y + 0.5f), rr, h, rnd);
                }
            }
        }

        private static void Fill(int[] g, Vector3 c, float r, int id, System.Random rnd)
        {
            int ri = Mathf.CeilToInt(r);
            for (int y = (int)c.y - ri; y <= c.y + ri; y++)
            for (int z = (int)c.z - ri; z <= c.z + ri; z++)
            for (int x = (int)c.x - ri; x <= c.x + ri; x++)
            {
                if (!In(x, y, z) || g[Idx(x, y, z)] != MineCave.Stone) continue;
                if ((new Vector3(x, y, z) - c).magnitude <= r * (0.85f + (float)rnd.NextDouble() * 0.3f)) g[Idx(x, y, z)] = id;
            }
        }

        private static bool IsRock(int id)
        {
            return id == MineCave.Stone || id == MineCave.Dirt;
        }

        private static bool NearAir(int[] g, int x, int y, int z, int dist)
        {
            for (int dy = -dist; dy <= dist; dy++)
            for (int dz = -dist; dz <= dist; dz++)
            for (int dx = -dist; dx <= dist; dx++)
            {
                int nx = x + dx, ny = y + dy, nz = z + dz;
                if (In(nx, ny, nz) && g[Idx(nx, ny, nz)] == MineCave.Air) return true;
            }

            return false;
        }

        private static bool Exposed(int[] g, int x, int y, int z)
        {
            foreach (var d in MineCave.Dirs)
            {
                int nx = x + (int)d.x, ny = y + (int)d.y, nz = z + (int)d.z;
                if (In(nx, ny, nz) && g[Idx(nx, ny, nz)] == MineCave.Air) return true;
            }

            return false;
        }

        private static bool FindRockNearAir(int[] g, System.Random rnd, int dist, out Vector3Int cell)
        {
            for (int k = 0; k < 400; k++)
            {
                int x = rnd.Next(1, SX - 1), y = rnd.Next(1, SY - 1), z = rnd.Next(1, SZ - 1);
                if (!IsRock(g[Idx(x, y, z)])) continue;
                if (!NearAir(g, x, y, z, dist)) continue;
                cell = new Vector3Int(x, y, z);
                return true;
            }

            cell = Vector3Int.zero;
            return false;
        }

        private static void GrowVein(int[] g, System.Random rnd, Vector3Int start, int id, int size, bool preferExposed)
        {
            var vein = new List<Vector3Int> { start };
            g[Idx(start.x, start.y, start.z)] = id;
            for (int guard = 0; guard < 60 && vein.Count < size; guard++)
            {
                Vector3Int from = vein[rnd.Next(vein.Count)];
                Vector3 d = MineCave.Dirs[rnd.Next(6)];
                var n = new Vector3Int(from.x + (int)d.x, from.y + (int)d.y, from.z + (int)d.z);
                if (!In(n.x, n.y, n.z) || !IsRock(g[Idx(n.x, n.y, n.z)])) continue;
                if (preferExposed && !Exposed(g, n.x, n.y, n.z) && rnd.NextDouble() < 0.7) continue;
                g[Idx(n.x, n.y, n.z)] = id;
                vein.Add(n);
            }
        }

        private static bool AimCell(int[] g, Vector3 eye, float yaw, float pitch, out Vector3Int cell)
        {
            Vector3 dir = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
            for (float t = 0.3f; t < 6.5f; t += 0.05f)
            {
                Vector3 p = eye + dir * t;
                int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y), z = Mathf.FloorToInt(p.z);
                if (!In(x, y, z)) break;
                int id = g[Idx(x, y, z)];
                if (id == MineCave.Air) continue;
                if (id == MineCave.Obsidian) break;
                cell = new Vector3Int(x, y, z);
                return true;
            }

            cell = Vector3Int.zero;
            return false;
        }

        // ================================================================== imports / materials

        private static void ConfigureImports()
        {
            AssetDatabase.Refresh();
            var atlas = (TextureImporter)AssetImporter.GetAtPath(Root + "/Textures/mine_atlas.png");
            atlas.textureType = TextureImporterType.Default;
            atlas.filterMode = FilterMode.Point; // crisp pixels (also keep luna.json override: 1024, no compression)
            atlas.anisoLevel = 0;
            atlas.mipmapEnabled = true;
            atlas.mipmapFilter = TextureImporterMipFilter.BoxFilter;
            atlas.alphaIsTransparency = false;
            atlas.wrapMode = TextureWrapMode.Clamp;
            atlas.textureCompression = TextureImporterCompression.Uncompressed;
            atlas.SaveAndReimport();

            foreach (string s in new[] { "fx_face_glow", "fx_glow", "fx_sparkle", "fx_square", "icon_bomb_mega" })
            {
                var ti = (TextureImporter)AssetImporter.GetAtPath(Root + "/Textures/" + s + ".png");
                ti.textureType = TextureImporterType.Default;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = s != "icon_bomb_mega";
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = s == "icon_bomb_mega" ? FilterMode.Point : FilterMode.Bilinear;
                ti.SaveAndReimport();
            }

            foreach (string s in new[] { "icon_silver", "icon_gold", "icon_emerald", "icon_ruby", "icon_bomb", "crosshair", "crosshair_bold" })
            {
                MakeSprite(Root + "/Textures/" + s + ".png", Vector4.zero, FilterMode.Point);
            }

            // UI glow sprite (separate copy so the world material keeps a plain texture import)
            string uiGlow = Root + "/Textures/ui_glow.png";
            if (!File.Exists(uiGlow)) File.Copy(Root + "/Textures/fx_glow.png", uiGlow);
            AssetDatabase.ImportAsset(uiGlow);
            MakeSprite(uiGlow, Vector4.zero, FilterMode.Bilinear);
        }

        private static void MakeSprite(string path, Vector4 border, FilterMode filter)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            if (ti == null) return;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.filterMode = filter;
            ti.spriteBorder = border;
            ti.SaveAndReimport();
        }

        private static Texture2D Tex(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Textures/" + name);
        }

        private static AudioClip Clip(string name)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Sound/" + name);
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
            if (mat.HasProperty("_Color")) mat.color = color;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Transform Quad(string name, Transform parent, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var m = new Mesh();
            m.name = name + "Quad";
            m.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(0.5f, -0.5f, 0f) };
            m.uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) };
            m.colors = new[] { Color.white, Color.white, Color.white, Color.white };
            m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            m.RecalculateBounds();
            string path = Root + "/Materials/" + name + "Quad.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(m, path);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go.transform;
        }

        // ================================================================== pickaxe

        /// <summary>Bakes the skinned glTF pickaxe into a static mesh + plain material (glTF shaders don't run in Luna).</summary>
        private static GameObject MakePickaxe(Transform cam)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Models/pickaxe.glb");
            if (prefab == null) return null;
            var inst = (GameObject)Object.Instantiate(prefab);
            inst.transform.position = Vector3.zero;
            inst.transform.rotation = Quaternion.identity;
            inst.transform.localScale = Vector3.one;
            var smr = inst.GetComponentInChildren<SkinnedMeshRenderer>();
            var baked = new Mesh();
            smr.BakeMesh(baked);
            // baked vertices are in the renderer's space without its scale → bring them to world (root) space
            Matrix4x4 m = Matrix4x4.TRS(smr.transform.position, smr.transform.rotation, Vector3.one);
            Vector3[] v = baked.vertices;
            Vector3[] n = baked.normals;
            Vector3 min = Vector3.positiveInfinity, max = Vector3.negativeInfinity;
            for (int i = 0; i < v.Length; i++)
            {
                v[i] = m.MultiplyPoint3x4(v[i]);
                min = Vector3.Min(min, v[i]);
                max = Vector3.Max(max, v[i]);
            }

            Vector3 center = (min + max) * 0.5f;
            float size = Mathf.Max(max.x - min.x, Mathf.Max(max.y - min.y, max.z - min.z));
            for (int i = 0; i < v.Length; i++)
            {
                v[i] = (v[i] - center) / Mathf.Max(0.0001f, size);
                if (n != null && n.Length == v.Length) n[i] = m.MultiplyVector(n[i]).normalized;
            }

            var mesh = new Mesh();
            mesh.name = "PickaxeMesh";
            mesh.vertices = v;
            if (n != null && n.Length == v.Length) mesh.normals = n;
            mesh.uv = baked.uv;
            mesh.triangles = baked.triangles;
            mesh.RecalculateBounds();
            if (n == null || n.Length != v.Length) mesh.RecalculateNormals();
            string meshPath = Root + "/Models/PickaxeMesh.asset";
            AssetDatabase.DeleteAsset(meshPath);
            AssetDatabase.CreateAsset(mesh, meshPath);

            // texture → readable PNG
            Texture src = smr.sharedMaterial.mainTexture;
            if (src == null)
            {
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Root + "/Models/pickaxe.glb"))
                    if (o is Texture2D) src = (Texture2D)o;
            }

            string texPath = Root + "/Models/pickaxe_tex.png";
            if (src != null)
            {
                var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                var t = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
                t.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
                t.Apply();
                RenderTexture.active = null;
                RenderTexture.ReleaseTemporary(rt);
                File.WriteAllBytes(texPath, t.EncodeToPNG());
                Object.DestroyImmediate(t);
                AssetDatabase.ImportAsset(texPath);
                var ti = (TextureImporter)AssetImporter.GetAtPath(texPath);
                ti.filterMode = FilterMode.Point;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.SaveAndReimport();
            }

            Object.DestroyImmediate(inst);
            Material mat = MakeMaterial("Pickaxe", "Legacy Shaders/Transparent/Cutout/Diffuse", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath), Color.white);
            mat.SetFloat("_Cutoff", 0.5f);

            var go = new GameObject("Pickaxe");
            go.layer = PickaxeLayer;
            go.transform.SetParent(cam, false);
            go.transform.localPosition = new Vector3(0.3f, -0.3f, 0.7f);
            go.transform.localEulerAngles = new Vector3(0f, 100f, 10f);
            go.transform.localScale = Vector3.one * 0.34f;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        // ================================================================== particles

        private static ParticleSystem NewPs(string name, Transform parent, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission;
            em.rateOverTime = 0f;
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
            return ps;
        }

        private static ParticleSystem MakeChunks(string name, Transform parent, Material mat, Color c, bool ore)
        {
            var ps = NewPs(name, parent, mat);
            var main = ps.main;
            main.duration = 0.5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, ore ? 5f : 3.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, ore ? 0.22f : 0.18f);
            main.startColor = new ParticleSystem.MinMaxGradient(c, Color.Lerp(c, ore ? Color.white : Color.black, 0.3f));
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = 1.4f;
            main.maxParticles = 120;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = Vector3.one * 0.8f;
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));
            return ps;
        }

        private static ParticleSystem MakeExplosionFire(Transform parent, Material mat)
        {
            var ps = NewPs("Explosion_Fire", parent, mat);
            var main = ps.main;
            main.duration = 0.6f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 9f);
            main.startSize = new ParticleSystem.MinMaxCurve(1.2f, 3f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.3f), new Color(1f, 0.4f, 0.1f));
            main.maxParticles = 200;
            var em = ps.emission;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, 70), new ParticleSystem.Burst(0.1f, 30) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 1f;
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.1f));
            return ps;
        }

        private static ParticleSystem MakeExplosionSmoke(Transform parent, Material mat)
        {
            var ps = NewPs("Explosion_Smoke", parent, mat);
            var main = ps.main;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 1.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 3.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(2f, 4f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.35f, 0.33f, 0.32f, 0.8f), new Color(0.6f, 0.58f, 0.55f, 0.6f));
            main.gravityModifier = -0.1f;
            main.maxParticles = 80;
            var em = ps.emission;
            em.SetBursts(new[] { new ParticleSystem.Burst(0.05f, 35) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 1.5f;
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(grad);
            return ps;
        }

        private static ParticleSystem MakeExplosionDebris(Transform parent, Material mat)
        {
            var ps = NewPs("Explosion_Debris", parent, mat);
            var main = ps.main;
            main.duration = 0.5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 12f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.5f, 0.52f, 0.55f), new Color(0.62f, 0.4f, 0.22f));
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = 1.6f;
            main.maxParticles = 150;
            var em = ps.emission;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, 90) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 1.2f;
            return ps;
        }

        // ================================================================== UI

        private class UiRefs
        {
            public RectTransform Canvas;
            public GameObject Hud;
            public Button Install;
            public RectTransform Hand, TutorialLabel, MineBar;
            public Image Crosshair;
            public Image MineBarFill;
            public TMPro.TMP_Text Objective, Timer;
            public List<RectTransform> Slots = new List<RectTransform>();
            public List<Image> SlotIcons = new List<Image>();
            public List<TMPro.TMP_Text> SlotCounts = new List<TMPro.TMP_Text>();
            public List<GameObject> SlotChecks = new List<GameObject>();
            public List<Image> SlotGlows = new List<Image>();
            public RectTransform JoyBase, JoyKnob;
            public RectTransform FlyRoot;
            public Image FlyIcon;
            public TMPro.TMP_Text FloatText;
            public RectTransform Popup, PopupRays;
            public Image PopupIcon;
            public TMPro.TMP_Text PopupName;
            public Image ScreenFlash;
            public RectTransform BombButton, BombRays, BombHand;
            public GameObject Endcard;
            public List<RectTransform> EndButtons = new List<RectTransform>();
            public List<RectTransform> EndRays = new List<RectTransform>();
            public List<RectTransform> EndHands = new List<RectTransform>();
            public List<TMPro.TMP_Text> EndCounts = new List<TMPro.TMP_Text>();
        }

        private static Sprite Spr(string name)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Textures/" + name + ".png");
            return s != null ? s : AssetDatabase.LoadAssetAtPath<Sprite>(BcRoot + "/Textures/" + name + ".png");
        }

        private static Sprite HandSprite()
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Texture/UI/icon_hand.png");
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

        private static TMPro.TextMeshProUGUI Tmp(RectTransform rt, string text, float size, TMPro.TextAlignmentOptions align, Color? color = null, bool outline = true)
        {
            var t = rt.gameObject.AddComponent<TMPro.TextMeshProUGUI>();
            t.font = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset");
            t.text = text;
            t.fontSize = size;
            t.enableAutoSizing = true;
            t.fontSizeMax = size;
            t.fontSizeMin = 12f;
            t.alignment = align;
            t.color = color ?? Color.white;
            t.raycastTarget = false;
            t.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            if (outline)
            {
                t.outlineWidth = 0.22f;
                t.outlineColor = new Color32(20, 16, 24, 255);
            }

            return t;
        }

        private static UiRefs BuildUi()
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
            scaler.matchWidthOrHeight = 0f;
            canvasGo.AddComponent<GraphicRaycaster>();
            r.Canvas = (RectTransform)canvasGo.transform;

            var hud = Stretch("HUD", canvasGo.transform);
            r.Hud = hud.gameObject;

            // crosshair (decor, like the reference)
            var cross = Rect("Crosshair", hud, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(56, 56));
            r.Crosshair = Img(cross, Spr("crosshair_bold"), Color.white);

            // ---------------- top (pushed down in portrait for the notch)
            var top = Stretch("TopGroup", hud);
            var logo = Rect("Logo", top, new Vector2(0, 1), new Vector2(20, -24), new Vector2(300, 96), new Vector2(0, 1));
            Img(logo, Spr("logo_realm_builder"), Color.white);
            var install = Rect("InstallButton", top, new Vector2(0, 1), new Vector2(170, -160), new Vector2(200, 66));
            Img(install, Spr("button_green"), Color.white, true, true);
            r.Install = install.gameObject.AddComponent<Button>();
            Tmp(Stretch("Text", install), "INSTALL", 26, TMPro.TextAlignmentOptions.Center, Color.white, false);

            var timer = Rect("Timer", top, new Vector2(1, 1), new Vector2(-24, -28), new Vector2(230, 96), new Vector2(1, 1));
            Img(timer, Spr("ui_round"), new Color(0.06f, 0.06f, 0.08f, 0.75f), true);
            var timerText = Rect("Text", timer, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200, 80));
            r.Timer = Tmp(timerText, "2:00", 52, TMPro.TextAlignmentOptions.Center);

            var band = Rect("Objective", top, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(0, 104));
            band.anchorMin = new Vector2(0, 1);
            band.anchorMax = new Vector2(1, 1);
            band.sizeDelta = new Vector2(0, 104);
            r.Objective = Tmp(Stretch("Text", band), "MINE PRECIOUS ORES", 50, TMPro.TextAlignmentOptions.Center);

            // ---------------- hotbar (4 ore slots)
            var hot = Rect("Hotbar", hud, new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(700, 170), new Vector2(0.5f, 0));
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * 170f;
                var slot = Rect("Slot_" + OreNames[i], hot, new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(154, 154));
                var glow = Rect("Glow", slot, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 320));
                r.SlotGlows.Add(Img(glow, Spr("ui_glow"), new Color(1, 1, 1, 0)));
                Img(Stretch("Bg", slot), Spr("ui_round"), new Color(0.08f, 0.08f, 0.1f, 0.72f), true);
                var icon = Rect("Icon", slot, new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(104, 104));
                r.SlotIcons.Add(Img(icon, Spr(OreIcons[i]), new Color(0.15f, 0.15f, 0.18f, 0.85f)));
                var count = Rect("Count", slot, new Vector2(0.5f, 0), new Vector2(0, 4), new Vector2(140, 42), new Vector2(0.5f, 0));
                r.SlotCounts.Add(Tmp(count, "0/3", 30, TMPro.TextAlignmentOptions.Bottom));
                var check = Stretch("Done", slot);
                check.offsetMin = new Vector2(-6, -6);
                check.offsetMax = new Vector2(6, 6);
                Img(check, Spr("ui_round_frame"), new Color(0.45f, 1f, 0.35f), true);
                check.gameObject.SetActive(false);
                r.SlotChecks.Add(check.gameObject);
                r.Slots.Add(slot);
            }

            // ---------------- joystick (bottom-left)
            var joy = Rect("Joystick", hud, new Vector2(0, 0), new Vector2(210, 400), new Vector2(240, 240));
            Img(joy, Spr("ui_circle"), new Color(1, 1, 1, 0.12f));
            var ring = Stretch("Ring", joy);
            Img(ring, Spr("ui_ring"), new Color(1, 1, 1, 0.45f));
            var knob = Rect("Knob", joy, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(110, 110));
            Img(knob, Spr("ui_circle"), new Color(0.85f, 1f, 0.85f, 0.55f));
            r.JoyBase = joy;
            r.JoyKnob = knob;

            // ---------------- bomb button (above the hotbar)
            var bomb = Rect("BombButton", hud, new Vector2(0.5f, 0), new Vector2(0, 390), new Vector2(240, 240));
            var bombRays = Rect("Rays", bomb, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560, 560));
            Img(bombRays, Spr("FlashBuild"), new Color(1f, 0.6f, 0.3f, 0.85f));
            Img(Stretch("Bg", bomb), Spr("ui_circle"), new Color(0.75f, 0.12f, 0.1f, 0.9f));
            var bombIcon = Rect("Icon", bomb, new Vector2(0.5f, 0.5f), new Vector2(0, 4), new Vector2(190, 190));
            Img(bombIcon, Spr("icon_bomb"), Color.white);
            var bombLabel = Rect("Label", bomb, new Vector2(0.5f, 1), new Vector2(0, 70), new Vector2(700, 90), new Vector2(0.5f, 0));
            Tmp(bombLabel, "TAP TO BLAST!", 64, TMPro.TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.3f));
            var bombHand = Rect("Hand", bomb, new Vector2(0.5f, 0.5f), new Vector2(40, -40), new Vector2(150, 176), new Vector2(0.2f, 0.97f));
            Img(bombHand, HandSprite(), Color.white);
            bomb.gameObject.SetActive(false);
            r.BombButton = bomb;
            r.BombRays = bombRays;
            r.BombHand = bombHand;

            // ---------------- world-following tutorial items (anchored bottom-left = canvas coordinates)
            var bar = Rect("MineBar", hud, Vector2.zero, new Vector2(540, 900), new Vector2(190, 30));
            Img(bar, Spr("ui_round"), new Color(0, 0, 0, 0.75f), true);
            var fillRt = Stretch("Fill", bar);
            fillRt.offsetMin = new Vector2(4, 4);
            fillRt.offsetMax = new Vector2(-4, -4);
            var fill = fillRt.gameObject.AddComponent<Image>();
            fill.sprite = Spr("ui_bar_fill");
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 0f;
            fill.color = new Color(0.5f, 1f, 0.35f);
            fill.raycastTarget = false;
            r.MineBar = bar;
            r.MineBarFill = fill;

            var label = Rect("TouchAndHold", hud, Vector2.zero, new Vector2(540, 980), new Vector2(560, 80), new Vector2(0.5f, 0f));
            Tmp(label, "TOUCH AND HOLD", 46, TMPro.TextAlignmentOptions.Center);
            r.TutorialLabel = label;

            var hand = Rect("TutorialHand", hud, Vector2.zero, new Vector2(540, 900), new Vector2(150, 176), new Vector2(0.2f, 0.97f));
            Img(hand, HandSprite(), Color.white);
            r.Hand = hand;

            // ---------------- collect FX layer
            var fly = Stretch("FlyLayer", hud);
            r.FlyRoot = fly;
            var flyIcon = Rect("FlyIconTemplate", fly, Vector2.zero, Vector2.zero, new Vector2(120, 120));
            r.FlyIcon = Img(flyIcon, Spr(OreIcons[0]), Color.white);
            var floatText = Rect("FloatTextTemplate", fly, Vector2.zero, Vector2.zero, new Vector2(500, 110));
            r.FloatText = Tmp(floatText, "+1", 80, TMPro.TextAlignmentOptions.Center);

            var popup = Rect("NewOrePopup", hud, new Vector2(0.5f, 0.5f), new Vector2(0, 170), new Vector2(600, 420));
            var popRays = Rect("Rays", popup, new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(760, 760));
            Img(popRays, Spr("FlashBuild"), new Color(1f, 0.95f, 0.7f, 0.85f));
            var popIcon = Rect("Icon", popup, new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(230, 230));
            r.PopupIcon = Img(popIcon, Spr(OreIcons[1]), Color.white);
            var popTitle = Rect("Title", popup, new Vector2(0.5f, 0.5f), new Vector2(0, 205), new Vector2(800, 100));
            Tmp(popTitle, "NEW ORE!", 76, TMPro.TextAlignmentOptions.Center);
            var popName = Rect("Name", popup, new Vector2(0.5f, 0.5f), new Vector2(0, -160), new Vector2(800, 110));
            r.PopupName = Tmp(popName, "GOLD!", 90, TMPro.TextAlignmentOptions.Center, new Color(1f, 0.82f, 0.15f));
            r.Popup = popup;
            r.PopupRays = popRays;

            var flash = Stretch("ScreenFlash", hud);
            r.ScreenFlash = Img(flash, null, new Color(1, 1, 1, 0));

            // ---------------- end card
            var end = Stretch("Endcard", canvasGo.transform);
            r.Endcard = end.gameObject;
            Img(Stretch("Dim", end), null, new Color(0.02f, 0.02f, 0.05f, 0.72f), false, true);
            var portrait = Stretch("Portrait", end);
            BuildEndcardLayout(r, portrait, false);
            var landscape = Stretch("Landscape", end);
            BuildEndcardLayout(r, landscape, true);
            landscape.gameObject.SetActive(false);

            var orientation = canvasGo.AddComponent<BlockCraft.OrientationLayout>();
            var oso = new SerializedObject(orientation);
            oso.FindProperty("_scaler").objectReferenceValue = scaler;
            oso.FindProperty("_topGroup").objectReferenceValue = top;
            SetObjects(oso, "_portraitOnly", new Object[] { portrait.gameObject });
            SetObjects(oso, "_landscapeOnly", new Object[] { landscape.gameObject });
            SetObjects(oso, "_landscapeBigger", new Object[0]);
            SetObjects(oso, "_landscapeLower", new Object[0]);
            oso.ApplyModifiedPropertiesWithoutUndo();
            end.gameObject.SetActive(false);
            return r;
        }

        private static void BuildEndcardLayout(UiRefs r, RectTransform parent, bool landscape)
        {
            Vector2 c = new Vector2(0.5f, 0.5f);
            float k = landscape ? 0.8f : 1f;
            var rays = Rect("Rays", parent, c, new Vector2(0, landscape ? 120 : 120), new Vector2(1250, 1250) * k);
            Img(rays, Spr("FlashBuild"), new Color(1f, 0.95f, 0.7f, 0.6f));
            r.EndRays.Add(rays);
            var logo = Rect("Logo", parent, new Vector2(0.5f, 1), landscape ? new Vector2(0, -36) : new Vector2(0, -150), new Vector2(820, 263) * k, new Vector2(0.5f, 1));
            Img(logo, Spr("logo_realm_builder"), Color.white);

            var row = Rect("Ores", parent, c, new Vector2(0, landscape ? 110 : 120), new Vector2(960, 300) * k);
            for (int i = 0; i < 4; i++)
            {
                var cell = Rect(OreNames[i], row, c, new Vector2((i - 1.5f) * 225f * k, 0), new Vector2(210, 270) * k);
                var glow = Rect("Glow", cell, c, new Vector2(0, 30 * k), new Vector2(300, 300) * k);
                Color oc = MineCave.OreColor(MineCave.Silver + i);
                oc.a = 0.55f;
                Img(glow, Spr("ui_glow"), oc);
                var icon = Rect("Icon", cell, c, new Vector2(0, 30 * k), new Vector2(170, 170) * k);
                Img(icon, Spr(OreIcons[i]), Color.white);
                var count = Rect("Count", cell, new Vector2(0.5f, 0), new Vector2(0, 0), new Vector2(210, 70) * k, new Vector2(0.5f, 0));
                r.EndCounts.Add(Tmp(count, "x0", 54 * k, TMPro.TextAlignmentOptions.Center));
            }

            var title = Rect("Title", parent, c, new Vector2(0, landscape ? -170 : -260), new Vector2(1000, 200) * k);
            Tmp(title, "DIG DEEPER FOR\nMORE TREASURE!", 76 * k, TMPro.TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.3f));
            var btn = Rect("PlayButton", parent, c, new Vector2(0, landscape ? -400 : -560), new Vector2(620, 190) * k);
            Img(btn, Spr("button_green"), Color.white, true);
            Tmp(Stretch("Text", btn), "PLAY NOW", 78 * k, TMPro.TextAlignmentOptions.Center);
            r.EndButtons.Add(btn);
        }

        private static void SetObjects(SerializedObject so, string prop, Object[] values)
        {
            var p = so.FindProperty(prop);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
