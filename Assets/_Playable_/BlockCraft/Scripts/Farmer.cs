using UnityEngine;

namespace BlockCraft
{
    /// <summary>
    /// The farmer of the reference playable: a boxy body built at start from one small atlas and animated by code
    /// (no Animator): idle, walk cycle, hammer swing, victory jump, blink. Faces +Z, feet at y = 0.
    /// The game moves the transform and calls <see cref="Tick"/> once per frame.
    /// </summary>
    public class Farmer : MonoBehaviour
    {
        [SerializeField] private Material _material;

        /// <summary>Part of the swing at which the block lands (0..1); the arm is down a moment earlier.</summary>
        public const float HitMoment = 0.62f;
        private const float ArmDown = 0.55f;

        // cells of farmer_atlas.png (4 x 4, row 0 on top)
        private const int Shirt = 0, Torso = 1, Jeans = 2, Skin = 3, Leather = 4, Band = 5, Scarf = 6, FaceOpen = 7,
            FaceClosed = 8, Wood = 9, WoodTop = 10, Cobble = 11, Planks = 12;

        private const float ArmRest = -0.45f;
        private static readonly float[] Shade = { 0.75f, 0.75f, 0.94f, 0.56f, 1f, 0.87f };

        private Transform _legL, _legR, _body, _head, _hat, _armL, _armR;
        private GameObject _eyesClosed;
        private float _walkPhase, _walkSpeed;
        private float _swingStart = -10f, _swingDuration = 0.36f, _swingHop;
        private bool _wasBeforeHit;
        private float _victoryStart = -1f;
        private float _nodStart = -10f, _appearStart = -10f;
        private float _nextBlink = 1.8f, _blinkEnd;
        private float _hatBob;
        private float _yaw, _yawTarget;

        /// <summary>Height of the feet (walking: the ground, flying: the hover height).</summary>
        public float GroundY { get; set; }
        /// <summary>Ground below, for the shadow.</summary>
        public float FloorY { get; set; }
        public bool Swinging { get { return Time.time - _swingStart < _swingDuration; } }

        private Transform _shadow;
        private Vector3 _shadowScale = Vector3.one;
        private bool _flying;
        private float _flyBlend, _flyLean, _flyEffort, _kickPhase;

        private void Awake()
        {
            _shadow = transform.Find("Shadow");
            if (_shadow != null) _shadowScale = _shadow.localScale;
            _yaw = _yawTarget = transform.eulerAngles.y;
            Build();
        }

        // ------------------------------------------------------------------ control

        public void Face(Vector3 direction, bool instant)
        {
            if (direction.x * direction.x + direction.z * direction.z < 0.0001f) return;
            _yawTarget = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            if (instant) _yaw = _yawTarget;
        }

        /// <summary>Ground speed of this frame, drives the walk cycle (0 = stand).</summary>
        public void SetWalkSpeed(float speed)
        {
            _walkSpeed = speed;
        }

        /// <summary>Superman pose. lean -1..1 = sideways, effort 0..1 = forward speed.</summary>
        public void SetFlying(bool flying, float lean, float effort)
        {
            _flying = flying;
            _flyLean = lean;
            _flyEffort = effort;
        }

        public void Swing(float duration, float hop)
        {
            _swingStart = Time.time;
            _swingDuration = duration;
            _swingHop = hop;
            _wasBeforeHit = true;
        }

        /// <summary>Content nod after a delay.</summary>
        public void Nod(float delay)
        {
            _nodStart = Time.time + delay;
        }

        /// <summary>Jumps to a spot (with a quick pop-in) and looks at a point.</summary>
        public void Teleport(Vector3 feet, Vector3 lookAt)
        {
            transform.position = feet;
            GroundY = feet.y;
            Face(lookAt - feet, true);
            _hatBob = 0.1f;
            _appearStart = Time.time;
            transform.localScale = Vector3.one * 0.35f;
        }

        public void Celebrate()
        {
            _victoryStart = Time.time;
        }

        // ------------------------------------------------------------------ animation

