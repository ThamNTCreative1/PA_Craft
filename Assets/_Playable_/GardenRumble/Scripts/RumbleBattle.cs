using System.Collections.Generic;
using PlantDefenders;
using UnityEngine;

namespace GardenRumble
{
    [System.Serializable]
    public class UnitDef
    {
        public GameObject prefab;
        public bool pest;
        public float hp = 6f;
        public float damage = 2f;
        public float range = 1f;
        public float cooldown = 1.4f;
        public float speed = 0.8f;
        public float splash = 0.8f;
        public float slow;
        public float radius = 0.4f;
        public float shadow = 1f;
    }

    [System.Serializable]
    public class GunDef
    {
        public GameObject prefab;
        public float interval = 0.12f;
        public float damage = 0.7f;
        public int pellets = 1;
        public float spread = 0.15f;
        public float splash;
        public float bulletSize = 1f;
        public float kick = 0.08f;
    }

    /// <summary>Auto-battle on the garden island: dropped units and guns, bullets, waves of pests.</summary>
    public sealed class RumbleBattle : MonoBehaviour
    {
        private class Fighter
        {
            public UnitDef Def;
            public Transform Body, Shadow;
            public PlantDefender Plant;
            public GardenPest Pest;
            public float Hp, Cooldown, Slow, Fall, Land, Dying;
            public bool Dead, Leapt, Falling, Walking;
        }

        private class Gun
        {
            public GunDef Def;
            public Transform Body, Head, Flash, Shadow;
            public float Fall, Land, Timer, Kick, Sweep;
            public bool Falling;
        }

        private class Bullet
        {
            public Transform Body;
            public Vector3 Dir;
            public Fighter Target;
            public float Life, Damage, Splash;
        }

        [SerializeField] private UnitDef[] units;
        [SerializeField] private GunDef[] guns;
        [SerializeField] private RumbleFx fx;
        [SerializeField] private GameObject shadowPrefab;
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private float halfWidth = 2.9f;
        [SerializeField] private float nearZ = -2.6f;
        [SerializeField] private float farZ = 2.8f;
        [SerializeField] private int maxPerSide = 12;
        [SerializeField] private float dropHeight = 5f;
        [Tooltip("How much units turn their face to the camera")]
        [SerializeField] private float cameraBias = 0.6f;

        private const int BulletCount = 70;
        private readonly List<Fighter> _fighters = new List<Fighter>();
        private readonly List<Gun> _guns = new List<Gun>();
        private Bullet[] _bullets;
        private int _nextBullet;
        private float _waveTimer;
        private int _waveIndex;

        public bool Fighting { get; set; }
        public bool Frenzy { get; set; }
        public int UnitCount { get { return units.Length; } }
        public int GunCount { get { return guns.Length; } }
        public int Kills { get; private set; }

        private void Awake()
        {
            _bullets = new Bullet[BulletCount];
            for (int i = 0; i < BulletCount; i++)
            {
                _bullets[i] = new Bullet { Body = Instantiate(bulletPrefab, transform).transform };
                _bullets[i].Body.gameObject.SetActive(false);
            }
        }

        // ---------------------------------------------------------------- spawning

        public Vector3 Clamp(Vector3 p)
        {
            return new Vector3(Mathf.Clamp(p.x, -halfWidth, halfWidth), 0f, Mathf.Clamp(p.z, nearZ, farZ));
        }

        public void DropUnit(int index, Vector3 at)
        {
            Fighter f = Spawn(index, Clamp(at));
            f.Falling = true;
            f.Body.position += Vector3.up * dropHeight;
            f.Shadow.localScale = Vector3.zero;
        }

        /// <summary>Unit standing on the ground straight away (start line-up, waves).</summary>
        public void PlaceUnit(int index, Vector3 at)
        {
            Spawn(index, at);
        }

