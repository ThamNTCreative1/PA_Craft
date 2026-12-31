using UnityEngine;

namespace GardenRumble
{
    [System.Serializable]
    public class DuelFighterDef
    {
        public const int Melee = 0, Thrower = 1, Jumper = 2;

        public Puppet2D prefab;
        public Sprite icon;
        [Tooltip("0 melee, 1 thrower, 2 jumper")]
        public int style;
        [Tooltip("Thrown sprite (throwers only)")]
        public SpriteRenderer shot;
        public Vector2 muzzle = new Vector2(0.3f, 1f);
        public float release = 0.3f;
        public float length = 0.7f;
        public float height = 1.4f;
        public float width = 0.4f;
        public float speed = 0.8f;
        [Tooltip("Loses its armour at half health")]
        public bool shell;
        [Tooltip("Hops instead of walking")]
        public bool hopper;
    }

    /// <summary>One plant against one ghoul on the ground floor of the playground map.</summary>
    public sealed class DuelArena : MonoBehaviour
    {
        private class Fighter
        {
            public DuelFighterDef Def;
            public Puppet2D Puppet;
            public Transform Shadow;
            public float X, Y, Hp, Time, Contact, Cooldown, Jump, Hop;
            public bool Busy, Struck, Broken, Dead;
        }

        private class Shot
        {
            public Transform Body;
            public Vector2 From, To;
            public float Time, Length;
        }

        [SerializeField] private DuelFighterDef[] plants;
        [SerializeField] private DuelFighterDef[] ghouls;
        [SerializeField] private Puppet2D[] spectators;
        [SerializeField] private RumbleFx fx;
        [SerializeField] private SpriteRenderer shadowPrefab;
        [SerializeField] private float homeX = 1.35f;
        [SerializeField] private float reach = 1.05f;
        [SerializeField] private float knockBack = 0.2f;
        [SerializeField] private float attackPace = 1.7f;
        [SerializeField] private float ghoulCooldown = 1.1f;
        [SerializeField] private float ghoulDamage = 0.12f;
        [Tooltip("The player's plant never drops below this share of its health")]
        [SerializeField] private float plantFloor = 0.2f;

        private const float JumpTime = 0.28f;
        private Fighter _plant, _ghoul;
        private readonly Shot[] _shots = new Shot[4];
        private bool _queued;
        private float _hitDamage = 0.1f;

        public bool Fighting { get; private set; }
        public float PlantHealth { get { return _plant != null ? _plant.Hp : 1f; } }
        public float GhoulHealth { get { return _ghoul != null ? _ghoul.Hp : 1f; } }
        public bool GhoulDown { get { return _ghoul != null && _ghoul.Dead; } }
        public float Shake { get; private set; }

        public Sprite PlantIcon(int index) { return plants[index].icon; }
        public Sprite GhoulIcon(int index) { return ghouls[index].icon; }

        private void Start()
        {
            for (int i = 0; i < spectators.Length; i++) spectators[i].SetOrder(60 + i * 12);
        }

        // ---------------------------------------------------------------- line-up

        public void ShowPlant(int index, bool pop) { _plant = Swap(_plant, plants[index], -homeX, 1f, 200, pop); }
        public void ShowGhoul(int index, bool pop) { _ghoul = Swap(_ghoul, ghouls[index], homeX, -1f, 230, pop); }

        private Fighter Swap(Fighter old, DuelFighterDef def, float x, float side, int order, bool pop)
        {
            if (old != null)
            {
                Destroy(old.Puppet.gameObject);
                Destroy(old.Shadow.gameObject);
            }

            var f = new Fighter { Def = def, X = x, Hp = 1f, Cooldown = 0.6f };
            f.Puppet = Instantiate(def.prefab, new Vector3(x, 0f, 0f), Quaternion.identity, transform);
            f.Puppet.Face(side);
            f.Puppet.SetOrder(order);
            f.Shadow = Instantiate(shadowPrefab, transform).transform;
            f.Shadow.localScale = Vector3.one * (def.width * 2.4f);
            f.Shadow.position = new Vector3(x, 0f, 0f);
            if (!pop) return f;
            f.Puppet.Pop();
            f.Puppet.Squash();
            fx.Burst(side > 0f ? 1 : 2, new Vector3(x, 0.3f, 0f), 8, 2.2f, 1f);
            return f;
        }

        public void Taunt()
        {
            _plant.Puppet.Squash();
            _ghoul.Puppet.Squash();
            fx.Burst(0, new Vector3(_plant.X, 0.1f, 0f), 6, 1.8f, 1f);
            fx.Burst(0, new Vector3(_ghoul.X, 0.1f, 0f), 6, 1.8f, 1f);
        }

