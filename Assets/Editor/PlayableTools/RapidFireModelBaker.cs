#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RapidFire.Editor
{
    public static class RapidFireModelBaker
    {
        private const string Source = "Assets/Playable/Models/";
        private const string Target = "Assets/Playable/Generated/";
        [Serializable] private class Model { public MaterialData[] materials; public Part[] parts; }
        [Serializable] private class MaterialData { public string name; public string texture; public float[] color; }
        [Serializable] private class Part { public string name; public int material; public float[] vertices; public float[] uv; public int[] triangles; }

        public static GameObject Bake(string name, float size, bool lengthAxis)
        {
            EnsureFolder("Assets/Playable", "Generated");
            string prefabPath = Target + name + ".prefab";
            GameObject cached = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (cached != null) return cached;
            TextAsset input = AssetDatabase.LoadAssetAtPath<TextAsset>(Source + name + ".json");
            if (input == null) throw new InvalidOperationException("Missing prepared model: " + name);
            Model model = JsonUtility.FromJson<Model>(input.text);
            Vector3 min = Vector3.one * float.MaxValue;
            Vector3 max = Vector3.one * float.MinValue;
            foreach (Part part in model.parts)
                for (int i = 0; i < part.vertices.Length; i += 3)
                {
                    Vector3 p = new Vector3(part.vertices[i], part.vertices[i + 1], part.vertices[i + 2]);
                    min = Vector3.Min(min, p); max = Vector3.Max(max, p);
                }
            float extent = lengthAxis ? max.z - min.z : max.y - min.y;
            if (extent <= 0f) throw new InvalidOperationException("Empty mesh extent: " + name);
            float scale = size / extent;
            Vector3 origin = (min + max) * 0.5f;
            if (!lengthAxis && name == "Drowned") origin.y = min.y;
            GameObject root = new GameObject(name);
            try
            {
                for (int m = 0; m < model.materials.Length; m++)
                {
                    List<Vector3> vertices = new List<Vector3>();
                    List<Vector2> uv = new List<Vector2>();
                    List<int> triangles = new List<int>();
                    foreach (Part part in model.parts)
                    {
                        if (part.material != m) continue;
                        int start = vertices.Count;
                        for (int i = 0; i < part.vertices.Length; i += 3)
                            vertices.Add((new Vector3(part.vertices[i], part.vertices[i + 1], part.vertices[i + 2]) - origin) * scale);
                        for (int i = 0; i < part.uv.Length; i += 2) uv.Add(new Vector2(part.uv[i], part.uv[i + 1]));
                        foreach (int index in part.triangles) triangles.Add(start + index);
                    }
                    if (vertices.Count == 0) continue;
                    string meshPath = Target + name + "_" + m + ".asset";
                    Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
                    if (mesh == null)
                    {
                        mesh = new Mesh { name = name + "_" + m };
                        mesh.SetVertices(vertices); mesh.SetUVs(0, uv); mesh.SetTriangles(triangles, 0);
                        mesh.RecalculateNormals(); mesh.RecalculateBounds();
                        AssetDatabase.CreateAsset(mesh, meshPath);
                    }
                    string matPath = Target + model.materials[m].name + ".mat";
                    Material material = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                    if (material == null)
                    {
                        Shader shader = Shader.Find("Playable/BlockUnlit");
                        if (shader == null) throw new InvalidOperationException("BlockUnlit shader unavailable");
                        material = new Material(shader);
                        string texturePath = Source + model.materials[m].texture;
                        TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
                        if (importer != null)
                        {
                            importer.filterMode = FilterMode.Point;
                            importer.mipmapEnabled = false;
                            importer.maxTextureSize = 512;
                            importer.textureCompression = TextureImporterCompression.Uncompressed;
                            importer.SaveAndReimport();
                        }
                        material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
                        float[] c = model.materials[m].color;
                        material.color = new Color(c[0], c[1], c[2], c[3]);
                        AssetDatabase.CreateAsset(material, matPath);
                    }
                    GameObject partObject = new GameObject("Mesh_" + m);
                    partObject.transform.SetParent(root.transform, false);
                    partObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                    MeshRenderer renderer = partObject.AddComponent<MeshRenderer>();
                    renderer.sharedMaterial = material;
                    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    renderer.receiveShadows = false;
                }
                return PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
        public static GameObject BakeDrowned()
        {
            const string path = Target + "DrownedStreet.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            // The source atlas is shared by rigid voxel limbs. Rebuild the rest pose
            // because the supplied FBX bind transforms separate the pieces.
            Material skin = AssetDatabase.LoadAssetAtPath<Material>(Target + "Drowned_Material_0.mat");
            Material layer = AssetDatabase.LoadAssetAtPath<Material>(Target + "Drowned_Material_1.mat");
            GameObject root = new GameObject("DrownedStreet");
            try
            {
                DrownedPart(root.transform, "Head", new Vector3(0f, 1.78f, 0f), Vector3.zero,
                    new Vector3(0.54f, 0.54f, 0.54f), 0, 0, 8, 8, 8, skin, layer);
                DrownedPart(root.transform, "Torso", new Vector3(0f, 1.13f, 0f), Vector3.zero,
                    new Vector3(0.55f, 0.76f, 0.30f), 16, 16, 8, 12, 4, skin, layer);
                DrownedPart(root.transform, "LeftArm", new Vector3(-0.43f, 1.45f, 0f), new Vector3(0f, -0.30f, 0f),
                    new Vector3(0.26f, 0.73f, 0.29f), 40, 16, 4, 12, 4, skin, layer);
                DrownedPart(root.transform, "RightArm", new Vector3(0.43f, 1.45f, 0f), new Vector3(0f, -0.30f, 0f),
                    new Vector3(0.26f, 0.73f, 0.29f), 32, 48, 4, 12, 4, skin, layer);
                DrownedPart(root.transform, "LeftLeg", new Vector3(-0.145f, 0.76f, 0f), new Vector3(0f, -0.375f, 0f),
                    new Vector3(0.26f, 0.74f, 0.29f), 16, 48, 4, 12, 4, skin, layer);
                DrownedPart(root.transform, "RightLeg", new Vector3(0.145f, 0.76f, 0f), new Vector3(0f, -0.375f, 0f),
                    new Vector3(0.26f, 0.74f, 0.29f), 0, 16, 4, 12, 4, skin, layer);

                root.transform.Find("LeftArm").localEulerAngles = new Vector3(-66f, 0f, 3f);
                root.transform.Find("RightArm").localEulerAngles = new Vector3(-66f, 0f, -3f);
                return PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        private static void DrownedPart(Transform root, string name, Vector3 pivot, Vector3 center, Vector3 size,
            int u, int v, int width, int height, int depth, Material skin, Material layer)
        {
            GameObject part = new GameObject(name);
            part.transform.SetParent(root, false);
            part.transform.localPosition = pivot;
            string meshPath = Target + "DrownedStreet_" + name + ".asset";
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (mesh == null)
            {
                var vertices = new List<Vector3>(48);
                var uv = new List<Vector2>(48);
                var baseTriangles = new List<int>(36);
                var layerTriangles = new List<int>(36);
                AtlasBox(vertices, uv, baseTriangles, center, size, u, v, width, height, depth);
                AtlasBox(vertices, uv, layerTriangles, center, size + Vector3.one * 0.025f, u, v, width, height, depth);
                mesh = new Mesh { name = "Drowned " + name, subMeshCount = 2 };
                mesh.SetVertices(vertices);
                mesh.SetUVs(0, uv);
                mesh.SetTriangles(baseTriangles, 0);
                mesh.SetTriangles(layerTriangles, 1);
                mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh, meshPath);
            }
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = new[] { skin, layer };
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private static void AtlasBox(List<Vector3> vertices, List<Vector2> uv, List<int> triangles,
            Vector3 center, Vector3 size, int u, int v, int w, int h, int d)
        {
            Vector3 lo = center - size * 0.5f;
            Vector3 hi = center + size * 0.5f;
            Vector3 a = new Vector3(lo.x, lo.y, lo.z), b = new Vector3(hi.x, lo.y, lo.z);
            Vector3 c = new Vector3(hi.x, hi.y, lo.z), e = new Vector3(lo.x, hi.y, lo.z);
            Vector3 f = new Vector3(lo.x, lo.y, hi.z), g = new Vector3(hi.x, lo.y, hi.z);
            Vector3 j = new Vector3(hi.x, hi.y, hi.z), k = new Vector3(lo.x, hi.y, hi.z);
            AtlasFace(vertices, uv, triangles, g, f, k, j, u + d, v + d, w, h);
            AtlasFace(vertices, uv, triangles, a, b, c, e, u + 2 * d + w, v + d, w, h);
            AtlasFace(vertices, uv, triangles, f, a, e, k, u + d + w, v + d, d, h);
            AtlasFace(vertices, uv, triangles, b, g, j, c, u, v + d, d, h);
            AtlasFace(vertices, uv, triangles, e, c, j, k, u + d, v, w, d);
            AtlasFace(vertices, uv, triangles, f, g, b, a, u + d + w, v, w, d);
        }

        private static void AtlasFace(List<Vector3> vertices, List<Vector2> uv, List<int> triangles,
            Vector3 a, Vector3 b, Vector3 c, Vector3 d, int x, int y, int w, int h)
        {
            int start = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            const float pixel = 1f / 64f;
            float left = (x + 0.02f) * pixel, right = (x + w - 0.02f) * pixel;
            // The supplied Drowned atlases are vertically flipped relative to the standard skin layout.
            float top = (y + 0.02f) * pixel, bottom = (y + h - 0.02f) * pixel;
            uv.Add(new Vector2(left, bottom)); uv.Add(new Vector2(right, bottom));
            uv.Add(new Vector2(right, top)); uv.Add(new Vector2(left, top));
            triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
            triangles.Add(start); triangles.Add(start + 2); triangles.Add(start + 3);
        }


        public static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + child)) AssetDatabase.CreateFolder(parent, child);
        }
    }
}
#endif
