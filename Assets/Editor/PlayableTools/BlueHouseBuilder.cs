#if UNITY_EDITOR
// Nhà 2 tầng xanh nhạt + trắng và cây lá xanh dương cho scene cbbw2_v30 (chỉ chạy trong Editor).
// Dùng chung menu Tools/Playable/Build Cat House: scene nào đang mở thì dựng nhà của scene đó.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PlayableTools
{
    public static partial class CatHouseBuilder
    {
        public const string BlueScene = "Assets/_Playable_/Scenes/cbbw2_v30.unity";
        const string BlueDir = "Assets/_Playable_/TutorialBuildHouse/", CatDir = "Assets/_Playable_/TutorialBuildCat/";
        // số ô trong tbh_atlas: 0 xanh nhạt (Pink), 1 trắng, 2 gỗ hàng rào, 3 cỏ, 5-6 thân cây
        const int Main = Pink, Wood = 2, Grass = 3;
        const int Fence = 103, Slab = 104, Flower = 105;    // Tulip = cây non
        static Material flowerMat;

        static readonly Vector3 PostLo = new Vector3(-0.125f, -0.5f, -0.125f), PostHi = new Vector3(0.125f, 0.5f, 0.125f);

        static void Box(Buf b, Vector3Int p, Material m, int tile, Vector3 lo, Vector3 hi) { foreach (var d in Dirs) FaceBox(b, p, d, m, tile, lo, hi); }

        // 2 thanh ngang từ cột sang ô bên cạnh theo hướng d
        static void Rails(Buf b, Vector3Int p, Material m, Vector3Int d)
        {
            foreach (float y in new[] { -0.03f, 0.34f })
            {
                Vector3 lo = new Vector3(d.x > 0 ? 0.125f : d.x < 0 ? -0.5f : -0.07f, y - 0.09f, d.z > 0 ? 0.125f : d.z < 0 ? -0.5f : -0.07f);
                Vector3 hi = new Vector3(d.x > 0 ? 0.5f : d.x < 0 ? -0.125f : 0.07f, y + 0.09f, d.z > 0 ? 0.5f : d.z < 0 ? -0.125f : 0.07f);
                Box(b, p, m, Wood, lo, hi);
            }
        }

        static void Special(Buf b, Vector3Int p, int type, Material atlas)
        {
            if (type == Flower) { Cross(b, p, flowerMat); return; }
            if (type == Slab) { Box(b, p, atlas, White, Vector3.one * -0.5f, new Vector3(0.5f, 0f, 0.5f)); return; }
            if (railOnly != Vector3Int.zero) { Rails(b, p, atlas, railOnly); return; }
            Box(b, p, atlas, Wood, PostLo, PostHi);
            foreach (var d in Dirs) { int t; if (d.y == 0 && cells.TryGetValue(p + d, out t) && t == Fence) Rails(b, p, atlas, d); }
        }

        static void BlueLayout()
        {
            cells = new Dictionary<Vector3Int, int>();
            missing = new HashSet<Vector3Int>(); order = new List<Vector3Int>(); tapCount = 0;

            // nền trắng + thảm cỏ trước nhà + bậc thềm
            Fill(-1, 13, 0, 0, -4, 6, White);
            Fill(1, 8, 0, 0, -3, -1, Grass);
            Fill(10, 11, 0, 0, -4, -4, Slab);
            // khung xanh nhô ra trước: 2 cột, mái, dầm giữa 2 tầng, tường sau
            Fill(0, 0, 1, 10, 0, 5, Main); Fill(11, 11, 1, 10, 0, 5, Main);
            Fill(1, 10, 10, 10, 0, 5, Main);
            Fill(1, 8, 5, 5, 0, 5, Main);
            Fill(1, 10, 1, 9, 5, 5, Main);
            // 2 phòng trắng lùi vào 1 ô, mỗi tầng 2 cửa sổ
            for (int y0 = 1; y0 <= 6; y0 += 5)
            {
                Fill(1, 7, y0, y0 + 3, 1, 1, White); Fill(7, 7, y0, y0 + 3, 2, 4, White);
                Fill(2, 3, y0 + 1, y0 + 2, 1, 1, Glass); Fill(5, 6, y0 + 1, y0 + 2, 1, 1, Glass);
            }
            Fill(11, 11, 7, 8, 2, 2, Glass);
            // khoang cầu thang bên phải
            for (int i = 0; i < 4; i++) Fill(9, 10, 1 + i, 1 + i, 1 + i, 1 + i, Slab);
            Clear(8, 1, 5); Clear(8, 2, 5);
            DoorCell = new Vector3Int(8, 1, 5);
            // hàng rào quanh nền
            Fill(-1, 9, 1, 1, -4, -4, Fence); Fill(-1, -1, 1, 1, -3, -1, Fence);
            Fill(12, 13, 1, 1, -4, -4, Fence); Fill(13, 13, 1, 1, -3, 2, Fence);
            // cây non và hoa
            foreach (int x in new[] { 1, 4, 7, 8 }) Set(x, 1, -1, Tulip);
            Set(2, 1, -2, Tulip); Set(6, 1, -2, Tulip); Set(8, 6, 3, Tulip);
            Set(1, 1, -3, Flower); Set(6, 1, -3, Flower); Set(5, 1, -2, Flower); Set(7, 1, -3, Flower);

            // ---- phần còn thiếu, theo thứ tự đặt ----
            for (int x = 4; x <= 7; x++) Tap(x, 5, 0);                       // Bước 1: 4 block xanh trên dầm giữa
            for (int y = 6; y <= 9; y++) for (int x = 4; x <= 7; x++) Tap(x, y, 1);   // Bước 2: ô đầu là block trắng; tường phòng trên
            Tap(11, 8, 0); Tap(11, 9, 0);
            for (int x = 11; x >= 7; x--) Tap(x, 10, 0);                     // góc mái phải
            for (int x = 5; x <= 9; x++) Tap(x, 1, -4);
            for (int z = 0; z <= 2; z++) Tap(13, 1, z);
            Tap(4, 1, -1); Tap(7, 1, -1); Tap(6, 1, -2);
            order.Add(DoorCell);
            // ô khuất phía sau: tự xây nốt lúc kết thúc
            Auto(7, 7, 6, 9, 2, 4);
            Auto(11, 11, 8, 9, 1, 5);
            Auto(7, 11, 10, 10, 1, 5);
        }

        static int[] Pack(List<Vector3Int> l)
        {
            var a = new int[l.Count * 3];
            for (int i = 0; i < l.Count; i++) { a[i * 3] = l[i].x; a[i * 3 + 1] = l[i].y; a[i * 3 + 2] = l[i].z; }
            return a;
        }

        // thứ tự ô hotbar theo brief: xanh, hàng rào, cây non, trắng, cửa; -1 = không có trong hotbar (kính)
        static int SlotOf(int type) { return type == Main ? 0 : type == Fence ? 1 : type == Tulip ? 2 : type == White || type == Slab ? 3 : 5; }

        static string BuildBlue()
        {
            var keepDoor = DoorCell;
            Dir = BlueDir; MeshPrefix = "TBH_";
            try { return BuildBlueScene(); }
            finally { Dir = CatDir; MeshPrefix = "TBC_"; DoorCell = keepDoor; single = false; }
        }

        static string BuildBlueScene()
        {
            var scene = EditorSceneManager.GetActiveScene();
            Material atlas = Mat("TBH_Blocks", "Stone", "tbh_atlas"), sapling = Mat("TBH_Propagule", "Short_Grass", "tbh_propagule");
            Material leaves = Mat("TBH_BlueLeaves", "Oak_Leaves", "tbh_blue_leaves"), door = Mat("TBH_Door", "Short_Grass", "tbh_door");
            Material glass = AssetDatabase.LoadAssetAtPath<Material>(CatDir + "Materials/TBC_Glass.mat");
            flowerMat = Mat("TBH_Flower", "Short_Grass", "tbh_cornflower");

            BlueLayout();
            foreach (var n in new[] { "CatHouse", "PinkTrees", "BlueHouse" }) { var old = GameObject.Find(n); if (old != null) Object.DestroyImmediate(old); }
            var root = new GameObject("BlueHouse"); root.transform.position = Origin;

            var built = new List<Vector3Int>(); var solid = new List<Vector3Int>(); var soft = new List<Vector3Int>();
            foreach (var kv in cells)
            {
                if (missing.Contains(kv.Key)) continue;
                built.Add(kv.Key);
                bool walk = kv.Value == Tulip || kv.Value == Flower || (kv.Value == Slab && kv.Key.y == 0);
                (walk ? soft : solid).Add(kv.Key);
            }
            var body = Part(root.transform, "Built", built, atlas, glass, sapling, leaves, false);
            // chặn NPC: nền thấp + khối nhà
            var c1 = body.AddComponent<BoxCollider>(); c1.center = new Vector3(6, 0.5f, 1) * Cell; c1.size = new Vector3(15, 2, 11) * Cell;
            var c2 = body.AddComponent<BoxCollider>(); c2.center = new Vector3(5.5f, 5.5f, 2.5f) * Cell; c2.size = new Vector3(12, 10, 6) * Cell;

            var miss = new GameObject("Missing"); miss.transform.SetParent(root.transform, false);
            var spots = new BuildSpot[order.Count];
            for (int i = 0; i < order.Count; i++)
            {
                var c = order[i]; bool isDoor = c == DoorCell;
                int slot = isDoor ? 4 : SlotOf(cells[c]);
                string name = (i + 1).ToString("00") + "_" + (slot > 4 ? "Glass" : SlotNames[slot]);
                var g = isDoor ? Door(miss.transform, name, door) : Part(miss.transform, name, new List<Vector3Int> { c }, atlas, glass, sapling, leaves, false);
                spots[i] = g.AddComponent<BuildSpot>();
                spots[i].type = (BlockType)slot; spots[i].auto = i >= tapCount; spots[i].cellPos = new Vector3(c.x, c.y, c.z);
            }

            // block mẫu cho lúc chơi tự do
            var house = cells;
            var tmpl = new GameObject("Templates"); tmpl.transform.SetParent(root.transform, false);
            var types = new[] { Main, Fence, Tulip, White, -1 };
            var templates = new GameObject[types.Length];
            var zero = new List<Vector3Int> { Vector3Int.zero };
            single = true;
            for (int i = 0; i < types.Length; i++)
            {
                string name = "Block_" + SlotNames[i];
                cells = new Dictionary<Vector3Int, int>();
                if (types[i] >= 0) cells[Vector3Int.zero] = types[i];
                GameObject g;
                if (types[i] < 0) g = Door(tmpl.transform, name, door);
                else if (types[i] == Fence)
                {
                    g = new GameObject(name); g.transform.SetParent(tmpl.transform, false);
                    Part(g.transform, "FencePost", zero, atlas, glass, sapling, leaves, false);
                    foreach (var d in new[] { Vector3Int.right, Vector3Int.left, new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1) })
                    { railOnly = d; Part(g.transform, "FenceRail_" + (d.x != 0 ? "X" + d.x : "Z" + d.z), zero, atlas, glass, sapling, leaves, false).SetActive(false); }
                    railOnly = Vector3Int.zero;
                }
                else g = Part(tmpl.transform, name, zero, atlas, glass, sapling, leaves, false);
                g.transform.localPosition = Vector3.zero;
                if (types[i] >= 0 && types[i] != Tulip) { var bc = g.AddComponent<BoxCollider>(); bc.center = Vector3.zero; bc.size = Vector3.one * Cell; }
                g.SetActive(false); templates[i] = g;
            }
            single = false; cells = house;

            var flow = Object.FindFirstObjectByType<TutorialBuildFlow>();
            var fb = flow.GetComponent<FreeBuilder>();
            fb.origin = Origin; fb.cell = Cell; fb.builtCells = Pack(solid); fb.softCells = Pack(soft); fb.templates = templates;
            fb.doorType = 4; fb.plantType = 2; fb.fenceType = 1;
            fb.houseLow = new Vector3(0, 1, 0); fb.houseHigh = new Vector3(11, 9, 5); fb.mapMask = 1 << MapLayer;
            flow.spots = spots; flow.builder = fb; flow.hero.builder = fb; flow.catCamera.builder = fb;
            foreach (var o in new Object[] { fb, flow, flow.hero, flow.catCamera }) EditorUtility.SetDirty(o);

            int total = cells.Count + 2, lack = missing.Count + 2;
            Trees(atlas, glass, sapling, leaves, "BlueTrees");
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            return "tổng " + total + " ô, còn thiếu " + lack + ", đã xây " + Mathf.RoundToInt(100f * (total - lack) / total) + "%, 2 cây xanh dương.";
        }

        public static Material BlueSkin()
        {
            Dir = BlueDir;
            try { return Mat("TBH_HeroSkin", "Oak_Leaves", "tbh_hero_skin"); } finally { Dir = CatDir; }
        }

        public static readonly string[] SlotNames = { "Blue", "Fence", "Propagule", "White", "Door" };
        static Vector3Int railOnly;
    }
}
#endif
