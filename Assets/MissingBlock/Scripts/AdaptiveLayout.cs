using UnityEngine;
using UnityEngine.UI;

namespace MissingBlock
{
    /// Keeps the playable usable in both portrait and landscape:
    /// - CanvasScaler: portrait matches width 1080, landscape matches height 1080 (UI keeps the same physical size).
    /// - Camera FOV: narrower vertical FOV in landscape so the world doesn't look fish-eyed.
    [ExecuteAlways]
    [RequireComponent(typeof(CanvasScaler))]
    public class AdaptiveLayout : MonoBehaviour
    {
        public Camera cam;
        public float portraitFov = 70f;
        public float landscapeFov = 55f;
        public Vector2 portraitReference = new Vector2(1080, 1920);
        public Vector2 landscapeReference = new Vector2(1920, 1080);

        public bool IsLandscape { get; private set; }
        CanvasScaler scaler;
        int lastW, lastH;

        void OnEnable() { scaler = GetComponent<CanvasScaler>(); lastW = lastH = 0; Apply(); }

        void Update()
        {
            if (Screen.width != lastW || Screen.height != lastH) Apply();
        }

        void Apply()
        {
            lastW = Screen.width; lastH = Screen.height;
            if (!scaler) scaler = GetComponent<CanvasScaler>();
            IsLandscape = Screen.width > Screen.height;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = IsLandscape ? landscapeReference : portraitReference;
            scaler.matchWidthOrHeight = IsLandscape ? 1f : 0f;
            if (!cam) cam = Camera.main;
            if (cam) cam.fieldOfView = IsLandscape ? landscapeFov : portraitFov;
        }
    }
}