        public void Begin(int hitsToWin)
        {
            _hitDamage = 1f / Mathf.Max(1, hitsToWin);
            Fighting = true;
        }

        public void Stop()
        {
            Fighting = false;
            if (_ghoul != null) _ghoul.Puppet.Walking = false;
        }

        /// <summary>One tap = one attack; a tap during an attack is remembered once.</summary>
        public void PlayerAttack()
        {
            if (!Fighting) return;
            if (_plant.Busy || _plant.Jump > 0f)
            {
                _queued = true;
                return;
            }

            StartAttack(_plant, _ghoul, attackPace);
        }

        // ---------------------------------------------------------------- loop

        private void Update()
        {
            float dt = Mathf.Min(0.05f, Time.deltaTime);
            Shake = Mathf.Max(0f, Shake - dt * 4f);
            if (_plant == null || _ghoul == null) return;
            UpdatePlant(dt);
            if (!_ghoul.Dead) UpdateGhoul(dt);
            Place(_plant);
            Place(_ghoul);
            for (int i = 0; i < _shots.Length; i++)
                if (_shots[i] != null) UpdateShot(i, dt);
        }

        private static void Place(Fighter f)
        {
            f.Puppet.transform.position = new Vector3(f.X, f.Y, 0f);
            f.Shadow.position = new Vector3(f.X, 0f, 0f);
            if (f.Dead) f.Shadow.localScale = Vector3.MoveTowards(f.Shadow.localScale, Vector3.zero, Time.deltaTime * 1.5f);
        }

        private void StartAttack(Fighter f, Fighter target, float pace)
        {
            f.Busy = true;
            f.Struck = false;
            f.Time = 0f;
            f.Contact = target.X;
            f.Puppet.Pace = pace;
            f.Puppet.Attack(f.Def.release, f.Def.length);
        }

        private void UpdatePlant(float dt)
        {
            Fighter f = _plant;
            if (f.Jump > 0f)
            {
                UpdateJump(f, dt);
            }
            else if (f.Busy)
            {
                f.Time += dt * attackPace;
                float release = f.Def.release, length = f.Def.length;
                if (f.Def.style == DuelFighterDef.Melee)
                {
                    // dash in, hit, step back
                    float spot = Mathf.Max(-homeX, _ghoul.X - 0.8f);
                    float k = f.Time < release ? f.Time / release : 1f - Mathf.Clamp01((f.Time - release * 1.5f) / Mathf.Max(0.01f, length - release * 1.5f));
                    f.X = Mathf.Lerp(-homeX, spot, k * k * (3f - 2f * k));
                }

                if (!f.Struck && f.Time >= release)
                {
                    f.Struck = true;
                    if (f.Def.style == DuelFighterDef.Thrower) Throw(f);
                    else if (f.Def.style == DuelFighterDef.Jumper) f.Jump = 0.0001f;
                    else HurtGhoul(new Vector3(_ghoul.X - 0.2f, 0.8f, 0f));
                }

                if (f.Time >= length) f.Busy = false;
            }

            if (f.Busy || f.Jump > 0f || !_queued) return;
            _queued = false;
            if (Fighting) StartAttack(f, _ghoul, attackPace);
        }

        /// <summary>Leap onto the ghoul and bounce back home.</summary>
        private void UpdateJump(Fighter f, float dt)
        {
            float before = f.Jump;
            f.Jump += dt / JumpTime;
            if (before < 1f && f.Jump >= 1f)
            {
                fx.Play(RumbleFx.Boom);
                f.Puppet.Squash();
                HurtGhoul(new Vector3(_ghoul.X, _ghoul.Def.height * 0.8f, 0f));
            }

            if (f.Jump >= 2f)
            {
                f.Jump = 0f;
                f.Busy = false;
                f.X = -homeX;
                f.Y = 0f;
                f.Puppet.Squash();
                return;
            }

            bool back = f.Jump >= 1f;
            float k = back ? f.Jump - 1f : f.Jump, top = _ghoul.Def.height * 0.7f;
            f.X = back ? Mathf.Lerp(f.Contact, -homeX, k) : Mathf.Lerp(-homeX, f.Contact, k);
            f.Y = (back ? top * (1f - k) : top * k) + 4f * 1.3f * k * (1f - k);
        }