        public void Tick(float dt)
        {
            float now = Time.time;
            _yaw = Mathf.LerpAngle(_yaw, _yawTarget, 1f - Mathf.Exp(-16f * dt));
            _flyBlend = Mathf.MoveTowards(_flyBlend, _flying ? 1f : 0f, dt / (_flying ? 0.5f : 0.2f));
            transform.rotation = Quaternion.Euler((0.25f + 0.45f * _flyEffort) * _flyBlend * Mathf.Rad2Deg, _yaw,
                -0.4f * _flyLean * _flyBlend * Mathf.Rad2Deg);

            if (now > _nextBlink)
            {
                _eyesClosed.SetActive(true);
                _blinkEnd = now + 0.14f;
                _nextBlink = now + 2.2f + 2.6f * Random.value;
            }
            else if (_eyesClosed.activeSelf && now > _blinkEnd)
            {
                _eyesClosed.SetActive(false);
            }

            float y = GroundY;
            float legs = 0f, legsBack = 0f, armLOut = 0f, armL, armR, bodyX, bodyZ = 0f, headX = 0f;
            bool walking = _walkSpeed > 0.05f;
            if (walking)
            {
                _walkPhase += dt * Mathf.Min(_walkSpeed, 6f) * 4.2f;
                float s = Mathf.Sin(_walkPhase);
                legs = 0.7f * s;
                armL = -0.4f * s;
                armR = ArmRest + 0.22f * s;
                bodyX = 0.07f;
                bodyZ = 0.03f * s;
                y += 0.035f * Mathf.Abs(s);
            }
            else
            {
                _walkPhase = 0f;
                armR = ArmRest + 0.05f * Mathf.Sin(1.9f * now);
                armL = 0.08f * Mathf.Sin(1.9f * now + 1.5f);
                bodyX = 0.02f * Mathf.Sin(1.4f * now);
            }

            float n = (now - _swingStart) / _swingDuration;
            if (_flyBlend > 0f)
            {
                _kickPhase += dt * (3f + 4f * _flyEffort);
                legs = Mathf.Lerp(legs, Mathf.Sin(_kickPhase) * (0.1f + 0.2f * _flyEffort), _flyBlend);
                legsBack = 0.35f * _flyBlend;
                headX = -0.35f * _flyBlend;
                armL = Mathf.Lerp(armL, 0.3f * _flyEffort - 2.6f, _flyBlend);
                armLOut = -0.15f * _flyBlend;
                armR = Mathf.Lerp(armR, ArmRest + 1.35f, _flyBlend);
                bodyX = Mathf.Lerp(bodyX, 0f, _flyBlend);
            }

            if (n >= 0f && n < 1f)
            {
                if (n < 0.35f)
                {
                    float e = n / 0.35f;
                    armR = ArmRest + (-2.9f - ArmRest) * (1f - (1f - e) * (1f - e));
                }
                else if (n < ArmDown)
                {
                    float e = (n - 0.35f) / (ArmDown - 0.35f);
                    armR = 2.3f * e * e - 2.9f;
                }
                else
                {
                    float e = (n - ArmDown) / (1f - ArmDown);
                    armR = (ArmRest + 0.6f) * (e * e * (3f - 2f * e)) - 0.6f;
                }

                bodyX = Mathf.Clamp(0.07f * (armR - ArmRest), -0.16f, 0.1f);
                armL = -0.15f * (armR - ArmRest);
                if (n < HitMoment) y += Mathf.Sin(Mathf.PI * n / HitMoment) * _swingHop;
                else if (_wasBeforeHit)
                {
                    _wasBeforeHit = false;
                    _hatBob = 0.075f;
                }
            }

            if (_victoryStart >= 0f)
            {
                float t = now - _victoryStart;
                float jump = Mathf.Abs(Mathf.Sin(6.8f * t));
                y = GroundY + jump * 0.5f;
                if (jump < 0.12f) _hatBob = 0.09f;
                armR = 0.3f * Mathf.Sin(9f * t) - 2.55f;
                armL = 0.3f * Mathf.Cos(9f * t) - 2.55f;
                legs = 0f;
                bodyX = 0f;
                bodyZ = 0f;
                headX = -0.1f;
            }

            float nod = (now - _nodStart) / 0.45f;
            if (nod >= 0f && nod < 1f) headX += 0.16f * Mathf.Sin(nod * Mathf.PI * 2f);
            float appear = Mathf.Clamp01((now - _appearStart) / 0.09f);
            transform.localScale = Vector3.one * (0.55f + appear * (2f - appear) * 0.45f);

            Pitch(_legL, legsBack + legs, 0f);
            Pitch(_legR, legsBack - legs, 0f);
            Pitch(_armL, armL, armLOut);
            Pitch(_armR, armR, 0f);
            Pitch(_body, bodyX, bodyZ);
            Pitch(_head, headX, 0f);
            _hatBob = _hatBob > 0.004f ? _hatBob * Mathf.Exp(-10f * dt) : 0f;
            _hat.localPosition = new Vector3(0f, _hatBob, 0f);

            Vector3 p = transform.position;
            transform.position = new Vector3(p.x, y, p.z);
            if (_shadow == null) return;
            _shadow.position = new Vector3(p.x, FloorY + 0.02f, p.z);
            _shadow.rotation = Quaternion.Euler(90f, 0f, 0f);
            _shadow.localScale = _shadowScale * Mathf.Clamp(1f - 0.08f * (y - FloorY), 0.4f, 1f);
        }

        private static void Pitch(Transform t, float x, float z)
        {
            t.localRotation = Quaternion.Euler(x * Mathf.Rad2Deg, 0f, z * Mathf.Rad2Deg);
        }

        // ------------------------------------------------------------------ model

