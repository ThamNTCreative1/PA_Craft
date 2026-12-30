using System.Collections.Generic;
using System.IO;
using CherryGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 1) Thay nhân vật bằng model "cute-minecraft-girl-7" (đọc từ JSON chuyển từ glTF Blockbench).
/// 2) Thu hotbar còn 5 ô vật phẩm + 1 ô trống, ô to hơn.
/// Menu: Tools/Cherry Map/Apply Cute Girl Character  |  Tools/Cherry Map/Rebuild Hotbar (6 slots)
/// </summary>
public static class CharacterHotbarSetup
{
    const string ModelJson = "Assets/Game/Art/Characters/cute_girl_model.json";
    const string GirlTex = "Assets/Game/Art/Characters/cute_girl_skin.png"; // ảnh nhúng trong glTF (bản trong /textures bị lật dọc)
    const string MeshDir = "Assets/Game/Art/Meshes";
    const string MatDir = "Assets/Game/Art/Materials";
    const string UiDir = "Assets/Game/Art/UI";

    // ---- thông số hotbar (chỉnh tại đây rồi chạy lại menu)
    public static int SlotCount = 5;      // 5 vật phẩm
    public static int PixelScale = 5;
    public static float EmissionStrength = 0.35f; // độ sáng thêm cho nhân vật     // 1 pixel sprite = 5 đơn vị UI -> ô 100px

    [System.Serializable] class Part { public string name; public float[] pivot; public float[] v; public float[] n; public float[] uv; public int[] t; }
    [System.Serializable] class Model { public Part[] parts; }

    // ===================================================================== CHARACTER
    [MenuItem("Tools/Cherry Map/Apply Cute Girl Character")]
    public static void ApplyCharacter()
    {
        var player = GameObject.Find("Player");
        if (player == null) { Debug.LogError("[CharacterHotbarSetup] Không thấy Player"); return; }
        var bc = player.GetComponent<BlockCharacter>();
        var model = JsonUtility.FromJson<Model>(File.ReadAllText(ModelJson));

        var ti = (TextureImporter)AssetImporter.GetAtPath(GirlTex);
        ti.textureType = TextureImporterType.Default; ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.wrapMode = TextureWrapMode.Clamp;
        ti.SaveAndReimport();

        string matPath = MatDir + "/Girl_Skin.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null) { mat = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(mat, matPath); }
        mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(GirlTex);
        mat.SetFloat("_Mode", 1); mat.SetOverrideTag("RenderType", "TransparentCutout");
        mat.SetInt("_SrcBlend", 1); mat.SetInt("_DstBlend", 0); mat.SetInt("_ZWrite", 1);
        mat.EnableKeyword("_ALPHATEST_ON"); mat.SetFloat("_Cutoff", 0.05f); // như glTF gốc (alphaCutoff 0.05) mat.renderQueue = 2450;
        mat.SetFloat("_Glossiness", 0f); mat.SetFloat("_Metallic", 0f);
        // sáng hơn: phát sáng nhẹ bằng chính texture (chỉnh EmissionStrength để tăng/giảm)
        mat.EnableKeyword("_EMISSION"); mat.SetTexture("_EmissionMap", mat.mainTexture);
        mat.SetColor("_EmissionColor", Color.white * EmissionStrength); mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        EditorUtility.SetDirty(mat);

        var map = new Dictionary<string, Transform>
        {
            { "Head", bc.head }, { "Body", bc.body }, { "RightArm", bc.rightArm },
            { "LeftArm", bc.leftArm }, { "RightLeg", bc.rightLeg }, { "LeftLeg", bc.leftLeg },
        };
        foreach (var p in model.parts)
        {
            Transform tr;
            if (!map.TryGetValue(p.name, out tr) || tr == null) continue;
            var mesh = BuildMesh("Girl_" + p.name, p);
            tr.localPosition = new Vector3(p.pivot[0], p.pivot[1], p.pivot[2]);
            tr.localRotation = Quaternion.identity;
            tr.GetComponent<MeshFilter>().sharedMesh = mesh;
            tr.GetComponent<MeshRenderer>().sharedMaterial = mat;
            if (p.name == "RightArm" && bc.handSocket != null)
            {
                // tay: tâm theo x/z, sát đáy tay
                float minY = float.MaxValue, minX = float.MaxValue, maxX = float.MinValue;
                for (int i = 0; i < p.v.Length; i += 3) { minX = Mathf.Min(minX, p.v[i]); maxX = Mathf.Max(maxX, p.v[i]); minY = Mathf.Min(minY, p.v[i + 1]); }
                bc.handSocket.localPosition = new Vector3((minX + maxX) * 0.5f, minY + 0.05f, 0f);
            }
        }
        EditorUtility.SetDirty(bc);
        AssetDatabase.SaveAssets();
        Save(player.scene);
        Debug.Log("[CharacterHotbarSetup] Đã thay nhân vật bằng cute-minecraft-girl-7.");
    }

