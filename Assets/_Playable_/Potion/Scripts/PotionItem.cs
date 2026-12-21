using DG.Tweening;
using UnityEngine;

namespace PotionPlayable
{
    /// <summary>The draggable potion. Touching the player ragdoll powers it up.</summary>
    public class PotionItem : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rb;
        [SerializeField] private TargetJoint2D _joint;
        [SerializeField] private GameObject _hint;
        [SerializeField] private float _deliverDistance = 1.3f;

        private bool _consumed;

        public bool IsConsumed => _consumed;

        private void Awake()
        {
            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
            if (_joint == null) _joint = GetComponent<TargetJoint2D>();
            if (_joint != null)
            {
                // reference values (TargetJoint2D on the potion in the original playable)
                _joint.autoConfigureTarget = false;
                _joint.maxForce = 10000f;
                _joint.frequency = 5f;
                _joint.dampingRatio = 1f;
                _joint.enabled = false;
            }
        }

        /// <summary>Like the reference: touching anywhere pulls the potion to the finger.</summary>
        public bool Grab(Vector2 worldPoint)
        {
            if (_consumed || _joint == null) return false;

            _joint.anchor = Vector2.zero;
            _joint.target = worldPoint;
            _joint.enabled = true;
            return true;
        }

        public void DragTo(Vector2 worldPoint)
        {
            if (_joint != null && _joint.enabled) _joint.target = worldPoint;
        }

        public void Release()
        {
            if (_joint != null) _joint.enabled = false;
        }

        private void Update()
        {
            if (_consumed) return;
            PotionGame game = PotionGame.Instance;
            if (game == null || game.Player == null || game.Player.Head == null) return;

            if (Vector2.Distance(_rb.position, game.Player.Head.position) <= _deliverDistance) Deliver();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_consumed) return;
            RagdollPart part = collision.collider.GetComponent<RagdollPart>();
            if (part != null && part.Owner != null && part.Owner.IsPlayer) Deliver();
        }

        private void Deliver()
        {
            if (_consumed) return;
            _consumed = true;

            Release();
            if (_hint != null) _hint.SetActive(false);

            Collider2D[] cols = GetComponents<Collider2D>();
            for (int i = 0; i < cols.Length; i++) cols[i].enabled = false;
            _rb.bodyType = RigidbodyType2D.Kinematic;

            PotionGame game = PotionGame.Instance;
            Vector3 target = game != null && game.Player != null && game.Player.Head != null
                ? game.Player.Head.position
                : transform.position;

            DOTween.Sequence()
                .Append(transform.DOMove(target, 0.2f).SetEase(Ease.OutQuad))
                .Join(transform.DOScale(0f, 0.25f).SetEase(Ease.InBack))
                .OnComplete(() => gameObject.SetActive(false))
                .SetLink(gameObject);

            if (game != null) game.OnPotionDelivered();
        }
    }
}