        private Fighter Spawn(int index, Vector3 at)
        {
            UnitDef def = units[index];
            TrimSide(def.pest);
            var f = new Fighter { Def = def, Hp = def.hp, Cooldown = 0.3f + Random.value * 0.4f };
            f.Body = Instantiate(def.prefab, at, Quaternion.LookRotation(Facing(def.pest ? Vector3.left : Vector3.right)), transform).transform;
            f.Shadow = Instantiate(shadowPrefab, at, Quaternion.identity, transform).transform;
            f.Shadow.localScale = Vector3.one * def.shadow;
            f.Plant = f.Body.GetComponent<PlantDefender>();
            f.Pest = f.Body.GetComponent<GardenPest>();
            if (f.Plant != null) f.Plant.Released += (p, shot) => OnStrike(f, shot);
            if (f.Pest != null)
            {
                f.Pest.SetSpeed(0f);
                f.Pest.Impact += (p, shot) => OnStrike(f, shot);
            }

            _fighters.Add(f);
            return f;
        }

        private void TrimSide(bool pest)
        {
            int count = 0;
            Fighter oldest = null;
            for (int i = 0; i < _fighters.Count; i++)
            {
                Fighter f = _fighters[i];
                if (f.Dead || f.Def.pest != pest) continue;
                if (oldest == null) oldest = f;
                count++;
            }

            if (count >= maxPerSide) Kill(oldest);
        }

        public void DropGun(int index, Vector3 at)
        {
            var g = new Gun { Def = guns[index], Falling = true, Sweep = Random.value * 6f };
            Vector3 p = Clamp(at);
            g.Body = Instantiate(g.Def.prefab, p + Vector3.up * dropHeight, Quaternion.identity, transform).transform;
            g.Head = g.Body.Find("Head");
            g.Flash = g.Head.Find("Flash");
            g.Flash.localScale = Vector3.zero;
            g.Head.localRotation = Quaternion.Euler(0f, 90f, 0f);
            g.Shadow = Instantiate(shadowPrefab, p, Quaternion.identity, transform).transform;
            g.Shadow.localScale = Vector3.zero;
            _guns.Add(g);
        }

        // ---------------------------------------------------------------- loop

        private void Update()
        {
            float dt = Time.deltaTime;
            if (Fighting) UpdateWaves(dt);
            for (int i = _fighters.Count - 1; i >= 0; i--)
            {
                if (UpdateFighter(_fighters[i], dt)) continue;
                Destroy(_fighters[i].Shadow.gameObject);
                Destroy(_fighters[i].Body.gameObject);
                _fighters.RemoveAt(i);
            }

            for (int i = 0; i < _guns.Count; i++) UpdateGun(_guns[i], dt);
            for (int i = 0; i < _bullets.Length; i++) UpdateBullet(_bullets[i], dt);
        }

        // indices of the pests in units: 5 caterpillar, 6 snail, 7 locust, 8 mole, 9 toad king
        private static readonly int[] CalmWave = { 5, 7, 5, 6, 5, 7, 8 };
        private static readonly int[] FrenzyWave = { 9, 5, 7, 5, 6, 5, 8, 5, 7, 6, 5 };

        private void UpdateWaves(float dt)
        {
            _waveTimer -= dt;
            if (_waveTimer > 0f) return;
            _waveTimer = Frenzy ? 0.55f : 1.7f;
            int alive = 0;
            for (int i = 0; i < _fighters.Count; i++)
                if (!_fighters[i].Dead && _fighters[i].Def.pest) alive++;
            if (alive >= (Frenzy ? 9 : 5)) return;
            int[] wave = Frenzy ? FrenzyWave : CalmWave;
            PlaceUnit(wave[_waveIndex % wave.Length], new Vector3(halfWidth + 1.9f, 0f, Mathf.Lerp(nearZ + 0.6f, farZ, Random.value)));
            _waveIndex++;
        }

        public void StartFrenzy()
        {
            Frenzy = true;
            _waveIndex = 0;
            _waveTimer = 0f;
        }