    static Mesh BuildMesh(string name, Part p)
    {
        // model gốc là double-sided: nhân đôi mặt (mặt sau đảo chiều + pháp tuyến ngược) để lớp tóc/áo ngoài
        // nhìn từ bên trong vẫn hiện, dùng được với shader Standard (không có tuỳ chọn Cull Off)
        int vc = p.v.Length / 3;
        var verts = new Vector3[vc * 2]; var norms = new Vector3[vc * 2]; var uvs = new Vector2[vc * 2];
        for (int i = 0; i < vc; i++)
        {
            verts[i] = new Vector3(p.v[i * 3], p.v[i * 3 + 1], p.v[i * 3 + 2]);
            norms[i] = new Vector3(p.n[i * 3], p.n[i * 3 + 1], p.n[i * 3 + 2]);
            uvs[i] = new Vector2(p.uv[i * 2], p.uv[i * 2 + 1]);
            verts[vc + i] = verts[i]; norms[vc + i] = -norms[i]; uvs[vc + i] = uvs[i];
        }
        var tris = new int[p.t.Length * 2];
        for (int i = 0; i < p.t.Length; i += 3)
        {
            tris[i] = p.t[i]; tris[i + 1] = p.t[i + 1]; tris[i + 2] = p.t[i + 2];
            int j = p.t.Length + i;
            tris[j] = vc + p.t[i]; tris[j + 1] = vc + p.t[i + 2]; tris[j + 2] = vc + p.t[i + 1];
        }
        var m = new Mesh { name = name };
        m.vertices = verts; m.normals = norms; m.uv = uvs; m.triangles = tris;
        m.RecalculateBounds();
        string path = MeshDir + "/" + name + ".asset";
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null) { existing.Clear(); EditorUtility.CopySerialized(m, existing); Object.DestroyImmediate(m); return existing; }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    // ===================================================================== HOTBAR
    [MenuItem("Tools/Cherry Map/Rebuild Hotbar (6 slots)")]
    public static void RebuildHotbar()
    {
        var bar = Object.FindFirstObjectByType<Hotbar>(FindObjectsInactive.Include);
        if (bar == null) { Debug.LogError("[CharacterHotbarSetup] Không thấy Hotbar"); return; }
        int n = SlotCount, ps = PixelScale;
        float spacing = 20 * ps;
        float width = (n * 20 + 2) * ps, height = 22 * ps;

        // sprite nền hotbar đúng số ô
        var sprite = HotbarSprite(n);
        var img = bar.GetComponent<Image>(); img.sprite = sprite;
        var hrt = (RectTransform)bar.transform; hrt.sizeDelta = new Vector2(width, height);

        // giữ n ô đầu, xoá phần thừa
        var keepSlots = new List<RectTransform>(); var keepIcons = new List<Image>(); var keepItems = new List<ItemDefinition>();
        for (int i = 0; i < bar.slots.Length; i++)
        {
            if (bar.slots[i] == null) continue;
            if (keepSlots.Count < n)
            {
                keepSlots.Add(bar.slots[i]);
                keepIcons.Add(i < bar.icons.Length ? bar.icons[i] : null);
                keepItems.Add(i < bar.items.Length ? bar.items[i] : null);
            }
            else Object.DestroyImmediate(bar.slots[i].gameObject);
        }
        bar.slots = keepSlots.ToArray(); bar.icons = keepIcons.ToArray(); bar.items = keepItems.ToArray();
        bar.slotSize = spacing; bar.slotSpacing = spacing; bar.iconSize = 16 * ps - 2; bar.selectorSize = 24 * ps;
        bar.Relayout();
        bar.Refresh();
        EditorUtility.SetDirty(bar);

        // các phần HUD bám theo kích thước hotbar
        var hud = hrt.parent as RectTransform;
        if (hud != null)
        {
            hud.sizeDelta = new Vector2(width, height + 160);
            var xp = hud.Find("XPBar") as RectTransform;
            if (xp != null) { xp.sizeDelta = new Vector2(width, 4 * ps); xp.anchoredPosition = new Vector2(0, height + 8); }
            float row = height + 8 + 4 * ps + 8;
            float step = Mathf.Min(32f, (width * 0.5f - 44f) / 10f), icon = step + 4f;
            LayoutRow(hud.Find("Hearts") as RectTransform, row, step, icon, false, width);
            LayoutRow(hud.Find("Hunger") as RectTransform, row, step, icon, true, width);
            var level = hud.Find("Level") as RectTransform; if (level != null) level.anchoredPosition = new Vector2(0, row - 8);
            var nameLbl = hud.Find("ItemName") as RectTransform; if (nameLbl != null) nameLbl.anchoredPosition = new Vector2(0, row + icon + 16);
        }
        Save(bar.gameObject.scene);
        Debug.Log("[CharacterHotbarSetup] Hotbar còn " + n + " ô, ô " + spacing + "px.");
    }

