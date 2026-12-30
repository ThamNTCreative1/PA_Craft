using UnityEngine;

namespace CherryGame
{
    /// <summary>Animation thủ tục kiểu Minecraft (đung đưa tay chân, vung tay khi đặt khối) + cầm vật phẩm ở tay phải.</summary>
    public class BlockCharacter : MonoBehaviour
    {
        public Transform head, body, rightArm, leftArm, rightLeg, leftLeg, handSocket;

        [Header("Walk")]
        public float walkSwing = 42f;
        public float walkCycleSpeed = 10f;
        [Header("Idle")]
        public float idleSway = 3f;
        [Header("Holding")]
        public float holdArmPitch = -20f;
        public float equipDuration = 0.25f;
        public float swingDuration = 0.25f;

        float speed, smoothSpeed, phase, equipT = 1f, swingT = 1f;
        GameObject held;
        ItemDefinition heldItem;

        public ItemDefinition HeldItem { get { return heldItem; } }

        public void SetMoveSpeed(float normalized) { speed = Mathf.Clamp01(normalized); }

        /// <summary>Vung tay phải (khi đặt khối).</summary>
        public void Swing() { swingT = 0f; }

        public void SetHeldItem(ItemDefinition item)
        {
            if (held != null) Destroy(held);
            held = null; heldItem = item;
            equipT = 0f;
            if (item == null || item.heldPrefab == null || handSocket == null) return;
            held = Instantiate(item.heldPrefab, handSocket);
            held.name = "Held_" + item.displayName;
            held.transform.localPosition = item.heldPosition;
            held.transform.localRotation = Quaternion.Euler(item.heldEuler);
            held.transform.localScale = Vector3.one * item.heldScale;
            SetLayerRecursive(held, gameObject.layer);
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            smoothSpeed = Mathf.MoveTowards(smoothSpeed, speed, dt * 6f);
            phase += dt * walkCycleSpeed * Mathf.Max(smoothSpeed, 0.0001f);
            equipT = Mathf.Min(1f, equipT + dt / Mathf.Max(0.01f, equipDuration));
            swingT = Mathf.Min(1f, swingT + dt / Mathf.Max(0.01f, swingDuration));

            float swing = Mathf.Sin(phase) * walkSwing * smoothSpeed;
            float t = Time.time;
            float sway = Mathf.Sin(t * 1.3f) * idleSway;

            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(swing, 0, 0);
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(-swing, 0, 0);

            bool holding = held != null;
            float equipDip = Mathf.Sin(equipT * Mathf.PI) * 35f;
            float swingArm = -Mathf.Sin(swingT * Mathf.PI) * 70f;
            float rightPitch = holding ? holdArmPitch - swing * 0.35f + equipDip : -swing * 0.8f + equipDip * 0.5f;
            rightPitch += swingArm;
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(rightPitch, 0, 2f + sway);
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(swing * 0.8f, 0, -2f - sway);
            if (head != null) head.localRotation = Quaternion.Euler(Mathf.Sin(t * 0.7f) * 2f, Mathf.Sin(t * 0.4f) * 4f, 0);
        }

        static void SetLayerRecursive(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform c in go.transform) SetLayerRecursive(c.gameObject, layer);
        }
    }
}
