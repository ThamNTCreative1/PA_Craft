using System.Collections.Generic;
using UnityEngine;

namespace GardenRumble
{
    [System.Serializable]
    public class Unit2D
    {
        public Puppet2D prefab;
        public bool ghoul;
        public float hp = 8f;
        public float damage = 2f;
        public float range = 1f;
        public float cooldown = 1.2f;
        public float speed = 0.8f;
        public float splash = 0.5f;
        public float slow;
        public float width = 0.4f;
        public float height = 1.2f;
        public float release = 0.35f;
        public float length = 0.8f;
        [Tooltip("Thrown sprite, empty for melee")]
        public SpriteRenderer shot;
        public Vector2 muzzle = new Vector2(0.3f, 1f);
        public bool smash;
        public bool hopper;
        public bool shell;
    }

    [System.Serializable]
    public class Gun2D
    {
        public GameObject prefab;
        public float interval = 0.12f;
        public float damage = 0.7f;
        public int pellets = 1;
        public float spread = 0.1f;
        public float splash;
        public float kick = 0.08f;
        [Tooltip("Own ammunition, empty = standard bullet / rocket")]
        public SpriteRenderer ammo;
        public float bulletSpeed = 13f;
        public float bulletLife = 0.75f;
        [Tooltip("Flies on through every ghoul it hits")]
        public bool pierce;
        [Tooltip("Seconds of slow on hit")]
        public float slow;
        [Tooltip("Size gained over its life (flames)")]
        public float grow;
        public bool flash = true;
    }

    /// <summary>Side-view auto-battle: gravity, one-way platforms, plants against ghouls, guns that fire on their own.</summary>
    public sealed class Rumble2DBattle : MonoBehaviour
    {
        private class Fighter
        {
            public Unit2D Def;
            public Puppet2D Puppet;
            public Transform Body, Shadow;
            public float X, Y, Vy, Hp, Cooldown, Strike, Busy, Slow, Dying, Dash, DashSpeed;
            public bool Dead, Grounded, Struck, Smashing, Leapt, Enraged;
        }

        private class Gun
        {
            public Gun2D Def;
            public Transform Body, Head, Flash;
            public int Index;
            public float X, Y, Vy, Timer, Kick, Sweep, Land;
            public Vector3 HeadRest;
            public bool Grounded;
        }

        private class Shot
        {
            public Transform Body;
            public Vector2 From, To;
            public float Time, Length, Height;
            public Unit2D Def;
        }

        private class Bullet
        {
            public Transform Body;
            public Vector2 Dir;
            public float Life;
            public Gun2D Def;
            public Fighter Last;
        }

        [SerializeField] private Unit2D[] units;
        [SerializeField] private Gun2D[] guns;
        [SerializeField] private RumbleFx fx;
        [SerializeField] private SpriteRenderer shadowPrefab;
        [SerializeField] private SpriteRenderer bulletPrefab;
        [SerializeField] private SpriteRenderer rocketPrefab;
        [Tooltip("One-way platforms: x centre, top y, half width")]
        [SerializeField] private Vector3[] platforms;
        [SerializeField] private float halfWidth = 3.2f;
        [SerializeField] private float entryX = 5f;
        [SerializeField] private int maxPerSide = 12;
        [SerializeField] private int calmCrowd = 5;
        [SerializeField] private int frenzyCrowd = 10;
        [Tooltip("Ghouls that tumble in from above land here")]
        [SerializeField] private float shelfX = 2.6f;

        private const float Gravity = 22f;
        private const int PoolSize = 60;
        private readonly List<Fighter> _fighters = new List<Fighter>();
        private readonly List<Gun> _guns = new List<Gun>();
        private readonly List<Shot> _shots = new List<Shot>();
        private Bullet[][] _pools; // one per gun type, filled when that gun is first dropped
        private int[] _next;
        private int _order, _waveIndex;
        private float _waveTimer;

        public bool Fighting { get; set; }
        public bool Frenzy { get; private set; }
        public int Kills { get; private set; }

        private void Awake()
        {
            _pools = new Bullet[guns.Length][];
            _next = new int[guns.Length];
        }

