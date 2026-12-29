using UnityEngine;
using UnityEngine.UI;

namespace BlastTNT
{
    /// <summary>
    /// Portrait / landscape support for the UI and the camera. UI elements are laid out by hand in the
    /// scene; this only picks the CanvasScaler match, toggles orientation-only groups, keeps the
    /// SafeRoot container inside the fallback notch / home-bar margins (Luna's Screen.safeArea always
    /// returns the full screen) and blends the camera between the portrait and landscape framing.
    /// </summary>
    public class BlastLayout : MonoBehaviour
    {
        [SerializeField] private CanvasScaler _scaler;
        [SerializeField] private Vector2 _portraitReference = new Vector2(1080f, 1920f);
        [SerializeField] private Vector2 _landscapeReference = new Vector2(1500f, 844f);
        [SerializeField] private RectTransform _safeRoot;
        [Tooltip("Fallback margins, fraction of the screen: left, top, right, bottom")]
        [SerializeField] private Vector4 _portraitInsets = new Vector4(0.02f, 0.055f, 0.02f, 0.04f);
        [SerializeField] private Vector4 _landscapeInsets = new Vector4(0.06f, 0.03f, 0.06f, 0.055f);
        [SerializeField] private GameObject[] _portraitOnly;
        [SerializeField] private GameObject[] _landscapeOnly;

        [Header("End card (panel: x, y, scale / button: x, y, width, height)")]
        [SerializeField] private RectTransform _endPanel;
        [SerializeField] private RectTransform _endButton;
        [SerializeField] private Vector3 _portraitPanel = new Vector3(0f, 64f, 1f);
        [SerializeField] private Vector3 _landscapePanel = new Vector3(0f, -6f, 0.6f);
        [SerializeField] private Vector4 _portraitButton = new Vector4(0f, -524f, 624f, 200f);
        [SerializeField] private Vector4 _landscapeButton = new Vector4(0f, -305f, 468f, 150f);

        [Header("Camera")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Vector3 _portraitCamPos = new Vector3(0f, 3.6f, -14f);
        [SerializeField] private Vector3 _portraitCamEuler = new Vector3(4f, 0f, 0f);
        [SerializeField] private float _portraitFov = 64f;
        [SerializeField] private Vector3 _landscapeCamPos = new Vector3(0f, 4.0f, -14.5f);
        [SerializeField] private Vector3 _landscapeCamEuler = new Vector3(3.5f, 0f, 0f);
        [SerializeField] private float _landscapeFov = 54f;

        public bool Landscape { get; private set; }

        private int _w = -1;
        private int _h = -1;
        private float _shake;
        private float _shakeTime;

        private void Awake()
        {
            Apply();
        }

        public void Shake(float amount)
        {
            _shake = Mathf.Max(_shake, amount);
        }

        private void LateUpdate()
        {
            if (Screen.width != _w || Screen.height != _h) Apply();
            UpdateCamera();
        }

        private void Apply()
        {
            _w = Screen.width;
            _h = Screen.height;
            if (_w <= 0 || _h <= 0) return;
            float aspect = _w / (float)_h;
            Landscape = aspect > 1f;

            if (_scaler != null)
            {
                Vector2 reference = Landscape ? _landscapeReference : _portraitReference;
                _scaler.referenceResolution = reference;
                // the reference area always fits: wider than reference → match height, taller → width
                _scaler.matchWidthOrHeight = aspect >= reference.x / reference.y ? 1f : 0f;
            }

            Toggle(_portraitOnly, !Landscape);
            Toggle(_landscapeOnly, Landscape);

            if (_endPanel != null)
            {
                Vector3 p = Landscape ? _landscapePanel : _portraitPanel;
                _endPanel.anchoredPosition = new Vector2(p.x, p.y);
                _endPanel.localScale = new Vector3(p.z, p.z, 1f);
            }

            if (_endButton != null)
            {
                Vector4 b = Landscape ? _landscapeButton : _portraitButton;
                _endButton.anchoredPosition = new Vector2(b.x, b.y);
                _endButton.sizeDelta = new Vector2(b.z, b.w);
            }

            if (_safeRoot != null)
            {
                Vector4 m = Landscape ? _landscapeInsets : _portraitInsets;
                _safeRoot.anchorMin = new Vector2(m.x, m.w);
                _safeRoot.anchorMax = new Vector2(1f - m.z, 1f - m.y);
                _safeRoot.offsetMin = Vector2.zero;
                _safeRoot.offsetMax = Vector2.zero;
            }

            UpdateCamera();
        }

        private void UpdateCamera()
        {
            if (_camera == null || _h <= 0) return;
            float aspect = _w / (float)_h;
            // 9:16 → portrait framing, 16:9 → landscape framing, blend in between (tablets)
            float t = Mathf.Clamp01(Mathf.InverseLerp(0.5625f, 1.7778f, aspect));
            Vector3 pos = Vector3.Lerp(_portraitCamPos, _landscapeCamPos, t);
            Vector3 euler = Vector3.Lerp(_portraitCamEuler, _landscapeCamEuler, t);
            float fov = Mathf.Lerp(_portraitFov, _landscapeFov, t);
            // very tall phones (e.g. 9:19.5): widen so the play area keeps its width
            if (aspect < 0.5625f) fov = Mathf.Min(85f, 2f * Mathf.Atan(Mathf.Tan(_portraitFov * 0.5f * Mathf.Deg2Rad) * 0.5625f / aspect) * Mathf.Rad2Deg);

            if (_shake > 0.001f)
            {
                _shakeTime += Time.unscaledDeltaTime;
                pos += new Vector3(Mathf.Sin(_shakeTime * 53f), Mathf.Sin(_shakeTime * 41f + 1.3f), 0f) * _shake * 0.25f;
                _shake = Mathf.MoveTowards(_shake, 0f, Time.unscaledDeltaTime * 2.5f);
            }

            Transform ct = _camera.transform;
            ct.position = pos;
            ct.rotation = Quaternion.Euler(euler);
            _camera.fieldOfView = fov;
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
