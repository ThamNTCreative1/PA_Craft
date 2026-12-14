using UnityEngine;

namespace Playable
{
    [RequireComponent(typeof(RectTransform))]
    public class ScaleToFitParent : MonoBehaviour
    {
        [SerializeField] private RectTransform _content;
        [SerializeField] private float _maxScale = 1f;

        private RectTransform _rect;

        private void OnEnable()
        {
            Apply();
        }

        private void OnRectTransformDimensionsChange()
        {
            Apply();
        }

        public void Apply()
        {
            if (_content == null)
            {
                return;
            }

            if (_rect == null)
            {
                _rect = (RectTransform)transform;
            }

            Vector2 area = _rect.rect.size;
            Vector2 size = _content.rect.size;
            if (area.x <= 0f || area.y <= 0f || size.x <= 0f || size.y <= 0f)
            {
                return;
            }

            float scale = Mathf.Min(_maxScale, area.x / size.x, area.y / size.y);
            _content.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
