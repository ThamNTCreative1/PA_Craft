using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.Collections;

// Originals stay byte-for-byte intact. Standard-compatible meshes/materials live in Generated.
public static class StandardArtConverter
{
    public const string Folder = "Assets/Generated/StandardArt";
    private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
    public static void EnsureFolders()
    {
        Directory.CreateDirectory(Folder + "/Meshes"); Directory.CreateDirectory(Folder + "/Materials");
        Directory.CreateDirectory(Folder + "/Textures"); Directory.CreateDirectory(Folder + "/Prefabs");
    }
    public static GameObject Prefab(string path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        EnsureFolders();
        string guid = AssetDatabase.AssetPathToGUID(path);
        string output = Folder + "/Prefabs/" + guid + (path == "Assets/JesterEgg.prefab" ? "_v3.prefab" : "_v2.prefab");
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(output);
        if (existing != null) return existing;
        GameObject original = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (original == null) return null;
        GameObject copy = (GameObject)PrefabUtility.InstantiatePrefab(original);
        copy.SetActive(false);
        PrefabUtility.UnpackPrefabInstance(copy, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        ConvertHierarchy(copy);
        copy.SetActive(true);
        GameObject result = PrefabUtility.SaveAsPrefabAsset(copy, output);
        UnityEngine.Object.DestroyImmediate(copy);
        return result;
    }
    public static void ConvertHierarchy(GameObject root)
    {
        EnsureFolders();
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            t.gameObject.layer = 0; t.gameObject.tag = "Untagged";
        }
        foreach (TMPro.TMP_Text text in root.GetComponentsInChildren<TMPro.TMP_Text>(true))
            if (text.fontSharedMaterial != null) text.fontSharedMaterial = ConvertMaterial(text.fontSharedMaterial);
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            MeshFilter filter = renderer.GetComponent<MeshFilter>();
            SkinnedMeshRenderer skin = renderer as SkinnedMeshRenderer;
            Mesh original = filter != null ? filter.sharedMesh : skin != null ? skin.sharedMesh : null;
            Material[] source = renderer.sharedMaterials;
            Material[] converted = new Material[source.Length];
            bool vertex = original != null && original.HasVertexAttribute(VertexAttribute.Color) && original.vertexCount > 0;
            bool[] bake = new bool[source.Length]; bool any = false;
            for (int i = 0; i < source.Length; i++)
            {
                Material mat = source[i];
                string name = mat != null ? (mat.name + " " + (mat.shader != null ? mat.shader.name : "")).ToLowerInvariant() : "";
                bool usesBakedBricks = mat && mat.HasProperty("_Baked_Bricks") && mat.GetFloat("_Baked_Bricks") > 0.5f;
                bake[i] = vertex && !IsEggShell(mat) && (usesBakedBricks || name.Contains("vertex") || name.Contains("baked")); any |= bake[i];
                converted[i] = ConvertMaterial(mat);
            }
            if (any)
            {
                if (!original.isReadable) original = ReadableCopy(original);
                Texture2D atlas;
                Mesh baked = BakeVertexColors(original, bake, converted, out atlas);
                if (filter != null) filter.sharedMesh = baked; else if (skin != null) skin.sharedMesh = baked;
                for (int i = 0; i < converted.Length; i++)
                    if (bake[i])
                    {
                        string key = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(atlas)) + "_" + i;
                        string path = Folder + "/Materials/Vertex_" + key + ".mat";
                        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                        if (mat == null) { mat = new Material(converted[i]); mat.mainTexture = atlas; mat.color = Color.white; AssetDatabase.CreateAsset(mat, path); }
                        converted[i] = mat;
                    }
            }
            renderer.sharedMaterials = converted;
        }
    }
    private static Material ConvertUnlitTransparent(Material source)
    {
        bool additive = source.GetFloat("_Blend") == 2;
        string prefix = additive ? "Particle_" : "";
        string path = Folder + "/Materials/" + prefix + AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source)) + ".mat";
        var result = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!result)
        {
            result = new Material(Shader.Find("Particles/Standard Unlit"));
            AssetDatabase.CreateAsset(result, path);
        }
        result.shader = Shader.Find("Particles/Standard Unlit");
        result.mainTexture = source.GetTexture("_BaseMap");
        result.mainTextureScale = source.GetTextureScale("_BaseMap");
        result.mainTextureOffset = source.GetTextureOffset("_BaseMap");
        result.color = source.GetColor("_BaseColor");
        result.SetFloat("_Mode", additive ? 4 : 2);
        result.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        result.SetInt("_DstBlend", additive ? (int)BlendMode.One : (int)BlendMode.OneMinusSrcAlpha);
        result.SetInt("_ZWrite", 0);
        result.SetInt("_Cull", source.GetInt("_Cull"));
        result.SetOverrideTag("RenderType", "Transparent");
        result.EnableKeyword("_ALPHABLEND_ON");
        result.renderQueue = source.renderQueue;
        if (source.HasProperty("_SoftParticlesEnabled") && source.GetFloat("_SoftParticlesEnabled") > 0)
        {
            float near = source.GetFloat("_SoftParticlesNearFadeDistance");
            float far = source.GetFloat("_SoftParticlesFarFadeDistance");
            result.SetFloat("_SoftParticlesEnabled", 1);
            result.SetVector("_SoftParticleFadeParams", new Vector4(near, 1f / Mathf.Max(.001f, far - near), 0, 0));
            result.EnableKeyword("_FADING_ON");
        }
        EditorUtility.SetDirty(result);
        return result;
    }

    public static Material ConvertMaterial(Material source)
    {
        if (source == null) return new Material(Shader.Find("Standard"));
        if (AssetDatabase.GetAssetPath(source) == "Assets/Game/Materials/Environment/M_IconSpeed_Unlit.mat")
            return ConvertUnlitTransparent(source);
        if (source.shader && source.shader.name == "Universal Render Pipeline/2D/Sprite-Unlit-Default")
            return AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        // Text/UI materials are not 3D surfaces.
        if (source.shader != null && source.shader.name.Contains("TextMeshPro"))
        {
            if (!source.shader.name.Contains("URP")) return source;
            string textPath = Folder + "/Materials/TMP_" + AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source)) + ".mat";
            Material textMaterial = AssetDatabase.LoadAssetAtPath<Material>(textPath);
            if (textMaterial == null) { textMaterial = new Material(source); textMaterial.shader = Shader.Find("TextMeshPro/Mobile/Distance Field"); AssetDatabase.CreateAsset(textMaterial, textPath); }
            return textMaterial;
        }
        if (source.shader && source.shader.name == "Universal Render Pipeline/Particles/Unlit"
            && (source.GetFloat("_Blend") == 2 || (source.name == "em_text_ah_zz" && source.GetFloat("_Blend") == 0)))
            return ConvertUnlitTransparent(source);
        if (source.shader != null && (source.shader.name.StartsWith("UI/") || source.shader.name.StartsWith("Mobile/Particles/") || source.shader.name.StartsWith("Particles/"))) return source;
        if (source.shader != null && source.shader.name == "Standard" && AssetDatabase.GetAssetPath(source).StartsWith(Folder)) return source;
        string key = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source));
        if (string.IsNullOrEmpty(key)) key = source.GetInstanceID().ToString();
        Material result;
        if (materials.TryGetValue(key, out result)) return result;
        string path = Folder + "/Materials/" + key + ".mat";
        result = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (result == null)
        {
            result = new Material(Shader.Find("Standard")); result.name = source.name + " Standard";
            var serialized = new SerializedObject(source);
            var textures = serialized.FindProperty("m_SavedProperties.m_TexEnvs");
            Texture main = null, normal = null, emission = null;
            for (int i = 0; textures != null && i < textures.arraySize; i++)
            {
                var entry = textures.GetArrayElementAtIndex(i); string property = entry.FindPropertyRelative("first").stringValue;
                Texture tex = entry.FindPropertyRelative("second.m_Texture").objectReferenceValue as Texture;
                if (tex == null) continue;
                if (property == "_MainTex" || property == "_BaseMap" || property == "_Albedo")
                {
                    main = tex; result.mainTextureScale = entry.FindPropertyRelative("second.m_Scale").vector2Value; result.mainTextureOffset = entry.FindPropertyRelative("second.m_Offset").vector2Value;
                }
                if (property == "_BumpMap") normal = tex;
                if (property == "_EmissionMap") emission = tex;
            }
            Color color = Color.white;
            var colors = serialized.FindProperty("m_SavedProperties.m_Colors");
            bool hasBase = false;
            for (int i = 0; colors != null && i < colors.arraySize; i++)
            {
                var entry = colors.GetArrayElementAtIndex(i); string property = entry.FindPropertyRelative("first").stringValue;
                if (property == "_BaseColor") { color = entry.FindPropertyRelative("second").colorValue; hasBase = true; }
                else if (property == "_Color" && !hasBase) color = entry.FindPropertyRelative("second").colorValue;
            }
            result.color = color; result.mainTexture = main; result.SetFloat("_Glossiness", 0.1f);
            if (normal != null) { result.SetTexture("_BumpMap", normal); result.EnableKeyword("_NORMALMAP"); }
            if (emission != null) { result.SetTexture("_EmissionMap", emission); result.SetColor("_EmissionColor", Color.white); result.EnableKeyword("_EMISSION"); }
            if (source.name.ToLowerInvariant().Contains("particle") || color.a < 0.99f)
            {
                result.SetFloat("_Mode", 2); result.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); result.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                result.SetInt("_ZWrite", 0); result.EnableKeyword("_ALPHABLEND_ON"); result.renderQueue = 3000;
            }
            AssetDatabase.CreateAsset(result, path);
        }
        if (IsEggShell(source))
        {
            result.shader = Shader.Find("SAEEH/BuiltIn/EggBricks");
            result.CopyPropertiesFromMaterial(source);
            EditorUtility.SetDirty(result);
        }
        if (source.shader && source.shader.name == "Shader Graphs/ScrollMoving")
        {
            result.shader = Shader.Find("SAEEH/BuiltIn/TreadmillBelt");
            result.CopyPropertiesFromMaterial(source);
            EditorUtility.SetDirty(result);
        }
        if (IsWorldTile(source))
        {
            result.shader = Shader.Find("SAEEH/BuiltIn/WorldTiles");
            result.CopyPropertiesFromMaterial(source);
            EditorUtility.SetDirty(result);
        }
        materials[key] = result; return result;
    }
    public static void RefreshBeltMaterials()
    {
        materials.Clear();
        foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets/Game" }))
        {
            var source = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
            if (source && source.shader && source.shader.name == "Shader Graphs/ScrollMoving"
                && AssetDatabase.LoadAssetAtPath<Material>(Folder + "/Materials/" + guid + ".mat")) ConvertMaterial(source);
        }
    }

    public static int RefreshMapPalette()
    {
        materials.Clear();
        int count = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets/Game" }))
        {
            var source = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
            if (!IsWorldTile(source) || !AssetDatabase.LoadAssetAtPath<Material>(Folder + "/Materials/" + guid + ".mat")) continue;
            ConvertMaterial(source);
            count++;
        }
        AssetDatabase.SaveAssets();
        return count;
    }

    private static bool IsEggShell(Material material)
    {
        return material && material.name.StartsWith("M_EggBaked_") && material.HasProperty("_Baked_Bricks");
    }

    private static bool IsWorldTile(Material material)
    {
        return material && material.shader && material.shader.name == "Bounce/DotTilingWorldSpace";
    }

    private static Mesh BakeVertexColors(Mesh source, bool[] bake, Material[] materialsForMesh, out Texture2D atlas)
    {
        string guid; long localId; AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source, out guid, out localId);
        string key = guid + "_" + localId + "_" + string.Join("", Array.ConvertAll(bake, b => b ? "1" : "0"));
        string meshPath = Folder + "/Meshes/" + key + ".asset", texPath = Folder + "/Textures/" + key + ".asset";
        Mesh cached = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath); atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (cached != null && atlas != null) return cached;
        int triangles = source.triangles.Length / 3, tiles = Mathf.CeilToInt(Mathf.Sqrt(triangles)), tile = 8, size = tiles * tile;
        atlas = new Texture2D(size, size, TextureFormat.RGBA32, false); atlas.name = source.name + " vertex color atlas"; atlas.wrapMode = TextureWrapMode.Clamp; atlas.filterMode = FilterMode.Bilinear;
        Color32[] pixels = new Color32[size * size];
        Vector3[] vertices = source.vertices, normals = source.normals; Vector4[] tangents = source.tangents;
        Vector2[] uv = source.uv; Color[] colors = source.colors; BoneWeight[] weights = source.boneWeights;
        var outVertices = new List<Vector3>(); var outNormals = new List<Vector3>(); var outTangents = new List<Vector4>(); var outUv = new List<Vector2>(); var outWeights = new List<BoneWeight>();
        var sourceIndices = new List<int>(); var submeshIndices = new List<int[]>(); int triangle = 0;
        var flatVertices = new Dictionary<int, int>();
        var colorTexels = new Dictionary<Color, Vector2>();
        for (int sub = 0; sub < source.subMeshCount; sub++)
        {
            int[] indices = source.GetTriangles(sub); var output = new List<int>();
            bool useAtlas = sub < bake.Length && bake[sub];
            Material material = useAtlas ? materialsForMesh[sub] : null;
            bool shareFlatVertices = material && material.shader.name == "Standard" &&
                material.mainTextureScale.Equals(Vector2.one) && material.mainTextureOffset.Equals(Vector2.zero) &&
                !Array.Exists(material.GetTexturePropertyNames(), name => name != "_MainTex" && material.GetTexture(name));
            for (int t = 0; t < indices.Length; t += 3, triangle++)
            {
                int x = triangle % tiles * tile, y = triangle / tiles * tile;
                // A solid atlas tile has the same color throughout. Its triangles can share one texel.
                bool flat = shareFlatVertices && normals.Length == vertices.Length &&
                    colors[indices[t]].Equals(colors[indices[t + 1]]) && colors[indices[t]].Equals(colors[indices[t + 2]]);
                Vector2 flatTexel = Vector2.zero;
                if (flat && !colorTexels.TryGetValue(colors[indices[t]], out flatTexel))
                {
                    flatTexel = new Vector2((x + 3.5f) / size, (y + 3.5f) / size);
                    colorTexels.Add(colors[indices[t]], flatTexel);
                }
                if (useAtlas)
                    for (int py = 0; py < tile; py++) for (int px = 0; px < tile; px++)
                    {
                        float b = Mathf.Clamp01((px - 1f) / 5), c = Mathf.Clamp01((py - 1f) / 5); if (b + c > 1) { float sum = b + c; b /= sum; c /= sum; }
                        pixels[(y + py) * size + x + px] = colors[indices[t]] * (1 - b - c) + colors[indices[t + 1]] * b + colors[indices[t + 2]] * c;
                    }
                for (int corner = 0; corner < 3; corner++)
                {
                    int original = indices[t + corner];
                    if (flat && flatVertices.TryGetValue(original, out int previous))
                    {
                        output.Add(previous);
                        continue;
                    }
                    if (flat) flatVertices.Add(original, outVertices.Count);
                    output.Add(outVertices.Count); sourceIndices.Add(original); outVertices.Add(vertices[original]);
                    if (normals.Length == vertices.Length) outNormals.Add(normals[original]);
                    if (tangents.Length == vertices.Length) outTangents.Add(tangents[original]);
                    if (weights.Length == vertices.Length) outWeights.Add(weights[original]);
                    if (flat) outUv.Add(flatTexel);
                    else outUv.Add(useAtlas ? new Vector2((x + (corner == 1 ? 6.5f : 1.5f)) / size, (y + (corner == 2 ? 6.5f : 1.5f)) / size) : uv.Length == vertices.Length ? uv[original] : Vector2.zero);
                }
            }
            submeshIndices.Add(output.ToArray());
        }
        Mesh mesh = new Mesh();
        mesh.name = source.name + " Standard vertex bake"; mesh.indexFormat = outVertices.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.SetVertices(outVertices); mesh.SetUVs(0, outUv); if (outNormals.Count > 0) mesh.SetNormals(outNormals); if (outTangents.Count > 0) mesh.SetTangents(outTangents);
        mesh.subMeshCount = source.subMeshCount; for (int sub = 0; sub < submeshIndices.Count; sub++) mesh.SetTriangles(submeshIndices[sub], sub);
        if (outWeights.Count > 0) { mesh.boneWeights = outWeights.ToArray(); mesh.bindposes = source.bindposes; }
        for (int shape = 0; shape < source.blendShapeCount; shape++)
            for (int frame = 0; frame < source.GetBlendShapeFrameCount(shape); frame++)
            {
                var dv = new Vector3[source.vertexCount]; var dn = new Vector3[source.vertexCount]; var dt = new Vector3[source.vertexCount]; source.GetBlendShapeFrameVertices(shape, frame, dv, dn, dt);
                var bv = new Vector3[sourceIndices.Count]; var bn = new Vector3[sourceIndices.Count]; var bt = new Vector3[sourceIndices.Count];
                for (int i = 0; i < sourceIndices.Count; i++) { bv[i] = dv[sourceIndices[i]]; bn[i] = dn[sourceIndices[i]]; bt[i] = dt[sourceIndices[i]]; }
                mesh.AddBlendShapeFrame(source.GetBlendShapeName(shape), source.GetBlendShapeFrameWeight(shape, frame), bv, bn, bt);
            }
        if (outNormals.Count == 0) mesh.RecalculateNormals(); mesh.RecalculateBounds();
        atlas.SetPixels32(pixels); atlas.Apply(false, false);
        if (bake.Length == 1 && bake[0])
            CompactColorAtlas(mesh, atlas, materialsForMesh[0]);
        AssetDatabase.CreateAsset(mesh, meshPath); AssetDatabase.CreateAsset(atlas, texPath); return mesh;
    }

    private static void CompactColorAtlas(Mesh mesh, Texture2D atlas, Material material)
    {
        if (mesh.subMeshCount != 1 || mesh.blendShapeCount != 0 || atlas.mipmapCount != 1 ||
            material.shader.name != "Standard" || material.shaderKeywords.Length != 0 ||
            !material.mainTextureScale.Equals(Vector2.one) || !material.mainTextureOffset.Equals(Vector2.zero) ||
            Array.Exists(material.GetTexturePropertyNames(), name => name != "_MainTex" && material.GetTexture(name)))
            return;

        // The plain Standard material uses the mesh normals but never samples a tangent-space map.
        mesh.tangents = Array.Empty<Vector4>();
        const int tile = 8;
        int width = atlas.width, columns = width / tile;
        var uv = mesh.uv;
        var cells = new Dictionary<int, int>();
        var oldCell = new int[uv.Length];
        for (int i = 0; i < uv.Length; i++)
        {
            int cell = (int)(uv[i].x * width) / tile + columns * ((int)(uv[i].y * atlas.height) / tile);
            oldCell[i] = cell;
            if (!cells.ContainsKey(cell)) cells.Add(cell, cells.Count);
        }
        int newColumns = Mathf.CeilToInt(Mathf.Sqrt(cells.Count)), size = newColumns * tile;
        if (size >= width || width != atlas.height) return;
        var triangles = mesh.triangles;
        for (int i = 0; i < triangles.Length; i += 3)
            if (oldCell[triangles[i]] != oldCell[triangles[i + 1]] || oldCell[triangles[i]] != oldCell[triangles[i + 2]])
                return;

        var pixels = atlas.GetPixels32();
        var packed = new Color32[size * size];
        foreach (var cell in cells)
        {
            int src = cell.Key / columns * tile * width + cell.Key % columns * tile;
            int dst = cell.Value / newColumns * tile * size + cell.Value % newColumns * tile;
            for (int row = 0; row < tile; row++)
                Array.Copy(pixels, src + row * width, packed, dst + row * size, tile);
        }
        for (int i = 0; i < uv.Length; i++)
        {
            int src = oldCell[i], dst = cells[src];
            var shift = new Vector2(dst % newColumns - src % columns, dst / newColumns - src / columns) * tile;
            uv[i] = (uv[i] * width + shift) / size;
        }
        if (!atlas.Reinitialize(size, size)) throw new InvalidOperationException("Could not resize " + atlas.name);
        atlas.SetPixels32(packed);
        atlas.Apply(false, false);
        mesh.uv = uv;
    }
    private static Mesh ReadableCopy(Mesh source)
    {
        string guid; long localId; AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source, out guid, out localId);
        string path = Folder + "/Meshes/Readable_" + guid + "_" + localId + ".asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (mesh != null) return mesh;
        mesh = new Mesh(); mesh.name = source.name; mesh.indexFormat = source.indexFormat;
        using (var dataArray = MeshUtility.AcquireReadOnlyMeshData(source))
        {
            var data = dataArray[0]; int count = data.vertexCount;
            using (var values = new NativeArray<Vector3>(count, Allocator.Temp)) { data.GetVertices(values); mesh.vertices = values.ToArray(); }
            if (data.HasVertexAttribute(VertexAttribute.Normal)) using (var values = new NativeArray<Vector3>(count, Allocator.Temp)) { data.GetNormals(values); mesh.normals = values.ToArray(); }
            if (data.HasVertexAttribute(VertexAttribute.Tangent)) using (var values = new NativeArray<Vector4>(count, Allocator.Temp)) { data.GetTangents(values); mesh.tangents = values.ToArray(); }
            if (data.HasVertexAttribute(VertexAttribute.Color)) using (var values = new NativeArray<Color>(count, Allocator.Temp)) { data.GetColors(values); mesh.colors = values.ToArray(); }
            if (data.HasVertexAttribute(VertexAttribute.TexCoord0)) using (var values = new NativeArray<Vector2>(count, Allocator.Temp)) { data.GetUVs(0, values); mesh.uv = values.ToArray(); }
            mesh.subMeshCount = data.subMeshCount;
            for (int sub = 0; sub < data.subMeshCount; sub++)
                using (var values = new NativeArray<int>(data.GetSubMesh(sub).indexCount, Allocator.Temp)) { data.GetIndices(values, sub); mesh.SetIndices(values.ToArray(), data.GetSubMesh(sub).topology, sub); }
        }
        mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh, path); return mesh;
    }
}