        private void EnsurePool(int index)
        {
            if (_pools[index] != null) return;
            Gun2D def = guns[index];
            SpriteRenderer prefab = def.ammo != null ? def.ammo : def.splash > 0f ? rocketPrefab : bulletPrefab;
            _pools[index] = new Bullet[PoolSize];
            for (int i = 0; i < PoolSize; i++)
            {
                _pools[index][i] = new Bullet { Def = def, Body = Instantiate(prefab, transform).transform };
                _pools[index][i].Body.gameObject.SetActive(false);
            }
        }

        // ---------------------------------------------------------------- spawning

        public void DropUnit(int index, Vector3 at)
        {
            Fighter f = Spawn(index, Mathf.Clamp(at.x, -halfWidth, halfWidth), Mathf.Max(0.5f, at.y));
            f.Puppet.Pop();
        }

        public void PlaceUnit(int index, Vector3 at)
        {
            Fighter f = Spawn(index, at.x, at.y);
            f.Grounded = true;
        }

        private Fighter Spawn(int index, float x, float y)
        {
            Unit2D def = units[index];
            TrimSide(def.ghoul);
            var f = new Fighter { Def = def, X = x, Y = y, Hp = def.hp, Cooldown = 0.2f + Random.value * 0.4f };
            f.Puppet = Instantiate(def.prefab, new Vector3(x, y, 0f), Quaternion.identity, transform);
            f.Body = f.Puppet.transform;
            f.Puppet.Face(def.ghoul ? -1f : 1f);
            f.Puppet.SetOrder(100 + _order * 10);
            _order = (_order + 1) % 300;
            f.Shadow = Instantiate(shadowPrefab, transform).transform;
            f.Shadow.localScale = Vector3.one * (def.width * 2.3f);
            _fighters.Add(f);
            Place(f);
            return f;
        }

        private void TrimSide(bool ghoul)
        {
            int count = 0;
            Fighter oldest = null;
            for (int i = 0; i < _fighters.Count; i++)
            {
                Fighter f = _fighters[i];
                if (f.Dead || f.Def.ghoul != ghoul) continue;
                if (oldest == null) oldest = f;
                count++;
            }

            if (count >= maxPerSide) Kill(oldest);
        }

        public void DropGun(int index, Vector3 at)
        {
            EnsurePool(index);
            var g = new Gun { Index = index, Def = guns[index], X = Mathf.Clamp(at.x, -halfWidth, halfWidth), Y = Mathf.Max(0.5f, at.y), Sweep = Random.value * 6f };
            g.Body = Instantiate(g.Def.prefab, new Vector3(g.X, g.Y, 0f), Quaternion.identity, transform).transform;
            g.Head = g.Body.Find("Head");
            g.HeadRest = g.Head.localPosition;
            g.Flash = g.Head.Find("Flash");
            g.Flash.localScale = Vector3.zero;
            _guns.Add(g);
        }

        // ---------------------------------------------------------------- loop

        private void Update()
        {
            float dt = Mathf.Min(0.05f, Time.deltaTime);
            if (Fighting) UpdateWaves(dt);
            for (int i = _fighters.Count - 1; i >= 0; i--)
            {
                if (UpdateFighter(_fighters[i], dt)) continue;
                Destroy(_fighters[i].Shadow.gameObject);
                Destroy(_fighters[i].Body.gameObject);
                _fighters.RemoveAt(i);
            }

            for (int i = 0; i < _guns.Count; i++) UpdateGun(_guns[i], dt);
            for (int i = _shots.Count - 1; i >= 0; i--) UpdateShot(i, dt);
            for (int k = 0; k < _pools.Length; k++)
            {
                if (_pools[k] == null) continue;
                for (int i = 0; i < _pools[k].Length; i++) UpdateBullet(_pools[k][i], dt);
            }
        }

        // unit indices: 5 gardener, 6 barrel, 7 bunny, 8 hulk, 9 pumpkin king
        private static readonly int[] CalmWave = { 5, 7, 5, 6, 5, 7, 8 };
        private static readonly int[] FrenzyWave = { 9, 5, 7, 6, 5, 8, 7, 5, 6, 5, 7 };

