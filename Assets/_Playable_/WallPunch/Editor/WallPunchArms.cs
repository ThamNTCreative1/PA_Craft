using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WallPunch.EditorTools
{
    /// <summary>
    /// Minecraft-style first-person arms: a 4×12×4 px box UV-mapped on the classic 64×64 skin layout
    /// (right arm at x 40..56, y 16..32), lying along +Z (shoulder at -Z, fist at +Z), outer side +X.
    /// Textures: Art/Textures/arm_steve.png (Steve) and arm_&lt;block&gt;.png (block gauntlets for the shop).
    /// </summary>
    public static class WallPunchArms
    {
        public const string Root = "Assets/_Playable_/WallPunch";
        public const float Pixel = 0.036f; // metres per skin pixel → arm 0.144 × 0.432 m

        public static readonly string[] Gauntlets = { "diamond", "emerald", "gold", "obsidian" };
        public static readonly string[] IconSkins = { "steve", "diamond", "emerald", "gold", "obsidian" };

        /// <summary>Right arm mesh, pivot at the arm centre.</summary>
        public static Mesh BuildRightArm()
        {
            float hw = 2f * Pixel, hl = 6f * Pixel;
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var uv = new List<Vector2>();
            var t = new List<int>();
            // skin rects (x, y, w, h) in pixels; vDir = skin "down" (toward the hand) for side faces
            Face(v, n, uv, t, new Vector3(0, hw, 0), Vector3.up, -Vector3.right, Vector3.forward, hw, hl, 44, 20, 4, 12);    // front → top
            Face(v, n, uv, t, new Vector3(hw, 0, 0), Vector3.right, Vector3.up, Vector3.forward, hw, hl, 40, 20, 4, 12);     // outer side
            Face(v, n, uv, t, new Vector3(-hw, 0, 0), -Vector3.right, -Vector3.up, Vector3.forward, hw, hl, 48, 20, 4, 12);  // inner side
            Face(v, n, uv, t, new Vector3(0, -hw, 0), -Vector3.up, Vector3.right, Vector3.forward, hw, hl, 52, 20, 4, 12);   // back → bottom
            Face(v, n, uv, t, new Vector3(0, 0, -hl), -Vector3.forward, -Vector3.right, Vector3.up, hw, hw, 44, 16, 4, 4);   // shoulder end
            Face(v, n, uv, t, new Vector3(0, 0, hl), Vector3.forward, -Vector3.right, -Vector3.up, hw, hw, 48, 16, 4, 4);    // fist end
            var m = new Mesh();
            m.vertices = v.ToArray();
            m.normals = n.ToArray();
            m.uv = uv.ToArray();
            m.triangles = t.ToArray();
            m.RecalculateBounds();
            return m;
        }

        private static void Face(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> t,
            Vector3 c, Vector3 normal, Vector3 uDir, Vector3 vDir, float hu, float hv, int px, int py, int pw, int ph)
        {
            int s = v.Count;
            // (u,v) corners: (0,0) (1,0) (1,1) (0,1); skin y grows downward, Unity v grows upward
            Vector2[] k = { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
            for (int i = 0; i < 4; i++)
            {
                v.Add(c + uDir * (k[i].x * 2f - 1f) * hu + vDir * (k[i].y * 2f - 1f) * hv);
                n.Add(normal);
                float sx = px + k[i].x * pw, sy = py + k[i].y * ph;
                uv.Add(new Vector2(sx / 64f, 1f - sy / 64f));
            }

            // front faces: cross(b-a, c-a) points outward
            Vector3 cr = Vector3.Cross(v[s + 1] - v[s], v[s + 2] - v[s]);
            if (Vector3.Dot(cr, normal) > 0f)
            {
                t.Add(s); t.Add(s + 1); t.Add(s + 2);
                t.Add(s); t.Add(s + 2); t.Add(s + 3);
            }
            else
            {
                t.Add(s); t.Add(s + 2); t.Add(s + 1);
                t.Add(s); t.Add(s + 3); t.Add(s + 2);
            }
        }

        /// <summary>Saves Arm_R / Arm_L meshes and the arm materials; returns (R, L, steveMat, diamondMat).</summary>
        public static void Ensure(out Mesh right, out Mesh left, out Material steve, out Material diamond)
        {
            foreach (var name in new[] { "arm_steve" })
                Pixelated(Root + "/Art/Textures/" + name + ".png");
            foreach (var g in Gauntlets)
                Pixelated(Root + "/Art/Textures/arm_" + g + ".png");
            right = SaveMesh(BuildRightArm(), "Arm_R");
            left = SaveMesh(Mirror(right), "Arm_L");
            steve = Mat("M_Arm_Steve", Root + "/Art/Textures/arm_steve.png");
            diamond = Mat("M_Arm_Diamond", Root + "/Art/Textures/arm_diamond.png");
        }

        public static void Pixelated(string path)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) { Debug.LogWarning("[WallPunch] missing " + path); return; }
            ti.textureType = TextureImporterType.Default;
            ti.filterMode = FilterMode.Point;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 64;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }

        private static Material Mat(string name, string texPath)
        {
            string path = Root + "/Materials/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Legacy Shaders/Diffuse"));
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.shader = Shader.Find("Legacy Shaders/Diffuse");
            mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            mat.color = Color.white;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Mesh Mirror(Mesh src)
        {
            var m = new Mesh();
            var v = src.vertices;
            var n = src.normals;
            for (int i = 0; i < v.Length; i++)
            {
                v[i].x = -v[i].x;
                n[i].x = -n[i].x;
            }

            var t = src.triangles;
            for (int i = 0; i < t.Length; i += 3)
            {
                int tmp = t[i + 1];
                t[i + 1] = t[i + 2];
                t[i + 2] = tmp;
            }

            m.vertices = v;
            m.normals = n;
            m.uv = src.uv;
            m.triangles = t;
            m.RecalculateBounds();
            return m;
        }

        private static Mesh SaveMesh(Mesh m, string name)
        {
            string path = Root + "/Meshes/" + name + ".asset";
            m.name = name;
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(m, existing);
                existing.name = name;
                EditorUtility.SetDirty(existing);
                return existing;
            }

            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        // ------------------------------------------------------------------ shop icons

        /// <summary>Renders an arm (with the given texture) to a transparent PNG for the shop cards.</summary>
        public static void RenderIcon(Mesh arm, Texture2D tex, string outPath, int size)
        {
            var go = new GameObject("IconArm");
            go.hideFlags = HideFlags.HideAndDontSave;
            var mat = new Material(Shader.Find("Unlit/Texture"));
            mat.mainTexture = tex;
            go.AddComponent<MeshFilter>().sharedMesh = arm;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            go.transform.position = new Vector3(1000f, 1000f, 1000f);
            // fist toward the upper right, showing the top and outer side like the reference hand icons
            go.transform.rotation = Quaternion.LookRotation(new Vector3(0.62f, 0.62f, -0.25f).normalized, new Vector3(-0.3f, 0.3f, -1f).normalized);

            var camGo = new GameObject("IconCam");
            camGo.hideFlags = HideFlags.HideAndDontSave;
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 0.19f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.transform.position = go.transform.position + new Vector3(0, 0, -2f);
            cam.cullingMask = ~0;
            var rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var img = new Texture2D(size, size, TextureFormat.RGBA32, false);
            img.ReadPixels(new UnityEngine.Rect(0, 0, size, size), 0, 0);
            img.Apply();
            RenderTexture.active = null;
            System.IO.File.WriteAllBytes(outPath, img.EncodeToPNG());
            cam.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(img);
            Object.DestroyImmediate(camGo);
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(mat);
        }
    }
}
