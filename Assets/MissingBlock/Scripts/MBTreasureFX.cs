using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MissingBlock
{
    /// Chest effects built from simple billboard quads (no ParticleSystem — keeps Luna output predictable):
    /// - Treasure: the diamond block rises out of the chest and spins, glow + light rays + sparkles + spark fountain + fireworks.
    /// - Empty: a puff of dust and cobwebs inside the chest.
    public class MBTreasureFX : MonoBehaviour
    {
        // tiles of fx_atlas.png (4x4)
        public const int Glow = 0, Rays = 1, Star = 2, DotYellow = 3, DotCyan = 4, DotGreen = 5, DotRed = 6, DotPink = 7,
                         ConfettiYellow = 8, ConfettiBlue = 9, ConfettiGreen = 10, ConfettiRed = 11, Dust = 12, Cobweb = 13, Shard = 14, DotWhite = 15;

        [Header("Refs (filled by the editor setup)")]
        public Camera cam;
        public Transform diamond;            // hidden 3D diamond block
        public Mesh[] quads = new Mesh[16];  // one quad mesh per atlas tile
        public Material additive;            // glow, rays, sparkles, firework sparks
        public Material alpha;               // confetti, dust, cobweb

        [Header("Treasure")]
        public float riseHeight = 1.0f;
        public float riseTime = 0.6f;
        public float showTime = 2.2f;
        public float spinSpeed = 120f;
        public float diamondSize = 0.7f;
        [Tooltip("Fireworks launched from the chest while the diamond is shown.")]
        public int fireworks = 6;
        public float fireworkInterval = 0.28f;
        public int burstSparks = 40;

        class P { public Transform t; public Vector3 v; public float age, life, s0, s1, spin, grav; public bool billboard; }
        readonly List<P> parts = new List<P>();
        readonly Stack<GameObject>[] pool = new Stack<GameObject>[16];

        Transform glow, rays;
        bool treasureOn;
        float treasureT;
        Vector3 diamondBase;

        void Awake()
        {
            for (int i = 0; i < pool.Length; i++) pool[i] = new Stack<GameObject>();
            if (diamond != null) diamond.gameObject.SetActive(false);
        }

        // ---------- particles ----------
        GameObject Get(int tile)
        {
            GameObject go;
            if (pool[tile].Count > 0) { go = pool[tile].Pop(); go.SetActive(true); return go; }
            go = new GameObject("fx" + tile);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = quads[tile];
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = (tile >= ConfettiYellow && tile <= Cobweb) ? alpha : additive;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            return go;
        }

        void Put(int tile, GameObject go) { go.SetActive(false); pool[tile].Push(go); }

        P Spawn(int tile, Vector3 pos, Vector3 vel, float life, float s0, float s1, float grav, float spin = 0f, bool billboard = true)
        {
            var go = Get(tile);
            var p = new P { t = go.transform, v = vel, life = life, s0 = s0, s1 = s1, grav = grav, spin = spin, billboard = billboard };
            p.t.position = pos; p.t.localScale = Vector3.one * s0;
            p.t.rotation = Quaternion.Euler(UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(0f, 360f), 0);
            go.name = tile.ToString();
            parts.Add(p);
            return p;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            Quaternion face = cam != null ? cam.transform.rotation : Quaternion.identity;
            for (int i = parts.Count - 1; i >= 0; i--)
            {
                var p = parts[i];
                p.age += dt;
                if (p.age >= p.life) { Put(int.Parse(p.t.gameObject.name), p.t.gameObject); parts.RemoveAt(i); continue; }
                p.v += Vector3.down * p.grav * dt;
                p.v *= 1f - 0.6f * dt;   // a little drag
                p.t.position += p.v * dt;
                float k = p.age / p.life;
                p.t.localScale = Vector3.one * Mathf.Lerp(p.s0, p.s1, k);
                if (p.billboard) p.t.rotation = face * Quaternion.Euler(0, 0, p.spin * p.age);
                else p.t.Rotate(p.spin * dt, p.spin * 0.7f * dt, 0, Space.Self);
            }

            if (treasureOn && diamond != null)
            {
                treasureT += dt;
                diamond.Rotate(0, spinSpeed * dt, 0, Space.World);
                if (glow != null)
                {
                    Vector3 behind = diamond.position + (diamond.position - cam.transform.position).normalized * 0.4f;
                    glow.position = behind; glow.rotation = face;
                    glow.localScale = Vector3.one * (2.6f + 0.25f * Mathf.Sin(treasureT * 6f));
                    rays.position = behind + (cam.transform.position - behind).normalized * 0.05f;
                    rays.rotation = face * Quaternion.Euler(0, 0, treasureT * 25f);
                    rays.localScale = Vector3.one * (3.6f + 0.3f * Mathf.Sin(treasureT * 3f));
                }
            }
        }

        // ---------- empty chest ----------
        public void PlayEmpty(Vector3 chestTop)
        {
            for (int i = 0; i < 9; i++)
            {
                Vector3 off = new Vector3(UnityEngine.Random.Range(-0.7f, 0.7f), 0, UnityEngine.Random.Range(-0.25f, 0.25f));
                Spawn(Dust, chestTop + off, new Vector3(off.x * 0.5f, UnityEngine.Random.Range(0.5f, 1.0f), off.z * 0.4f),
                      UnityEngine.Random.Range(0.7f, 1.1f), UnityEngine.Random.Range(0.18f, 0.28f), 0.02f, -0.2f, UnityEngine.Random.Range(-30f, 30f));
            }
        }

        // ---------- treasure ----------
        /// Rise + spin + effects. `onShown` runs when the show time is over (diamond still floating above the chest).
        public void PlayTreasure(Vector3 chestTop, Action onShown)
        {
            StartCoroutine(TreasureRoutine(chestTop, onShown));
        }

        IEnumerator TreasureRoutine(Vector3 chestTop, Action onShown)
        {
            diamond.gameObject.SetActive(true);
            diamond.position = chestTop - Vector3.up * 0.3f;
            diamond.localScale = Vector3.one * 0.2f;
            diamondBase = chestTop + Vector3.up * riseHeight;
            treasureOn = true; treasureT = 0f;

            glow = Get(Glow).transform; rays = Get(Rays).transform;
            glow.localScale = rays.localScale = Vector3.zero;

            // light beams shooting up out of the chest
            for (int i = 0; i < 10; i++)
                Spawn(DotYellow, chestTop + new Vector3(UnityEngine.Random.Range(-0.7f, 0.7f), 0, UnityEngine.Random.Range(-0.25f, 0.25f)),
                      Vector3.up * UnityEngine.Random.Range(2f, 3.5f), 0.6f, 0.5f, 0.1f, 0f);

            Vector3 from = diamond.position;
            yield return Tween.Run(riseTime, k =>
            {
                diamond.position = Vector3.LerpUnclamped(from, diamondBase, k);
                diamond.localScale = Vector3.one * Mathf.LerpUnclamped(0.2f, diamondSize, k);
            }, Tween.EaseOutBack);

            SparkFountain(chestTop + Vector3.up * 0.3f);
            float t = 0f, nextStar = 0f, nextFirework = 0f; int fired = 0; bool shown = false;
            while (treasureOn)   // keeps floating/spinning until FlyDiamondTo is called
            {
                t += Time.deltaTime;
                diamond.position = diamondBase + Vector3.up * Mathf.Sin(t * 3f) * 0.06f;
                if (t >= nextStar)
                {
                    nextStar = t + (shown ? 0.25f : 0.12f);
                    Vector3 o = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(0.4f, 0.8f);
                    Spawn(Star, diamond.position + o, Vector3.zero, 0.5f, 0.4f, 0.0f, 0f, 90f);
                    if (!shown) Spawn(Shard, diamond.position + o * 0.6f, o * 1.2f, 0.7f, 0.16f, 0.0f, 0.5f, 200f);
                }
                if (fired < fireworks && t >= nextFirework)
                {
                    fired++; nextFirework = t + fireworkInterval;
                    StartCoroutine(Firework(chestTop + new Vector3(UnityEngine.Random.Range(-0.7f, 0.7f), 0.2f, UnityEngine.Random.Range(-0.2f, 0.2f))));
                }
                if (!shown && t >= showTime) { shown = true; if (onShown != null) onShown(); }
                yield return null;
            }
        }

        /// Burst of glowing sparks shooting up out of the chest (replaces the old paper confetti).
        void SparkFountain(Vector3 at)
        {
            for (int i = 0; i < 30; i++)
            {
                Vector3 dir = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(1.6f, 2.6f), UnityEngine.Random.Range(-0.5f, 0.5f)).normalized;
                int tile = i % 3 == 0 ? DotWhite : DotYellow + UnityEngine.Random.Range(0, 5);
                Spawn(tile, at, dir * UnityEngine.Random.Range(4f, 6.5f), UnityEngine.Random.Range(0.8f, 1.2f), 0.4f, 0.05f, 5f);
            }
            Spawn(Glow, at, Vector3.zero, 0.4f, 3f, 0.3f, 0f);
        }

        IEnumerator Firework(Vector3 from)
        {
            int color = DotYellow + UnityEngine.Random.Range(0, 5);
            Vector3 pos = from, vel = new Vector3(UnityEngine.Random.Range(-1.6f, 1.6f), UnityEngine.Random.Range(4.6f, 5.6f), UnityEngine.Random.Range(0.2f, 0.8f));   // stays inside the view, slightly behind the chest
            float t = 0f, life = UnityEngine.Random.Range(0.42f, 0.55f);
            var rocket = Spawn(DotWhite, pos, Vector3.zero, life + 0.05f, 0.35f, 0.35f, 0f);
            while (t < life)
            {
                t += Time.deltaTime;
                vel += Vector3.down * 6f * Time.deltaTime;
                pos += vel * Time.deltaTime;
                rocket.t.position = pos;
                Spawn(color, pos, Vector3.zero, 0.35f, 0.25f, 0f, 0f);   // trail
                yield return null;
            }
            // burst
            int color2 = DotYellow + UnityEngine.Random.Range(0, 5);
            for (int i = 0; i < burstSparks; i++)
            {
                Vector3 d = UnityEngine.Random.onUnitSphere;
                int tile = i % 4 == 0 ? DotWhite : (i % 4 == 1 ? color2 : color);
                Spawn(tile, pos, d * UnityEngine.Random.Range(2.2f, 3.4f), UnityEngine.Random.Range(0.9f, 1.4f), 0.42f, 0.05f, 2.2f);
            }
            for (int i = 0; i < 6; i++)   // a few twinkles
                Spawn(Star, pos + UnityEngine.Random.insideUnitSphere * 0.8f, Vector3.zero, 0.5f, 0.6f, 0f, 0f, 90f);
            Spawn(Glow, pos, Vector3.zero, 0.35f, 2.5f, 0.2f, 0f);
        }

        /// Shrinks the diamond into a screen position (e.g. the hotbar slot), then hides it.
        public IEnumerator FlyDiamondTo(Vector2 screenPos, float duration)
        {
            treasureOn = false;
            if (glow != null) { Put(Glow, glow.gameObject); Put(Rays, rays.gameObject); glow = rays = null; }
            Vector3 a = diamond.position;
            Vector3 b = cam.ScreenPointToRay(screenPos).GetPoint(1.2f);
            Vector3 ctrl = (a + b) * 0.5f + Vector3.up * 0.8f;
            float s0 = diamond.localScale.x;
            yield return Tween.Run(duration, k =>
            {
                diamond.position = (1 - k) * (1 - k) * a + 2 * (1 - k) * k * ctrl + k * k * b;
                diamond.localScale = Vector3.one * Mathf.Lerp(s0, 0.06f, k);
                diamond.Rotate(0, 720f * Time.deltaTime, 0, Space.World);
            }, Tween.EaseInCubic);
            diamond.gameObject.SetActive(false);
        }
    }
}
