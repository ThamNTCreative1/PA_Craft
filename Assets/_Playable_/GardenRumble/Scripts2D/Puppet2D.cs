using UnityEngine;

namespace GardenRumble
{
    /// <summary>Cut-out character made of sprites. Idle, walk, attack, hit and death are plain C# (no Animator needed).</summary>
    public sealed class Puppet2D : MonoBehaviour
    {
        public const int Normal = 0, Ammo = 1, Shell = 2, Pull = 3;

        [SerializeField] private Transform rig;
        [SerializeField] private Transform[] bones;
        [SerializeField] private SpriteRenderer[] sprites;
        [SerializeField] private int[] layers;
        [SerializeField] private int[] kinds;
        [Tooltip("Degrees: idle sway, its phase, walk swing, attack wind-up, attack strike")]
        [SerializeField] private float[] sway;
        [SerializeField] private float[] phase;
        [SerializeField] private float[] walk;
        [SerializeField] private float[] windUp;
        [SerializeField] private float[] strike;
        [SerializeField] private float lunge = 0.15f;

        private Vector3[] _rest;
        private float _time, _walkBlend, _walkTime, _attack = -1f, _release, _length, _hit, _squash, _die = -1f, _pop;
        private bool _pulls;
        private Color _tint = Color.white;

        public bool Walking { get; set; }
        public float Pace { get; set; }
        public bool Attacking { get { return _attack >= 0f; } }

        private void Awake()
        {
            Pace = 1f;
            _time = Random.value * 5f;
            _rest = new Vector3[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                _rest[i] = bones[i].localPosition;
                if (kinds[i] == Pull) _pulls = true;
            }
        }

        public void SetOrder(int order)
        {
            for (int i = 0; i < sprites.Length; i++) sprites[i].sortingOrder = order + layers[i];
        }

        /// <summary>1 = right, -1 = left.</summary>
        public void Face(float side)
        {
            transform.localScale = new Vector3(side < 0f ? -1f : 1f, 1f, 1f);
        }

        public void Attack(float release, float length)
        {
            _attack = 0f;
            _release = release;
            _length = length;
        }

        public void Hit() { _hit = 0.16f; }
        public void Squash() { _squash = 0.3f; }
        public void Pop() { _pop = 0.18f; }
        public void Die() { _die = 0f; }

        public void BreakShell()
        {
            for (int i = 0; i < bones.Length; i++)
                if (kinds[i] == Shell) bones[i].gameObject.SetActive(false);
            _tint = new Color(1f, 0.72f, 0.78f);
        }

        private void Update()
        {
            float dt = Time.deltaTime * Pace;
            _time += dt;
            _walkBlend = Mathf.MoveTowards(_walkBlend, Walking ? 1f : 0f, dt * 6f);
            _walkTime += dt * 7f;

            float back = 0f, front = 0f, pull = 0f, ammo = 1f;
            if (_attack >= 0f)
            {
                _attack += dt;
                float ready = _release * 0.72f;
                if (_attack < ready)
                {
                    float k = _attack / ready;
                    back = 1f - (1f - k) * (1f - k);
                    pull = back;
                }
                else if (_attack < _release)
                {
                    float k = (_attack - ready) / (_release - ready);
                    back = 1f - k;
                    front = k;
                    pull = 1f - k * 1.5f;
                }
                else
                {
                    float k = Mathf.Clamp01((_attack - _release) / Mathf.Max(0.01f, _length - _release));
                    front = (1f - k) * (1f - k) * Mathf.Cos(k * 5f);
                    pull = -0.5f * Mathf.Cos(k * 16f) * (1f - k);
                    ammo = Mathf.Clamp01((k - 0.45f) / 0.5f);
                    if (k >= 1f) _attack = -1f;
                }
            }

            float step = Mathf.Sin(_walkTime) * _walkBlend;
            for (int i = 0; i < bones.Length; i++)
            {
                float a = Mathf.Sin(_time * 3f + phase[i] * 6.283f) * sway[i] * (1f - _walkBlend * 0.5f) + step * walk[i] + back * windUp[i] + front * strike[i];
                bones[i].localRotation = Quaternion.Euler(0f, 0f, a);
                if (kinds[i] == Pull || (kinds[i] == Ammo && _pulls)) bones[i].localPosition = _rest[i] + Vector3.left * (pull * 0.28f);
                if (kinds[i] == Ammo) bones[i].localScale = Vector3.one * ammo;
            }

            float breathe = Mathf.Sin(_time * 3f) * 0.018f;
            float sy = 1f + breathe + Mathf.Abs(step) * 0.035f - back * 0.07f + front * 0.05f;
            if (_squash > 0f)
            {
                _squash = Mathf.Max(0f, _squash - Time.deltaTime);
                float k = _squash / 0.3f;
                sy -= Mathf.Sin(k * Mathf.PI * 2f + 0.6f) * 0.32f * k;
            }

            float size = 1f;
            if (_pop > 0f)
            {
                _pop = Mathf.Max(0f, _pop - Time.deltaTime);
                size = 1f - _pop / 0.18f * 0.6f;
            }

            float lean = 0f, x = front * lunge - back * lunge * 0.5f;
            if (_hit > 0f)
            {
                _hit -= Time.deltaTime;
                lean = 7f * Mathf.Clamp01(_hit / 0.16f);
                x -= 0.04f;
            }

            if (_die >= 0f)
            {
                _die += Time.deltaTime;
                float k = Mathf.Clamp01(_die / 0.35f);
                lean = 88f * k * k;
                size = 1f - Mathf.Clamp01((_die - 0.5f) / 0.2f);
            }

            rig.localPosition = new Vector3(x, 0f, 0f);
            rig.localRotation = Quaternion.Euler(0f, 0f, lean);
            rig.localScale = new Vector3((2f - sy) * size, sy * size, 1f);
            Color c = _hit > 0f ? new Color(1f, 0.5f, 0.45f) : _tint;
            for (int i = 0; i < sprites.Length; i++) sprites[i].color = c;
        }

        /// <summary>Cold tint while slowed.</summary>
        public void SetCold(bool cold, bool enraged)
        {
            _tint = cold ? new Color(0.6f, 0.85f, 1f) : enraged ? new Color(1f, 0.72f, 0.78f) : Color.white;
        }
    }
}
