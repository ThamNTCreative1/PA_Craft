using System;
using UnityEngine;

namespace MissingBlock
{
    /// Gameplay input:
    /// - joystick: polled from UnityEngine.Input (a finger that starts on the joystick moves the player until lifted),
    /// - look / tap: EventSystem pointer events from the full-screen LookArea (see LookArea.cs), forwarded to LookDown/LookDrag/LookUp.
    [DefaultExecutionOrder(-100)]   // read input before PlayerController uses it (no one-frame lag)
    public class MBInput : MonoBehaviour
    {
        public MBJoystick joystick;
        [Tooltip("Tap / drag threshold in pixels of a 1080-wide screen (scaled to the real screen).")]
        public float tapMaxPixels = 70f;
        /// Luna reports Screen and touches in CSS pixels (e.g. 390 wide) while the editor uses real pixels (1080):
        /// scale pixel values by the short screen side so behaviour is the same everywhere.
        public static float PixelScale { get { return Mathf.Max(1f, Mathf.Min(Screen.width, Screen.height)) / 1080f; } }
        float TapPx { get { return tapMaxPixels * PixelScale; } }
        public float tapMaxTime = 0.6f;

        /// When true, new touches are ignored (chest panel open, game over).
        public bool Blocked;
        public event Action<Vector2> OnTap;
        /// Fired once, the first time the player drags to look around.
        public event Action OnFirstLook;
        bool lookedOnce;

        // finger slots: id -1 = free
        int joyFinger = -999, lookFinger = -999;
        Vector2 lookLast, lookStart; float lookStartTime;
        Vector2 lookDelta;
        float ignoreUntil;
        bool mouseHeld;
        bool touchSeen;
        bool joyPending;   // joystick finger went down while blocked: press when unblocked
        bool lookNoTap;    // look finger went down while blocked: never counts as a tap

        /// True while a finger (or the mouse) is dragging the look area.
        public bool IsLooking { get { return lookFinger != -999; } }

        public Vector2 ConsumeLookDelta() { Vector2 d = lookDelta; lookDelta = Vector2.zero; return d; }
        public void IgnoreFor(float seconds) { ignoreUntil = Time.realtimeSinceStartup + seconds; }

        /// Stops the current joystick/look effect but keeps tracking fingers that are still down,
        /// so a drag started during a chest animation keeps working as soon as input is unblocked.
        public void ReleaseAll()
        {
            if (joystick != null) joystick.Release();
            if (joyFinger != -999) joyPending = true;
            lookNoTap = true; lookDelta = Vector2.zero;
        }

        void Update()
        {
            int count = Input.touchCount;
            if (count > 0)
            {
                if (!touchSeen)
                {
                    touchSeen = true;
                    // a slot taken by an emulated mouse press would block the real finger
                    if (joyFinger == -1) { if (joystick != null) joystick.Release(); joyFinger = -999; }
                    mouseHeld = false;
                }
                for (int i = 0; i < count; i++)
                {
                    Touch t = Input.GetTouch(i);
                    if (t.phase == TouchPhase.Began)
                    {
                        // a recycled id whose "Ended" we never got: drop the old slot first
                        if (t.fingerId == joyFinger) Drop(t.fingerId);
                        Down(t.fingerId, t.position);
                    }
                    else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) Up(t.fingerId, t.position);
                    else Held(t.fingerId, t.position);
                }
            }
            // free slots whose finger is gone without an Ended/Canceled event (happens in some browsers)
            if (joyFinger >= 0 && !TouchAlive(joyFinger)) Drop(joyFinger);
            if (touchSeen) return;

            // mouse: editor and desktop browsers
            Vector2 m = Input.mousePosition;
            if (Input.GetMouseButtonDown(0)) { if (mouseHeld) Drop(-1); mouseHeld = true; Down(-1, m); }
            else if (mouseHeld && Input.GetMouseButton(0)) Held(-1, m);
            if (mouseHeld && !Input.GetMouseButton(0)) { mouseHeld = false; Up(-1, m); }
        }

        static bool TouchAlive(int id)
        {
            for (int i = 0; i < Input.touchCount; i++) if (Input.GetTouch(i).fingerId == id) return true;
            return false;
        }

        /// Release a slot without treating it as a tap.
        void Drop(int id)
        {
            if (id == joyFinger) { if (joystick != null) joystick.Release(); joyFinger = -999; joyPending = false; }
        }

        // ---------- joystick (polled) ----------
        void Down(int id, Vector2 p)
        {
            if (joyFinger != -999 || joystick == null || !joystick.IsInside(p)) return;   // everything else is the LookArea's job
            bool held = Blocked || Time.realtimeSinceStartup < ignoreUntil;   // track the finger, apply it once unblocked
            joyFinger = id; joyPending = held;
            if (!held) joystick.Press(p);
        }

        void Held(int id, Vector2 p)
        {
            if (id != joyFinger || Blocked) return;
            if (joyPending) { joyPending = false; joystick.Press(p); }
            else joystick.Drag(p);
        }

        void Up(int id, Vector2 p)
        {
            if (id == joyFinger) { joystick.Release(); joyFinger = -999; joyPending = false; }
        }

        // ---------- look / tap (EventSystem pointer events from LookArea) ----------
        public void LookDown(int id, Vector2 p)
        {
            if (lookFinger != -999) return;                                 // one look finger at a time
            if (joystick != null && joystick.IsInside(p)) return;           // that finger belongs to the joystick
            bool held = Blocked || Time.realtimeSinceStartup < ignoreUntil;
            lookFinger = id; lookLast = lookStart = p; lookStartTime = Time.realtimeSinceStartup; lookNoTap = held;
        }

        public void LookDrag(int id, Vector2 p)
        {
            if (id != lookFinger) return;
            if (!Blocked) lookDelta += p - lookLast;
            lookLast = p;
            if (!Blocked && !lookedOnce && (p - lookStart).magnitude > TapPx) { lookedOnce = true; if (OnFirstLook != null) OnFirstLook(); }
        }

        public void LookUp(int id, Vector2 p)
        {
            if (id != lookFinger) return;
            lookFinger = -999;
            bool isTap = !lookNoTap && !Blocked && (p - lookStart).magnitude <= TapPx && Time.realtimeSinceStartup - lookStartTime <= tapMaxTime;
            lookNoTap = false;
            if (isTap && OnTap != null) OnTap(p);
        }
    }
}
