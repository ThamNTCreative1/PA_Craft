#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Bakes a cropped copy of the Minecraft map for the playable. The player never moves (only turns),
/// so a triangle can be dropped when it can never be seen from the eye:
///  - it faces away from the eye (back-face, the terrain shader culls back faces), or
///  - it lies behind the player (outside the max yaw + widest landscape FOV), or
///  - it is too far away, or
///  - it is hidden from the eye by opaque terrain (underground / behind hills): ray-tested from the eye.
/// Output: Assets/Playable/Map/Map_Cropped.prefab (+ one mesh asset per material part, baked in world space).
/// </summary>
public static class CFZAMapCropper
{
    public const string SourcePath = "Assets/Outsources/generated-assets/minecraft-map-crop-extended.fbx";
    public const string OutDir = "Assets/Playable/Map";
    public const string PrefabPath = OutDir + "/Map_Cropped.prefab";
    public static readonly Vector3 MapPosition = new Vector3(22.4f, -20.95f, 27.3f);
    public const float MapScale = 35f;

    // what the camera can ever see: yaw limit 30 + ~52 deg half FOV on a 19.5:9 landscape screen
    private const float MaxHorizontalAngle = 90f;
    private const float MaxDistance = 75f;
    private const float EyeHeight = 1.62f;
    private static readonly Vector2 EyeXZ = new Vector2(0f, 2f);

    [MenuItem("Tools/Playable/Bake Cropped Map")]
    public static void BakeMenu()
    {
        Bake(MeshAssetMaterial());
        Debug.Log("CFZA cropped map baked: " + PrefabPath);
    }

    private static Material MeshAssetMaterial()
    {
        return AssetDatabase.LoadAssetAtPath<Material>("Assets/Playable/Art/MinecraftTerrain.mat");
    }

