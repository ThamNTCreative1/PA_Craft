using UnityEngine;

namespace PotionPlayable
{
    /// <summary>
    /// After the potion: a hand (Screen Space - Overlay UI) repeatedly drags from the player to the current target,
    /// showing "drag the monster onto them". Hidden on the first touch of the destroy phase.
    /// Size / sprite / pivot are authored in the scene; only the position follows the characters.
    /// </summary>
    public class TutorialDragHand : MonoBehaviour
    {
        [SerializeField] private RectTransform _hand;
        [SerializeField] private Camera _camera;
        [SerializeField] private float _moveTime = 1.1f;
        [SerializeField] private float _holdTime = 0.35f;
        [SerializeField] private float _pressScale = 0.85f;
        [Tooltip("Keep the hand this fraction of the screen width away from the edges.")]
        [SerializeField] private float _screenMargin = 0.15f;

        private bool _shown;
        private bool _done;
        private float _startTime;
        private Vector3 _baseScale = Vector3.one;

        private void Start()
        {
            if (_hand != null)
            {
                _baseScale = _hand.localScale;
                _hand.gameObject.SetActive(false);
            }
        }

        public void Show()
        {
            if (_done || _hand == null) return;
            _shown = true;
            _startTime = Time.time;
            _hand.gameObject.SetActive(true);
        }

        public void Hide()
        {
            _done = true;
            _shown = false;
            if (_hand != null) _hand.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (!_shown || _hand == null || _camera == null) return;

            PotionGame game = PotionGame.Instance;
            RagdollCharacter target = game != null ? game.CurrentTarget : null;
            if (game == null || game.Player == null || game.Player.Head == null || target == null || target.Head == null)
            {
                _hand.gameObject.SetActive(false);
                return;
            }

            if (!_hand.gameObject.activeSelf) _hand.gameObject.SetActive(true);

            Vector2 from = ClampToScreen(_camera.WorldToScreenPoint(game.Player.Head.position));
            // target may be off screen: drag toward the screen edge in its direction (where the arrow is)
            Vector2 to = ClampToScreen(_camera.WorldToScreenPoint(target.Head.position));

            float cycle = _holdTime + _moveTime + _holdTime;
            float t = (Time.time - _startTime) % cycle;
            float press;
            Vector2 pos;
            if (t < _holdTime)
            {
                pos = from;
                press = t / _holdTime; // pressing down
            }
            else if (t < _holdTime + _moveTime)
            {
                float u = (t - _holdTime) / _moveTime;
                u = u * u * (3f - 2f * u);
                pos = Vector2.Lerp(from, to, u);
                press = 1f;
            }
            else
            {
                pos = to;
                press = 1f - (t - _holdTime - _moveTime) / _holdTime; // releasing
            }

            _hand.position = pos;
            _hand.localScale = _baseScale * Mathf.Lerp(1f, _pressScale, press);
        }

        private Vector2 ClampToScreen(Vector3 screen)
        {
            float mx = Screen.width * _screenMargin;
            float my = Screen.height * _screenMargin * 0.6f;
            return new Vector2(Mathf.Clamp(screen.x, mx, Screen.width - mx), Mathf.Clamp(screen.y, my, Screen.height - my));
        }
    }
}
