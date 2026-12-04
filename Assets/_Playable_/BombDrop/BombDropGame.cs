using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Gameplay only: every UI element is authored in the prefab, this script never lays it out.
public sealed class BombDropGame : MonoBehaviour
{
    [System.Serializable]
    public struct BombKind
    {
        [SerializeField] public Sprite sprite;
        [SerializeField] public float size;      // on-screen length of the falling bomb
        [SerializeField] public float radius;    // blast radius in terrain units
        [SerializeField] public bool spin;       // round bombs tumble while falling
        [SerializeField] public float angle;     // fall orientation for bombs that don't spin
        [SerializeField] public AudioClip dropSound;    // when the bomb appears (pin, fuse, whistle)
        [SerializeField] public AudioClip impactSound;  // when it lands (glass, click, sizzle)
        [SerializeField] public AudioClip explodeSound;
    }

    [SerializeField] BombKind[] bombs;
    [SerializeField] Sprite[] explosion;
    [SerializeField] RectTransform[] slots;
    [SerializeField] RectTransform selector;
    [SerializeField] RectTransform field;
    [SerializeField] RectTransform shake;
    [SerializeField] RectTransform terrain;
    [SerializeField] RectTransform effects;
    [SerializeField] List<RectTransform> crowd = new List<RectTransform>();
    [SerializeField] Vector2[] ground;       // normalized terrain surface profile, sorted by x
    [SerializeField] RectTransform tutorial, tutorialHand, tutorialGlow;
    [SerializeField] Image tutorialBomb;            // demo bomb dropped from the fingertip on each tap
    [SerializeField] float tutorialFallDistance = 70f; // how far it falls before vanishing (stays off the ground)
    [LunaPlaygroundField("Tutorial Idle Time", 3, "Gameplay")]
    [SerializeField] float tutorialIdleTime = 4f;   // seconds without a tap before the tutorial returns
    [SerializeField] RectTransform trashButton, refreshButton, menuButton, zoomButton, collapseButton;
    [LunaPlaygroundField("Bomb Drops", 1, "Gameplay")]
    [SerializeField] int maxDrops = 10;
    [LunaPlaygroundField("End Time", 2, "Gameplay")]
    [SerializeField] float endTime = 30f;   // seconds from start; on timeout the game ends and opens the store
    [SerializeField] float gravity = 1400f;
    [SerializeField] AudioSource music, sfx;
    [SerializeField] AudioClip selectSound, clickSound, trashSound, reviveSound;
    [SerializeField] AudioClip boneCrackSound, hitSound;
    [SerializeField] AudioClip[] zombieVoices;
    [SerializeField] Vector2 voiceInterval = new Vector2(2.5f, 5f);

    struct Actor
    {
        public RectTransform root;
        public RectTransform[] parts;
        public Vector2[] partPos;
        public Quaternion[] partRot;
        public bool dead;
    }

    struct Debris
    {
        public RectTransform rect;
        public Vector2 velocity;
        public float spin, life;
    }

    Actor[] actors;
    readonly List<Debris> debris = new List<Debris>();
    readonly List<GameObject> spawned = new List<GameObject>();
    Vector2 shakeRest, handRest, bombRest;
    float lastTap;
    Image tutorialHandImage;
    int selected, drops;
    float shakeTime, shakePower, nextVoice, timeLeft;
    bool ended;

    void Play(AudioClip clip, float volume = 1f)
    {
        if (clip) sfx.PlayOneShot(clip, volume);
    }

    void PlayVoice(float volume)
    {
        if (zombieVoices.Length > 0) Play(zombieVoices[Random.Range(0, zombieVoices.Length)], volume);
    }

    void Start()
    {
        shakeRest = shake.anchoredPosition;
        handRest = tutorialHand.anchoredPosition;
        tutorialHandImage = tutorialHand.GetComponent<Image>();
        bombRest = tutorialBomb.rectTransform.anchoredPosition;
        actors = new Actor[crowd.Count];
        for (int i = 0; i < crowd.Count; i++)
        {
            var root = crowd[i];
            var a = new Actor { root = root, parts = new RectTransform[root.childCount] };
            a.partPos = new Vector2[a.parts.Length];
            a.partRot = new Quaternion[a.parts.Length];
            for (int p = 0; p < a.parts.Length; p++)
            {
                a.parts[p] = (RectTransform)root.GetChild(p);
                a.partPos[p] = a.parts[p].anchoredPosition;
                a.partRot[p] = a.parts[p].localRotation;
            }
            actors[i] = a;
        }
        Select(0);
        nextVoice = Time.time + voiceInterval.x;
        timeLeft = endTime;
        if (music && !music.isPlaying) music.Play();
    }

