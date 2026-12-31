using UnityEngine;

namespace BattleHub
{
    /// <summary>One fighter: drops onto the field, takes its weapon, then plays the clash moves.</summary>
    public sealed class HubFighter : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [Tooltip("Squashed on landing; pivot on the feet")]
        [SerializeField] private Transform body;
        [SerializeField] private GameObject weapon;
        [Tooltip("Tip of the weapon: muzzle or blade")]
        [SerializeField] private Transform tip;
        [SerializeField] private float dropHeight = 2.6f;
        [SerializeField] private float dropTime = 0.24f;
        [SerializeField] private float receiveTime = 0.5f;

        private Vector3 _home;
        private float _drop = -1f, _squash = -1f, _receive = -1f;
        private bool _landed;

        public bool Placed { get; private set; }
        public bool Armed { get; private set; }
        public Vector3 Home { get { return _home; } }
        public Vector3 TipPosition { get { return tip.position; } }

        private void Awake()
        {
            _home = transform.position;
            weapon.SetActive(false);
        }

        public void SetHome(float x)
        {
            _home = new Vector3(x, _home.y, _home.z);
            transform.position = new Vector3(x, transform.position.y, _home.z);
        }

        public void Drop()
        {
            Placed = true;
            gameObject.SetActive(true);
            _drop = 0f;
            transform.position = _home + Vector3.up * dropHeight;
            Play("idle");
        }

        public void Equip()
        {
            Armed = true;
            weapon.SetActive(true);
            _receive = 0f;
            Play("receive");
        }

        /// <summary>Clash move, cancels a weapon pick-up still running.</summary>
        public void Act(string state)
        {
            _receive = -1f;
            Play(state);
        }

        private void Play(string state) { animator.Play(state, 0, 0f); }

        public void MoveTo(float x) { transform.position = new Vector3(x, _home.y, _home.z); }

        /// <returns>true once, on the frame the feet touch the ground</returns>
        public bool TakeLanding()
        {
            bool now = _landed;
            _landed = false;
            return now;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (_drop >= 0f)
            {
                _drop += dt / dropTime;
                float k = Mathf.Min(1f, _drop);
                transform.position = _home + Vector3.up * (dropHeight * (1f - k * k));
                if (_drop >= 1f)
                {
                    _drop = -1f;
                    _squash = 0f;
                    _landed = true;
                }
            }

            if (_squash >= 0f)
            {
                _squash += dt / 0.28f;
                float s = _squash >= 1f ? 0f : Mathf.Sin(_squash * Mathf.PI * 2f) * (1f - _squash) * 0.16f;
                body.localScale = new Vector3(1f + s, 1f - s, 1f);
                if (_squash >= 1f) _squash = -1f;
            }

            if (_receive < 0f) return;
            _receive += dt;
            if (_receive < receiveTime) return;
            _receive = -1f;
            Play("ready");
        }
    }
}
