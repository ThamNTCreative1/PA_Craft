using UnityEngine;

namespace PotionPlayable
{
    /// <summary>
    /// Reference camera: smoothly follows the target with an offset (0, 2) at speed 5.
    /// Because the dragged head chases the finger while the camera chases the head, holding the finger
    /// away from the centre keeps the character flying that way - exactly like the reference.
    /// Only the floor limit is kept so the camera never dips below its start height.
    /// </summary>
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector2 _followOffset = new Vector2(0f, 2f);
        [SerializeField] private float _followSpeed = 5f;

        private float _minY;
        private bool _following;

        private void Awake()
        {
            _minY = transform.position.y;
        }

        public void SetFollowing(bool follow)
        {
            _following = follow;
        }

        private void LateUpdate()
        {
            if (!_following || _target == null) return;

            Vector3 pos = transform.position;
            Vector2 goal = (Vector2)_target.position + _followOffset;
            goal.y = Mathf.Max(goal.y, _minY);
            float k = 1f - Mathf.Exp(-_followSpeed * Time.deltaTime);
            pos.x = Mathf.Lerp(pos.x, goal.x, k);
            pos.y = Mathf.Lerp(pos.y, goal.y, k);
            transform.position = pos;
        }
    }
}
