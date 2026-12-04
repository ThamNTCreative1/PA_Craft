#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Playable.Shooter.EditorTools
{
    /// <summary>
    /// Dựng view model súng (có tay + anim gốc) từ prefab ViewModel của project minecraft:
    /// unpack, gỡ script thiếu, gán override controller, gán material built-in, gộp mesh theo từng
    /// bộ phận có anim (giữ anim chạy được mà vẫn nhẹ), căn node "Camera" của súng trùng camera game.
    /// </summary>
    public static class ViewModelBuilder
    {
        public const string Root = "Assets/_Playable_/Shooter/";

        public static GameObject Build(Transform gunHolder, string prefabName, string overrideName,
            string gunMaterialName, string displayName, float scale, out string log)
        {
            var sb = new System.Text.StringBuilder();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "ViewModels/Prefabs/" + prefabName + ".prefab");
            var oc = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(
                Root + "ViewModels/Animators/" + overrideName + " Animator Controller.overrideController");
            var gunMat = AssetDatabase.LoadAssetAtPath<Material>(Root + "Guns/Materials/" + gunMaterialName + ".mat");
            var handMat = AssetDatabase.LoadAssetAtPath<Material>(Root + "ViewModels/Hands/Hands.mat");

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, gunHolder);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = "VM_" + displayName;

            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            }

            Animator animator = go.GetComponentInChildren<Animator>(true);
            animator.runtimeAnimatorController = oc;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            // Transform có anim: lấy path từ mọi clip của controller.
            var anchors = new HashSet<Transform> { animator.transform };
            foreach (AnimationClip clip in oc.animationClips)
            {
                if (clip == null) continue;
                foreach (EditorCurveBinding b in AnimationUtility.GetCurveBindings(clip))
                {
                    if (b.type != typeof(Transform)) continue;
                    Transform a = string.IsNullOrEmpty(b.path) ? animator.transform : animator.transform.Find(b.path);
                    if (a != null) anchors.Add(a);
                }
            }

            // Gom mesh theo (anchor gần nhất, tay/súng).
            var groups = new Dictionary<Transform, List<CombineInstance>>[2];
            groups[0] = new Dictionary<Transform, List<CombineInstance>>();
            groups[1] = new Dictionary<Transform, List<CombineInstance>>();
            var hadMesh = new List<GameObject>();
            int parts = 0;

            foreach (MeshFilter mf in go.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                bool isArm = AssetDatabase.GetAssetPath(mf.sharedMesh).Contains("MinecraftPlayer9");
                // Bỏ 2 khối tay giả (righthand/lefthand) của model súng - đã có tay thật.
                if (!isArm && IsUnder(mf.transform, "righthand", "lefthand")
                    && !IsUnder(mf.transform, "shoulder.R", "shoulder.L"))
                {
                    hadMesh.Add(mf.gameObject);
                    continue;
                }

                Transform anchor = mf.transform;
                while (anchor != null && !anchors.Contains(anchor)) anchor = anchor.parent;
                if (anchor == null) anchor = animator.transform;

                var dict = groups[isArm ? 1 : 0];
                if (!dict.TryGetValue(anchor, out var list)) dict[anchor] = list = new List<CombineInstance>();
                Mesh m = mf.sharedMesh;
                for (int s = 0; s < m.subMeshCount; s++)
                {
                    list.Add(new CombineInstance
                    {
                        mesh = m, subMeshIndex = s,
                        transform = anchor.worldToLocalMatrix * mf.transform.localToWorldMatrix
                    });
                }

                hadMesh.Add(mf.gameObject);
                parts++;
            }

            string meshFolder = Root + "ViewModels/Meshes";
            if (!AssetDatabase.IsValidFolder(meshFolder)) AssetDatabase.CreateFolder(Root + "ViewModels", "Meshes");

            int combined = 0;
            for (int k = 0; k < 2; k++)
            {
                foreach (var kv in groups[k])
                {
                    var mesh = new Mesh { name = displayName + "_" + kv.Key.name + (k == 1 ? "_arm" : "") };
                    if (CountVerts(kv.Value) > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                    mesh.CombineMeshes(kv.Value.ToArray(), true, true);
                    mesh.RecalculateBounds();
                    MeshUtility.Optimize(mesh);
                    string path = AssetDatabase.GenerateUniqueAssetPath(meshFolder + "/" + Sanitize(mesh.name) + ".asset");
                    AssetDatabase.CreateAsset(mesh, path);

                    var holder = new GameObject(k == 1 ? "__ArmMesh" : "__GunMesh");
                    holder.transform.SetParent(kv.Key, false);
                    holder.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var mr = holder.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = k == 1 ? handMat : gunMat;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    mr.receiveShadows = false;
                    combined++;
                }
            }

            // Gỡ mesh gốc; xoá GameObject chỉ còn Transform, không phải anchor, không còn con.
            foreach (GameObject g in hadMesh)
            {
                if (g == null) continue;
                Object.DestroyImmediate(g.GetComponent<MeshRenderer>());
                Object.DestroyImmediate(g.GetComponent<MeshFilter>());
            }

            bool removed = true;
            while (removed)
            {
                removed = false;
                foreach (GameObject g in hadMesh)
                {
                    if (g == null) continue;
                    Transform t = g.transform;
                    if (anchors.Contains(t) || t.childCount > 0 || g.GetComponents<Component>().Length > 1) continue;
                    Object.DestroyImmediate(g);
                    removed = true;
                }
            }

            // Căn node "Camera" của súng trùng gốc GunHolder (camera game), scale để súng gần hơn.
            Transform camNode = FindDeep(go.transform, "Camera");
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            if (camNode != null)
            {
                Matrix4x4 rel = go.transform.worldToLocalMatrix * camNode.localToWorldMatrix;
                Quaternion inv = Quaternion.Inverse(rel.rotation);
                go.transform.localRotation = inv;
                go.transform.localPosition = -(inv * (Vector3)rel.GetColumn(3)) * scale;
            }
            go.transform.localScale = Vector3.one * scale;

            int renderers = go.GetComponentsInChildren<Renderer>(true).Length;
            sb.Append(displayName + ": parts " + parts + " -> " + combined + " meshes, renderers=" + renderers
                      + ", anchors=" + anchors.Count + ", camNode=" + (camNode != null));
            log = sb.ToString();
            return go;
        }

        public static Transform FindDeep(Transform root, string name)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        private static bool IsUnder(Transform t, string a, string b)
        {
            for (Transform p = t; p != null; p = p.parent)
                if (p.name == a || p.name == b) return true;
            return false;
        }

        private static int CountVerts(List<CombineInstance> list)
        {
            int n = 0;
            foreach (var c in list) n += c.mesh.vertexCount;
            return n;
        }

        private static string Sanitize(string s)
        {
            foreach (char c in System.IO.Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s.Replace(' ', '_');
        }
    }
}
#endif