        /// <returns>false when the fighter can be removed</returns>
        private bool UpdateFighter(Fighter f, float dt)
        {
            if (f.Dead)
            {
                f.Dying += dt;
                if (f.Pest != null)
                {
                    f.Shadow.localScale = Vector3.one * (f.Def.shadow * Mathf.Clamp01(1f - f.Dying));
                    return f.Body.gameObject.activeSelf;
                }

                float k = Mathf.Clamp01(f.Dying / 0.22f);
                f.Body.localScale = new Vector3(1f + k * 0.4f, 1f - k, 1f + k * 0.4f);
                f.Shadow.localScale = Vector3.one * (f.Def.shadow * (1f - k));
                return k < 1f;
            }

            if (f.Falling)
            {
                f.Fall += 26f * dt;
                Vector3 p = f.Body.position;
                p.y = Mathf.Max(0f, p.y - f.Fall * dt);
                f.Body.position = p;
                f.Shadow.localScale = Vector3.one * (f.Def.shadow * (1f - p.y / dropHeight));
                if (p.y > 0f) return true;
                f.Falling = false;
                f.Land = 0.28f;
                Landed(p);
            }

            if (f.Land > 0f)
            {
                f.Land = Mathf.Max(0f, f.Land - dt);
                f.Body.localScale = LandSquash(f.Land / 0.28f);
            }

            if (f.Slow > 0f) f.Slow -= dt;
            f.Shadow.position = new Vector3(f.Body.position.x, 0f, f.Body.position.z);
            if (!Fighting)
            {
                return true;
            }

            f.Cooldown -= dt;
            Fighter target = Nearest(f.Body.position, !f.Def.pest);
            bool busy = f.Pest != null ? f.Pest.IsBusy : f.Plant.IsAttacking;
            if (target == null)
            {
                // nobody to fight: pests march across the garden
                if (f.Pest != null && !busy)
                {
                    bool march = f.Body.position.x > -halfWidth * 0.6f;
                    Walk(f, march);
                    if (march) Move(f, Vector3.left, dt);
                }

                return true;
            }

            Vector3 to = target.Body.position - f.Body.position;
            to.y = 0f;
            float gap = to.magnitude;
            Vector3 dir = gap > 0.01f ? to / gap : Vector3.right;
            if (!busy)
                f.Body.rotation = Quaternion.Slerp(f.Body.rotation, Quaternion.LookRotation(Facing(dir)), Mathf.Min(1f, 9f * dt));
            Separate(f, dt);

            float reach = f.Def.range + target.Def.radius;
            if (f.Pest != null)
            {
                if (f.Def.prefab.name == "CaoCao" && !f.Leapt && !busy && gap < 1.7f)
                {
                    f.Leapt = true;
                    Walk(f, false);
                    f.Body.rotation = Quaternion.LookRotation(dir);
                    f.Pest.Leap(Mathf.Min(gap + 1f, f.Body.position.x + halfWidth + 0.1f));
                    return true;
                }

                bool walk = !busy && gap > reach;
                Walk(f, walk || (busy && f.Walking));
                if (walk) Move(f, dir, dt);
                if (busy || gap > reach || f.Cooldown > 0f) return true;
                f.Cooldown = f.Def.cooldown;
                Walk(f, false);
                f.Pest.Attack(target.Body.position);
                return true;
            }

            if (busy || gap > reach || f.Cooldown > 0f) return true;
            f.Cooldown = f.Def.cooldown;
            f.Plant.Attack(Clamp(target.Body.position));
            return true;
        }

        private void Landed(Vector3 p)
        {
            fx.Burst(0, p + Vector3.up * 0.1f, 7, 1.7f, 1f);
            fx.Play(RumbleFx.Drop);
        }

        private static Vector3 LandSquash(float k)
        {
            float s = Mathf.Sin(k * Mathf.PI * 2f) * 0.28f * k;
            return new Vector3(1f - s * 0.6f, 1f + s, 1f - s * 0.6f);
        }

        private Vector3 Facing(Vector3 dir)
        {
            Vector3 d = dir + Vector3.back * cameraBias;
            return d.sqrMagnitude > 0.01f ? d.normalized : dir;
        }

        private static void Walk(Fighter f, bool walking)
        {
            if (f.Walking == walking) return;
            f.Walking = walking;
            f.Pest.SetWalking(walking);
        }

        private static void Move(Fighter f, Vector3 dir, float dt)
        {
            float v = f.Def.speed * (f.Slow > 0f ? 0.45f : 1f) * (f.Pest.IsEnraged ? 1.8f : 1f);
            f.Body.position += dir * (v * dt);
        }

