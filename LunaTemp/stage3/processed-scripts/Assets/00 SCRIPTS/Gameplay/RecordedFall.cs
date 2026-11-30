using UnityEngine;

namespace Saeeh
{
    // Recorded at 25 Hz from the original player rig. Each take starts with its
    // frame count, root position (2 mm units), pelvis position (mm), and bone quaternions.
    internal sealed class RecordedFall
    {
        private const int Directions = 8;
        private const float Rate = 25f;
        private static TextAsset cachedAsset;
        private static byte[] cachedData;
        private readonly byte[] data;
        internal bool OnRecordedFloor => previousRoot.y <= 0.002f;
        private readonly Transform[] bones;
        private readonly Transform model;
        private readonly Quaternion[] before;
        private readonly int stride;
        private int start, count, first, second;
        private float fraction, travelScale;
        private Quaternion travelRotation;
        private Vector3 previousRoot, beforeHips;
        private bool posed;

        internal RecordedFall(TextAsset asset, Transform[] bones, Transform model)
        {
            if (cachedData == null || cachedAsset != asset)
            {
                cachedData = System.Convert.FromBase64String(asset.text);
                cachedAsset = asset;
            }
            data = cachedData;
            this.bones = bones;
            this.model = model;
            before = new Quaternion[bones.Length];
            stride = 12 + 8 * bones.Length;
        }

        internal float Begin([Bridge.Ref] Vector3 direction, float force)
        {
            Vector3 local = Quaternion.Inverse(model.rotation) * direction;
            int heading = (Mathf.RoundToInt(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg / 45f) + Directions) % Directions;
            int strength = force < 16.5f ? 0 : force < 19.8f ? 1 : 2;
            int take = strength * Directions + heading;
            start = 0;
            for (int i = 0; i < take; i++) start += 2 + Read(start) * stride;
            count = Read(start);
            start += 2;
            travelScale = force / (strength == 0 ? 15f : strength == 1 ? 18f : 21.6f);
            travelRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, -heading * 45f, 0f);
            Sample(0f);
            previousRoot = VectorAt(0);
            return (count - 1) / Rate;
        }

        internal void Sample(float elapsed)
        {
            float frame = Mathf.Clamp(elapsed * Rate, 0f, count - 1);
            int index = Mathf.FloorToInt(frame);
            first = start + stride * index;
            second = start + stride * Mathf.Min(index + 1, count - 1);
            fraction = frame - index;
        }

        internal Vector3 RootStep()
        {
            Vector3 root = VectorAt(0);
            Vector3 delta = travelRotation * (root - previousRoot) * travelScale;
            previousRoot = root;
            return delta;
        }

        internal void Pose(float weight)
        {
            beforeHips = bones[0].localPosition;
            for (int i = 0; i < bones.Length; i++) before[i] = bones[i].localRotation;
            posed = true;
            bones[0].position = Vector3.Lerp(bones[0].position, model.TransformPoint(VectorAt(6)), weight);
            for (int i = 0; i < bones.Length; i++)
            {
                int offset = 12 + 8 * i;
                Quaternion rotation = Quaternion.Slerp(Rotation(first + offset), Rotation(second + offset), fraction);
                if (i == 0) rotation = Quaternion.Inverse(bones[i].parent.rotation) * model.rotation * rotation;
                bones[i].localRotation = Quaternion.Slerp(before[i], rotation, weight);
            }
        }

        internal void Restore()
        {
            if (!posed) return;
            bones[0].localPosition = beforeHips;
            for (int i = 0; i < bones.Length; i++) bones[i].localRotation = before[i];
            posed = false;
        }

        private int Read(int offset)
        {
            int value = data[offset] + (data[offset + 1] << 8);
            return value >= 32768 ? value - 65536 : value;
        }

        private Vector3 VectorAt(int offset)
        {
            int a = first + offset, b = second + offset;
            return new Vector3(Mathf.Lerp(Read(a), Read(b), fraction), Mathf.Lerp(Read(a + 2), Read(b + 2), fraction),
                Mathf.Lerp(Read(a + 4), Read(b + 4), fraction)) * (offset == 0 ? 0.002f : 0.001f);
        }

        private Quaternion Rotation(int offset)
        {
            return new Quaternion(Read(offset) / 32767f, Read(offset + 2) / 32767f,
                Read(offset + 4) / 32767f, Read(offset + 6) / 32767f);
        }
    }
}
