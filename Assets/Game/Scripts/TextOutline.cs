using UnityEngine;
using UnityEngine.UI;

namespace CherryGame
{
    /// <summary>
    /// Viền + bóng đổ cho Text bằng các bản sao đặt phía sau (không dùng Outline/Shadow mesh effect,
    /// vốn không hiển thị ổn định trên Luna). Tự đồng bộ chữ, cỡ, màu, alpha, vị trí với Text gốc.
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class TextOutline : MonoBehaviour
    {
        public Color outlineColor = new Color(0f, 0f, 0f, 0.95f);
        [Tooltip("Độ dày viền (px theo canvas). 0 = tự tính theo cỡ chữ")] public float thickness = 0f;
        public bool shadow = true;
        public Color shadowColor = new Color(0f, 0f, 0f, 0.6f);
        [Tooltip("Hướng bóng đổ, nhân với độ dày viền")] public Vector2 shadowDir = new Vector2(1f, -1.6f);

        Text source;
        RectTransform srcRt;
        Text[] copies;
        Vector2[] dirs;
        string lastText;
        int lastSize = -1;
        float lastAlpha = -1f;

        static readonly Vector2[] Ring =
        {
            new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1),
            new Vector2(0.7071f, 0.7071f), new Vector2(-0.7071f, 0.7071f), new Vector2(0.7071f, -0.7071f), new Vector2(-0.7071f, -0.7071f)
        };

        void Awake()
        {
            source = GetComponent<Text>();
            srcRt = source.rectTransform;
            Build();
        }

        void Build()
        {
            int n = Ring.Length + (shadow ? 1 : 0);
            copies = new Text[n];
            dirs = new Vector2[n];
            Transform parent = srcRt.parent;
            int index = srcRt.GetSiblingIndex();
            for (int i = 0; i < n; i++)
            {
                bool isShadow = shadow && i == 0;
                GameObject go = new GameObject(isShadow ? name + "_Shadow" : name + "_Outline", typeof(RectTransform));
                RectTransform rt = (RectTransform)go.transform;
                rt.SetParent(parent, false);
                rt.SetSiblingIndex(index + i); // nằm trước (vẽ sau lưng) Text gốc
                Text t = go.AddComponent<Text>();
                t.raycastTarget = false;
                t.color = isShadow ? shadowColor : outlineColor;
                copies[i] = t;
                dirs[i] = isShadow ? shadowDir : Ring[shadow ? i - 1 : i];
            }
            srcRt.SetSiblingIndex(index + n);
            Sync(true);
        }

        void OnEnable() { SetCopiesActive(true); }
        void OnDisable() { SetCopiesActive(false); }

        void SetCopiesActive(bool on)
        {
            if (copies == null) return;
            for (int i = 0; i < copies.Length; i++) if (copies[i] != null) copies[i].gameObject.SetActive(on);
        }

        void LateUpdate() { Sync(false); }

        void Sync(bool force)
        {
            if (copies == null || source == null) return;
            float alpha = source.color.a * source.canvasRenderer.GetAlpha();
            bool textChanged = force || source.text != lastText || source.fontSize != lastSize;
            float th = thickness > 0f ? thickness : Mathf.Max(2f, source.fontSize * 0.07f);
            for (int i = 0; i < copies.Length; i++)
            {
                Text c = copies[i];
                if (c == null) continue;
                if (textChanged)
                {
                    c.font = source.font; c.text = source.text; c.fontSize = source.fontSize; c.fontStyle = source.fontStyle;
                    c.alignment = source.alignment;
                    c.horizontalOverflow = source.horizontalOverflow; c.verticalOverflow = source.verticalOverflow;
                    c.supportRichText = false;
                }
                RectTransform rt = c.rectTransform;
                rt.anchorMin = srcRt.anchorMin; rt.anchorMax = srcRt.anchorMax; rt.pivot = srcRt.pivot;
                rt.sizeDelta = srcRt.sizeDelta;
                rt.localScale = srcRt.localScale;
                rt.localRotation = srcRt.localRotation;
                Vector2 off = dirs[i] * th;
                off.x *= srcRt.localScale.x; off.y *= srcRt.localScale.y;
                rt.anchoredPosition = srcRt.anchoredPosition + off;
                if (force || !Mathf.Approximately(alpha, lastAlpha)) c.canvasRenderer.SetAlpha(alpha);
            }
            lastText = source.text; lastSize = source.fontSize; lastAlpha = alpha;
        }
    }
}