        private void Separate(Fighter f, float dt)
        {
            for (int i = 0; i < _fighters.Count; i++)
            {
                Fighter o = _fighters[i];
                if (o == f || o.Dead || o.Falling || o.Def.pest != f.Def.pest) continue;
                Vector3 d = f.Body.position - o.Body.position;
                d.y = 0f;
                float min = f.Def.radius + o.Def.radius;
                float m = d.magnitude;
                if (m >= min) continue;
                Vector3 push = m > 0.02f ? d / m : new Vector3(Random.value - 0.5f, 0f, Random.value - 0.5f);
                Vector3 p = f.Body.position + push * ((min - m) * 4f * dt);
                f.Body.position = new Vector3(Mathf.Clamp(p.x, -halfWidth - 0.2f, halfWidth + 2f), p.y, Mathf.Clamp(p.z, nearZ, farZ));
            }
        }

        private Fighter Nearest(Vector3 from, bool pest)
        {
            Fighter best = null;
            float bestD = 999f;
            for (int i = 0; i < _fighters.Count; i++)
            {
                Fighter f = _fighters[i];
                if (f.Dead || f.Falling || f.Def.pest != pest) continue;
                float dx = f.Body.position.x - from.x, dz = f.Body.position.z - from.z;
                float d = dx * dx + dz * dz;
                if (d >= bestD) continue;
                bestD = d;
                best = f;
            }

            return best;
        }

        // ---------------------------------------------------------------- damage

        private void OnStrike(Fighter f, ArcProjectile shot)
        {
            if (shot == null)
            {
                Vector3 at = f.Body.position + f.Body.forward * (f.Def.prefab.name == "NamBua" ? 0f : f.Def.range * 0.7f);
                Area(!f.Def.pest, at, f.Def.splash + 0.3f, f.Def.damage, f.Def.slow);
                fx.Play(f.Def.splash > 1f ? RumbleFx.Boom : RumbleFx.Punch);
                if (f.Def.splash > 1f) fx.Burst(0, at + Vector3.up * 0.1f, 9, 2.2f, 1.2f);
                return;
            }

            shot.Landed += s =>
            {
                Area(!f.Def.pest, s.transform.position, f.Def.splash, f.Def.damage, f.Def.slow);
                fx.Play(RumbleFx.Punch);
                if (f.Def.prefab.name == "DenChuong")
                {
                    fx.Burst(1, s.transform.position + Vector3.up * 0.2f, 6, 1.8f, 0.9f);
                    Destroy(s.gameObject);
                }
            };
        }

        private void Area(bool hitPests, Vector3 at, float radius, float damage, float slow)
        {
            for (int i = 0; i < _fighters.Count; i++)
            {
                Fighter o = _fighters[i];
                if (o.Dead || o.Falling || o.Def.pest != hitPests) continue;
                float dx = o.Body.position.x - at.x, dz = o.Body.position.z - at.z;
                float r = radius + o.Def.radius;
                if (dx * dx + dz * dz > r * r) continue;
                if (slow > 0f) o.Slow = slow;
                Hurt(o, damage);
            }
        }

        private void Hurt(Fighter f, float damage)
        {
            if (f.Dead) return;
            f.Hp -= damage;
            fx.Burst(f.Def.pest ? 2 : 1, f.Body.position + Vector3.up * 0.6f, 2, 1.5f, 0.8f);
            if (f.Hp <= 0f)
            {
                Kill(f);
                return;
            }

            float left = f.Hp / f.Def.hp;
            if (f.Pest != null)
            {
                if (left < 0.5f) f.Pest.BreakShell();
                f.Pest.Hit();
            }
            else
            {
                f.Plant.SetDamage(left < 0.34f ? 2 : left < 0.67f ? 1 : 0);
                f.Plant.Hit();
            }
        }

        private void Kill(Fighter f)
        {
            f.Dead = true;
            fx.Burst(f.Def.pest ? 2 : 1, f.Body.position + Vector3.up * 0.4f, 8, 2.4f, 1.2f);
            fx.Play(RumbleFx.Death);
            if (f.Pest == null) return;
            Kills++;
            f.Pest.Die();
        }