        private void Build()
        {
            _legL = Joint("LegL", transform, new Vector3(0.11f, 0.56f, 0f));
            _legR = Joint("LegR", transform, new Vector3(-0.11f, 0.56f, 0f));
            Box(_legL, new Vector3(0.19f, 0.56f, 0.19f), new Vector3(0f, -0.28f, 0f), Jeans);
            Box(_legR, new Vector3(0.19f, 0.56f, 0.19f), new Vector3(0f, -0.28f, 0f), Jeans);

            _body = Joint("Body", transform, new Vector3(0f, 0.56f, 0f));
            Box(_body, new Vector3(0.42f, 0.56f, 0.24f), new Vector3(0f, 0.28f, 0f), Torso);
            Box(_body, new Vector3(0.46f, 0.1f, 0.3f), new Vector3(0f, 0.55f, 0.01f), Scarf);
            Box(_body, new Vector3(0.14f, 0.16f, 0.08f), new Vector3(-0.06f, 0.45f, 0.16f), Scarf)
                .localRotation = Quaternion.Euler(0f, 0f, -17f);

            _head = Joint("Head", _body, new Vector3(0f, 0.77f, 0f));
            Box(_head, new Vector3(0.42f, 0.42f, 0.42f), Vector3.zero, Skin, Skin, FaceOpen);
            _eyesClosed = Box(_head, new Vector3(0.421f, 0.421f, 0.421f), Vector3.zero, Skin, Skin, FaceClosed).gameObject;
            _eyesClosed.SetActive(false);

            _hat = Joint("Hat", _body, Vector3.zero);
            Box(_hat, new Vector3(0.74f, 0.05f, 0.68f), new Vector3(0f, 1f, 0.03f), Leather);
            Box(_hat, new Vector3(0.1f, 0.09f, 0.62f), new Vector3(0.34f, 1.05f, 0.03f), Leather);
            Box(_hat, new Vector3(0.1f, 0.09f, 0.62f), new Vector3(-0.34f, 1.05f, 0.03f), Leather);
            Box(_hat, new Vector3(0.44f, 0.07f, 0.44f), new Vector3(0f, 1.05f, 0f), Band);
            Box(_hat, new Vector3(0.4f, 0.3f, 0.4f), new Vector3(0f, 1.2f, 0f), Leather);
            Box(_hat, new Vector3(0.16f, 0.05f, 0.3f), new Vector3(0f, 1.34f, 0f), Band);

            _armL = Joint("ArmL", _body, new Vector3(-0.29f, 0.52f, 0f));
            _armR = Joint("ArmR", _body, new Vector3(0.29f, 0.52f, 0f));
            Transform[] arms = { _armL, _armR };
            for (int i = 0; i < arms.Length; i++)
            {
                Box(arms[i], new Vector3(0.15f, 0.46f, 0.15f), new Vector3(0f, -0.17f, 0f), Shirt);
                Box(arms[i], new Vector3(0.15f, 0.12f, 0.15f), new Vector3(0f, -0.46f, 0f), Skin);
            }

            Transform hammer = Joint("Hammer", _armR, new Vector3(0f, -0.46f, 0.1f));
            hammer.localRotation = Quaternion.Euler(0.9f * Mathf.Rad2Deg, 0f, 0f);
            Box(hammer, new Vector3(0.1f, 0.06f, 0.1f), new Vector3(0f, -0.14f, 0f), Band);
            Box(hammer, new Vector3(0.082f, 0.26f, 0.082f), new Vector3(0f, 0.02f, 0f), Leather);
            Box(hammer, new Vector3(0.062f, 0.62f, 0.062f), new Vector3(0f, 0.42f, 0f), Wood, WoodTop, Wood);
            Box(hammer, new Vector3(0.17f, 0.17f, 0.34f), new Vector3(0f, 0.78f, 0f), Cobble);
            Box(hammer, new Vector3(0.21f, 0.21f, 0.115f), new Vector3(0f, 0.78f, -0.215f), Cobble);
            Box(hammer, new Vector3(0.21f, 0.21f, 0.115f), new Vector3(0f, 0.78f, 0.215f), Cobble);
            Box(hammer, new Vector3(0.05f, 0.05f, 0.05f), new Vector3(0f, 0.885f, 0f), Planks);
        }

        private static Transform Joint(string name, Transform parent, Vector3 position)
        {
            Transform t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            return t;
        }

        private Transform Box(Transform parent, Vector3 size, Vector3 center, int cell)
        {
            return Box(parent, size, center, cell, cell, cell);
        }

        private Transform Box(Transform parent, Vector3 size, Vector3 center, int cell, int topCell, int frontCell)
        {
            var b = new VoxelMesher.Builder();
            for (int f = 0; f < 6; f++)
            {
                int c = f == 2 || f == 3 ? topCell : (f == 4 ? frontCell : cell);
                Rect uv = new Rect((c % 4 + 0.01f) * 0.25f, (3 - c / 4 + 0.01f) * 0.25f, 0.245f, 0.245f);
                b.AddQuad(size * -0.5f, size, f, uv, new Color(Shade[f], Shade[f], Shade[f], 1f));
            }

            Transform t = Joint("Box", parent, center);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = b.ToMesh("FarmerBox");
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = _material;
            return t;
        }
    }
}