    static void LayoutRow(RectTransform row, float y, float step, float icon, bool fromRight, float width)
    {
        if (row == null) return;
        row.anchoredPosition = new Vector2(0, y);
        row.sizeDelta = new Vector2(step * 9 + icon, icon);
        int i = 0;
        foreach (RectTransform c in row)
        {
            c.sizeDelta = new Vector2(icon, icon);
            c.anchoredPosition = new Vector2(fromRight ? -step * i : step * i, 0);
            i++;
        }
    }

    static Sprite HotbarSprite(int n)
    {
        int w = n * 20 + 2, h = 22;
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var clear = new Color[w * h]; for (int i = 0; i < clear.Length; i++) clear[i] = new Color(0, 0, 0, 0); t.SetPixels(clear);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool outer = x == 0 || y == 0 || x == w - 1 || y == h - 1;
                Color c = outer ? new Color(0.07f, 0.07f, 0.07f, 0.9f) : new Color(0.17f, 0.17f, 0.17f, 0.6f);
                int sx = (x - 1) % 20;
                if (!outer)
                {
                    bool frame = sx == 0 || sx == 19 || y == 1 || y == 20;
                    bool frame2 = sx == 1 || sx == 18 || y == 2 || y == 19;
                    if (frame) c = new Color(0.545f, 0.545f, 0.545f, 0.95f);
                    else if (frame2) c = (sx == 1 || y == 2) ? new Color(0.215f, 0.215f, 0.215f, 0.8f) : new Color(0.35f, 0.35f, 0.35f, 0.8f);
                }
                t.SetPixel(x, h - 1 - y, c);
            }
        t.Apply();
        string path = UiDir + "/hotbar_" + n + ".png";
        File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single;
        imp.filterMode = FilterMode.Point; imp.mipmapEnabled = false; imp.npotScale = TextureImporterNPOTScale.None;
        imp.textureCompression = TextureImporterCompression.Uncompressed; imp.alphaIsTransparency = true;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void Save(UnityEngine.SceneManagement.Scene s) { EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s); }
}
