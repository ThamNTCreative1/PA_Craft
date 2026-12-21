using UnityEngine;

namespace PotionPlayable
{
    /// <summary>One limb of a ragdoll. Forwards impacts to its owner.</summary>
    public class RagdollPart : MonoBehaviour
    {
        [SerializeField] private RagdollCharacter _owner;
        [SerializeField] private GameObject _skin;
        [SerializeField] private GameObject _meat;

        [SerializeField] private float _playerHitMultiplier = 1.5f;
        [SerializeField] private float _propHitMultiplier = 0.8f;
        [SerializeField] private float _wallHitMinSpeed = 9f;

        public RagdollCharacter Owner => _owner;

        public void ShowWound()
        {
            if (_skin != null) _skin.SetActive(false);
            if (_meat != null) _meat.SetActive(true);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_owner == null || _owner.IsPlayer || _owner.IsDead) return;

            PotionGame game = PotionGame.Instance;
            if (game == null || game.CurrentPhase != PotionGame.Phase.Destroy) return;

            float speed = collision.relativeVelocity.magnitude;
            Vector2 point = transform.position; // (contact-point APIs avoided for Luna compatibility)
            Vector2 direction = -collision.relativeVelocity;

            RagdollPart other = collision.collider.GetComponent<RagdollPart>();
            if (other != null && other.Owner != null && other.Owner.IsPlayer)
            {
                _owner.TakeHit(speed * _playerHitMultiplier, point, direction, this);
                return;
            }

            Rigidbody2D otherRb = collision.rigidbody;
            if (otherRb != null && otherRb.bodyType == RigidbodyType2D.Dynamic)
            {
                _owner.TakeHit(speed * _propHitMultiplier, point, direction, this);
                return;
            }

            if (speed >= _wallHitMinSpeed) _owner.TakeHit(speed, point, direction, this);
        }
    }
}