    public static GameObject Bake(Material material)
    {
        var source = AssetDatabase.LoadAssetAtPath<GameObject>(SourcePath);
        if (source == null) { Debug.LogError("Map source missing: " + SourcePath); return null; }
        var temp = (GameObject)Object.Instantiate(source);
        temp.transform.position = MapPosition;
        temp.transform.localScale = Vector3.one * MapScale;

        // eye position = same rule as the scene builder (ground under the player + eye height)
        var colliders = new List<MeshCollider>();
        foreach (var f in temp.GetComponentsInChildren<MeshFilter>())
        {
            if (f.sharedMesh == null) continue;
            var c = f.gameObject.AddComponent<MeshCollider>();
            c.sharedMesh = f.sharedMesh;
            colliders.Add(c);
        }
        Physics.SyncTransforms();
        float ground = 0f, best = float.MinValue;
        foreach (var h in Physics.RaycastAll(new Vector3(EyeXZ.x, 60f, EyeXZ.y), Vector3.down, 200f))
            if (h.point.y > best) best = h.point.y;
        if (best > float.MinValue) ground = best;
        Vector3 eye = new Vector3(EyeXZ.x, ground + EyeHeight, EyeXZ.y);

        // only opaque parts block the view: leaves, grass, flowers (cutout alpha) must not hide what is behind
        Color32[] atlas;
        int aw, ah;
        LoadAtlas(out atlas, out aw, out ah);
        foreach (var c in colliders)
        {
            var mf = c.GetComponent<MeshFilter>();
            if (atlas != null && !IsOpaque(mf.sharedMesh, atlas, aw, ah)) Object.DestroyImmediate(c);
        }
        Physics.SyncTransforms();
        int hidden = 0;

        Directory.CreateDirectory(OutDir);
        var root = new GameObject("Minecraft Terrain (cropped)");
        int before = 0, after = 0;
        float cosLimit = Mathf.Cos(MaxHorizontalAngle * Mathf.Deg2Rad);
        foreach (var f in temp.GetComponentsInChildren<MeshFilter>())
        {
            var mesh = f.sharedMesh;
            if (mesh == null) continue;
            Matrix4x4 m = f.transform.localToWorldMatrix;
            Vector3[] v = mesh.vertices;
            Vector2[] uv = mesh.uv;
            Color[] col = mesh.colors;
            bool hasUv = uv != null && uv.Length == v.Length;
            bool hasCol = col != null && col.Length == v.Length;
            var world = new Vector3[v.Length];
            for (int i = 0; i < v.Length; i++) world[i] = m.MultiplyPoint3x4(v[i]);

            var remap = new Dictionary<int, int>();
            var nv = new List<Vector3>();
            var nuv = new List<Vector2>();
            var ncol = new List<Color>();
            var nt = new List<int>();
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                int[] tri = mesh.GetTriangles(s);
                before += tri.Length / 3;
                for (int i = 0; i < tri.Length; i += 3)
                {
                    Vector3 a = world[tri[i]], b = world[tri[i + 1]], c = world[tri[i + 2]];
                    Vector3 centre = (a + b + c) / 3f;
                    Vector3 toEye = eye - centre;
                    Vector3 n = Vector3.Cross(b - a, c - a);         // Unity front-face normal
                    if (Vector3.Dot(n, toEye) <= 0f) continue;       // back face: never visible
                    Vector3 flat = new Vector3(centre.x - eye.x, 0f, centre.z - eye.z);
                    float dist = flat.magnitude;
                    if (dist > MaxDistance) continue;
                    if (dist > 2f && Vector3.Dot(flat / dist, Vector3.forward) < cosLimit) continue;   // behind
                    if (!Visible(eye, a, b, c)) { hidden++; continue; }                               // occluded
                    for (int k = 0; k < 3; k++)
                    {
                        int idx = tri[i + k];
                        int ni;
                        if (!remap.TryGetValue(idx, out ni))
                        {
                            ni = nv.Count;
                            remap[idx] = ni;
                            nv.Add(world[idx]);
                            if (hasUv) nuv.Add(uv[idx]);
                            if (hasCol) ncol.Add(col[idx]);
                        }
                        nt.Add(ni);
                    }
                }
            }
            if (nt.Count == 0) continue;
            after += nt.Count / 3;

            var cropped = new Mesh();
            cropped.name = "Crop_" + f.name;
            if (nv.Count > 65000) cropped.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            cropped.SetVertices(nv);
            if (hasUv) cropped.SetUVs(0, nuv);
            if (hasCol) cropped.SetColors(ncol);
            cropped.SetTriangles(nt, 0);
            // terrain uses an unlit shader: no normals needed (smaller export)
            cropped.RecalculateBounds();
            string meshPath = OutDir + "/Crop_" + f.name + ".asset";
            AssetDatabase.DeleteAsset(meshPath);
            AssetDatabase.CreateAsset(cropped, meshPath);

            var part = new GameObject(f.name);
            part.transform.SetParent(root.transform, false);
            part.AddComponent<MeshFilter>().sharedMesh = cropped;
            var r = part.AddComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }
        Object.DestroyImmediate(temp);
        Debug.Log("CFZA map crop: occluded (underground / hidden) triangles removed: " + hidden);
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        Debug.Log(string.Format("CFZA map crop: {0} -> {1} triangles ({2:F0}% kept), eye {3}",
            before, after, after * 100f / Mathf.Max(1, before), eye));
        return prefab;
    }

    /// <summary>Visible when at least one sample point on the triangle has a clear ray from the eye.
    /// Mineways merges coplanar faces into big quads, so the sample grid scales with the triangle size.</summary>
    private static bool Visible(Vector3 eye, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 centre = (a + b + c) / 3f;
        if (Clear(eye, centre)) return true;
        float maxEdge = Mathf.Max((b - a).magnitude, Mathf.Max((c - b).magnitude, (a - c).magnitude));
        int n = Mathf.Clamp(Mathf.CeilToInt(maxEdge / 0.5f), 2, 40);
        for (int i = 0; i <= n; i++)
            for (int j = 0; i + j <= n; j++)
            {
                Vector3 p = a + (b - a) * (i / (float)n) + (c - a) * (j / (float)n);
                if (Clear(eye, Vector3.Lerp(p, centre, 0.03f))) return true;
            }
        return false;
    }

    private static bool Clear(Vector3 eye, Vector3 point)
    {
        Vector3 d = point - eye;
        float len = d.magnitude;
        if (len < 0.3f) return true;
        // stop a little before the face so the face itself (or a coplanar neighbour) does not block
        // (the hit-info overload: the bool-only overload reported false hits on mesh colliders here)
        RaycastHit hit;
        return !Physics.Raycast(eye, d / len, out hit, len - 0.06f);
    }

    private static void LoadAtlas(out Color32[] pixels, out int w, out int h)
    {
        pixels = null; w = h = 0;
        string path = "Assets/Outsources/generated-assets/textures/Mineways2Skfb-RGBA.png";
        if (!File.Exists(path)) return;
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(path));
        pixels = tex.GetPixels32();
        w = tex.width; h = tex.height;
        Object.DestroyImmediate(tex);
    }

    /// <summary>A mesh is opaque when (almost) none of the texels under its triangles are transparent.</summary>
    private static bool IsOpaque(Mesh mesh, Color32[] atlas, int w, int h)
    {
        Vector2[] uv = mesh.uv;
        if (uv == null || uv.Length == 0) return true;
        int[] tri = mesh.triangles;
        int samples = 0, clear = 0;
        int step = Mathf.Max(3, (tri.Length / 3 / 400) * 3);
        for (int i = 0; i + 2 < tri.Length; i += step)
        {
            Vector2 u0 = uv[tri[i]], u1 = uv[tri[i + 1]], u2 = uv[tri[i + 2]];
            for (int k = 0; k < 6; k++)
            {
                float r1 = (k + 0.5f) / 6f, r2 = ((k * 7) % 6 + 0.5f) / 6f;
                if (r1 + r2 > 1f) { r1 = 1f - r1; r2 = 1f - r2; }
                Vector2 p = u0 + (u1 - u0) * r1 + (u2 - u0) * r2;
                int x = Mathf.Clamp((int)(Mathf.Repeat(p.x, 1f) * w), 0, w - 1);
                int y = Mathf.Clamp((int)(Mathf.Repeat(p.y, 1f) * h), 0, h - 1);
                samples++;
                if (atlas[y * w + x].a < 200) clear++;
            }
        }
        return samples == 0 || clear < samples * 0.02f;
    }
}
#endif
