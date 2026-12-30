using UnityEngine;

// Responsive layout: switches between a landscape (1920x1080) and portrait (1080x1920) preset.
// Sets canvas.scaleFactor itself (match width/height 0.5), so no CanvasScaler is needed.
[ExecuteAlways]
public class LayoutSwitcher : MonoBehaviour
{
    [System.Serializable]
    public class Item
    {
        public RectTransform target;
        public Vector2 anchorL = new Vector2(0.5f, 0.5f);
        public Vector2 posL;
        public Vector2 sizeL;
        public float scaleL = 1f;
        public Vector2 anchorP = new Vector2(0.5f, 0.5f);
        public Vector2 posP;
        public Vector2 sizeP;
        public float scaleP = 1f;
    }

    [SerializeField] Canvas canvas;
    [SerializeField] Item[] items;

    [Header("Background / ground")]
    [SerializeField] RectTransform background;   // anchor bottom-center, pivot (0.5, groundRatio)
    [SerializeField] RectTransform dirtFill;     // anchor bottom stretch, pivot (0.5, 0)
    [SerializeField] RectTransform stage;        // anchor bottom-center, pivot (0.5, 0); y = ground line
    [SerializeField] float bgAspect = 1.7768f;
    [SerializeField] float groundRatio = 0.272f;
    [SerializeField] float portraitGroundY = 900f;
    [SerializeField] float portraitBgHeight = 1400f;
    [Tooltip("Portrait screens taller than 1920: ground + these objects move up by (extra height * liftRatio)")]
    [SerializeField] RectTransform[] portraitLift;
    [SerializeField] float liftRatio = 0.45f;

    [Header("Landscape notch (safe margin)")]
    [Tooltip("Pushed right in landscape by the safe margin")]
    [SerializeField] RectTransform[] leftEdge;
    [Tooltip("Pushed left in landscape by the safe margin")]
    [SerializeField] RectTransform[] rightEdge;
    [Tooltip("Landscape aspect (w/h) from which a notch is assumed")]
    [SerializeField] float notchAspect = 1.95f;
    [SerializeField] float notchMargin = 100f;
    [Tooltip("Stage scale multiplier when a landscape safe margin is applied")]
    [SerializeField] float notchStageScale = 0.9f;

    [Header("Portrait notch (top safe margin)")]
    [Tooltip("Pushed down in portrait by the top safe margin")]
    [SerializeField] RectTransform[] topEdge;
    [Tooltip("Portrait aspect (h/w) from which a notch is assumed")]
    [SerializeField] float notchAspectPortrait = 1.95f;
    [SerializeField] float notchMarginTop = 100f;

    [Header("Block grid (top-left anchored cells)")]
    [SerializeField] RectTransform[] cells;
    [SerializeField] float cellSize = 125f;
    [SerializeField] float cellSpacing = 14f;
    [SerializeField] int colsLandscape = 3;
    [SerializeField] int colsPortrait = 4;

    int lastW = -1;
    int lastH = -1;

    void OnEnable()
    {
        lastW = -1;
#if UNITY_EDITOR
        Canvas.willRenderCanvases += EditorRefresh;
#endif
    }

    void OnDisable()
    {
#if UNITY_EDITOR
        Canvas.willRenderCanvases -= EditorRefresh;
#endif
    }

#if UNITY_EDITOR
    void EditorRefresh()
    {
        if (!Application.isPlaying) Refresh();
    }
#endif

    void Update()
    {
        Refresh();
    }

    void Refresh()
    {
        if (canvas == null) return;
        Camera cam = canvas.worldCamera;
        // Explicit casts: Luna's UnityEngine stub types these as float.
        int w = (int)(cam != null ? cam.pixelWidth : Screen.width);
        int h = (int)(cam != null ? cam.pixelHeight : Screen.height);
        if (w <= 0 || h <= 0) return;
        if (w == lastW && h == lastH) return;
        lastW = w;
        lastH = h;
        Apply(w, h);
    }

    static void ShiftX(RectTransform[] list, float dx)
    {
        if (list == null) return;
        for (int i = 0; i < list.Length; i++)
        {
            if (list[i] == null) continue;
            Vector2 p = list[i].anchoredPosition;
            list[i].anchoredPosition = new Vector2(p.x + dx, p.y);
        }
    }