        private void UpdateWaves(float dt)
        {
            _waveTimer -= dt;
            if (_waveTimer > 0f) return;
            _waveTimer = Frenzy ? 0.5f : 1.5f;
            int alive = 0;
            for (int i = 0; i < _fighters.Count; i++)
                if (!_fighters[i].Dead && _fighters[i].Def.ghoul) alive++;
            if (alive >= (Frenzy ? frenzyCrowd : calmCrowd)) return;
            int[] wave = Frenzy ? FrenzyWave : CalmWave;
            // every third one tumbles onto the right shelf instead of walking in
            bool shelf = _waveIndex % 3 == 2;
            Fighter f = Spawn(wave[_waveIndex % wave.Length], shelf ? shelfX : entryX, shelf ? 7f : 0f);
            f.Grounded = !shelf;
            _waveIndex++;
        }

        public void StartFrenzy()
        {
            Frenzy = true;
            _waveIndex = 0;
            _waveTimer = 0f;
        }

        private float Support(float x, float y)
        {
            float best = 0f;
            for (int i = 0; i < platforms.Length; i++)
                if (Mathf.Abs(x - platforms[i].x) <= platforms[i].z && platforms[i].y <= y + 0.02f && platforms[i].y > best) best = platforms[i].y;
            return best;
        }

        /// <returns>true on the frame it lands</returns>
        private bool Fall(float x, ref float y, ref float vy, ref bool grounded, float dt)
        {
            float floor = Support(x, y);
            if (grounded && y - floor < 0.03f && vy <= 0f)
            {
                y = floor;
                return false;
            }

            grounded = false;
            vy -= Gravity * dt;
            float next = y + vy * dt;
            if (vy <= 0f && next <= floor)
            {
                y = floor;
                vy = 0f;
                grounded = true;
                return true;
            }

            y = next;
            return false;
        }

        private static void Place(Fighter f)
        {
            f.Body.position = new Vector3(f.X, f.Y, 0f);
        }

        /// <returns>false when the fighter can be removed</returns>
        private bool UpdateFighter(Fighter f, float dt)
        {
            if (f.Dead)
            {
                f.Dying += dt;
                f.Shadow.localScale = Vector3.one * (f.Def.width * 2.3f * Mathf.Clamp01(1f - f.Dying / 0.7f));
                return f.Dying < 0.72f;
            }

            if (Fall(f.X, ref f.Y, ref f.Vy, ref f.Grounded, dt)) Landed(f);
            if (f.Dash > 0f)
            {
                f.Dash -= dt;
                f.X = Mathf.Clamp(f.X + f.DashSpeed * dt, -halfWidth, entryX);
            }

            f.Shadow.position = new Vector3(f.X, Support(f.X, f.Y), 0f);
            if (Fighting) Think(f, dt);
            Place(f);
            return true;
        }

        private void Landed(Fighter f)
        {
            f.Puppet.Squash();
            f.Dash = 0f;
            if (f.Smashing)
            {
                f.Smashing = false;
                Area(!f.Def.ghoul, new Vector2(f.X, f.Y + 0.4f), f.Def.splash, f.Def.damage, 0f);
                fx.Burst(0, new Vector3(f.X, f.Y + 0.1f, 0f), 10, 2.6f, 1.2f);
                fx.Play(RumbleFx.Boom);
                return;
            }

            if (f.Def.hopper && f.Puppet.Walking) return;
            fx.Burst(0, new Vector3(f.X, f.Y + 0.05f, 0f), 6, 1.6f, 0.9f);
            fx.Play(RumbleFx.Drop);
        }

