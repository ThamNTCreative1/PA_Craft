using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Playable.TowerShoot.EditorTools
{
    /// <summary>
    /// Nhân vật "Roblox Bacon Hair" (glTF, CC-BY-4.0 — xem Character/BaconHair/Source/license.txt).
    ///
    /// glTF được glTFast import với shader riêng → chuyển sang asset Unity thuần cho Luna:
    /// mesh copy ra BaconHair_Meshes.asset, vật liệu Standard dùng texture diffuse, prefab BaconHair.prefab
    /// đã scale về chiều cao thật, quay mặt +Z, không Animator.
    /// </summary>
    public static class BaconHairCharacter
    {
        private const string Dir = "Assets/_Playable_/TowerShoot/Character/BaconHair/";
        private const string SourcePath = Dir + "Source/scene.gltf";
        private const string DiffusePath = Dir + "Source/textures/Scene_-_Root_diffuse.png";
        public const string PrefabPath = Dir + "BaconHair.prefab";
        private const string MeshesPath = Dir + "BaconHair_Meshes.asset";
        private const string MaterialPath = Dir + "M_BaconHair.mat";

        /// <summary>Chiều cao nhân vật sau khi scale (m).</summary>
        public const float Height = 1.9f;

        // Tên xương (glTF thêm hậu tố số vào tên mixamo).
        public const string RightUpper = "mixamorig:RightArm_017_36";
        public const string RightLower = "mixamorig:RightForeArm_018_37";
        public const string RightEnd = "mixamorig:RightHand_019_38";
        public const string LeftUpper = "mixamorig:LeftArm_09_28";
        public const string LeftLower = "mixamorig:LeftForeArm_010_29";
        public const string LeftEnd = "mixamorig:LeftHand_011_30";

        [MenuItem("Tools/Tower Shoot/Character/Build Bacon Hair Prefab")]
        public static GameObject BuildPrefab()
        {
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(SourcePath);
            if (source == null) throw new InvalidOperationException("Missing " + SourcePath);

            Material material = BuildMaterial();
            GameObject model = Object.Instantiate(source);
            model.name = "Model";
            foreach (Animator a in model.GetComponentsInChildren<Animator>(true)) Object.DestroyImmediate(a);
            foreach (Animation a in model.GetComponentsInChildren<Animation>(true)) Object.DestroyImmediate(a);

            // Copy mesh ra asset riêng (không phụ thuộc importer glTF).
            if (AssetDatabase.LoadAssetAtPath<Object>(MeshesPath) != null) AssetDatabase.DeleteAsset(MeshesPath);
            bool first = true;
            foreach (SkinnedMeshRenderer smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                Mesh copy = Object.Instantiate(smr.sharedMesh);
                copy.name = "BaconHair_" + smr.sharedMesh.name;
                if (first) AssetDatabase.CreateAsset(copy, MeshesPath);
                else AssetDatabase.AddObjectToAsset(copy, MeshesPath);
                first = false;
                smr.sharedMesh = copy;
                smr.sharedMaterial = material;
                smr.shadowCastingMode = ShadowCastingMode.Off;
                smr.receiveShadows = false;
                smr.updateWhenOffscreen = true;
            }

            // Gốc prefab: chân chạm y = 0, cao Height, quay mặt +Z.
            var root = new GameObject("BaconHair");
            model.transform.SetParent(root.transform, false);
            Bounds b = RendererBounds(model);
            float scale = Height / Mathf.Max(0.0001f, b.size.y);
            model.transform.localScale = Vector3.one * scale;
            b = RendererBounds(model);
            model.transform.localPosition = new Vector3(-b.center.x, -b.min.y, -b.center.z);
            if (FacesBackward(model.transform)) model.transform.RotateAround(Vector3.zero, Vector3.up, 180f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Debug.Log("[TowerShoot] Đã tạo " + PrefabPath + " (scale " + scale.ToString("0.0") + ")");
            return prefab;
        }

        /// <summary>
        /// Thay nhân vật trong scene đang mở bằng Bacon Hair: xoá model cũ dưới "Character", gắn prefab mới,
        /// nối lại ArmPose vào xương tay mới. Giữ nguyên bazooka + các chỉnh tay khác trong scene.
        /// </summary>
        [MenuItem("Tools/Tower Shoot/Character/Use Bacon Hair In Scene")]
        public static void UseInScene()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null) prefab = BuildPrefab();

            GameObject character = GameObject.Find("Character");
            if (character == null) throw new InvalidOperationException("Không tìm thấy 'Character' trong scene.");
            Transform gun = character.transform.Find("Bazooka");
            if (gun == null) throw new InvalidOperationException("Không tìm thấy 'Character/Bazooka'.");

            // Gỡ model cũ (mọi con trừ Bazooka).
            var old = new List<GameObject>();
            foreach (Transform child in character.transform)
                if (child != gun) old.Add(child.gameObject);
            foreach (GameObject go in old) Undo.DestroyObjectImmediate(go);

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, character.transform);
            Undo.RegisterCreatedObjectUndo(instance, "Use Bacon Hair");
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;
            AttachArmPose(instance, gun);

            EditorSceneManager.MarkSceneDirty(character.scene);
        }

        /// <summary>Gắn ArmPose: 2 tay bám vào điểm cầm trên súng (con của súng).</summary>
        public static void AttachArmPose(GameObject model, Transform gun)
        {
            ArmPose pose = model.GetComponent<ArmPose>();
            if (pose == null) pose = Undo.AddComponent<ArmPose>(model);
            var so = new SerializedObject(pose);
            Set(so, "_right", model.transform, RightUpper, RightLower, RightEnd, gun.Find("Grip Right Hand"));
            Set(so, "_left", model.transform, LeftUpper, LeftLower, LeftEnd, gun.Find("Grip Left Hand"));
            so.ApplyModifiedProperties();
        }

        private static void Set(SerializedObject so, string field, Transform root, string upper, string lower, string end, Transform grip)
        {
            SerializedProperty arm = so.FindProperty(field);
            arm.FindPropertyRelative("Upper").objectReferenceValue = Find(root, upper);
            arm.FindPropertyRelative("Lower").objectReferenceValue = Find(root, lower);
            arm.FindPropertyRelative("End").objectReferenceValue = Find(root, end);
            arm.FindPropertyRelative("Grip").objectReferenceValue = grip;
        }

        public static Transform Find(Transform root, string name)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            throw new InvalidOperationException("Missing bone: " + name);
        }

        private static Material BuildMaterial()
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(DiffusePath);
            if (tex == null) throw new InvalidOperationException("Missing " + DiffusePath);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard")) { name = "M_BaconHair" };
                AssetDatabase.CreateAsset(mat, MaterialPath);
            }
            mat.shader = Shader.Find("Standard");
            mat.mainTexture = tex;
            mat.color = Color.white;
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Glossiness", 0.2f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Bounds RendererBounds(GameObject go)
        {
            Bounds b = new Bounds(go.transform.position, Vector3.zero);
            bool first = true;
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            {
                if (first) { b = r.bounds; first = false; }
                else b.Encapsulate(r.bounds);
            }
            return b;
        }

        /// <summary>Mặt nhân vật hướng -Z? (mũi chân nằm phía trước gót theo trục Z.)</summary>
        private static bool FacesBackward(Transform model)
        {
            Transform foot = Find(model, "mixamorig:RightFoot_030_50");
            Transform toe = Find(model, "mixamorig:RightToeBase_031_51");
            return toe.position.z < foot.position.z;
        }
    }
}
