using UnityEngine;
using UnityEngine.UI;

namespace CherryGame
{
    /// <summary>
    /// Tự đổi bố cục UI theo màn hình ngang / dọc (playable chạy cả 2 hướng).
    /// Gắn trên mỗi Canvas: chỉnh CanvasScaler + vị trí/kích thước/scale/font của từng phần tử.
    /// </summary>
    public class ResponsiveUI : MonoBehaviour
    {
        [System.Serializable]
        public class RectEntry
        {
            public RectTransform target;
            [Tooltip("Bỏ tick để script không đụng tới vị trí phần tử này (tự kéo thả trong editor)")] public bool apply = true;
            public Vector2 landscapeAnchor = new Vector2(0.5f, 0.5f);
            public Vector2 landscapePos;
            public Vector2 landscapeSize;
            public float landscapeScale = 1f;
            public Vector2 portraitAnchor = new Vector2(0.5f, 0.5f);
            public Vector2 portraitPos;
            public Vector2 portraitSize;
            public float portraitScale = 1f;
            [Tooltip("Không đổi localScale (phần tử tự animate scale)")] public bool keepScale;
        }

        [System.Serializable]
        public class TextEntry
        {
            public Text target;
            public int landscapeSize = 40;
            public int portraitSize = 40;
        }

        public CanvasScaler scaler;
        public Vector2 landscapeReference = new Vector2(1920, 1080);
        public Vector2 portraitReference = new Vector2(1080, 1920);
        public RectEntry[] rects = new RectEntry[0];
        public TextEntry[] texts = new TextEntry[0];

        int lastW = -1, lastH = -1;

#if UNITY_EDITOR
        [ContextMenu("Lưu vị trí hiện tại -> NGANG")]
        void CaptureLandscape() { Capture(false); }
        [ContextMenu("Lưu vị trí hiện tại -> DỌC")]
        void CapturePortrait() { Capture(true); }
        [ContextMenu("Áp dụng lại theo màn hình hiện tại")]
        void ApplyNow() { Apply(); }

        void Capture(bool portrait)
        {
            UnityEditor.Undo.RecordObject(this, "Capture layout");
            for (int i = 0; i < rects.Length; i++)
            {
                RectEntry e = rects[i];
                if (e == null || e.target == null) continue;
                if (portrait) { e.portraitAnchor = e.target.anchorMin; e.portraitPos = e.target.anchoredPosition; e.portraitSize = e.target.sizeDelta; e.portraitScale = e.target.localScale.x; }
                else { e.landscapeAnchor = e.target.anchorMin; e.landscapePos = e.target.anchoredPosition; e.landscapeSize = e.target.sizeDelta; e.landscapeScale = e.target.localScale.x; }
            }
            for (int i = 0; i < texts.Length; i++)
            {
                TextEntry t = texts[i];
                if (t == null || t.target == null) continue;
                if (portrait) t.portraitSize = t.target.fontSize; else t.landscapeSize = t.target.fontSize;
            }
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif

        public static bool IsPortrait { get { return Screen.height > Screen.width; } }

        void Awake() { if (scaler == null) scaler = GetComponent<CanvasScaler>(); Apply(); }

        void Update()
        {
            if (Screen.width != lastW || Screen.height != lastH) Apply();
        }

        public void Apply()
        {
            lastW = Screen.width; lastH = Screen.height;
            bool portrait = lastH > lastW;
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = portrait ? portraitReference : landscapeReference;
                // ngang: khớp theo chiều cao; dọc: khớp theo chiều rộng
                scaler.matchWidthOrHeight = portrait ? 0f : 1f;
            }
            for (int i = 0; i < rects.Length; i++)
            {
                RectEntry e = rects[i];
                if (e == null || e.target == null || !e.apply) continue;
                Vector2 anchor = portrait ? e.portraitAnchor : e.landscapeAnchor;
                e.target.anchorMin = anchor; e.target.anchorMax = anchor;
                e.target.anchoredPosition = portrait ? e.portraitPos : e.landscapePos;
                Vector2 size = portrait ? e.portraitSize : e.landscapeSize;
                if (size.x > 0f && size.y > 0f) e.target.sizeDelta = size;
                if (!e.keepScale)
                {
                    float s = portrait ? e.portraitScale : e.landscapeScale;
                    e.target.localScale = new Vector3(s, s, 1f);
                }
            }
            for (int i = 0; i < texts.Length; i++)
            {
                TextEntry t = texts[i];
                if (t == null || t.target == null) continue;
                t.target.fontSize = portrait ? t.portraitSize : t.landscapeSize;
            }
        }
    }
}