        // ---------------------------------------------------------------- guns

        private void UpdateGun(Gun g, float dt)
        {
            if (g.Falling)
            {
                g.Fall += 26f * dt;
                Vector3 p = g.Body.position;
                p.y = Mathf.Max(0f, p.y - g.Fall * dt);
                g.Body.position = p;
                g.Shadow.localScale = Vector3.one * (1f - p.y / dropHeight);
                if (p.y > 0f) return;
                g.Falling = false;
                g.Land = 0.28f;
                Landed(p);
            }

            if (g.Land > 0f)
            {
                g.Land = Mathf.Max(0f, g.Land - dt);
                g.Body.localScale = LandSquash(g.Land / 0.28f);
            }

            g.Sweep += dt;
            Fighter target = Nearest(g.Body.position, true);
            Vector3 aim = target != null ? target.Body.position - g.Body.position : new Vector3(1f, 0f, Mathf.Sin(g.Sweep * 1.7f) * 0.7f);
            aim.y = 0f;
            if (aim.sqrMagnitude < 0.01f) aim = Vector3.right;
            aim.Normalize();
            g.Head.rotation = Quaternion.Slerp(g.Head.rotation, Quaternion.LookRotation(aim), Mathf.Min(1f, 14f * dt));

            g.Kick = Mathf.Max(0f, g.Kick - dt * 9f);
            g.Head.localPosition = new Vector3(0f, g.Head.localPosition.y, 0f) - g.Head.localRotation * Vector3.forward * (g.Kick * g.Def.kick);
            g.Flash.localScale = Vector3.one * (g.Kick > 0.45f ? 0.7f + g.Kick * 0.6f : 0f);

            g.Timer -= dt;
            if (g.Timer > 0f) return;
            g.Timer = g.Def.interval;
            g.Kick = 1f;
            for (int i = 0; i < g.Def.pellets; i++) Fire(g, target, i);
            fx.Play(g.Def.splash > 0f ? RumbleFx.Boom : RumbleFx.Shoot);
        }

        private void Fire(Gun g, Fighter target, int pellet)
        {
            Bullet b = _bullets[_nextBullet];
            _nextBullet = (_nextBullet + 1) % _bullets.Length;
            float fan = g.Def.pellets > 1 ? (pellet - (g.Def.pellets - 1) * 0.5f) * g.Def.spread : (Random.value - 0.5f) * g.Def.spread;
            Vector3 d = g.Head.forward + g.Head.right * fan;
            b.Dir = d.normalized;
            b.Target = target;
            b.Damage = g.Def.damage;
            b.Splash = g.Def.splash;
            b.Life = 0.7f;
            b.Body.position = g.Flash.position;
            b.Body.rotation = Quaternion.LookRotation(b.Dir);
            b.Body.localScale = Vector3.one * g.Def.bulletSize;
            b.Body.gameObject.SetActive(true);
        }

        private void UpdateBullet(Bullet b, float dt)
        {
            if (b.Life <= 0f) return;
            b.Life -= dt;
            Vector3 p = b.Body.position + b.Dir * (12f * dt);
            b.Body.position = p;
            bool hit = false;
            for (int i = 0; i < _fighters.Count && !hit; i++)
            {
                Fighter f = _fighters[i];
                if (f.Dead || f.Falling || !f.Def.pest) continue;
                float dx = f.Body.position.x - p.x, dz = f.Body.position.z - p.z;
                float r = f.Def.radius + 0.12f;
                if (dx * dx + dz * dz > r * r) continue;
                hit = true;
                if (b.Splash <= 0f) Hurt(f, b.Damage);
            }

            if (hit)
            {
                if (b.Splash > 0f)
                {
                    Area(true, p, b.Splash, b.Damage, 0f);
                    fx.Burst(3, p, 9, 2.6f, 1.4f);
                }
                else fx.Burst(3, p, 2, 1.4f, 0.7f);
                b.Life = 0f;
            }

            if (b.Life <= 0f) b.Body.gameObject.SetActive(false);
        }
    }
}
