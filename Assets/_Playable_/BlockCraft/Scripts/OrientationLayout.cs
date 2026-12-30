using UnityEngine;
using UnityEngine.UI;

namespace BlockCraft
{
    /// <summary>
    /// Portrait / landscape support. Picks the CanvasScaler match so the 1080x1920 reference always
    /// fits on screen, and toggles between the portrait and landscape layout groups (both laid out
    /// by hand in the scene – this script only scales _landscapeBigger and shifts _landscapeLower by a fixed
    /// offset from their authored position in landscape).
    /// </summary>
    public class OrientationLayout : MonoBehaviour
    {
        [SerializeField] private CanvasScaler _scaler;
        [SerializeField] private Vector2 _portraitReference = new Vector2(1080f, 1920f);
        [Tooltip("Minimum canvas size kept on screen in landscape (smaller = bigger UI)")]
        [SerializeField] private Vector2 _landscapeReference = new Vector2(1950f, 1400f);
        [SerializeField] private GameObject[] _portraitOnly;
        [SerializeField] private GameObject[] _landscapeOnly;
        [Tooltip("HUD items drawn bigger in landscape (the landscape canvas is fitted to the height, so they look small)")]
        [SerializeField] private RectTransform[] _landscapeBigger;
        [SerializeField] private float _landscapeBiggerScale = 1.5f;
        [Tooltip("HUD items moved down in landscape (offset added to the authored position)")]
        [SerializeField] private RectTransform[] _landscapeLower;
        [SerializeField] private float _landscapeLowerOffset = -130f;
        [Tooltip("Full-screen container of the top HUD; pushed down in portrait only (phone notch)")]
        [SerializeField] private RectTransform _topGroup;
        [SerializeField] private float _portraitTopInset = 120f;
        [Tooltip("Landscape: keeps the top HUD clear of a notch on either side")]
        [SerializeField] private float _landscapeSideInset = 0f;

        private int _lastWidth = -1;
        private int _lastHeight = -1;
        private Vector2[] _lowerBase;

        private void Awake()
        {
            int n = _landscapeLower != null ? _landscapeLower.Length : 0;
            _lowerBase = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                if (_landscapeLower[i] != null) _lowerBase[i] = _landscapeLower[i].anchoredPosition;
            }

            Apply();
        }

        private void Update()
        {
            if (Screen.width != _lastWidth || Screen.height != _lastHeight) Apply();
        }

        private void Apply()
        {
            _lastWidth = Screen.width;
            _lastHeight = Screen.height;
            if (_lastHeight <= 0) return;

            float aspect = _lastWidth / (float)_lastHeight;
            bool landscape = aspect > 1f;
            if (_scaler != null)
            {
                Vector2 reference = landscape ? _landscapeReference : _portraitReference;
                _scaler.referenceResolution = reference;
                // wider than the reference → fit height, taller → fit width (the reference area always fits)
                _scaler.matchWidthOrHeight = aspect >= reference.x / reference.y ? 1f : 0f;
            }

            Toggle(_portraitOnly, !landscape);
            Toggle(_landscapeOnly, landscape);

            if (_topGroup != null)
            {
                float side = landscape ? _landscapeSideInset : 0f;
                _topGroup.offsetMin = new Vector2(side, _topGroup.offsetMin.y);
                _topGroup.offsetMax = new Vector2(-side, landscape ? 0f : -_portraitTopInset);
            }

            for (int i = 0; i < _lowerBase.Length; i++)
            {
                if (_landscapeLower[i] != null)
                    _landscapeLower[i].anchoredPosition = _lowerBase[i] + new Vector2(0f, landscape ? _landscapeLowerOffset : 0f);
            }

            float s = landscape ? _landscapeBiggerScale : 1f;
            if (_landscapeBigger != null)
            {
                for (int i = 0; i < _landscapeBigger.Length; i++)
                {
                    if (_landscapeBigger[i] != null) _landscapeBigger[i].localScale = new Vector3(s, s, 1f);
                }
            }
        }

        private static void Toggle(GameObject[] items, bool active)
        {
            if (items == null) return;
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] != null && items[i].activeSelf != active) items[i].SetActive(active);
            }
        }
    }
}