        private void Think(Fighter f, float dt)
        {
            if (f.Slow > 0f)
            {
                f.Slow -= dt;
                if (f.Slow <= 0f) f.Puppet.SetCold(false, f.Enraged);
            }

            float rate = (f.Slow > 0f ? 0.45f : 1f) * (f.Enraged ? 1.8f : 1f);
            f.Puppet.Pace = rate;
            f.Cooldown -= dt * rate;
            Fighter target = Nearest(f.X, f.Y, !f.Def.ghoul);

            if (f.Busy > 0f)
            {
                f.Busy -= dt * rate;
                f.Strike -= dt * rate;
                if (!f.Struck && f.Strike <= 0f)
                {
                    f.Struck = true;
                    Strike(f, target);
                }

                return;
            }

            if (f.Smashing || f.Dash > 0f) return;
            if (target == null)
            {
                bool march = f.Def.ghoul && f.X > -halfWidth * 0.7f;
                Walk(f, march, -1f, rate, dt);
                return;
            }

            float dx = target.X - f.X, dy = target.Y - f.Y, side = dx < 0f ? -1f : 1f;
            if (Mathf.Abs(dx) > 0.12f) f.Puppet.Face(side);
            Separate(f, dt);
            float reach = f.Def.range + target.Def.width;
            bool melee = f.Def.shot == null && !f.Def.smash;
            bool inReach = Mathf.Abs(dx) <= reach && (!melee || Mathf.Abs(dy) < 0.9f);

            if (f.Def.ghoul)
            {
                if (f.Def.hopper && !f.Leapt && f.Grounded && Mathf.Abs(dx) < 1.3f && Mathf.Abs(dy) < 0.5f)
                {
                    // the bunny clears the first defender
                    f.Leapt = true;
                    Jump(f, 9.5f, dx + side * 0.9f);
                    return;
                }

                if (f.Grounded && melee && dy > 0.9f && dy < 3.1f && Mathf.Abs(dx) < 1f)
                {
                    Walk(f, false, side, rate, dt);
                    if (f.Cooldown > 0f) return;
                    f.Cooldown = 0.8f;
                    Jump(f, Mathf.Sqrt(2f * Gravity * (dy + 0.35f)), dx);
                    return;
                }

                Walk(f, !inReach, side, rate, dt);
            }

            if (!inReach || f.Cooldown > 0f || !f.Grounded) return;
            f.Cooldown = f.Def.cooldown;
            f.Strike = f.Def.release;
            f.Busy = f.Def.length;
            f.Struck = false;
            f.Puppet.Attack(f.Def.release, f.Def.length);
        }

        private static void Jump(Fighter f, float speed, float distance)
        {
            f.Vy = speed;
            f.Grounded = false;
            f.Dash = 2f * speed / Gravity;
            f.DashSpeed = distance / f.Dash;
            f.Puppet.Squash();
        }

        private void Walk(Fighter f, bool walking, float side, float rate, float dt)
        {
            f.Puppet.Walking = walking;
            if (!walking) return;
            f.X += side * f.Def.speed * rate * dt;
            if (!f.Def.hopper || !f.Grounded) return;
            f.Vy = 4.2f;
            f.Grounded = false;
        }

        private void Separate(Fighter f, float dt)
        {
            for (int i = 0; i < _fighters.Count; i++)
            {
                Fighter o = _fighters[i];
                if (o == f || o.Dead || o.Def.ghoul != f.Def.ghoul || Mathf.Abs(o.Y - f.Y) > 0.5f) continue;
                float d = f.X - o.X, min = (f.Def.width + o.Def.width) * 0.75f;
                if (Mathf.Abs(d) >= min) continue;
                float push = Mathf.Abs(d) > 0.01f ? Mathf.Sign(d) : (Random.value < 0.5f ? -1f : 1f);
                f.X = Mathf.Clamp(f.X + push * (min - Mathf.Abs(d)) * 3f * dt, -halfWidth, entryX);
            }
        }

        private Fighter Nearest(float x, float y, bool ghoul)
        {
            Fighter best = null;
            float bestD = 9999f;
            for (int i = 0; i < _fighters.Count; i++)
            {
                Fighter f = _fighters[i];
                if (f.Dead || f.Def.ghoul != ghoul || f.X > halfWidth + 0.7f) continue;
                float dx = f.X - x, dy = (f.Y - y) * 1.6f; // prefer the same floor
                float d = dx * dx + dy * dy;
                if (d >= bestD) continue;
                bestD = d;
                best = f;
            }

            return best;
        }

        // ---------------------------------------------------------------- damage