    void Select(int index)
    {
        if (actors != null && index != selected) Play(selectSound);
        selected = index;
        selector.SetParent(slots[index], false);
        selector.SetAsLastSibling();
        // The tutorial preview always shows the bomb the player would drop.
        var kind = bombs[index];
        Vector2 px = kind.sprite.rect.size;
        float aspect = px.x / px.y, len = kind.size * 1.3f;
        tutorialBomb.sprite = kind.sprite;
        tutorialBomb.rectTransform.sizeDelta = aspect >= 1 ? new Vector2(len, len / aspect) : new Vector2(len * aspect, len);
        tutorialBomb.rectTransform.localRotation = Quaternion.Euler(0, 0, kind.angle);
    }

    static bool Hit(RectTransform rect, Vector2 screen)
    {
        return rect && rect.gameObject.activeInHierarchy &&
               RectTransformUtility.RectangleContainsScreenPoint(rect, screen, null);
    }

    void Update()
    {
        AnimateIdle();
        UpdateDebris();
        UpdateShake();
        UpdateCrowdVoices();
        UpdateEndTimer();
        UpdateTutorialReturn();
        if (!Input.GetMouseButtonDown(0)) return;
        Vector2 screen = Input.mousePosition;
        lastTap = Time.time;
        // Browsers block audio until the first user gesture, so the Play() from Start may
        // have been swallowed; (re)start the music on the first tap.
        if (music && !music.isPlaying) music.Play();

        if (ended)
        {
            Play(clickSound);
            Luna.Unity.Playable.InstallFullGame();
            return;
        }
        if (Hit(menuButton, screen) || Hit(zoomButton, screen) || Hit(collapseButton, screen))
        {
            Play(clickSound);
            Luna.Unity.Playable.InstallFullGame();
            return;
        }
        if (Hit(refreshButton, screen)) { Play(reviveSound); Revive(); return; }
        if (Hit(trashButton, screen)) { Play(trashSound); ClearDebris(); return; }
        for (int i = 0; i < slots.Length; i++)
            if (Hit(slots[i], screen)) { Select(i); return; }
        if (!Hit(field, screen) || drops >= maxDrops) return;

        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(terrain, screen, null, out local);
        local -= terrain.rect.min; // bottom-left origin
        tutorial.gameObject.SetActive(false);
        drops++;
        StartCoroutine(Drop(local, bombs[selected], drops >= maxDrops));
    }

    float GroundY(float x)
    {
        float w = terrain.rect.width, h = terrain.rect.height;
        float n = Mathf.Clamp01(x / w);
        for (int i = 1; i < ground.Length; i++)
            if (n <= ground[i].x)
            {
                float t = Mathf.InverseLerp(ground[i - 1].x, ground[i].x, n);
                return Mathf.Lerp(ground[i - 1].y, ground[i].y, t) * h;
            }
        return ground[ground.Length - 1].y * h;
    }

    Vector2 ActorPoint(RectTransform actor)
    {
        // Monsters are anchored at a single normalized point inside the terrain.
        return Vector2.Scale(actor.anchorMin, terrain.rect.size) + actor.anchoredPosition;
    }

