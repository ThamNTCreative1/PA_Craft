using UnityEngine;
using UnityEngine.UI;

namespace MissingBlock
{
    /// Keeps the black border copies (built by UIKit.ShadowText) in sync with the label's text and font size.
    /// Luna-safe replacement for UnityEngine.UI.Outline / Shadow.
    [ExecuteAlways]
    [RequireComponent(typeof(Text))]
    public class TextBorder : MonoBehaviour
    {
        public Text[] copies;
        Text label;
        string lastText; int lastSize; Font lastFont;

        void OnEnable() { label = GetComponent<Text>(); Sync(true); }
        void LateUpdate() { Sync(false); }

        void Sync(bool force)
        {
            if (!label || copies == null) return;
            if (!force && label.text == lastText && label.fontSize == lastSize && label.font == lastFont) return;
            lastText = label.text; lastSize = label.fontSize; lastFont = label.font;
            foreach (var c in copies)
            {
                if (!c) continue;
                c.text = label.text; c.fontSize = label.fontSize; c.font = label.font;
                c.alignment = label.alignment; c.fontStyle = label.fontStyle;
            }
        }
    }
}
