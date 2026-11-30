using UnityEngine;
namespace Saeeh
{
    public class WorldBillboard : MonoBehaviour
    {
        private Transform view;
        [SerializeField] internal TMPro.TextMeshPro text;
        [SerializeField] internal SpriteRenderer star;
        [SerializeField] private Renderer labelRenderer;

        public void Initialize(Camera camera, Renderer renderer = null)
        {
            view = camera.transform;
            if (renderer) labelRenderer = renderer;
        }

        private void LateUpdate()
        {
            if (!view) return;
            transform.rotation = view.rotation;
            if (labelRenderer) labelRenderer.enabled = (transform.position - view.position).sqrMagnitude < 42f * 42f;
        }
    }
}
