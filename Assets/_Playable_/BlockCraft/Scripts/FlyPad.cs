using UnityEngine;
using UnityEngine.UI;

namespace BlockCraft
{
    /// <summary>
    /// FLY toggle (bottom right) with the up / down buttons that appear next to it while flying.
    /// Layout is authored in the scene; the script only shifts the whole pad clear of the notch in landscape,
    /// swaps colours / icon and plays the pop.
    /// </summary>
    public class FlyPad : MonoBehaviour
    {
        [Tooltip("Full-screen container of the pad")]
        [SerializeField] private RectTransform _root;
        [SerializeField] private RectTransform _button;
        [SerializeField] private Image _face;
        [SerializeField] private Image _ring;
        [SerializeField] private Image _icon;
        [SerializeField] private Sprite _iconIdle;
        [SerializeField] private Sprite _iconFlying;
        [SerializeField] private CanvasGroup _altitude;
        [SerializeField] private Image _upFace, _upRing, _downFace, _downRing;
        [SerializeField] private Vector2 _landscapeOffset = new Vector2(-110f, -40f);

        [Header("Colours")]
        [SerializeField] private Color _faceIdle = new Color(0.071f, 0.102f, 0.18f, 0.74f);
        [SerializeField] private Color _faceFlying = new Color(0.118f, 0.251f, 0.078f, 0.8f);
        [SerializeField] private Color _ringIdle = new Color(1f, 1f, 1f, 0.38f);
        [SerializeField] private Color _ringFlying = new Color(0.561f, 0.886f, 0.227f, 1f);
        [SerializeField] private Color _smallIdle = new Color(0.047f, 0.071f, 0.125f, 0.38f);

        private const int None = -1000;
        private Vector3 _buttonScale = Vector3.one;
        private float _pop = 1f;
        private int _upId = None, _downId = None;

        public bool Flying { get; private set; }

        /// <summary>+1 rising, -1 sinking, 0 none.</summary>
        public float Lift { get { return (_upId != None ? 1f : 0f) - (_downId != None ? 1f : 0f); } }

        private void Awake()
        {
            _buttonScale = _button.localScale;
            SetFlying(false);
            _pop = 1f;
        }

        public void Show(bool visible)
        {
            if (_root.gameObject.activeSelf != visible) _root.gameObject.SetActive(visible);
            _upId = _downId = None;
        }

        public void SetFlying(bool flying)
        {
            Flying = flying;
            _icon.sprite = flying ? _iconFlying : _iconIdle;
            _face.color = flying ? _faceFlying : _faceIdle;
            _ring.color = flying ? _ringFlying : _ringIdle;
            _pop = 0f;
            _upId = _downId = None;
            _altitude.alpha = 0f;
            _altitude.gameObject.SetActive(flying);
        }

        public bool HitsToggle(Vector2 screen)
        {
            return Hits(_button, screen, 1.2f);
        }

        /// <summary>Takes the press when it is on the up or down button.</summary>
        public bool TryPress(Pointers.Pointer p)
        {
            if (!Flying || !_root.gameObject.activeSelf) return false;
            if (Hits(_upFace.rectTransform, p.Position, 1.25f)) _upId = p.Id;
            else if (Hits(_downFace.rectTransform, p.Position, 1.25f)) _downId = p.Id;
            else return false;
            return true;
        }

        public void Tick(float dt)
        {
            if (_upId != None && Pointers.Get(_upId) == null) _upId = None;
            if (_downId != None && Pointers.Get(_downId) == null) _downId = None;
            _root.anchoredPosition = Screen.width > Screen.height ? _landscapeOffset : Vector2.zero;
            if (_pop < 1f)
            {
                _pop = Mathf.Min(1f, _pop + dt / 0.26f);
                _button.localScale = _buttonScale * (1f + 0.24f * Mathf.Sin(_pop * Mathf.PI));
            }

            if (!Flying) return;
            if (_altitude.alpha < 1f) _altitude.alpha = Mathf.Min(1f, _altitude.alpha + dt / 0.32f);
            Paint(_upFace, _upRing, _upId != None);
            Paint(_downFace, _downRing, _downId != None);
        }

        private void Paint(Image face, Image ring, bool pressed)
        {
            face.color = pressed ? new Color(_faceFlying.r, _faceFlying.g, _faceFlying.b, 0.7f) : _smallIdle;
            ring.color = pressed ? new Color(_ringFlying.r, _ringFlying.g, _ringFlying.b, 0.9f) : new Color(1f, 1f, 1f, 0.22f);
        }

        /// <summary>Round hit area, a bit larger than the picture.</summary>
        private bool Hits(RectTransform target, Vector2 screen, float slack)
        {
            if (!target.gameObject.activeInHierarchy) return false;
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(target, screen, null, out local)) return false;
            return local.magnitude <= target.rect.width * 0.5f * slack;
        }
    }
}