        private void Strike(Fighter f, Fighter target)
        {
            float side = f.Body.localScale.x;
            if (f.Def.smash)
            {
                f.Smashing = true;
                Jump(f, 10f, target != null ? Mathf.Clamp(target.X - f.X, -3f, 3f) : side);
                return;
            }

            if (f.Def.shot == null)
            {
                Area(!f.Def.ghoul, new Vector2(f.X + side * f.Def.range * 0.7f, f.Y + 0.5f), f.Def.splash, f.Def.damage, 0f);
                bool heavy = f.Def.splash > 0.8f;
                fx.Play(heavy ? RumbleFx.Boom : RumbleFx.Punch);
                if (heavy) fx.Burst(0, new Vector3(f.X + side * f.Def.range, f.Y + 0.1f, 0f), 9, 2.4f, 1.2f);
                return;
            }

            var from = new Vector2(f.X + side * f.Def.muzzle.x, f.Y + f.Def.muzzle.y);
            Vector2 to = target != null ? new Vector2(target.X, target.Y + target.Def.height * 0.4f) : new Vector2(f.X + side * 2.5f, f.Y);
            var s = new Shot { Def = f.Def, From = from, To = to, Length = 0.42f + Vector2.Distance(from, to) * 0.07f, Height = 0.8f + Mathf.Abs(to.x - from.x) * 0.18f };
            s.Body = Instantiate(f.Def.shot, new Vector3(from.x, from.y, 0f), Quaternion.identity, transform).transform;
            _shots.Add(s);
        }

        private void UpdateShot(int index, float dt)
        {
            Shot s = _shots[index];
            s.Time += dt;
            float k = Mathf.Clamp01(s.Time / s.Length);
            Vector2 p = Vector2.Lerp(s.From, s.To, k);
            s.Body.position = new Vector3(p.x, p.y + 4f * s.Height * k * (1f - k), 0f);
            s.Body.rotation = Quaternion.Euler(0f, 0f, -s.Time * 420f * Mathf.Sign(s.To.x - s.From.x));
            if (k < 1f) return;
            Area(!s.Def.ghoul, s.To, s.Def.splash, s.Def.damage, s.Def.slow);
            fx.Burst(s.Def.ghoul ? 3 : 1, new Vector3(p.x, p.y, 0f), 6, 1.9f, 0.9f);
            fx.Play(RumbleFx.Punch);
            Destroy(s.Body.gameObject);
            _shots.RemoveAt(index);
        }

        private void Area(bool hitGhouls, Vector2 at, float radius, float damage, float slow)
        {
            for (int i = 0; i < _fighters.Count; i++)
            {
                Fighter o = _fighters[i];
                if (o.Dead || o.Def.ghoul != hitGhouls) continue;
                float dx = Mathf.Max(0f, Mathf.Abs(o.X - at.x) - o.Def.width);
                float dy = at.y < o.Y ? o.Y - at.y : Mathf.Max(0f, at.y - o.Y - o.Def.height);
                if (dx * dx + dy * dy > radius * radius) continue;
                if (slow > 0f)
                {
                    o.Slow = slow;
                    o.Puppet.SetCold(true, o.Enraged);
                }

                Hurt(o, damage);
            }
        }

        private void Hurt(Fighter f, float damage)
        {
            if (f.Dead) return;
            f.Hp -= damage;
            fx.Burst(f.Def.ghoul ? 2 : 1, new Vector3(f.X, f.Y + f.Def.height * 0.5f, 0f), 2, 1.6f, 0.8f);
            if (f.Hp <= 0f)
            {
                Kill(f);
                return;
            }

            f.Puppet.Hit();
            if (!f.Def.shell || f.Enraged || f.Hp > f.Def.hp * 0.5f) return;
            f.Enraged = true;
            f.Puppet.BreakShell();
            fx.Burst(0, new Vector3(f.X, f.Y + 0.6f, 0f), 12, 2.8f, 1.4f);
            fx.Play(RumbleFx.Boom);
        }

        private void Kill(Fighter f)
        {
            f.Dead = true;
            f.Puppet.Walking = false;
            f.Puppet.Die();
            if (f.Def.ghoul) Kills++;
            fx.Burst(f.Def.ghoul ? 2 : 1, new Vector3(f.X, f.Y + f.Def.height * 0.5f, 0f), 8, 2.6f, 1.2f);
            fx.Play(RumbleFx.Death);
        }

        // ---------------------------------------------------------------- guns

