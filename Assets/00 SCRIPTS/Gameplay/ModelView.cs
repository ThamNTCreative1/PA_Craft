using UnityEngine;

namespace Saeeh
{
    public sealed class ModelView : MonoBehaviour
    {
        [SerializeField] internal Renderer[] meshes;
        [SerializeField] internal Collider[] colliders;
        [SerializeField] internal Rigidbody[] bodies;
        [SerializeField] internal Animator animator;
        [SerializeField] internal Transform weaponHand, leftHand;
        [SerializeField] internal TrailRenderer[] trails;
        [SerializeField] private TextAsset knockdownRecording;
        [SerializeField] private Transform[] knockdownBones;

        internal RecordedFall CreateFall()
        {
            return new RecordedFall(knockdownRecording, knockdownBones, transform);
        }

        internal void DisableColliders()
        {
            foreach (var collider in colliders) collider.enabled = false;
        }

        internal void DisablePhysics()
        {
            DisableColliders();
            foreach (var body in bodies) { body.isKinematic = true; body.useGravity = false; }
        }
    }

}