        private void UpdateGhoul(float dt)
        {
            Fighter f = _ghoul;
            if (f.Hop > 0f)
            {
                f.Hop = Mathf.Max(0f, f.Hop - dt / 0.36f);
                f.Y = 4f * 0.35f * f.Hop * (1f - f.Hop);
            }

            if (!Fighting) return;
            f.Cooldown -= dt;
            if (f.Busy)
            {
                f.Time += dt;
                if (!f.Struck && f.Time >= f.Def.release)
                {
                    f.Struck = true;
                    if (f.X - _plant.X < reach + 0.3f && _plant.Jump <= 0f) HurtPlant();
                }

                if (f.Time >= f.Def.length) f.Busy = false;
                return;
            }

            bool near = f.X <= -homeX + reach;
            f.Puppet.Walking = !near;
            f.Puppet.Pace = 1f;
            if (!near)
            {
                f.X -= f.Def.speed * dt;
                if (f.Def.hopper && f.Hop <= 0f) f.Hop = 1f;
                return;
            }

            if (f.Cooldown > 0f) return;
            f.Cooldown = ghoulCooldown;
            StartAttack(f, _plant, 1f);
        }

        // ---------------------------------------------------------------- hits

        private void Throw(Fighter f)
        {
            var s = new Shot { From = new Vector2(f.X + f.Def.muzzle.x, f.Def.muzzle.y), To = new Vector2(_ghoul.X, _ghoul.Def.height * 0.55f) };
            s.Length = 0.16f + (s.To.x - s.From.x) * 0.06f;
            s.Body = Instantiate(f.Def.shot, new Vector3(s.From.x, s.From.y, 0f), Quaternion.identity, transform).transform;
            fx.Play(RumbleFx.Shoot);
            for (int i = 0; i < _shots.Length; i++)
            {
                if (_shots[i] != null) continue;
                _shots[i] = s;
                return;
            }

            Destroy(s.Body.gameObject);
            HurtGhoul(new Vector3(s.To.x, s.To.y, 0f));
        }

        private void UpdateShot(int index, float dt)
        {
            Shot s = _shots[index];
            s.Time += dt;
            float k = Mathf.Clamp01(s.Time / s.Length);
            Vector2 p = Vector2.Lerp(s.From, s.To, k);
            s.Body.position = new Vector3(p.x, p.y + 4f * 0.3f * k * (1f - k), 0f);
            s.Body.rotation = Quaternion.Euler(0f, 0f, -s.Time * 540f);
            if (k < 1f) return;
            _shots[index] = null;
            Destroy(s.Body.gameObject);
            HurtGhoul(new Vector3(p.x, p.y, 0f));
        }

        private void HurtGhoul(Vector3 at)
        {
            Fighter f = _ghoul;
            if (!Fighting || f.Dead) return;
            f.Hp = Mathf.Max(0f, f.Hp - _hitDamage);
            f.Puppet.Hit();
            f.X = Mathf.Min(homeX, f.X + knockBack);
            fx.Burst(3, at, 6, 2.6f, 1.1f);
            fx.Burst(2, at, 4, 2f, 1f);
            fx.Play(RumbleFx.Punch);
            Shake = Mathf.Max(Shake, 0.5f);
            if (f.Def.shell && !f.Broken && f.Hp <= 0.5f)
            {
                f.Broken = true;
                f.Puppet.BreakShell();
                fx.Burst(0, at, 14, 3f, 1.5f);
                fx.Play(RumbleFx.Boom);
            }

            if (f.Hp > 0.001f) return;
            f.Hp = 0f;
            f.Dead = true;
            f.Y = 0f;
            f.Puppet.Walking = false;
            f.Puppet.Die();
            _queued = false;
            Shake = 1f;
            fx.Burst(2, at, 20, 3.6f, 1.5f);
            fx.Burst(3, at, 16, 4f, 1.4f);
            fx.Play(RumbleFx.Death);
            Stop();
        }

        private void HurtPlant()
        {
            Fighter f = _plant;
            f.Hp = Mathf.Max(plantFloor, f.Hp - ghoulDamage);
            f.Puppet.Hit();
            fx.Burst(1, new Vector3(f.X + 0.2f, f.Def.height * 0.6f, 0f), 7, 2.2f, 1f);
            fx.Play(RumbleFx.Punch);
            Shake = Mathf.Max(Shake, 0.6f);
        }

        /// <summary>Winner hops and throws leaves.</summary>
        public void Cheer()
        {
            _plant.Puppet.Squash();
            fx.Burst(1, new Vector3(_plant.X, 1.4f, 0f), 8, 3f, 1.2f);
            fx.Burst(3, new Vector3(_plant.X, 1.4f, 0f), 6, 3.2f, 1.1f);
        }
    }
}