        private void UpdateGun(Gun g, float dt)
        {
            if (Fall(g.X, ref g.Y, ref g.Vy, ref g.Grounded, dt))
            {
                g.Land = 0.28f;
                fx.Burst(0, new Vector3(g.X, g.Y + 0.05f, 0f), 6, 1.6f, 0.9f);
                fx.Play(RumbleFx.Drop);
            }

            g.Body.position = new Vector3(g.X, g.Y, 0f);
            if (g.Land > 0f)
            {
                g.Land = Mathf.Max(0f, g.Land - dt);
                float k = g.Land / 0.28f, s = Mathf.Sin(k * Mathf.PI * 2f) * 0.28f * k;
                g.Body.localScale = new Vector3(1f - s, 1f + s, 1f);
            }

            if (!g.Grounded) return;
            g.Sweep += dt;
            Fighter target = Nearest(g.X, g.Y, true);
            Vector2 aim = target != null
                ? new Vector2(target.X - g.X, target.Y + target.Def.height * 0.5f - g.Y - g.HeadRest.y)
                : new Vector2(1f, Mathf.Sin(g.Sweep * 2f) * 0.35f);
            if (aim.sqrMagnitude < 0.01f) aim = Vector2.right;
            float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
            g.Head.localRotation = Quaternion.Slerp(g.Head.localRotation, Quaternion.Euler(0f, 0f, angle), Mathf.Min(1f, 16f * dt));
            Vector3 along = g.Head.localRotation * Vector3.right;
            g.Head.localScale = new Vector3(1f, along.x < 0f ? -1f : 1f, 1f); // never upside down
            g.Kick = Mathf.Max(0f, g.Kick - dt * 9f);
            g.Head.localPosition = g.HeadRest - along * (g.Kick * g.Def.kick);
            g.Flash.localScale = Vector3.one * (g.Def.flash && g.Kick > 0.4f ? 0.6f + g.Kick * 0.5f : 0f);

            g.Timer -= dt;
            if (g.Timer > 0f) return;
            g.Timer = g.Def.interval;
            g.Kick = 1f;
            for (int i = 0; i < g.Def.pellets; i++) Fire(g, along, i);
            fx.Play(g.Def.splash > 0f ? RumbleFx.Boom : RumbleFx.Shoot);
        }

        private void Fire(Gun g, Vector3 along, int pellet)
        {
            Bullet b = _pools[g.Index][_next[g.Index]];
            _next[g.Index] = (_next[g.Index] + 1) % PoolSize;
            float fan = g.Def.pellets > 1 ? (pellet - (g.Def.pellets - 1) * 0.5f) * g.Def.spread : (Random.value - 0.5f) * g.Def.spread;
            b.Dir = new Vector2(along.x - along.y * fan, along.y + along.x * fan).normalized;
            b.Last = null;
            b.Life = g.Def.bulletLife;
            Vector3 muzzle = g.Flash.position;
            b.Body.position = new Vector3(muzzle.x, muzzle.y, 0f);
            b.Body.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(b.Dir.y, b.Dir.x) * Mathf.Rad2Deg);
            b.Body.localScale = Vector3.one;
            b.Body.gameObject.SetActive(true);
        }

        private void UpdateBullet(Bullet b, float dt)
        {
            if (b.Life <= 0f) return;
            Gun2D def = b.Def;
            b.Life -= dt;
            Vector3 p = b.Body.position + new Vector3(b.Dir.x, b.Dir.y, 0f) * (def.bulletSpeed * dt);
            b.Body.position = p;
            if (def.grow > 0f) b.Body.localScale = Vector3.one * (1f + def.grow * (1f - Mathf.Max(0f, b.Life) / def.bulletLife));
            Fighter hit = null;
            for (int i = 0; i < _fighters.Count && hit == null; i++)
            {
                Fighter f = _fighters[i];
                if (f.Dead || f == b.Last || !f.Def.ghoul || Mathf.Abs(f.X - p.x) > f.Def.width + 0.08f || p.y < f.Y || p.y > f.Y + f.Def.height) continue;
                hit = f;
            }

            bool ground = p.y < 0f;
            if (hit != null || ground)
            {
                bool big = def.splash > 0f;
                if (big) Area(true, new Vector2(p.x, p.y), def.splash, def.damage, def.slow);
                else if (hit != null)
                {
                    if (def.slow > 0f)
                    {
                        hit.Slow = def.slow;
                        hit.Puppet.SetCold(true, hit.Enraged);
                    }

                    Hurt(hit, def.damage);
                }

                fx.Burst(3, p, big ? 10 : 2, big ? 2.8f : 1.4f, big ? 1.4f : 0.7f);
                b.Last = hit;
                if (ground || !def.pierce) b.Life = 0f;
            }

            if (b.Life <= 0f) b.Body.gameObject.SetActive(false);
        }
    }
}