    Image Spawn(string title, Sprite sprite, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(title, typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(effects, false);
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        spawned.Add(go);
        return image;
    }

    IEnumerator Drop(Vector2 pos, BombKind kind, bool last)
    {
        Vector2 spriteSize = kind.sprite.rect.size;
        float aspect = spriteSize.x / spriteSize.y;
        var size = aspect >= 1 ? new Vector2(kind.size, kind.size / aspect) : new Vector2(kind.size * aspect, kind.size);
        var bomb = Spawn("Bomb", kind.sprite, pos, size);
        var rect = bomb.rectTransform;
        float angle = kind.angle;
        rect.localRotation = Quaternion.Euler(0, 0, angle);
        Play(kind.dropSound, .8f);

        // A short pop at the tap point, then free fall straight down from there.
        for (float t = 0; t < 1; t += Time.deltaTime / .12f)
        {
            rect.localScale = Vector3.one * Mathf.Lerp(.4f, 1f, t);
            yield return null;
        }
        rect.localScale = Vector3.one;
        float vy = 0;
        while (true)
        {
            vy -= gravity * Time.deltaTime;
            pos.y += vy * Time.deltaTime;
            if (kind.spin) angle += 540 * Time.deltaTime;
            rect.localRotation = Quaternion.Euler(0, 0, angle);
            float floor = GroundY(pos.x) + size.y * .3f;
            bool touched = pos.y <= floor;
            if (!touched)
                foreach (var a in actors)
                    if (!a.dead && Vector2.Distance(ActorPoint(a.root) + Vector2.up * 14, pos) < 14) { touched = true; break; }
            if (touched) { pos.y = Mathf.Max(pos.y, floor); break; }
            rect.anchoredPosition = pos;
            yield return null;
        }
        spawned.Remove(bomb.gameObject);
        Destroy(bomb.gameObject);
        Play(kind.impactSound);
        Play(kind.explodeSound);
        Explode(pos, kind.radius);

        var flash = Spawn("Explosion", explosion[0], pos + Vector2.up * kind.radius * .35f, Vector2.one * kind.radius * 2.4f);
        for (float t = 0; t < 1; t += Time.deltaTime / .6f)
        {
            flash.sprite = explosion[Mathf.Min(explosion.Length - 1, (int)(t * explosion.Length))];
            flash.color = new Color(1, 1, 1, t < .8f ? 1 : (1 - t) / .2f); // smoke fades out
            yield return null;
        }
        spawned.Remove(flash.gameObject);
        Destroy(flash.gameObject);

        if (!last) yield break;
        // Out of drops: end the playable without an in-game end card.
        yield return new WaitForSeconds(.6f);
        if (ended) yield break;
        ended = true;
        Luna.Unity.LifeCycle.GameEnded();
    }

    void Explode(Vector2 center, float radius)
    {
        shakeTime = .35f;
        shakePower = Mathf.Clamp(radius * .12f, 4, 10);
        int killed = 0;
        for (int i = 0; i < actors.Length; i++)
        {
            var a = actors[i];
            if (a.dead) continue;
            Vector2 offset = ActorPoint(a.root) - center;
            if (offset.magnitude > radius) continue;
            // One set of gore sounds per blast, not per monster, so big hits don't clip.
            if (killed++ == 0)
            {
                Play(boneCrackSound);
                Play(hitSound, .8f);
                PlayVoice(.9f);
            }
            a.dead = true;
            actors[i] = a;
            float force = Mathf.Lerp(1.2f, .6f, offset.magnitude / radius);
            Vector2 push = new Vector2(offset.x, Mathf.Abs(offset.y) + radius * .6f).normalized;
            // Break the monster apart: every body part flies on its own.
            foreach (var part in a.parts)
            {
                part.SetParent(effects, true);
                var jitter = new Vector2(Random.Range(-.35f, .35f), Random.Range(0f, .4f));
                debris.Add(new Debris
                {
                    rect = part,
                    velocity = (push + jitter) * 520f * force,
                    spin = Random.Range(-720f, 720f),
                    life = 1.6f
                });
            }
        }
    }

    // Bring the tutorial back after the player has been idle for a while.
    void UpdateTutorialReturn()
    {
        if (ended || tutorial.gameObject.activeSelf || drops >= maxDrops) return;
        if (Time.time - lastTap >= tutorialIdleTime) tutorial.gameObject.SetActive(true);
    }

    // Countdown from start; when it runs out the playable ends and sends the player to the store.
    void UpdateEndTimer()
    {
        if (ended || endTime <= 0) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft > 0) return;
        ended = true;
        Luna.Unity.LifeCycle.GameEnded();
        Luna.Unity.Playable.InstallFullGame();
    }

    // Idle groans from the crowd while anyone is still standing.
    void UpdateCrowdVoices()
    {
        if (ended || Time.time < nextVoice) return;
        nextVoice = Time.time + Random.Range(voiceInterval.x, voiceInterval.y);
        foreach (var a in actors)
            if (!a.dead) { PlayVoice(.35f); return; }
    }

    void UpdateDebris()
    {
        for (int i = debris.Count - 1; i >= 0; i--)
        {
            var d = debris[i];
            d.velocity.y -= gravity * Time.deltaTime;
            d.rect.anchoredPosition += d.velocity * Time.deltaTime;
            d.rect.localRotation *= Quaternion.Euler(0, 0, d.spin * Time.deltaTime);
            d.life -= Time.deltaTime;
            debris[i] = d;
            if (d.life <= 0) { d.rect.gameObject.SetActive(false); debris.RemoveAt(i); }
        }
    }

