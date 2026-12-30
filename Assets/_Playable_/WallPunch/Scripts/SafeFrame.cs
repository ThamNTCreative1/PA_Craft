using UnityEngine;

namespace WallPunch
{
    /// <summary>
    /// Keeps the HUD container clear of notches / home bar with fixed fallback margins (canvas units):
    /// portrait = top + bottom margin, landscape = both sides (notch may be left or right) + bottom.
    /// Only the container's offsets change; the HUD items keep their hand-authored layout inside it.
    /// </summary>
    public sealed class SafeFrame : MonoBehaviour
    {
        [SerializeField] private RectTransform _frame;
        [SerializeField] private float _portraitTop = 90f;
        [SerializeField] private float _portraitBottom = 30f;
        [SerializeField] private float _landscapeSide = 110f;
        [SerializeField] private float _landscapeBottom = 20f;

        private int _w = -1;
        private int _h = -1;

        private void Awake() { Apply(); }

        private void Update()
        {
            if (Screen.width != _w || Screen.height != _h) Apply();
        }

        private void Apply()
        {
            _w = Screen.width;
            _h = Screen.height;
            if (_frame == null || _h <= 0) return;
            bool landscape = _w > _h;
            if (landscape)
            {
                _frame.offsetMin = new Vector2(_landscapeSide, _landscapeBottom);
                _frame.offsetMax = new Vector2(-_landscapeSide, 0f);
            }
            else
            {
                _frame.offsetMin = new Vector2(0f, _portraitBottom);
                _frame.offsetMax = new Vector2(0f, -_portraitTop);
            }
        }
    }
}
