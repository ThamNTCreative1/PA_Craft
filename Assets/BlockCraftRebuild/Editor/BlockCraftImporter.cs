using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace BlockCraft.EditorTools
{
    // Rebuilds the playable scene from the data extracted into BlockCraftRebuild/Data~.
    public static class BlockCraftImporter
    {
        const string Root = "Assets/BlockCraftRebuild";
        const string ScenePath = Root + "/Scenes/BlockCraft.unity";
        static JObject data;
        static Dictionary<long, Object> map;
        static List<string> log;

        static string DataDir { get { return Path.GetFullPath(Root + "/Data~"); } }

        [MenuItem("Tools/Block Craft/Rebuild Scene From Data")]
        public static void BuildMenu() { Debug.Log(Build()); }

        public static string Build()
        {
            log = new List<string>();
            map = new Dictionary<long, Object>();
            data = JObject.Parse(File.ReadAllText(DataDir + "/scene.json"));
            foreach (string d in new[] { "Materials", "Meshes", "Animations", "Fonts", "Scenes" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + d)) AssetDatabase.CreateFolder(Root, d);
            foreach (string t in new[] { "Interactive", "Teleport", "Floor", "Wall", "ResetZone" })
                if (!UnityEditorInternal.InternalEditorUtility.tags.Contains(t)) UnityEditorInternal.InternalEditorUtility.AddTag(t);

            AssetDatabase.StartAssetEditing();
            try { Textures(); Audio(); } finally { AssetDatabase.StopAssetEditing(); }
            LoadTextures();
            Meshes();
            Materials();
            Fonts();
            Animations();
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var pending = new List<KeyValuePair<Object, JObject>>();
            foreach (JObject r in data["roots"]) Create(r, null, pending);
            foreach (var p in pending)
            {
                try { Apply(p.Key, p.Value); }
                catch (Exception e) { log.Add(p.Value["type"] + " " + p.Key.name + ": " + e.Message); }
            }
            RenderSetup();
            AddThirdBox();
            var playerObject = SceneRoot("player");
            playerObject.AddComponent<SwipeLook>().playerCamera = playerObject.transform.Find("Main Camera");
            AddLunaController();
            RemoveEndcard();
            SceneRoot("music]bg").SetActive(true); // the original only started the music after the first pick
            EditorSceneManager.SaveScene(scene, ScenePath);
            return "objects " + Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length + "\n" + string.Join("\n", log.Distinct().Take(60));
        }

        // ---------- json helpers
        static float F(JToken t) { return t == null || t.Type == JTokenType.Null ? 0f : (float)t; }
        static bool B(JToken t) { return t != null && t.Type != JTokenType.Null && (t.Type == JTokenType.Boolean ? (bool)t : (float)t != 0f); }
        static int I(JToken t) { return (int)F(t); }
        static Vector2 V2(JToken t) { return new Vector2(F(t[0]), F(t[1])); }
        static Vector3 V3(JToken t) { return new Vector3(F(t[0]), F(t[1]), F(t[2])); }
        static Vector4 V4(JToken t) { return new Vector4(F(t[0]), F(t[1]), F(t[2]), F(t[3])); }
        static Color C(JToken t) { return new Color(F(t[0]), F(t[1]), F(t[2]), F(t[3])); }
        static Quaternion Q(JToken t) { return new Quaternion(F(t[0]), F(t[1]), F(t[2]), F(t[3])).normalized; }
        static T Ref<T>(JToken t) where T : Object
        {
            if (t == null || t.Type != JTokenType.Object || t["$ref"] == null) return null;
            Object o;
            return map.TryGetValue((long)t["$ref"], out o) ? o as T : null;
        }
        static string Safe(string s)
        {
            if (string.IsNullOrEmpty(s)) return "unnamed";
            return new string(s.Select(c => char.IsLetterOrDigit(c) && c < 128 || c == '_' || c == '-' ? c : '_').ToArray());
        }
        static string Find(string folder, long id)
        {
            return Directory.GetFiles(Root + "/" + folder).FirstOrDefault(f => !f.EndsWith(".meta") && Path.GetFileNameWithoutExtension(f).EndsWith("_" + id));
        }

        // ---------- assets
        static void Textures()
        {
            AssetDatabase.Refresh();
        }

        static void Audio() { }

        static void LoadTextures()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var spriteOf = new Dictionary<long, JObject>();
            foreach (JObject s in data["sprites"]) if (s["texture"].Type == JTokenType.Object) spriteOf[(long)s["texture"]["$ref"]] = s;
            foreach (JObject t in data["textures"])
            {
                long id = (long)t["id"];
                string path = Find("Textures", id);
                if (path == null) continue;
                path = path.Replace('\\', '/');
                var ti = (TextureImporter)AssetImporter.GetAtPath(path);
                int w, h;
                ti.GetSourceTextureWidthAndHeight(out w, out h);
                JObject s;
                bool sprite = spriteOf.TryGetValue(id, out s);
                ti.textureType = sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.mipmapEnabled = !sprite && I(t["mipmapCount"]) > 1;
                ti.filterMode = (FilterMode)I(t["filterMode"]);
                ti.wrapMode = (TextureWrapMode)I(t["wrapMode"]);
                ti.alphaIsTransparency = sprite;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                if (sprite)
                {
                    ti.spriteImportMode = SpriteImportMode.Single;
                    float k = w / Mathf.Max(1f, F(s["textureWidth"]));
                    ti.spritePixelsPerUnit = Mathf.Max(0.01f, F(s["pixelsPerUnit"]) * k);
                    Vector4 b = V4(s["border"]);
                    ti.spriteBorder = new Vector4(b.x * w, b.y * h, b.z * w, b.w * h);
                }
                ti.SaveAndReimport();
                map[id] = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (sprite) map[(long)s["id"]] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            map[748] = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            foreach (JObject a in data["sounds"])
            {
                string path = Find("Audio", (long)a["id"]);
                if (path != null) map[(long)a["id"]] = AssetDatabase.LoadAssetAtPath<AudioClip>(path.Replace('\\', '/'));
            }
        }

        static void Meshes()
        {
            byte[] bin = File.ReadAllBytes(DataDir + "/data.bin");
            string path = Root + "/Meshes/Meshes.asset";
            AssetDatabase.DeleteAsset(path);
            bool first = true;
            foreach (JObject m in data["meshes"])
            {
                int n = I(m["vc"]), o = I(m["v"][0]), stride = I(m["v"][1]) / n / 2;
                var pos = new Vector3[n]; var nor = new Vector3[n]; var tan = new Vector4[n]; var uv = new Vector2[n]; var uv1 = new Vector2[n];
                for (int i = 0; i < n; i++)
                {
                    int s = o + i * stride * 2;
                    Func<int, float> h = k => Mathf.HalfToFloat(BitConverter.ToUInt16(bin, s + k * 2));
                    pos[i] = new Vector3(h(0), h(1), h(2));
                    nor[i] = new Vector3(h(3), h(4), h(5));
                    tan[i] = new Vector4(h(6), h(7), h(8), h(9));
                    uv[i] = new Vector2(h(10), h(11));
                    if (stride >= 14) uv1[i] = new Vector2(h(12), h(13));
                }
                var mesh = new Mesh { name = (string)m["name"] + "_" + m["id"] };
                if (B(m["u32"]) || n > 65535) mesh.indexFormat = IndexFormat.UInt32;
                mesh.vertices = pos; mesh.normals = nor; mesh.tangents = tan; mesh.uv = uv;
                if (stride >= 14) mesh.uv2 = uv1;
                mesh.subMeshCount = ((JArray)m["sub"]).Count;
                for (int q = 0; q < mesh.subMeshCount; q++)
                {
                    int so = I(m["sub"][q][0]), len = I(m["sub"][q][1]);
                    int size = B(m["u32"]) ? 4 : 2;
                    var tri = new int[len / size];
                    for (int i = 0; i < tri.Length; i++) tri[i] = size == 4 ? BitConverter.ToInt32(bin, so + i * 4) : BitConverter.ToUInt16(bin, so + i * 2);
                    mesh.SetTriangles(tri, q);
                }
                mesh.RecalculateBounds();
                if (first) { AssetDatabase.CreateAsset(mesh, path); first = false; }
                else AssetDatabase.AddObjectToAsset(mesh, path);
                map[(long)m["id"]] = mesh;
            }
        }

        static void Materials()
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit"), unlit = Shader.Find("Universal Render Pipeline/Unlit"), particle = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            foreach (JObject m in data["materials"])
            {
                long id = (long)m["id"];
                if (id == 464) { map[id] = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat"); continue; }
                string name = (string)m["name"];
                if (name.Contains("SDF") || name.StartsWith("TextMeshPro") || name == "Default UI Material" || name == "Default-Skybox") continue;
                var f = m["floatParameters"].ToDictionary(x => (string)x["name"], x => F(x["value"]));
                var c = m["colorParameters"].ToDictionary(x => (string)x["name"], x => C(x["value"]));
                var t = m["textureParameters"].ToDictionary(x => (string)x["name"], x => Ref<Texture2D>(x["value"]));
                var v = m["vectorParameters"].ToDictionary(x => (string)x["name"], x => V4(x["value"]));
                Func<string, float, float> G = (k, d) => f.ContainsKey(k) ? f[k] : d;
                var flags = m["materialFlags"].Where(x => B(x["enabled"])).Select(x => (string)x["name"]).ToList();

                var mat = new Material(name.StartsWith("glow1") ? particle : lit) { name = name };
                if (c.ContainsKey("_Color")) mat.SetColor("_BaseColor", c["_Color"]);
                if (t.ContainsKey("_MainTex") && t["_MainTex"] != null) mat.SetTexture("_BaseMap", t["_MainTex"]);
                if (v.ContainsKey("_MainTex_ST"))
                {
                    mat.SetTextureScale("_BaseMap", new Vector2(v["_MainTex_ST"].x, v["_MainTex_ST"].y));
                    mat.SetTextureOffset("_BaseMap", new Vector2(v["_MainTex_ST"].z, v["_MainTex_ST"].w));
                }
                if (mat.shader == lit)
                {
                    mat.SetFloat("_Smoothness", G("_Glossiness", 0f));
                    mat.SetFloat("_Metallic", G("_Metallic", 0f));
                    if (flags.Contains("_SPECULARHIGHLIGHTS_OFF")) { mat.SetFloat("_SpecularHighlights", 0); mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF"); }
                    if (flags.Contains("_GLOSSYREFLECTIONS_OFF")) { mat.SetFloat("_EnvironmentReflections", 0); mat.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF"); }
                    if (flags.Contains("_EMISSION"))
                    {
                        mat.EnableKeyword("_EMISSION");
                        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                        if (c.ContainsKey("_EmissionColor")) mat.SetColor("_EmissionColor", c["_EmissionColor"]);
                        if (t.ContainsKey("_EmissionMap") && t["_EmissionMap"] != null) mat.SetTexture("_EmissionMap", t["_EmissionMap"]);
                    }
                }
                int mode = (int)G("_Mode", 0f);
                if (mode == 1)
                {
                    mat.SetFloat("_AlphaClip", 1); mat.SetFloat("_Cutoff", G("_Cutoff", 0.5f)); mat.EnableKeyword("_ALPHATEST_ON");
                    mat.SetOverrideTag("RenderType", "TransparentCutout"); mat.renderQueue = 2450;
                }
                else if (mode >= 2)
                {
                    mat.SetFloat("_Surface", 1);
                    mat.SetFloat("_Blend", mode == 4 ? 2 : 0);
                    if (mat.HasProperty("_BlendModePreserveSpecular")) mat.SetFloat("_BlendModePreserveSpecular", mode == 3 ? 1 : 0);
                    mat.SetFloat("_SrcBlend", G("_SrcBlend", 5)); mat.SetFloat("_DstBlend", G("_DstBlend", 10));
                    mat.SetFloat("_SrcBlendAlpha", 1); mat.SetFloat("_DstBlendAlpha", mode == 4 ? 1 : 10);
                    mat.SetFloat("_ZWrite", G("_ZWrite", 0));
                    mat.SetOverrideTag("RenderType", "Transparent");
                    mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    if (mode == 3)
                    {
                        mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                        mat.SetColor("_EmissionColor", new Color(0.12f, 0.12f, 0.12f)); // glass sheen
                        mat.EnableKeyword("_EMISSION");
                        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
                    }
                    mat.SetShaderPassEnabled("ShadowCaster", false);
                    mat.renderQueue = 3000;
                }
                else if (mat.shader == lit && !flags.Contains("_GLOSSYREFLECTIONS_OFF") && !flags.Contains("_EMISSION"))
                {
                    // In gamma space the built-in Standard shader reflects 22% of the environment, URP only 4%.
                    Color bc = mat.GetColor("_BaseColor");
                    bool floor = id == 31766 || id == 31782; // floor tiles sit under the room light and were nearly white
                    float k = floor ? 1f : 0.78f;
                    mat.SetColor("_BaseColor", new Color(bc.r * k, bc.g * k, bc.b * k, bc.a));
                    mat.SetColor("_EmissionColor", floor ? new Color(0.27f, 0.27f, 0.27f) : new Color(0.1f, 0.1f, 0.105f));
                    mat.EnableKeyword("_EMISSION");
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
                }
                if (name == "SimpleSky")
                {
                    // Luna draws URP/Unlit as magenta, so the sky is a black Lit material lit only by its emission.
                    mat.SetColor("_BaseColor", Color.black);
                    mat.SetColor("_EmissionColor", Color.white);
                    mat.SetTexture("_EmissionMap", mat.GetTexture("_BaseMap"));
                    mat.EnableKeyword("_EMISSION");
                    mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF"); mat.SetFloat("_SpecularHighlights", 0);
                    mat.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF"); mat.SetFloat("_EnvironmentReflections", 0);
                    mat.EnableKeyword("_RECEIVE_SHADOWS_OFF"); mat.SetFloat("_ReceiveShadows", 0);
                    mat.SetShaderPassEnabled("ShadowCaster", false);
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
                }
                if (mat.HasProperty("_Cull") && f.ContainsKey("_Cull")) mat.SetFloat("_Cull", f["_Cull"]);
                string path = Root + "/Materials/" + Safe(name) + "_" + id + ".mat";
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(mat, path);
                map[id] = mat;
            }
        }

        static void Fonts()
        {
            map[568] = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            foreach (JObject fa in data["fonts"])
            {
                string p = (string)fa["path"];
                long matId = (long)fa["material"]["$ref"], id = (long)fa["id"];
                if (!p.Contains("upheavtt"))
                {
                    var def = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
                    if (def == null) log.Add("TMP essentials missing");
                    else { map[id] = def; map[matId] = def.material; }
                    continue;
                }
                var atlas = Ref<Texture2D>(fa["m_AtlasTextures"][0]);
                var src = data["materials"].First(x => (long)x["id"] == matId);
                var mat = new Material(Shader.Find("TextMeshPro/Distance Field")) { name = "upheavtt SDF Material" };
                foreach (var x in src["floatParameters"]) if (mat.HasProperty((string)x["name"])) mat.SetFloat((string)x["name"], F(x["value"]));
                foreach (var x in src["colorParameters"]) if (mat.HasProperty((string)x["name"])) mat.SetColor((string)x["name"], C(x["value"]));
                foreach (var x in src["materialFlags"]) if (B(x["enabled"])) mat.EnableKeyword((string)x["name"]);
                mat.SetTexture("_MainTex", atlas);
                var font = ScriptableObject.CreateInstance<TMP_FontAsset>();
                font.name = "upheavtt SDF";
                string path = Root + "/Fonts/upheavtt SDF.asset";
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(font, path);
                AssetDatabase.AddObjectToAsset(mat, font);
                map[matId] = mat;
                var so = new SerializedObject(font);
                foreach (string k in new[] { "m_Version", "m_FaceInfo", "m_GlyphTable", "m_CharacterTable", "m_AtlasTextures", "m_AtlasWidth", "m_AtlasHeight", "m_AtlasPadding", "m_AtlasRenderMode", "normalStyle", "normalSpacingOffset", "boldStyle", "boldSpacing", "italicStyle", "tabSize" })
                    Set(so.FindProperty(k), fa[k], k);
                var mp = so.FindProperty("m_Material") ?? so.FindProperty("material");
                if (mp != null) mp.objectReferenceValue = mat; else log.Add("font material property missing");
                var ap = so.FindProperty("m_AtlasPopulationMode"); if (ap != null) ap.intValue = 0;
                so.ApplyModifiedPropertiesWithoutUndo();
                font.ReadFontAssetDefinition();
                EditorUtility.SetDirty(font);
                map[id] = font;
            }
        }

        static AnimationCurve Curve(JToken k)
        {
            var keys = new List<Keyframe>();
            for (int i = 0; i + 6 < ((JArray)k).Count; i += 7)
            {
                bool lc = F(k[i + 5]) == 3, rc = F(k[i + 6]) == 3;
                keys.Add(new Keyframe(F(k[i]), F(k[i + 1]), lc ? Mathf.Infinity : F(k[i + 2]), rc ? Mathf.Infinity : F(k[i + 3])));
            }
            return new AnimationCurve(keys.ToArray());
        }

        static void Animations()
        {
            foreach (JObject a in data["anims"])
            {
                var clip = new AnimationClip { name = Safe((string)a["name"]), frameRate = Mathf.Max(1, F(a["rate"])) };
                foreach (JObject c in a["curves"])
                {
                    string type = ((string)c["type"]).Split('.').Last(), prop = (string)c["prop"];
                    Type ty = type == "RectTransform" ? typeof(RectTransform) : type == "MeshRenderer" ? typeof(MeshRenderer) : typeof(Transform);
                    prop = prop.Replace("material._MainTex_ST", "material._BaseMap_ST").Replace("material._Color", "material._BaseColor");
                    AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve((string)c["path"], ty, prop), Curve(c["keys"]));
                }
                var s = AnimationUtility.GetAnimationClipSettings(clip);
                s.loopTime = B(a["loop"]);
                AnimationUtility.SetAnimationClipSettings(clip, s);
                string path = Root + "/Animations/" + clip.name + "_" + a["id"] + ".anim";
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(clip, path);
                map[(long)a["id"]] = clip;
            }
            foreach (JObject k in data["ctrls"])
            {
                string path = Root + "/Animations/" + Safe((string)k["name"]) + "_" + k["id"] + ".controller";
                AssetDatabase.DeleteAsset(path);
                var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
                foreach (var p in k["parameters"]) ctrl.AddParameter((string)p["name"], (AnimatorControllerParameterType)I(p["type"]));
                var sm = ctrl.layers[0].stateMachine;
                var src = k["layers"][0]["stateMachine"];
                var states = new Dictionary<long, AnimatorState>();
                foreach (var st in src["states"])
                {
                    var state = sm.AddState((string)st["name"]);
                    Object motion;
                    if (map.TryGetValue((long)st["motionId"], out motion)) state.motion = motion as Motion;
                    state.speed = F(st["speed"]);
                    state.writeDefaultValues = B(st["writeDefaultValues"]);
                    states[(long)st["id"]] = state;
                }
                foreach (var st in src["states"])
                    foreach (var t in st["transitions"])
                        if (states.ContainsKey((long)t["destinationStateId"])) Fill(states[(long)st["id"]].AddTransition(states[(long)t["destinationStateId"]]), t);
                foreach (var t in src["anyStateTransitions"]) Fill(sm.AddAnyStateTransition(states[(long)t["destinationStateId"]]), t);
                sm.defaultState = states[(long)src["defaultStateId"]];
                map[(long)k["id"]] = ctrl;
            }
        }

        static void Fill(AnimatorStateTransition tr, JToken t)
        {
            tr.hasExitTime = B(t["hasExitTime"]); tr.exitTime = F(t["exitTime"]); tr.duration = F(t["duration"]);
            tr.hasFixedDuration = B(t["hasFixedDuration"]); tr.offset = F(t["offset"]); tr.canTransitionToSelf = B(t["canTransitionToSelf"]);
            foreach (var c in t["conditions"]) tr.AddCondition((AnimatorConditionMode)I(c["mode"]), F(c["threshold"]), (string)c["parameter"]);
        }

        // ---------- scene
        static readonly string[] Tags = { "Untagged", "Respawn", "Finish", "EditorOnly", "MainCamera", "Player", "GameController", "Wall", "ResetZone", "Floor", "Teleport", "Interactive" };

        static Type TypeOf(string n)
        {
            string s = n.Split('.').Last();
            if (!n.Contains('.')) return Type.GetType("BlockCraft." + n + ", Assembly-CSharp");
            if (n.StartsWith("TMPro.")) return typeof(TMP_Text).Assembly.GetType(n);
            if (n.StartsWith("UnityEngine.UI.") || n.StartsWith("UnityEngine.EventSystems.")) return typeof(UnityEngine.UI.Image).Assembly.GetType(n);
            foreach (var a in new[] { typeof(Transform), typeof(Rigidbody), typeof(AudioSource), typeof(Animator), typeof(Canvas), typeof(ParticleSystem) })
            {
                var t = a.Assembly.GetType(n);
                if (t != null) return t;
            }
            return null;
        }

        static void Create(JObject g, Transform parent, List<KeyValuePair<Object, JObject>> pending)
        {
            var comps = (JArray)g["components"];
            bool rect = comps.Any(c => (string)c["type"] == "UnityEngine.RectTransform");
            var go = rect ? new GameObject((string)g["name"], typeof(RectTransform)) : new GameObject((string)g["name"]);
            go.SetActive(false);
            if (parent != null) go.transform.SetParent(parent, false);
            go.layer = I(g["layer"]);
            go.tag = Tags[I(g["tagId"])];
            if (B(g["isStatic"])) GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
            map[(long)g["id"]] = go;
            foreach (JObject c in comps)
            {
                string tn = (string)c["type"];
                var d = c["d"];
                if (tn == "UnityEngine.Transform")
                {
                    go.transform.localPosition = V3(d["position"]); go.transform.localRotation = Q(d["rotation"]); go.transform.localScale = V3(d["scale"]);
                    map[(long)c["id"]] = go.transform; continue;
                }
                if (tn == "UnityEngine.RectTransform")
                {
                    var r = (RectTransform)go.transform;
                    r.pivot = V2(d["pivot"]); r.anchorMin = V2(d["anchorMin"]); r.anchorMax = V2(d["anchorMax"]);
                    r.sizeDelta = V2(d["sizeDelta"]); r.anchoredPosition3D = V3(d["anchoredPosition3D"]);
                    r.localRotation = Q(d["rotation"]); r.localScale = V3(d["scale"]);
                    map[(long)c["id"]] = r; continue;
                }
                Type ty = TypeOf(tn);
                if (ty == null) { log.Add("no type " + tn); continue; }
                var comp = ty == typeof(BoxCollider) || ty == typeof(AudioSource) ? go.AddComponent(ty) : go.GetComponent(ty) ?? go.AddComponent(ty);
                if (comp == null) comp = go.AddComponent(ty);
                if (comp == null) { log.Add("cannot add " + tn); continue; }
                map[(long)c["id"]] = comp;
                pending.Add(new KeyValuePair<Object, JObject>(comp, c));
            }
            foreach (JObject ch in g["children"]) Create(ch, go.transform, pending);
            go.SetActive(B(g["enabled"]));
        }

        static void Apply(Object target, JObject c)
        {
            var d = c["d"] as JObject;
            if (target is Behaviour) ((Behaviour)target).enabled = B(c["enabled"]);
            if (d == null) return;
            if (target is Behaviour && d["enabled"] != null) ((Behaviour)target).enabled = B(d["enabled"]);

            if (target is MeshFilter) { ((MeshFilter)target).sharedMesh = Ref<Mesh>(d["sharedMesh"]); return; }
            if (target is ParticleSystem) { Particles((ParticleSystem)target, d); return; }
            if (target is Renderer)
            {
                var r = (Renderer)target;
                r.enabled = B(d["enabled"]);
                r.sharedMaterials = d["sharedMaterials"].Select(x => Ref<Material>(x)).ToArray();
                r.receiveShadows = B(d["receiveShadows"]); r.shadowCastingMode = (ShadowCastingMode)I(d["shadowCastingMode"]);
                r.sortingOrder = I(d["sortingOrder"]);
                var sr = r as SpriteRenderer;
                if (sr != null) { sr.sprite = Ref<Sprite>(d["sprite"]); sr.color = C(d["color"]); sr.flipX = B(d["flipX"]); sr.flipY = B(d["flipY"]); }
                var pr = r as ParticleSystemRenderer;
                if (pr != null)
                {
                    pr.renderMode = (ParticleSystemRenderMode)I(d["renderMode"]); pr.lengthScale = F(d["lengthScale"]); pr.velocityScale = F(d["velocityScale"]);
                    pr.alignment = (ParticleSystemRenderSpace)I(d["alignment"]); pr.sortMode = (ParticleSystemSortMode)I(d["sortMode"]);
                    pr.minParticleSize = F(d["minParticleSize"]); pr.maxParticleSize = F(d["maxParticleSize"]); pr.mesh = Ref<Mesh>(d["mesh"]);
                }
                return;
            }
            if (target is Light)
            {
                var l = (Light)target;
                l.type = (LightType)I(d["type"]); l.color = C(d["color"]); l.intensity = F(d["intensity"]); l.range = F(d["range"]);
                l.spotAngle = F(d["spotAngle"]); l.shadows = LightShadows.None; // realtime shadows were disabled in the playable
                return;
            }
            if (target is Camera)
            {
                var cam = (Camera)target;
                cam.clearFlags = (CameraClearFlags)I(d["clearFlags"]); cam.backgroundColor = C(d["backgroundColor"]);
                cam.orthographic = B(d["orthographic"]); cam.orthographicSize = F(d["orthographicSize"]); cam.fieldOfView = F(d["fieldOfView"]);
                cam.nearClipPlane = F(d["nearClipPlane"]); cam.farClipPlane = F(d["farClipPlane"]); cam.depth = F(d["depth"]); cam.cullingMask = I(d["cullingMask"]);
                return;
            }
            if (target is Canvas)
            {
                var cv = (Canvas)target;
                cv.renderMode = (RenderMode)I(d["renderMode"]); cv.worldCamera = Ref<Camera>(d["worldCamera"]); cv.sortingOrder = I(d["sortingOrder"]);
                cv.planeDistance = F(d["planeDistance"]); cv.pixelPerfect = B(d["pixelPerfect"]);
                return;
            }
            if (target is CanvasRenderer) return;
            if (target is Rigidbody)
            {
                var b = (Rigidbody)target;
                b.mass = F(d["mass"]); b.linearDamping = F(d["drag"]); b.angularDamping = F(d["angularDrag"]); b.useGravity = B(d["useGravity"]); b.isKinematic = B(d["isKinematic"]);
                b.constraints = (RigidbodyConstraints)I(d["constraints"]); b.collisionDetectionMode = (CollisionDetectionMode)I(d["collisionDetectionMode"]);
                b.interpolation = (RigidbodyInterpolation)I(d["interpolation"]);
                return;
            }
            if (target is Collider)
            {
                var col = (Collider)target;
                col.enabled = B(d["enabled"]);
                if (col is BoxCollider) { ((BoxCollider)col).center = V3(d["center"]); ((BoxCollider)col).size = V3(d["size"]); }
                if (col is CapsuleCollider) { var cc = (CapsuleCollider)col; cc.center = V3(d["center"]); cc.radius = F(d["radius"]); cc.height = F(d["height"]); cc.direction = I(d["direction"]); }
                if (col is MeshCollider) { ((MeshCollider)col).sharedMesh = Ref<Mesh>(d["sharedMesh"]); ((MeshCollider)col).convex = B(d["convex"]); }
                col.isTrigger = B(d["isTrigger"]);
                return;
            }
            if (target is Animator)
            {
                var an = (Animator)target;
                an.runtimeAnimatorController = Ref<RuntimeAnimatorController>(d["animatorController"]); an.applyRootMotion = B(d["applyRootMotion"]);
                return;
            }
            if (target is AudioSource)
            {
                var s = (AudioSource)target;
                s.clip = Ref<AudioClip>(d["clip"]); s.playOnAwake = B(d["playOnAwake"]); s.loop = B(d["loop"]); s.volume = F(d["volume"]); s.pitch = F(d["pitch"]);
                return;
            }

            // UI, TMP and game scripts keep their serialized field names, so they are copied generically.
            var so = new SerializedObject(target);
            foreach (var p in d.Properties())
            {
                string k = p.Name;
                if (k == "__t" || k == "m_OnClick" || k == "enabled" || k == "m_fontColor32" || k == "m_faceColor" || k == "m_hasFontAssetChanged") continue;
                if (k == "m_enableWordWrapping") { var w = so.FindProperty("m_TextWrappingMode"); if (w != null) w.intValue = B(p.Value) ? 1 : 0; continue; }
                var sp = so.FindProperty(k);
                if (sp != null) Set(sp, p.Value, k);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            var button = target as UnityEngine.UI.Button;
            if (button != null) Clicks(button, d["m_OnClick"]["m_PersistentCalls"]["m_Calls"]);
        }

        static void Set(SerializedProperty sp, JToken v, string key)
        {
            if (sp == null || v == null || v.Type == JTokenType.Null) return;
            if (key == "m_Padding" && v is JArray)
            {
                string[] side = { "m_Left", "m_Right", "m_Top", "m_Bottom" };
                for (int i = 0; i < 4; i++) sp.FindPropertyRelative(side[i]).intValue = I(v[i]);
                return;
            }
            switch (sp.propertyType)
            {
                case SerializedPropertyType.Integer: case SerializedPropertyType.Enum: case SerializedPropertyType.LayerMask: case SerializedPropertyType.Character:
                    sp.longValue = (long)(double)v; return;
                case SerializedPropertyType.Boolean: sp.boolValue = B(v); return;
                case SerializedPropertyType.Float: sp.floatValue = F(v); return;
                case SerializedPropertyType.String: sp.stringValue = (string)v; return;
                case SerializedPropertyType.Color: sp.colorValue = C(v); return;
                case SerializedPropertyType.Vector2: sp.vector2Value = V2(v); return;
                case SerializedPropertyType.Vector3: sp.vector3Value = V3(v); return;
                case SerializedPropertyType.Vector4: sp.vector4Value = V4(v); return;
                case SerializedPropertyType.ObjectReference:
                    if (v.Type == JTokenType.Object && v["$ref"] != null)
                    {
                        Object o;
                        if (map.TryGetValue((long)v["$ref"], out o)) sp.objectReferenceValue = o;
                        else log.Add("unresolved " + key + " " + v["t"] + " " + v["$ref"]);
                    }
                    return;
            }
            if (sp.isArray && v is JArray)
            {
                var arr = (JArray)v;
                sp.arraySize = arr.Count;
                for (int i = 0; i < arr.Count; i++) Set(sp.GetArrayElementAtIndex(i), arr[i], key);
                return;
            }
            if (v is JObject)
                foreach (var p in ((JObject)v).Properties()) Set(sp.FindPropertyRelative(p.Name), p.Value, p.Name);
        }

        static void Clicks(UnityEngine.UI.Button button, JToken calls)
        {
            int n = 0;
            foreach (var call in calls)
            {
                Object t = Ref<Object>(call["m_Target"]);
                string method = (string)call["m_MethodName"];
                if (t == null || t.GetType().GetMethod(method, I(call["m_Mode"]) == 6 ? new[] { typeof(bool) } : Type.EmptyTypes) == null) { log.Add("skipped click " + button.name + "." + method); continue; }
                if (I(call["m_Mode"]) == 6)
                    UnityEventTools.AddBoolPersistentListener(button.onClick, (UnityAction<bool>)Delegate.CreateDelegate(typeof(UnityAction<bool>), t, method), B(call["m_Arguments"]["m_BoolArgument"]));
                else
                    UnityEventTools.AddVoidPersistentListener(button.onClick, (UnityAction)Delegate.CreateDelegate(typeof(UnityAction), t, method));
                button.onClick.SetPersistentListenerState(n++, UnityEventCallState.RuntimeOnly);
            }
            EditorUtility.SetDirty(button);
        }

        // ---------- particles
        static ParticleSystem.MinMaxCurve MC(JToken t)
        {
            int mode = I(t["mode"]);
            if (mode == 0) return new ParticleSystem.MinMaxCurve(F(t["constantMax"]));
            if (mode == 3) return new ParticleSystem.MinMaxCurve(F(t["constantMin"]), F(t["constantMax"]));
            var max = PC(t["curveMax"]);
            if (mode == 1) return new ParticleSystem.MinMaxCurve(F(t["curveMultiplier"]), max);
            return new ParticleSystem.MinMaxCurve(F(t["curveMultiplier"]), PC(t["curveMin"]), max);
        }
        static AnimationCurve PC(JToken t)
        {
            var k = t["curve"][0]["keys_flow"];
            return k == null || k.Type == JTokenType.Null ? AnimationCurve.Constant(0, 1, 1) : Curve(k);
        }
        static Gradient Gr(JToken t)
        {
            var g = new Gradient();
            if (t == null || t.Type == JTokenType.Null) return g;
            g.SetKeys(t["colorKeys"].Select(x => new GradientColorKey(C(x["color"]), F(x["time"]))).ToArray(), t["alphaKeys"].Select(x => new GradientAlphaKey(F(x["alpha"]), F(x["time"]))).ToArray());
            return g;
        }
        static ParticleSystem.MinMaxGradient MG(JToken t)
        {
            switch (I(t["mode"]))
            {
                case 0: return new ParticleSystem.MinMaxGradient(C(t["colorMax"]));
                case 2: return new ParticleSystem.MinMaxGradient(C(t["colorMin"]), C(t["colorMax"]));
                case 3: return new ParticleSystem.MinMaxGradient(Gr(t["gradientMin"]), Gr(t["gradientMax"]));
                default: return new ParticleSystem.MinMaxGradient(Gr(t["gradientMax"]));
            }
        }

        static void Particles(ParticleSystem ps, JObject d)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var s = d["main"];
            var m = ps.main;
            m.duration = F(s["duration"]); m.loop = B(s["loop"]); m.prewarm = B(s["prewarm"]); m.startDelay = MC(s["startDelay"]); m.startLifetime = MC(s["startLifetime"]);
            m.startSpeed = MC(s["startSpeed"]); m.startSize = MC(s["startSizeX"]); m.startRotation = MC(s["startRotationZ"]); m.startColor = MG(s["startColor"]);
            m.gravityModifier = MC(s["gravityModifier"]); m.simulationSpace = (ParticleSystemSimulationSpace)I(s["simulationSpace"]); m.simulationSpeed = F(s["simulationSpeed"]);
            m.scalingMode = (ParticleSystemScalingMode)I(s["scalingMode"]); m.playOnAwake = B(s["playOnAwake"]); m.maxParticles = I(s["maxParticles"]);
            var e = ps.emission; e.enabled = B(d["emission"]["enabled"]); e.rateOverTime = MC(d["emission"]["rateOverTime"]); e.rateOverDistance = MC(d["emission"]["rateOverDistance"]);
            var q = d["shape"]; var sh = ps.shape;
            sh.enabled = B(q["enabled"]); sh.shapeType = (ParticleSystemShapeType)I(q["shapeType"]); sh.radius = F(q["radius"]); sh.radiusThickness = F(q["radiusThickness"]);
            sh.angle = F(q["angle"]); sh.length = F(q["length"]); sh.arc = F(q["arc"]); sh.randomDirectionAmount = F(q["randomDirectionAmount"]);
            if (q["position"] is JArray) sh.position = V3(q["position"]);
            if (q["rotation"] is JArray) sh.rotation = V3(q["rotation"]);
            if (q["scale"] is JArray) sh.scale = V3(q["scale"]);
            if (B(d["colorOverLifetime"]["enabled"])) { var x = ps.colorOverLifetime; x.enabled = true; x.color = MG(d["colorOverLifetime"]["color"]); }
            if (B(d["sizeOverLifetime"]["enabled"])) { var x = ps.sizeOverLifetime; x.enabled = true; x.size = MC(d["sizeOverLifetime"]["x"]); }
            if (B(d["rotationOverLifetime"]["enabled"])) { var x = ps.rotationOverLifetime; x.enabled = true; x.z = MC(d["rotationOverLifetime"]["z"]); }
            var vl = d["velocityOverLifetime"];
            if (B(vl["enabled"])) { var x = ps.velocityOverLifetime; x.enabled = true; x.x = MC(vl["x"]); x.y = MC(vl["y"]); x.z = MC(vl["z"]); }
            if (B(d["inheritVelocity"]["enabled"])) { var x = ps.inheritVelocity; x.enabled = true; x.curve = MC(d["inheritVelocity"]["curve"]); }
        }

        // Extra "?" box to the right of the first one, with its own pair of choice buttons.
        static void AddThirdBox()
        {
            var group = GameObject.Find("choose object");
            var canvas = SceneRoot("Canvas");
            var buttons = canvas.transform.Find("obj 1 Button").gameObject;
            var group3 = Object.Instantiate(group); group3.name = "choose object (3)";
            group3.transform.position = group.transform.position + new Vector3(0f, 0f, -7.911f);
            group3.transform.SetSiblingIndex(group.transform.GetSiblingIndex() + 1);
            var buttons3 = Object.Instantiate(buttons, canvas.transform, false); buttons3.name = "obj 3 Button";
            buttons3.transform.SetSiblingIndex(buttons.transform.GetSiblingIndex() + 1);

            var remap = new Dictionary<Object, Object>();
            Pair(group.transform, group3.transform, remap);
            Pair(buttons.transform, buttons3.transform, remap);
            foreach (var root in new[] { group3, buttons3 })
                foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    var so = new SerializedObject(mb);
                    var it = so.GetIterator();
                    while (it.Next(true))
                    {
                        Object o;
                        if (it.propertyType == SerializedPropertyType.ObjectReference && it.name != "m_GameObject" && it.objectReferenceValue != null && remap.TryGetValue(it.objectReferenceValue, out o)) it.objectReferenceValue = o;
                    }
                    so.ApplyModifiedPropertiesWithoutUndo();
                }

            var box1 = group.GetComponentInChildren<InteractiveObject>(true);
            var box3 = group3.GetComponentInChildren<InteractiveObject>(true);
            // Both boxes can be in range together: opening one hides the other's buttons.
            box1.objectsTodesbleOnClick.AddRange(box3.objectsToEnableOnClick);
            box3.objectsTodesbleOnClick.AddRange(box1.objectsToEnableOnClick);
            var gm = Object.FindFirstObjectByType<GameManager>();
            gm.trackedObjects.Insert(1, box3.gameObject);
            foreach (Object o in new Object[] { box1, box3, gm }) EditorUtility.SetDirty(o);
        }

        // Adds the LunaController object, the invisible end button and routes the item buttons through it.
        public static string AddLunaController()
        {
            var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            if (roots.Any(g => g.name == "LunaController")) return "already there";
            var go = new GameObject("LunaController");
            Undo.RegisterCreatedObjectUndo(go, "Add LunaController");
            var luna = go.AddComponent<LunaController>();
            luna.bgmSource = roots.First(g => g.name == "music]bg").GetComponent<AudioSource>();
            luna.bgmClip = luna.bgmSource.clip;
            luna.bgmVolume = luna.bgmSource.volume;

            var canvasObject = new GameObject("End CTA Canvas", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            canvasObject.layer = 5;
            canvasObject.transform.SetParent(go.transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            var buttonObject = new GameObject("End CTA Button (transparent)", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            buttonObject.layer = 5;
            var rt = (RectTransform)buttonObject.transform;
            rt.SetParent(canvasObject.transform, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            buttonObject.GetComponent<UnityEngine.UI.Image>().color = new Color(1f, 1f, 1f, 0f);
            buttonObject.GetComponent<CanvasRenderer>().cullTransparentMesh = false;
            var endButton = buttonObject.GetComponent<UnityEngine.UI.Button>();
            endButton.transition = UnityEngine.UI.Selectable.Transition.None;
            luna.endCtaButton = endButton;
            buttonObject.SetActive(false);

            int routed = 0;
            foreach (var b in Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                string group = b.transform.parent.name.Trim();
                int box = group == "obj 1 Button" ? 1 : group == "obj 3 Button" ? 2 : group == "obj 2 Button" ? 3 : 0;
                if (box == 0) continue;
                Undo.RecordObject(b, "Route item button");
                for (int i = b.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                    if (b.onClick.GetPersistentMethodName(i) == "SendToStore") UnityEventTools.RemovePersistentListener(b.onClick, i);
                UnityEventTools.AddIntPersistentListener(b.onClick, luna.OnItemChosen, box);
                EditorUtility.SetDirty(b);
                routed++;
            }
            EditorUtility.SetDirty(luna);
            return "routed " + routed;
        }

        // No logo / game name endcard: picking up the weapon ends the game with the invisible CTA button.
        public static string RemoveEndcard()
        {
            var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            var endcard = roots.FirstOrDefault(g => g.name == "endcard camera");
            if (endcard == null) return "no endcard";
            foreach (var io in Object.FindObjectsByType<InteractiveObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!io.objectsToEnableOnClick.Contains(endcard) && !io.endGameOnClick) continue;
                Undo.RecordObject(io, "Remove endcard");
                io.objectsToEnableOnClick.RemoveAll(g => g == endcard);
                io.objectsTodesbleOnClick.RemoveAll(g => g != null && g.GetComponent<Camera>() != null); // keep the game view behind the CTA
                io.endGameOnClick = true;
                EditorUtility.SetDirty(io);
            }
            foreach (var em in Object.FindObjectsByType<EndcardManagement>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { Undo.RecordObject(em, "Remove endcard"); em.endcard = null; EditorUtility.SetDirty(em); }
            foreach (var gm in Object.FindObjectsByType<GameManager>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { Undo.RecordObject(gm, "Remove endcard"); gm.victoryObject = null; EditorUtility.SetDirty(gm); }
            Undo.DestroyObjectImmediate(endcard);
            return "endcard removed";
        }

        static GameObject SceneRoot(string name)
        {
            return UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().First(g => g.name == name);
        }

        static void Pair(Transform a, Transform b, Dictionary<Object, Object> remap)
        {
            remap[a.gameObject] = b.gameObject;
            for (int i = 0; i < a.childCount; i++) Pair(a.GetChild(i), b.GetChild(i), remap);
        }

        static void RenderSetup()
        {
            var r = data["render"];
            var raw = r["ambientProbe"]["sh"].SelectMany(x => x.Type == JTokenType.Array ? x.Children() : new JEnumerable<JToken>(new[] { x })).Select(F).ToArray();
            var sh = new SphericalHarmonicsL2();
            for (int c = 0; c < 3; c++) for (int k = 0; k < 9; k++) sh[c, k] = raw[c * 9 + k];
            var res = new Color[3];
            sh.Evaluate(new[] { Vector3.up, Vector3.forward, Vector3.down }, res);
            // Luna cannot draw the built-in procedural skybox (it shows magenta), so the sky dome mesh does the job.
            RenderSettings.skybox = null;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (cam.clearFlags != CameraClearFlags.Skybox) continue;
                cam.clearFlags = CameraClearFlags.SolidColor;
                if (cam.name == "Main Camera") cam.backgroundColor = new Color(58 / 255f, 143 / 255f, 198 / 255f, 1f);
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = res[0].gamma; RenderSettings.ambientEquatorColor = res[1].gamma; RenderSettings.ambientGroundColor = res[2].gamma; // probe is stored in linear space
            RenderSettings.fog = false;
            RenderSettings.sun = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).FirstOrDefault(l => l.type == LightType.Directional);
            log.Add("ambient " + res[0] + res[1] + res[2]);
        }
    }
}
