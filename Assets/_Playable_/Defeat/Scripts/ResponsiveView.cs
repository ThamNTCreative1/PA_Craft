using UnityEngine;
using UnityEngine.UI;

namespace DefeatPlayable
{
    /// <summary>
    /// Portrait + landscape support without moving any UI element:
    /// - camera zoom keeps the play area (plank, monsters, acid, pillars) fully visible on any aspect;
    /// - the canvas scaler matches width in portrait and height in landscape, so the authored layout keeps its size.
    /// </summary>
    public class ResponsiveView : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private CanvasScaler[] _scalers;
        [Tooltip("World area that must always be visible: x = centre, y = bottom edge (extra space goes to the sky).")]
        [SerializeField] private Vector2 _portraitBottom = new Vector2(-50f, -6.6f);
        [SerializeField] private Vector2 _portraitSize = new Vector2(9.2f, 14f);
        [SerializeField] private Vector2 _landscapeBottom = new Vector2(-50f, -5.2f);
        [SerializeField] private Vector2 _landscapeSize = new Vector2(9.2f, 12.5f);

        private int _lastW;
        private int _lastH;

        private void Start()
        {
            Apply();
        }

        private void LateUpdate()
        {
            if (Screen.width != _lastW || Screen.height != _lastH) Apply();
        }

        private void Apply()
        {
            _lastW = Screen.width;
            _lastH = Screen.height;
            if (_lastW <= 0 || _lastH <= 0) return;

            float aspect = (float)_lastW / _lastH;
            bool landscape = aspect > 1f;

            if (_camera != null)
            {
                Vector2 size = landscape ? _landscapeSize : _portraitSize;
                float ortho = Mathf.Max(size.y * 0.5f, size.x * 0.5f / aspect);
                _camera.orthographicSize = ortho;
                Vector2 b = landscape ? _landscapeBottom : _portraitBottom;
                _camera.transform.position = new Vector3(b.x, b.y + ortho, _camera.transform.position.z);
            }

            for (int i = 0; i < _scalers.Length; i++)
            {
                if (_scalers[i] != null) _scalers[i].matchWidthOrHeight = landscape ? 1f : 0f;
            }
        }
    }
}