    void UpdateShake()
    {
        if (shakeTime <= 0) return;
        shakeTime -= Time.deltaTime;
        shake.anchoredPosition = shakeTime > 0 ? shakeRest + Random.insideUnitCircle * shakePower * (shakeTime / .35f) : shakeRest;
    }

    void AnimateIdle()
    {
        if (tutorial.gameObject.activeSelf)
        {
            // One tap, strictly in sequence (k = normalized time in a 1.6s cycle):
            //   0   - .15  hand moves down onto the tap point
            //   .15 - .40  the ring flashes and expands under the fingertip
            //   .40 - .48  hand and ring fade out together
            //   .48 - .85  demo bomb drops from the tap point and fades in mid-air
            //   .85 - 1    hand fades back in, raised, ready for the next tap
            const float down = .15f, flash = .40f, gone = .48f, dropEnd = .85f;
            float k = Mathf.Repeat(Time.time, 1.6f) / 1.6f;

            float press = k < down ? k / down : k < gone ? 1 : 0;
            press = press * press * (3 - 2 * press);
            tutorialHand.anchoredPosition = handRest + new Vector2(0, 10) * (1 - press);
            tutorialHand.localScale = Vector3.one * (1 - .1f * press);
            float fadeOut = 1 - Mathf.Clamp01((k - flash) / (gone - flash));
            float handAlpha = k < gone ? fadeOut : k < dropEnd ? 0 : (k - dropEnd) / (1 - dropEnd);
            tutorialHandImage.color = new Color(1, 1, 1, handAlpha);

            float ring = Mathf.Clamp01((k - down) / (flash - down));
            tutorialGlow.localScale = Vector3.one * Mathf.Lerp(.2f, 1.4f, 1 - (1 - ring) * (1 - ring));
            tutorialGlow.GetComponent<Image>().color = new Color(1, 1, 1, k >= down && k < gone ? fadeOut : 0);

            float fall = Mathf.Clamp01((k - gone) / (dropEnd - gone));
            var bombRect = tutorialBomb.rectTransform;
            bombRect.anchoredPosition = bombRest + Vector2.down * tutorialFallDistance * fall * fall;
            bombRect.localScale = Vector3.one * Mathf.Lerp(.5f, 1f, Mathf.Clamp01(fall / .15f));
            bombRect.localRotation = Quaternion.Euler(0, 0, bombs[selected].angle);
            tutorialBomb.color = new Color(1, 1, 1, k >= gone && k < dropEnd ? 1 - Mathf.Clamp01((fall - .55f) / .45f) : 0);
        }
        for (int i = 0; i < actors.Length; i++)
        {
            var a = actors[i];
            if (a.dead) continue;
            float phase = Time.time * (2.3f + .12f * (i % 5)) + i * 2.4f;
            Vector2 lift = Vector2.up * (1.35f * Mathf.Sin(phase));
            // children: leg, leg, body, arm, head
            a.parts[2].anchoredPosition = a.partPos[2] + lift * .55f;
            a.parts[3].anchoredPosition = a.partPos[3] + lift * .65f;
            a.parts[3].localRotation = a.partRot[3] * Quaternion.Euler(0, 0, 8 * Mathf.Sin(phase - .6f));
            a.parts[4].anchoredPosition = a.partPos[4] + lift;
            a.parts[4].localRotation = a.partRot[4] * Quaternion.Euler(0, 0, 2.8f * Mathf.Sin(phase + .5f));
        }
    }

    void ClearDebris()
    {
        foreach (var d in debris) d.rect.gameObject.SetActive(false);
        debris.Clear();
    }

    void Revive()
    {
        ClearDebris();
        foreach (var go in spawned) if (go) Destroy(go);
        spawned.Clear();
        StopAllCoroutines();
        if (drops >= maxDrops)
        {
            // The last bomb's coroutine was just cancelled; it was the one ending the game.
            ended = true;
            Luna.Unity.LifeCycle.GameEnded();
        }
        for (int i = 0; i < actors.Length; i++)
        {
            var a = actors[i];
            for (int p = 0; p < a.parts.Length; p++)
            {
                a.parts[p].SetParent(a.root, false);
                a.parts[p].SetSiblingIndex(p);
                a.parts[p].anchoredPosition = a.partPos[p];
                a.parts[p].localRotation = a.partRot[p];
                a.parts[p].gameObject.SetActive(true);
            }
            a.dead = false;
            actors[i] = a;
        }
        shake.anchoredPosition = shakeRest;
    }
}
