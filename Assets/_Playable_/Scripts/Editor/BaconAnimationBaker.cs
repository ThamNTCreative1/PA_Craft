using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Playable.EditorTools
{
    // Bakes Roblox-style Idle/Run clips directly on the Bacon Hair skeleton.
    // Poses are built from the model's own rest pose, so no other character's animation is used.
    public static class BaconAnimationBaker
    {
        private const string PrefabPath = "Assets/_Playable_/Prefabs/Character/Bacon Hair.prefab";
        private const string ClipDir = "Assets/_Playable_/Prefabs/Character/BaconAnimation/";
        private const float SampleRate = 60f;

        private static readonly Vector3 Right = Vector3.right, Up = Vector3.up, Forward = Vector3.forward;

        [MenuItem("Tools/Playable/Bake Bacon Idle & Run")]
        public static void Bake()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            try
            {
                root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                root.transform.localScale = Vector3.one;
                var rig = new Rig(root.transform);
                Write(rig, ClipDir + "Bacon_Idle.anim", 2.4f, PoseIdle);
                Write(rig, ClipDir + "Bacon_Run.anim", .5f, PoseRun);
                AssetDatabase.SaveAssets();
                Debug.Log("Baked Bacon Idle & Run.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        // Athletic ready stance: chest up, feet apart, soft knees, a light double bounce per loop.
        private static void PoseIdle(Rig r, float p)
        {
            float s = Mathf.Sin(p), c = Mathf.Cos(p);
            float bounce = Mathf.Sin(2f * p);
            r.HipsY(-.07f + .035f * bounce);
            r.Rot("Hips", Right, 4f);
            r.Rot("Spine1", Right, -6f - 1.5f * s);
            r.Rot("Spine2", Right, -5f - 1.5f * s);
            r.Rot("Spine2", Up, 3f * c);
            r.Rot("Neck", Right, 3f);
            r.Rot("Head", Up, 6f * c);
            r.Rot("Head", Right, 2f * s);
            // Feet planted wider with slightly bent knees.
            r.Rot("LeftUpLeg", Forward, -6f);
            r.Rot("RightUpLeg", Forward, 6f);
            r.Rot("LeftUpLeg", Right, -10f - 2f * bounce);
            r.Rot("RightUpLeg", Right, -10f - 2f * bounce);
            r.Rot("LeftLeg", Right, 18f + 4f * bounce);
            r.Rot("RightLeg", Right, 18f + 4f * bounce);
            r.Rot("LeftFoot", Right, -8f - 2f * bounce);
            r.Rot("RightFoot", Right, -8f - 2f * bounce);
            // Arms held out from the body, elbows bent, ready to move.
            r.Rot("LeftShoulder", Up, 4f);
            r.Rot("RightShoulder", Up, -4f);
            r.Rot("LeftArm", Forward, -(14f + 3f * bounce));
            r.Rot("RightArm", Forward, 14f + 3f * bounce);
            r.Rot("LeftArm", Right, -8f - 2f * c);
            r.Rot("RightArm", Right, -8f + 2f * c);
            r.Rot("LeftForeArm", Right, -28f - 4f * bounce);
            r.Rot("RightForeArm", Right, -28f - 4f * bounce);
        }

        // Power sprint: strong forward lean, high knees, arms pumping with bent elbows.
        private static void PoseRun(Rig r, float p)
        {
            float s = Mathf.Sin(p), c = Mathf.Cos(p);
            r.HipsY(.24f * Mathf.Abs(s) - .12f);
            r.Rot("Hips", Up, 10f * s);
            r.Rot("Hips", Right, 6f);
            r.Rot("Spine", Right, 10f);
            r.Rot("Spine1", Up, -14f * s);
            r.Rot("Spine2", Right, 2f * Mathf.Abs(s));
            r.Rot("Head", Right, -12f);
            r.Rot("Head", Up, 6f * s);
            // Legs: long drive back, high knee on the forward recovery.
            r.Rot("LeftUpLeg", Right, -55f * s - 12f * Mathf.Max(0f, c));
            r.Rot("RightUpLeg", Right, 55f * s - 12f * Mathf.Max(0f, -c));
            r.Rot("LeftLeg", Right, 20f + 75f * Mathf.Max(0f, c));
            r.Rot("RightLeg", Right, 20f + 75f * Mathf.Max(0f, -c));
            r.Rot("LeftFoot", Right, -15f * Mathf.Max(0f, c));
            r.Rot("RightFoot", Right, -15f * Mathf.Max(0f, -c));
            // Arms pump opposite to the legs with elbows near 90 degrees.
            r.Rot("LeftArm", Right, 65f * s);
            r.Rot("RightArm", Right, -65f * s);
            r.Rot("LeftArm", Forward, -10f);
            r.Rot("RightArm", Forward, 10f);
            r.Rot("LeftForeArm", Right, -80f - 10f * Mathf.Max(0f, -s));
            r.Rot("RightForeArm", Right, -80f - 10f * Mathf.Max(0f, s));
        }

        private static void Write(Rig rig, string path, float length, Action<Rig, float> pose)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            bool created = clip == null;
            if (created) clip = new AnimationClip();
            clip.ClearCurves();
            clip.frameRate = SampleRate;

            int frames = Mathf.RoundToInt(length * SampleRate);
            var rotKeys = new Dictionary<Transform, List<Keyframe>[]>();
            var prevRot = new Dictionary<Transform, Quaternion>();
            foreach (var b in rig.Bones) rotKeys[b] = new[] { new List<Keyframe>(), new List<Keyframe>(), new List<Keyframe>(), new List<Keyframe>() };
            var posKeys = new[] { new List<Keyframe>(), new List<Keyframe>(), new List<Keyframe>() };

            for (int f = 0; f <= frames; f++)
            {
                float t = f / SampleRate;
                rig.Reset();
                pose(rig, 2f * Mathf.PI * f / frames);
                foreach (var b in rig.Bones)
                {
                    Quaternion q = b.localRotation;
                    Quaternion prev;
                    if (prevRot.TryGetValue(b, out prev) && Quaternion.Dot(prev, q) < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                    prevRot[b] = q;
                    var k = rotKeys[b];
                    k[0].Add(new Keyframe(t, q.x)); k[1].Add(new Keyframe(t, q.y));
                    k[2].Add(new Keyframe(t, q.z)); k[3].Add(new Keyframe(t, q.w));
                }
                Vector3 hp = rig.Hips.localPosition;
                posKeys[0].Add(new Keyframe(t, hp.x)); posKeys[1].Add(new Keyframe(t, hp.y)); posKeys[2].Add(new Keyframe(t, hp.z));
            }

            string[] rotProps = { "m_LocalRotation.x", "m_LocalRotation.y", "m_LocalRotation.z", "m_LocalRotation.w" };
            foreach (var b in rig.Bones)
            {
                string bonePath = AnimationUtility.CalculateTransformPath(b, rig.Root);
                for (int i = 0; i < 4; i++)
                    AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(bonePath, typeof(Transform), rotProps[i]),
                        Smooth(posKeysToCurve(rotKeys[b][i])));
            }
            string hipsPath = AnimationUtility.CalculateTransformPath(rig.Hips, rig.Root);
            string[] posProps = { "m_LocalPosition.x", "m_LocalPosition.y", "m_LocalPosition.z" };
            for (int i = 0; i < 3; i++)
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(hipsPath, typeof(Transform), posProps[i]),
                    Smooth(posKeysToCurve(posKeys[i])));

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            if (created) AssetDatabase.CreateAsset(clip, path);
            else EditorUtility.SetDirty(clip);
        }

        private static AnimationCurve posKeysToCurve(List<Keyframe> keys) { return new AnimationCurve(keys.ToArray()); }

        private static AnimationCurve Smooth(AnimationCurve curve)
        {
            for (int i = 0; i < curve.length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
            }
            return curve;
        }

        private sealed class Rig
        {
            public readonly Transform Root, Hips;
            public readonly List<Transform> Bones = new List<Transform>();
            private readonly Dictionary<string, Transform> _byName = new Dictionary<string, Transform>();
            private readonly Dictionary<Transform, Quaternion> _base = new Dictionary<Transform, Quaternion>();
            private Vector3 _hipsBase;

            public Rig(Transform root)
            {
                Root = root;
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                {
                    if (!t.name.StartsWith("mixamorig:")) continue;
                    Bones.Add(t);
                    _byName[t.name.Substring("mixamorig:".Length)] = t;
                }
                Hips = _byName["Hips"];
                // Centre the hips over the character root, keeping the rig's own standing height.
                _hipsBase = new Vector3(0f, Hips.localPosition.y, 0f);
                Hips.localPosition = _hipsBase;
                // Neutral standing pose from the rest pose: straight legs, arms hanging at the sides.
                Aim("LeftUpLeg", "LeftLeg", new Vector3(0f, -1f, 0f));
                Aim("RightUpLeg", "RightLeg", new Vector3(0f, -1f, 0f));
                Aim("LeftLeg", "LeftFoot", new Vector3(0f, -1f, 0f));
                Aim("RightLeg", "RightFoot", new Vector3(0f, -1f, 0f));
                Aim("LeftArm", "LeftForeArm", new Vector3(-.12f, -1f, 0f));
                Aim("RightArm", "RightForeArm", new Vector3(.12f, -1f, 0f));
                Aim("LeftForeArm", "LeftHand", new Vector3(-.12f, -1f, 0f));
                Aim("RightForeArm", "RightHand", new Vector3(.12f, -1f, 0f));
                foreach (var b in Bones) _base[b] = b.localRotation;
            }

            private void Aim(string bone, string child, Vector3 direction)
            {
                Transform b = _byName[bone], c = _byName[child];
                Vector3 current = c.position - b.position;
                if (current.sqrMagnitude < 1e-8f) return;
                b.rotation = Quaternion.FromToRotation(current, direction.normalized) * b.rotation;
            }

            public void Reset()
            {
                foreach (var b in Bones) b.localRotation = _base[b];
                Hips.localPosition = _hipsBase;
            }

            public void HipsY(float offset) { Hips.localPosition = _hipsBase + new Vector3(0f, offset, 0f); }

            public void Rot(string bone, Vector3 worldAxis, float degrees)
            {
                Transform b;
                if (_byName.TryGetValue(bone, out b)) b.rotation = Quaternion.AngleAxis(degrees, worldAxis) * b.rotation;
            }
        }
    }
}
