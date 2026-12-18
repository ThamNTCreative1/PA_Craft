using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Portrait + landscape support. Portrait keeps the 1080x1920 layout (match width);
/// landscape matches height so corner-anchored HUD keeps its size, places the gun cards
/// side by side and shifts the held gun to the right of the wider screen.
/// </summary>
public sealed class CFZAOrientation : MonoBehaviour
{
    [System.Serializable]
    public sealed class Layout
    {
        public RectTransform target;
        public Vector2 landscapePosition;
        public float landscapeScale = 1f;
        [System.NonSerialized] public Vector2 portraitPosition;
        [System.NonSerialized] public Vector3 portraitScale = Vector3.one;
        [System.NonSerialized] public bool captured;
    }

    [SerializeField] private CanvasScaler scaler;
    [SerializeField] private Layout[] layouts;
    [SerializeField] private CFZAViewModel[] guns;
    [SerializeField] private Vector3[] landscapeGunOffsets;

    private int lastW = -1;
    private int lastH = -1;

    public bool IsLandscape { get { return Screen.width > Screen.height; } }

    private void Awake()
    {
        Capture();
        Apply();
    }

    /// <summary>Remembers the portrait layout once per element (the scene is authored in portrait).</summary>
    private void Capture()
    {
        if (layouts == null) return;
        for (int i = 0; i < layouts.Length; i++)
        {
            Layout l = layouts[i];
            if (l == null || l.target == null || l.captured) continue;
            l.captured = true;
            l.portraitPosition = l.target.anchoredPosition;
            Vector3 sc = l.target.localScale;
            l.portraitScale = sc.sqrMagnitude < 0.0001f ? Vector3.one : sc;
        }
    }

    private void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH) Apply();
    }

    private void Apply()
    {
        Capture();
        lastW = Screen.width;
        lastH = Screen.height;
        bool land = lastW > lastH;
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            // landscape: 1920 canvas units tall, wide canvas
            scaler.matchWidthOrHeight = land ? 1f : 0f;
        }
        if (layouts != null)
        {
            for (int i = 0; i < layouts.Length; i++)
            {
                Layout l = layouts[i];
                if (l == null || l.target == null) continue;
                l.target.anchoredPosition = land ? l.landscapePosition : l.portraitPosition;
                l.target.localScale = land ? l.portraitScale * l.landscapeScale : l.portraitScale;
            }
        }
        if (guns != null)
        {
            for (int i = 0; i < guns.Length; i++)
            {
                if (guns[i] == null) continue;
                Vector3 offset = land && landscapeGunOffsets != null && i < landscapeGunOffsets.Length
                    ? landscapeGunOffsets[i] : Vector3.zero;
                guns[i].layoutOffset = offset;
            }
        }
    }
}
