using UnityEngine;
using UnityEngine.UI;

namespace CFZA.Playable
{
    /// <summary>
    /// Luna-safe text outline / drop shadow. UGUI Outline/Shadow mesh effects render badly in Luna,
    /// so this builds plain Text copies behind the source text (as earlier siblings) and keeps them
    /// in sync (text, size, scale, alpha, active state).
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class TextOutlineCopies : MonoBehaviour
    {
        public Color outlineColor = Color.black;
        public float outlineSize = 4f;
        public bool shadow = true;
        public Color shadowColor = new Color(0f, 0f, 0f, 0.6f);
        public Vector2 shadowOffset = new Vector2(6f, -8f);

        private Text src;
        private Text[] copies;
        private Vector2[] offsets;
        private Color[] baseColors;
        private string lastText;

        private void Awake()
        {
            src = GetComponent<Text>();
            Build();
        }

        private void Build()
        {
            float d = outlineSize;
            var offs = new System.Collections.Generic.List<Vector2>();
            var cols = new System.Collections.Generic.List<Color>();
            if (shadow) { offs.Add(shadowOffset); cols.Add(shadowColor); }
            Vector2[] dirs = { new Vector2(-d, 0), new Vector2(d, 0), new Vector2(0, -d), new Vector2(0, d),
                               new Vector2(-d, -d) * 0.71f, new Vector2(d, -d) * 0.71f, new Vector2(-d, d) * 0.71f, new Vector2(d, d) * 0.71f };
            foreach (var v in dirs) { offs.Add(v); cols.Add(outlineColor); }
            offsets = offs.ToArray();
            baseColors = cols.ToArray();
            copies = new Text[offsets.Length];
            var parent = transform.parent;
            int index = transform.GetSiblingIndex();
            for (int i = 0; i < copies.Length; i++)
            {
                var go = new GameObject(name + "_outline" + i, typeof(RectTransform));
                go.layer = gameObject.layer;
                var rt = (RectTransform)go.transform;
                rt.SetParent(parent, false);
                rt.SetSiblingIndex(index);   // behind the source text
                index++;
                var t = go.AddComponent<Text>();
                t.raycastTarget = false;
                copies[i] = t;
            }
            Sync(true);
        }

        private void Sync(bool force)
        {
            if (copies == null || src == null) return;
            var srt = src.rectTransform;
            for (int i = 0; i < copies.Length; i++)
            {
                var c = copies[i];
                if (c == null) continue;
                if (force || lastText != src.text)
                {
                    c.font = src.font;
                    c.fontSize = src.fontSize;
                    c.fontStyle = src.fontStyle;
                    c.alignment = src.alignment;
                    c.horizontalOverflow = src.horizontalOverflow;
                    c.verticalOverflow = src.verticalOverflow;
                    c.text = src.text;
                }
                var rt = c.rectTransform;
                rt.anchorMin = srt.anchorMin;
                rt.anchorMax = srt.anchorMax;
                rt.pivot = srt.pivot;
                rt.sizeDelta = srt.sizeDelta;
                rt.localScale = srt.localScale;
                rt.localRotation = srt.localRotation;
                Vector3 off = srt.localRotation * new Vector3(offsets[i].x * srt.localScale.x, offsets[i].y * srt.localScale.y, 0f);
                rt.anchoredPosition = srt.anchoredPosition + new Vector2(off.x, off.y);
                Color bc = baseColors[i];
                bc.a *= src.color.a;
                c.color = bc;
                c.enabled = src.enabled;
            }
            lastText = src.text;
        }

        private void LateUpdate() { Sync(false); }

        private void OnEnable() { SetCopiesActive(true); Sync(true); }
        private void OnDisable() { SetCopiesActive(false); }

        private void SetCopiesActive(bool a)
        {
            if (copies == null) return;
            for (int i = 0; i < copies.Length; i++) if (copies[i] != null) copies[i].gameObject.SetActive(a);
        }
    }
}
