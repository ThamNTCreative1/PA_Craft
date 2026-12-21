using UnityEngine;

namespace PotionPlayable
{
    /// <summary>
    /// One UI arrow for the current target enemy (Screen Space - Overlay canvas).
    /// Target on screen: the arrow sits above its head pointing straight down at it (bobbing).
    /// Target off screen: the arrow sticks to the screen edge and points toward it.
    /// The arrow sprite points DOWN by default.
    /// </summary>
    public class TargetIndicator : MonoBehaviour
    {
        [SerializeField] private RectTransform _arrow;
        [SerializeField] private Camera _camera;
        [Tooltip("World offset above the target head where the arrow tip should be.")]
        [SerializeField] private float _headOffset = 1.1f;
        [Tooltip("Distance from the screen edge, in screen pixels at 1080 width.")]
        [SerializeField] private float _edgeMargin = 90f;
        [SerializeField] private float _bobPixels = 18f;
        [SerializeField] private float _bobSpeed = 6f;
        [SerializeField] private float _turnSpeed = 12f;

        private float _angle;

        private void Start()
        {
            if (_arrow != null) _arrow.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            PotionGame game = PotionGame.Instance;
            RagdollCharacter target = game != null && game.CurrentPhase == PotionGame.Phase.Destroy ? game.CurrentTarget : null;
            if (_arrow == null || _camera == null || target == null || target.Head == null)
            {
                if (_arrow != null && _arrow.gameObject.activeSelf) _arrow.gameObject.SetActive(false);
                return;
            }

            if (!_arrow.gameObject.activeSelf) _arrow.gameObject.SetActive(true);

            float scale = Screen.width / 1080f;
            float margin = _edgeMargin * scale;
            float arrowHalf = Mathf.Max(_arrow.rect.width, _arrow.rect.height) * 0.5f * _arrow.lossyScale.x;

            Vector3 world = target.Head.position + Vector3.up * _headOffset;
            Vector3 screen = _camera.WorldToScreenPoint(world);

            bool onScreen = screen.z > 0f &&
                            screen.x > margin && screen.x < Screen.width - margin &&
                            screen.y > margin && screen.y < Screen.height - margin;

            Vector2 pos;
            float wantedAngle;
            if (onScreen)
            {
                // above the head, pointing down at it
                float bob = (Mathf.Sin(Time.time * _bobSpeed) * 0.5f + 0.5f) * _bobPixels * scale;
                pos = new Vector2(screen.x, screen.y + arrowHalf + bob);
                wantedAngle = 0f;
            }
            else
            {
                Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
                Vector2 dir = (Vector2)screen - center;
                if (screen.z < 0f) dir = -dir;
                if (dir.sqrMagnitude < 0.01f) dir = Vector2.down;

                // clamp the direction ray to the screen rectangle (minus margin)
                float halfW = Screen.width * 0.5f - margin - arrowHalf;
                float halfH = Screen.height * 0.5f - margin - arrowHalf;
                float k = Mathf.Min(Mathf.Abs(dir.x) > 0.001f ? halfW / Mathf.Abs(dir.x) : float.MaxValue,
                    Mathf.Abs(dir.y) > 0.001f ? halfH / Mathf.Abs(dir.y) : float.MaxValue);
                pos = center + dir * k;

                // sprite points down (0,-1): rotate it onto dir
                wantedAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
            }

            _angle = Mathf.LerpAngle(_angle, wantedAngle, 1f - Mathf.Exp(-_turnSpeed * Time.deltaTime));
            _arrow.position = pos;
            _arrow.rotation = Quaternion.Euler(0f, 0f, _angle);
        }
    }
}
