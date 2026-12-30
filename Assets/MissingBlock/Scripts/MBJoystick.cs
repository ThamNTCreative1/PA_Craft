using UnityEngine;

namespace MissingBlock
{
    /// On-screen joystick (visual + math only). Input comes from MBInput.
    /// Put this on the joystick background Image; `knob` is the child that moves.
    public class MBJoystick : MonoBehaviour
    {
        public RectTransform knob;
        [Tooltip("How far the knob can travel, as a fraction of the background radius.")]
        public float knobRange = 0.5f;
        [Tooltip("Touch area as a fraction of the background radius (1 = edge of the circle).")]
        public float touchArea = 1.15f;

        public Vector2 Direction { get; private set; }
        public bool IsHeld { get; private set; }

        RectTransform bg;
        RectTransform Bg { get { if (bg == null) bg = (RectTransform)transform; return bg; } }
        float Radius { get { return Bg.rect.width * 0.5f; } }

        /// Screen point → joystick local point (relative to its centre), using the canvas' own conversion.
        Vector2 Local(Vector2 screen)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(Bg, screen, null, out local);
            return local - Bg.rect.center;
        }

        public bool IsInside(Vector2 screen)
        {
            if (!isActiveAndEnabled) return false;
            return Local(screen).magnitude <= Radius * touchArea;
        }

        public void Press(Vector2 screen) { IsHeld = true; Drag(screen); }

        public void Drag(Vector2 screen)
        {
            if (!IsHeld) return;
            float max = Radius * knobRange;
            Vector2 d = Local(screen);
            if (d.magnitude > max) d = d.normalized * max;
            if (knob != null) knob.anchoredPosition = d;
            Direction = max > 0f ? d / max : Vector2.zero;
        }

        public void Release()
        {
            IsHeld = false;
            Direction = Vector2.zero;
            if (knob != null) knob.anchoredPosition = Vector2.zero;
        }

        /// Used by the tutorial to show the knob moving while nobody touches it.
        public void ShowKnob(Vector2 normalized)
        {
            if (IsHeld || knob == null) return;
            knob.anchoredPosition = normalized * Radius * knobRange;
        }
    }
}
