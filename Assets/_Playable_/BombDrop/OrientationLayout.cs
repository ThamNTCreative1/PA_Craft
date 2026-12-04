using UnityEngine;
using UnityEngine.UI;

// Holds two hand-authored layouts (landscape / portrait) for a set of RectTransforms and
// applies whichever matches the screen. Nothing is computed here: every value is captured
// from what was arranged in the editor (right-click the component > Capture ...).
public sealed class OrientationLayout : MonoBehaviour
{
    [System.Serializable]
    public struct RectState
    {
        [SerializeField] public RectTransform target;
        [SerializeField] public Vector2 anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta;
        [SerializeField] public float rotation;
    }

    [SerializeField] RectTransform[] targets;
    [SerializeField] RectState[] landscape, portrait;
    [SerializeField] CanvasScaler scaler;
    [SerializeField] Vector2 landscapeReference = new Vector2(568, 320), portraitReference = new Vector2(320, 568);
    [SerializeField] GridLayoutGroup grid;
    [SerializeField] int landscapeColumns = 2, portraitColumns = 5;

    int applied = -1; // 0 landscape, 1 portrait

    void Start() { Refresh(); }
    void Update() { Refresh(); }

    void Refresh()
    {
        int mode = Screen.height > Screen.width ? 1 : 0;
        if (mode == applied) return;
        Apply(mode == 1);
    }

    void Apply(bool isPortrait)
    {
        applied = isPortrait ? 1 : 0;
        var states = isPortrait ? portrait : landscape;
        if (states != null)
            foreach (var s in states)
            {
                if (!s.target) continue;
                s.target.anchorMin = s.anchorMin;
                s.target.anchorMax = s.anchorMax;
                s.target.pivot = s.pivot;
                s.target.anchoredPosition = s.anchoredPosition;
                s.target.sizeDelta = s.sizeDelta;
                s.target.localRotation = Quaternion.Euler(0, 0, s.rotation);
            }
        if (scaler) scaler.referenceResolution = isPortrait ? portraitReference : landscapeReference;
        if (grid) grid.constraintCount = isPortrait ? portraitColumns : landscapeColumns;
    }

    RectState[] Capture()
    {
        var result = new RectState[targets.Length];
        for (int i = 0; i < targets.Length; i++)
        {
            var t = targets[i];
            result[i] = new RectState
            {
                target = t, anchorMin = t.anchorMin, anchorMax = t.anchorMax, pivot = t.pivot,
                anchoredPosition = t.anchoredPosition, sizeDelta = t.sizeDelta,
                rotation = t.localEulerAngles.z
            };
        }
        return result;
    }

    // Editor workflow: Apply a layout, arrange the UI by hand, then Capture it back.
    [ContextMenu("Capture Landscape")] void CaptureLandscape() { landscape = Capture(); }
    [ContextMenu("Capture Portrait")] void CapturePortrait() { portrait = Capture(); }
    [ContextMenu("Apply Landscape")] void ApplyLandscape() { Apply(false); }
    [ContextMenu("Apply Portrait")] void ApplyPortrait() { Apply(true); }
}
