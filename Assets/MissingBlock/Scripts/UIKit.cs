using UnityEngine;
using UnityEngine.UI;

namespace MissingBlock
{
    /// Small helpers to build Minecraft-style uGUI at runtime. Sizes are in "Minecraft pixels" × MBAssets.PixelScale.
    public static class UIKit
    {
        public static float Px(float mcPixels) => mcPixels * MBAssets.PixelScale;

        public static RectTransform Rect(string name, Transform parent, Vector2 size, Vector2 anchoredPos, Vector2? anchor = null, Vector2? pivot = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            Vector2 a = anchor ?? new Vector2(0.5f, 0.5f);
            rt.anchorMin = rt.anchorMax = a;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size; rt.anchoredPosition = anchoredPos;
            return rt;
        }

        public static RectTransform Stretch(string name, Transform parent)
        {
            var rt = Rect(name, parent, Vector2.zero, Vector2.zero);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static Image Image(string name, Transform parent, Sprite sprite, Vector2 size, Vector2 pos, Vector2? anchor = null, Vector2? pivot = null, bool sliced = false, bool raycast = false)
        {
            var rt = Rect(name, parent, size, pos, anchor, pivot);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite; img.raycastTarget = raycast;
            img.type = sliced ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            img.preserveAspect = !sliced;
            return img;
        }

        public static Text Text(string name, Transform parent, string text, Font font, int size, Color color, Vector2 rectSize, Vector2 pos, TextAnchor align = TextAnchor.MiddleCenter, Vector2? anchor = null, Vector2? pivot = null)
        {
            var rt = Rect(name, parent, rectSize, pos, anchor, pivot);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font; t.fontSize = size; t.color = color; t.text = text; t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false; t.fontStyle = FontStyle.Bold;
            return t;
        }

        /// White text with a thick black border + drop shadow.
        /// Luna drops UI mesh effects (Outline/Shadow), so the border is made of real black Text copies
        /// placed behind the label. Returns the label; its parent is the container to move/hide.
        public static Text ShadowText(string name, Transform parent, string text, Font font, int size, Color color, Vector2 rectSize, Vector2 pos, TextAnchor align = TextAnchor.MiddleCenter, Vector2? anchor = null, Vector2? pivot = null, float border = 4f)
        {
            var container = Rect(name, parent, rectSize, pos, anchor, pivot);
            var copies = new System.Collections.Generic.List<Text>();
            var offsets = new System.Collections.Generic.List<Vector2> { new Vector2(border * 1.5f, -border * 1.8f) }; // drop shadow first (furthest back)
            for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f; offsets.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * border); }
            for (int i = 0; i < offsets.Count; i++)
            {
                var c = Text(i == 0 ? "Shadow" : "Border" + i, container, text, font, size, i == 0 ? new Color(0, 0, 0, 0.85f) : Color.black, Vector2.zero, offsets[i], align);
                var crt = c.rectTransform; crt.anchorMin = Vector2.zero; crt.anchorMax = Vector2.one; crt.offsetMin = offsets[i]; crt.offsetMax = offsets[i];
                copies.Add(c);
            }
            var label = Text("Label", container, text, font, size, color, Vector2.zero, Vector2.zero, align);
            var lrt = label.rectTransform; lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one; lrt.offsetMin = lrt.offsetMax = Vector2.zero;
            var sync = label.gameObject.AddComponent<TextBorder>(); sync.copies = copies.ToArray();
            return label;
        }

        public static Outline Outline(Graphic g, Color c, float px)
        {
            var o = g.gameObject.AddComponent<Outline>(); o.effectColor = c; o.effectDistance = new Vector2(px, -px); return o;
        }
    }
}