    void Apply(int w, int h)
    {
        bool portrait = h > w;
        float refW = portrait ? 1080f : 1920f;
        float refH = portrait ? 1920f : 1080f;
        float s = Mathf.Sqrt((w / refW) * (h / refH));
        canvas.scaleFactor = s;
        float cw = w / s;
        float ch = h / s;

        if (items != null)
        {
            for (int i = 0; i < items.Length; i++)
            {
                Item it = items[i];
                if (it == null || it.target == null) continue;
                Vector2 a = portrait ? it.anchorP : it.anchorL;
                Vector2 size = portrait ? it.sizeP : it.sizeL;
                float sc = portrait ? it.scaleP : it.scaleL;
                it.target.anchorMin = a;
                it.target.anchorMax = a;
                it.target.anchoredPosition = portrait ? it.posP : it.posL;
                if (size.x > 0f && size.y > 0f) it.target.sizeDelta = size;
                it.target.localScale = new Vector3(sc, sc, 1f);
            }
        }

        if (portrait)
        {
            float top = (ch / cw >= notchAspectPortrait) ? notchMarginTop : 0f;
            if (Application.isPlaying)
            {
                Rect safe = Screen.safeArea;
                float sh = (float)Screen.height;
                if (sh > 0f)
                {
                    float t = (sh - safe.y - safe.height) / sh * ch;
                    if (t > top) top = t;
                }
            }
            if (top > 0f && topEdge != null)
            {
                for (int i = 0; i < topEdge.Length; i++)
                {
                    if (topEdge[i] == null) continue;
                    Vector2 p = topEdge[i].anchoredPosition;
                    topEdge[i].anchoredPosition = new Vector2(p.x, p.y - top);
                }
            }
        }
        else
        {
            float margin = (cw / ch >= notchAspect) ? notchMargin : 0f;
            if (Application.isPlaying)
            {
                Rect safe = Screen.safeArea;
                float sw = (float)Screen.width;
                if (sw > 0f)
                {
                    float l = safe.x / sw * cw;
                    float r = (sw - safe.x - safe.width) / sw * cw;
                    if (l > margin) margin = l;
                    if (r > margin) margin = r;
                }
            }
            if (margin > 0f)
            {
                ShiftX(leftEdge, margin);
                ShiftX(rightEdge, -margin);
                if (stage != null) stage.localScale = stage.localScale * notchStageScale;
            }
        }

        float bgH;
        float groundY;
        if (portrait)
        {
            bgH = portraitBgHeight;
            if (bgH * bgAspect < cw) bgH = cw / bgAspect;
            float extra = ch - 1920f;
            float lift = extra > 0f ? extra * liftRatio : 0f;
            groundY = portraitGroundY + lift;
            if (portraitLift != null)
            {
                for (int i = 0; i < portraitLift.Length; i++)
                {
                    if (portraitLift[i] == null) continue;
                    Vector2 p = portraitLift[i].anchoredPosition;
                    portraitLift[i].anchoredPosition = new Vector2(p.x, p.y + lift);
                }
            }
        }
        else
        {
            bgH = ch;
            if (bgH * bgAspect < cw) bgH = cw / bgAspect;
            groundY = bgH * groundRatio;
        }
        if (background != null)
        {
            background.sizeDelta = new Vector2(bgH * bgAspect, bgH);
            background.anchoredPosition = new Vector2(0f, groundY);
        }
        if (dirtFill != null)
        {
            float bottom = groundY - bgH * groundRatio;
            dirtFill.sizeDelta = new Vector2(0f, bottom > 0f ? bottom + 4f : 0f);
        }
        if (stage != null)
        {
            stage.anchoredPosition = new Vector2(stage.anchoredPosition.x, groundY);
        }

        if (cells != null)
        {
            int cols = portrait ? colsPortrait : colsLandscape;
            if (cols < 1) cols = 1;
            float step = cellSize + cellSpacing;
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i] == null) continue;
                int c = i % cols;
                int r = i / cols;
                cells[i].anchoredPosition = new Vector2(c * step + cellSize * 0.5f, -(r * step + cellSize * 0.5f));
            }
        }
    }
}
