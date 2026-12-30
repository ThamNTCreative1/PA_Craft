#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MissingBlock.EditorTools
{
    /// One-click setup for the chest effects (treasure diamond + fireworks, empty-chest cobwebs/dust).
    /// Menu: Tools ▸ Missing Block ▸ Setup Chest FX. Safe to run again.
    public static class MissingBlockSetup
    {
        const string Root = "Assets/MissingBlock/";
        const string FxTex = Root + "Textures/FX/fx_atlas.png";
        const string Atlas = "Assets/Outsources/MapMaterials/terrain_atlas.png";

        [MenuItem("Tools/Missing Block/Setup Chest FX")]
        public static void Setup()
        {
            // --- texture
            var ti = AssetImporter.GetAtPath(FxTex) as TextureImporter;
            if (ti == null) { Debug.LogError("Missing " + FxTex); return; }
            ti.textureType = TextureImporterType.Default; ti.alphaIsTransparency = false; ti.mipmapEnabled = false;   // premultiplied texture: keep RGB where alpha = 0
           
            ti.filterMode = FilterMode.Bilinear; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.wrapMode = TextureWrapMode.Clamp;
            ti.SaveAndReimport();
            var fxTex = AssetDatabase.LoadAssetAtPath<Texture2D>(FxTex);

            // --- materials (URP Simple Lit — already used everywhere, safe in Luna)
            var add = FxMaterial("MB_FX_Add", fxTex, true);
            var alpha = CutoutMaterial("MB_FX_Alpha", fxTex);

            // --- quad meshes, one per tile of the 4x4 FX atlas
            var quads = new Mesh[16];
            for (int i = 0; i < 16; i++) quads[i] = Quad("MB_FXQuad_" + i, i);

            // --- diamond block mesh + glowing material
            var dm = DiamondMesh();
            var dMat = LoadOrCreateMat(Root + "Materials/MB_Diamond.mat");
            var atlasTex = AssetDatabase.LoadAssetAtPath<Texture2D>(Atlas);
            dMat.SetTexture("_BaseMap", atlasTex); dMat.SetColor("_BaseColor", new Color(1.6f, 1.6f, 1.6f, 1f));   // extra bright = "glowing"
            NoSpec(dMat); EditorUtility.SetDirty(dMat);

            // --- remove Simple Lit's default grey specular from every material of the playable
            foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets/MissingBlock/Materials", "Assets/Outsources/MapMaterials" }))
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                if (mat != null && mat.shader != null && mat.shader.name.Contains("Simple Lit")) { NoSpec(mat); EditorUtility.SetDirty(mat); }
            }

            // --- scene objects
            var flow = Object.FindObjectOfType<GameFlow>();
            if (flow == null) { Debug.LogError("GameFlow not found in the open scene"); return; }

            var fxGo = GameObject.Find("TreasureFX");
            if (fxGo == null) fxGo = new GameObject("TreasureFX");
            var fx = fxGo.GetComponent<MBTreasureFX>(); if (fx == null) fx = fxGo.AddComponent<MBTreasureFX>();
            fx.cam = flow.player.cam; fx.quads = quads; fx.additive = add; fx.alpha = alpha;
            var d = fxGo.transform.Find("Diamond");
            if (d == null) { d = new GameObject("Diamond").transform; d.SetParent(fxGo.transform, false); d.gameObject.AddComponent<MeshFilter>(); d.gameObject.AddComponent<MeshRenderer>(); }
            d.GetComponent<MeshFilter>().sharedMesh = dm;
            var dr = d.GetComponent<MeshRenderer>(); dr.sharedMaterial = dMat; dr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; dr.receiveShadows = false;
            d.gameObject.SetActive(false);
            fx.diamond = d;
            flow.fx = fx;

            // cobwebs inside each chest (shown only when the chest is empty)
            foreach (var c in flow.chests)
            {
                var old = c.transform.Find("EmptyDecor"); if (old != null) Object.DestroyImmediate(old.gameObject);
                var decor = new GameObject("EmptyDecor").transform; decor.SetParent(c.transform, false);
                // webs stretched across the back corners of the open chest (visible from the player's height)
                Vector3[] pos = { new Vector3(-0.72f, 0.66f, 0.28f), new Vector3(0.72f, 0.66f, 0.28f), new Vector3(0f, 0.6f, 0.3f) };
                float[] size = { 0.5f, 0.5f, 0.38f };
                for (int k = 0; k < pos.Length; k++)
                {
                    var q = new GameObject("Cobweb").transform; q.SetParent(decor, false);
                    q.localPosition = pos[k];
                    q.localRotation = Quaternion.Euler(0, 0, k == 1 ? 90f : 0f);
                    q.localScale = Vector3.one * size[k];
                    q.gameObject.AddComponent<MeshFilter>().sharedMesh = quads[MBTreasureFX.Cobweb];
                    var r = q.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = alpha; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
                decor.gameObject.SetActive(false);
                c.emptyDecor = decor.gameObject;
                EditorUtility.SetDirty(c);
            }

            // easier opening: bigger reach, aim assist, relaxed taps
            flow.player.interactRange = 8f; flow.player.aimRadius = 0.22f; flow.player.chests = flow.chests;
            if (flow.input != null) { flow.input.tapMaxPixels = 70f; flow.input.tapMaxTime = 0.6f; EditorUtility.SetDirty(flow.input); }

            // remove the old inventory panel if it is still in the scene
            if (flow.canvas != null)
            {
                var ui = flow.canvas.transform.Find("ChestUI"); if (ui != null) Object.DestroyImmediate(ui.gameObject);
                foreach (var m in flow.canvas.GetComponents<MonoBehaviour>()) if (m != null && m.GetType().Name == "ChestUI") Object.DestroyImmediate(m);
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(flow.canvas.gameObject);
            }

            EditorUtility.SetDirty(fx); EditorUtility.SetDirty(flow); EditorUtility.SetDirty(flow.player);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);
            EditorSceneManager.SaveOpenScenes();

            // the inventory panel script is no longer used
            if (AssetDatabase.LoadAssetAtPath<MonoScript>(Root + "Scripts/ChestUI.cs") != null) AssetDatabase.DeleteAsset(Root + "Scripts/ChestUI.cs");
            Debug.Log("[MissingBlock] Chest FX setup done.");
        }

        static Material LoadOrCreateMat(string path)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Simple Lit")); AssetDatabase.CreateAsset(m, path); }
            m.shader = Shader.Find("Universal Render Pipeline/Simple Lit");
            return m;
        }

        static void NoSpec(Material m)
        {
            if (m.HasProperty("_SpecColor")) m.SetColor("_SpecColor", new Color(0, 0, 0, 0));   // Simple Lit adds specular even with smoothness 0 → washed-out look
            m.SetFloat("_Smoothness", 0); m.SetFloat("_SpecularHighlights", 0); m.SetFloat("_EnvironmentReflections", 0); m.SetFloat("_ReceiveShadows", 0);
            m.EnableKeyword("_RECEIVE_SHADOWS_OFF"); m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF"); m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
        }

        /// Additive glow: transparent Simple Lit, URP "Additive" (One, One). Texture RGB is already multiplied by brightness.
        static Material FxMaterial(string name, Texture2D tex, bool additive)
        {
            var m = LoadOrCreateMat(Root + "Materials/" + name + ".mat");
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", new Color(1.4f, 1.4f, 1.4f, 1f));
            m.DisableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black);
            m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 2);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.Zero);
            if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON"); m.DisableKeyword("_ALPHABLEND_ON"); m.DisableKeyword("_ALPHAMODULATE_ON");
            m.SetFloat("_ZWrite", 0); m.SetFloat("_Cull", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = 3100;
            NoSpec(m);
            EditorUtility.SetDirty(m);
            return m;
        }

        /// Confetti, dust and cobwebs: alpha-clipped (same technique as the map's grass/flowers — reliable, no halo).
        static Material CutoutMaterial(string name, Texture2D tex)
        {
            var m = LoadOrCreateMat(Root + "Materials/" + name + ".mat");
            m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", new Color(1.15f, 1.15f, 1.15f, 1f));
            m.DisableKeyword("_EMISSION");
            m.SetFloat("_Surface", 0); m.SetFloat("_Blend", 0);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.Zero);
            m.SetFloat("_ZWrite", 1); m.SetFloat("_Cull", 0);
            m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.DisableKeyword("_ALPHAPREMULTIPLY_ON"); m.DisableKeyword("_ALPHABLEND_ON");
            m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", 0.35f); m.EnableKeyword("_ALPHATEST_ON");
            m.SetOverrideTag("RenderType", "TransparentCutout");
            m.renderQueue = 2450;
            NoSpec(m);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Mesh Quad(string name, int tile)
        {
            string path = Root + "Meshes/" + name + ".asset";
            var m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool isNew = m == null; if (isNew) m = new Mesh();
            m.Clear(); m.name = name;
            float u0 = (tile % 4) / 4f, v1 = 1f - (tile / 4) / 4f, u1 = u0 + 0.25f, v0 = v1 - 0.25f;
            const float e = 0.002f;
            m.vertices = new[] { new Vector3(-0.5f, -0.5f, 0), new Vector3(-0.5f, 0.5f, 0), new Vector3(0.5f, 0.5f, 0), new Vector3(0.5f, -0.5f, 0) };
            m.uv = new[] { new Vector2(u0 + e, v0 + e), new Vector2(u0 + e, v1 - e), new Vector2(u1 - e, v1 - e), new Vector2(u1 - e, v0 + e) };
            m.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            m.RecalculateBounds();
            if (isNew) AssetDatabase.CreateAsset(m, path); else EditorUtility.SetDirty(m);
            return m;
        }

        static Mesh DiamondMesh()
        {
            string path = Root + "Meshes/MB_DiamondBlock.asset";
            var mb = new VoxelUtil.MeshBuilder();
            var t = VoxelUtil.DiamondBlock;
            mb.AddBlock(new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(0.5f, 0.5f, 0.5f), t, t, t, t);
            var src = mb.ToMesh("MB_DiamondBlock");
            var m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (m == null) { AssetDatabase.CreateAsset(src, path); return src; }
            m.Clear(); m.vertices = src.vertices; m.uv = src.uv; m.normals = src.normals; m.triangles = src.triangles; m.RecalculateBounds();
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
#endif
