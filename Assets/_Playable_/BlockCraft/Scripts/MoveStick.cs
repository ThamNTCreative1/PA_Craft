using UnityEngine;

namespace BlockCraft
{
    /// <summary>
    /// Virtual stick (any finger / mouse). While walking the finger can start anywhere: the stick jumps under it and
    /// returns to its authored place on release. While building it only reacts around its authored place, so every
    /// other tap builds. A short press without a drag on the stick is reported as a tap.
    /// </summary>
    public class MoveStick : MonoBehaviour
    {
        [SerializeField] private RectTransform _canvasRect;
        [Tooltip("Anchored to the bottom-left corner of the full-screen HUD")]
        [SerializeField] private RectTransform _base;
        [SerializeField] private RectTransform _knob;
        [SerializeField] private float _radius = 105f;
        [SerializeField] private float _deadZone = 0.14f;
        [Tooltip("Added to the authored position in landscape (notch side)")]
        [SerializeField] private Vector2 _landscapeOffset = new Vector2(110f, -40f);

        public Vector2 Value { get; private set; }
        public bool Held { get; private set; }
        public Vector2 Home { get { return Screen.width > Screen.height ? _home + _landscapeOffset : _home; } }
        public float Radius { get { return _radius; } }

        private Vector2 _home;
        private Vector2 _origin;
        private float _downTime;
        private bool _dragged;
        private int _pointer;
        private Vector2 _lastScreen;
        private int _screenW, _screenH, _settle;

        private void Awake()
        {
            _home = _base.anchoredPosition;
            _origin = _home;
        }

        public void Show(bool visible)
        {
            if (_base.gameObject.activeSelf != visible) _base.gameObject.SetActive(visible);
            if (!visible) Release();
        }

        private Vector2 OnCanvas(Vector2 m)
        {
            Vector2 size = _canvasRect.rect.size;
            return new Vector2(m.x / Mathf.Max(1, Screen.width) * size.x, m.y / Mathf.Max(1, Screen.height) * size.y);
        }

        /// <summary>Tries to take a new press. True = the stick owns it.</summary>
        public bool TryPress(Pointers.Pointer pointer, bool anywhere)
        {
            if (Held || !_base.gameObject.activeSelf) return false;
            Vector2 p = OnCanvas(pointer.Position);
            bool onStick = (p - Home).magnitude <= _radius * 1.5f;
            if (!onStick && !anywhere) return false;
            Held = true;
            _pointer = pointer.Id;
            _lastScreen = pointer.Position;
            _dragged = false;
            _downTime = Time.time;
            _origin = onStick ? Home : p;
            _base.anchoredPosition = _origin;
            return true;
        }

        /// <summary>Updates the drag. Returns true when the press ended as a short tap on the stick.</summary>
        public bool Tick()
        {
            if (Screen.width != _screenW || Screen.height != _screenH)
            {
                // rotated: the canvas changed size, so an old drag origin means nothing any more
                _screenW = Screen.width;
                _screenH = Screen.height;
                _settle = 3; // the canvas scaler needs a frame or two to follow
            }

            if (_settle > 0)
            {
                _settle--;
                _origin = Held ? OnCanvas(_lastScreen) : Home;
                _base.anchoredPosition = _origin;
            }

            if (!Held) return false;
            Pointers.Pointer finger = Pointers.Get(_pointer);
            if (finger == null)
            {
                bool tap = !_dragged && Time.time - _downTime < 0.3f;
                Release();
                return tap;
            }

            _lastScreen = finger.Position;
            Vector2 v = (OnCanvas(finger.Position) - _origin) / _radius;
            if (v.magnitude > 1f) v = v.normalized;
            _knob.anchoredPosition = v * _radius;
            if (v.magnitude < _deadZone) v = Vector2.zero;
            else _dragged = true;
            Value = v;
            return false;
        }

        /// <summary>Tutorial: shows the knob being dragged (ignored while the player holds the stick).</summary>
        public void Demo(Vector2 offset)
        {
            if (!Held) _knob.anchoredPosition = offset;
        }

        public void Release()
        {
            Held = false;
            Value = Vector2.zero;
            _knob.anchoredPosition = Vector2.zero;
            _base.anchoredPosition = Home;
        }
    }
}
