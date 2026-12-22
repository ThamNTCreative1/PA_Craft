using UnityEngine;

namespace DefeatPlayable
{
    /// <summary>
    /// Drag tutorial: moves the hand (holding the tutorial sword) back and forth across the monsters' bodies.
    /// The path is defined in world space relative to the plank, so it lines up on any screen orientation.
    /// Only anchoredPosition is driven; size/scale stay as authored.
    /// </summary>
    /// <remarks>
    /// Works in canvas units (viewport * canvas size) instead of screen pixels: Luna does not place
    /// Screen Space - Overlay canvases in pixel world coordinates, so transform.position = screen point
    /// pushed the hand off-screen in the build. Assumes the hand's parent (Tut2) sits at the canvas centre.
    /// </remarks>
    public class TutorialSweep : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _anchor;
        [SerializeField] private RectTransform _canvas;
        [Tooltip("Grip point (sword handle) in the hand's local space - this point follows the path.")]
        [SerializeField] private Vector2 _gripLocal = new Vector2(-22f, 50f);
        [SerializeField] private Vector2 _fromOffset = new Vector2(-2.2f, 1.15f);
        [SerializeField] private Vector2 _toOffset = new Vector2(2.2f, 1.15f);
        [SerializeField] private float _duration = 0.9f;

        private RectTransform _rt;
        private float _t;

        private void Awake()
        {
            _rt = (RectTransform)transform;
            if (_canvas == null)
            {
                Canvas c = GetComponentInParent<Canvas>();
                if (c != null) _canvas = (RectTransform)c.rootCanvas.transform;
            }
        }

        private void OnEnable()
        {
            _t = 0f;
            Place();
        }

        private void LateUpdate()
        {
            _t += Time.deltaTime;
            Place();
        }

        private void Place()
        {
            if (_camera == null || _anchor == null || _canvas == null || _rt == null) return;
            float k = Mathf.PingPong(_t / Mathf.Max(0.05f, _duration), 1f);
            k = k * k * (3f - 2f * k); // ease in-out
            Vector2 offset = Vector2.Lerp(_fromOffset, _toOffset, k);
            Vector3 world = _anchor.position + new Vector3(offset.x, offset.y, 0f);
            Vector3 vp = _camera.WorldToViewportPoint(world);
            Vector2 size = _canvas.rect.size;
            Vector3 s = _rt.localScale;
            float x = (vp.x - 0.5f) * size.x - _gripLocal.x * s.x;
            float y = (vp.y - 0.5f) * size.y - _gripLocal.y * s.y;
            _rt.anchoredPosition = new Vector2(x, y);
        }
    }
}
