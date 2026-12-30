// Editor-only: nạp village2.bin (bake từ minecraft-village.glb) -> prefab Village (VoxelVillage + mesh tĩnh) và thay map trong scene.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class VillageImporter
{
    public const string Src = @"C:\Users\Admin\Downloads\MODHUB_extract\bake\";
    const string Out = "Assets/Models/Village";

    [MenuItem("Tools/Playable/Monster/Import Minecraft Village")]
    public static void Import()
    {
        Build(true);
    }

    public static string Build(bool applyScene)
    {
        if (!AssetDatabase.IsValidFolder(Out)) AssetDatabase.CreateFolder("Assets/Models", "Village");

        // atlas
        string atlasPath = Out + "/VillageAtlas.png";
        File.Copy(Src + "VillageAtlas.png", atlasPath, true);
        AssetDatabase.ImportAsset(atlasPath, ImportAssetOptions.ForceSynchronousImport);
        var ti = (TextureImporter)AssetImporter.GetAtPath(atlasPath);
        ti.textureType = TextureImporterType.Default;
        ti.filterMode = FilterMode.Point;
        ti.mipmapEnabled = false;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.alphaIsTransparency = false;
        ti.npotScale = TextureImporterNPOTScale.None;
        ti.maxTextureSize = 512;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.SaveAndReimport();
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(atlasPath);

        string matPath = Out + "/VillageBlocks.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Playable/BlockAtlas"));
            AssetDatabase.CreateAsset(mat, matPath);
        }
        mat.shader = Shader.Find("Playable/BlockAtlas");
        mat.mainTexture = atlas;
        EditorUtility.SetDirty(mat);

        var br = new BinaryReader(File.OpenRead(Src + "village2.bin"));
        string magic = new string(br.ReadChars(4));
        if (magic != "VLG2") { br.Close(); throw new System.Exception("sai định dạng " + magic); }
        float sea = br.ReadSingle(), wade = br.ReadSingle();
        Vector3 mstart = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
        int sx = br.ReadInt32(), sy = br.ReadInt32(), sz = br.ReadInt32();
        int gx0 = br.ReadInt32(), gy0 = br.ReadInt32(), gz0 = br.ReadInt32();
        byte[] cells = br.ReadBytes(sx * sy * sz);
        int nt = br.ReadInt32();
        byte[] tiles = br.ReadBytes(nt * 6);
        byte[] flags = br.ReadBytes(nt);
        float[] natTop = ReadF(br, sx * sz), standTop = ReadF(br, sx * sz), groundStatic = ReadF(br, sx * sz);
        byte[] water = br.ReadBytes(sx * sz);
        int nd = br.ReadInt32();
        int[] decoCell = new int[nd];
        for (int i = 0; i < nd; i++) decoCell[i] = br.ReadInt32();
        var dv = new Vector3[nd * 3]; var duv = new Vector2[nd * 3]; var dts = new Vector2[nd * 3];
        for (int i = 0; i < nd * 3; i++) dv[i] = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
        for (int i = 0; i < nd * 3; i++) duv[i] = new Vector2(br.ReadSingle(), br.ReadSingle());
        for (int i = 0; i < nd * 3; i++) dts[i] = new Vector2(br.ReadSingle(), br.ReadSingle());

        // mesh tĩnh -> 1 file asset chứa nhiều mesh con
        string meshAssetPath = Out + "/VillageStatic.asset";
        AssetDatabase.DeleteAsset(meshAssetPath);
        int nm = br.ReadInt32();
        var names = new List<string>(); var meshes = new List<Mesh>();
        Mesh container = null;
        long tris = 0, verts = 0;
        for (int k = 0; k < nm; k++)
        {
            int ln = br.ReadInt32();
            string name = System.Text.Encoding.UTF8.GetString(br.ReadBytes(ln));
            int kind = br.ReadInt32(); int nv = br.ReadInt32();
            var v = new Vector3[nv]; var u = new Vector2[nv]; var t = new Vector2[nv];
            for (int i = 0; i < nv; i++) v[i] = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
            for (int i = 0; i < nv; i++) u[i] = new Vector2(br.ReadSingle(), br.ReadSingle());
            for (int i = 0; i < nv; i++) t[i] = new Vector2(br.ReadSingle(), br.ReadSingle());
            int ni = br.ReadInt32();
            var idx = new int[ni];
            for (int i = 0; i < ni; i++) idx[i] = br.ReadInt32();
            var m = new Mesh(); m.name = name;
            m.vertices = v; m.uv = u; m.uv2 = t; m.triangles = idx; m.RecalculateBounds();
            if (container == null) { AssetDatabase.CreateAsset(m, meshAssetPath); container = m; }
            else AssetDatabase.AddObjectToAsset(m, container);
            names.Add(name); meshes.Add(m);
            tris += ni / 3; verts += nv;
        }
        br.Close();
        AssetDatabase.SaveAssets();

        // dựng prefab
        var root = new GameObject("Village");
        var vv = root.AddComponent<VoxelVillage>();
        vv.material = mat; vv.sea = sea; vv.wade = wade;
        vv.sx = sx; vv.sy = sy; vv.sz = sz; vv.gx0 = gx0; vv.gy0 = gy0; vv.gz0 = gz0;
        vv.cells = cells; vv.tiles = tiles; vv.flags = flags;
        vv.natTop = natTop; vv.standTop = standTop; vv.groundStatic = groundStatic; vv.water = water;
        vv.decoCell = decoCell; vv.decoV = dv; vv.decoUV = duv; vv.decoTS = dts;
        vv.mapHalfExtents = new Vector2(sx * 0.5f, sz * 0.5f);
        vv.groundHeight = sea;
        var stat = new GameObject("Static"); stat.transform.SetParent(root.transform, false);
        for (int k = 0; k < meshes.Count; k++)
        {
            var g = new GameObject(names[k]); g.transform.SetParent(stat.transform, false);
            g.AddComponent<MeshFilter>().sharedMesh = meshes[k];
            g.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }
        string prefabPath = Out + "/Village.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);

        string report = "static meshes " + nm + " tris " + tris + " verts " + verts + " | grid " + sx + "x" + sy + "x" + sz + " types " + nt + " deco tris " + nd + " | start " + mstart;
        if (applyScene) report += "\n" + ApplyScene(prefabPath, mstart);
        Debug.Log("[Village] " + report);
        return report;
    }

    static float[] ReadF(BinaryReader br, int n)
    {
        var a = new float[n];
        for (int i = 0; i < n; i++) a[i] = br.ReadSingle();
        return a;
    }

    // Thay map trong scene: tắt Castle cũ, đặt Village, chỉnh quái + camera
    public static Vector3? keepMonsterPos = new Vector3(-23.5f, 4f, -10.5f); // chỗ xuất phát đã chọn (sau lưng trống, nhà ngay trước mặt)

    public static string ApplyScene(string prefabPath, Vector3 mstart)
    {
        var old = GameObject.Find("Village");
        if (old != null) Object.DestroyImmediate(old);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.transform.position = Vector3.zero;
        inst.transform.SetSiblingIndex(3);

        var castle = GameObject.Find("Castle");
        if (castle != null) castle.SetActive(false);

        var game = Object.FindObjectOfType<MonsterGame>();
        var vv = inst.GetComponent<VoxelVillage>();
        game.castle = vv;

        // quái cao ~10 block (bằng 1 ngôi nhà: nhà thường 8-9, tháp 12)
        var mon = game.monster.transform;
        float targetH = 10f;
        float curH = MonsterHeight(mon);
        if (curH > 0.01f) mon.localScale = mon.localScale * (targetH / curH);
        if (keepMonsterPos == null) mon.position = mstart; else mon.position = keepMonsterPos.Value;
        float k = targetH / 12f; // thông số gameplay cũ chỉnh cho quái cao 12
        game.reach = 8f * k;
        game.impactDist = 7f * k;
        game.smashRadius = 4.6f;
        game.walkSpeed = 6f * k;
        game.footRadius = 1.8f * k;
        game.camHeight = 6f;
        game.cam.farClipPlane = 1500f;
        game.cam.nearClipPlane = 0.3f;
        EditorUtility.SetDirty(game); EditorUtility.SetDirty(game.cam); EditorUtility.SetDirty(mon);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(inst.scene);
        return "monster h " + curH.ToString("F1") + " -> " + targetH + " scale " + mon.localScale.x.ToString("F2");
    }

    static float MonsterHeight(Transform mon)
    {
        var rs = mon.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return 0f;
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b.size.y;
    }
}
