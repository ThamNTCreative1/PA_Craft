using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// VD_PickSideWin: choose Killer or Survivor, short scripted sequence, then end card.
// Luna: only GameStarted / GameEnded / InstallFullGame are called. Coroutines only, no allocation in Update.
public class PickSideGame : MonoBehaviour
{
    [Header("Playground")]
    [SerializeField] LunaController luna;
    [LunaPlaygroundField("Use countdown timer", 1, "Flow")] public bool useTimer = false;
    [LunaPlaygroundField("Timer seconds", 2, "Flow")] public float timerSeconds = 25f;
    [LunaPlaygroundField("Survivors left", 3, "Killer")] public int survivorsLeft = 4;
    [LunaPlaygroundField("Drop window seconds", 4, "Survivor")] public float dropWindow = 1.6f;
    [LunaPlaygroundField("Text drag", 5, "Text")] public string textDrag = "DRAG TO THROW CHAIN";
    [LunaPlaygroundField("Text attack", 6, "Text")] public string textAttack = "ATTACK";
    [LunaPlaygroundField("Text drop", 7, "Text")] public string textDrop = "DROP!";
    [LunaPlaygroundField("Text escaped", 8, "Text")] public string textEscaped = "YOU ESCAPED";
    [LunaPlaygroundField("Text time over", 9, "Text")] public string textTimeOver = "TIME'S OVER";
    [LunaPlaygroundField("Text missed", 10, "Text")] public string textMissed = "MISSED!";
    [LunaPlaygroundField("Text win (end card)", 11, "Text")] public string textWin = "LEVEL 2 UNLOCKED";
    [LunaPlaygroundField("Text play now", 12, "Text")] public string textPlayNow = "PLAY NOW";
    [LunaPlaygroundField("Text play again", 13, "Text")] public string textPlayAgain = "PLAY AGAIN";
    [LunaPlaygroundField("Text goal survivor", 14, "Text")] public string textGoalSurvivor = "ESCAPE THROUGH THE GATE!";
    [LunaPlaygroundField("Text goal killer", 15, "Text")] public string textGoalKiller = "CATCH THE SURVIVOR!";
    [LunaPlaygroundField("Text caught", 16, "Text")] public string textCaught = "YOU GOT CAUGHT";
    [LunaPlaygroundField("Survivor move speed", 17, "Control")] public float survivorSpeed = 5.2f;
    [LunaPlaygroundField("Killer move speed", 18, "Control")] public float killerMoveSpeed = 5.4f;
    [LunaPlaygroundField("Killer chase speed (AI)", 19, "Control")] public float killerChaseSpeed = 4.8f;
    [LunaPlaygroundField("Hits before caught", 20, "Control")] public int hitsToFail = 3;
    [LunaPlaygroundField("Kills to win (killer)", 21, "Killer")] public int killsToWin = 1;

    [Header("Roam")]
    [SerializeField] RoamController roam;
    [Tooltip("Extra survivors placed in the scene (Luna cannot Instantiate scene objects at runtime).")]
    [SerializeField] Transform[] extraSurvivors;
    [SerializeField] GameObject exitMarkerRoot;   // "EXIT" marker over the fog gate (survivor only)
    [SerializeField] Text endButtonText;
    [SerializeField] Vector3[] preySpawns = new Vector3[] { new Vector3(0.2f, 0f, 11f), new Vector3(-2.2f, 0f, 22f), new Vector3(2.2f, 0f, 33f), new Vector3(-1f, 0f, 44f), new Vector3(1.5f, 0f, 52f) };
    bool lastWin;
    bool killerBusy;
    Transform[] prey;
    Animator[] preyAnim;
    int[] preyState; // 0 idle, 1 flee, 2 dead, 3 pulled in by the chain

    [Header("Chain (killer)")]
    [SerializeField] RectTransform chainBtn;      // press + drag from here to aim, release to throw
    [SerializeField] GameObject chainHint;        // "DRAG TO THROW CHAIN" label above the button
    [SerializeField] RectTransform chainHintArrow;
    int aimId = -99;
    Vector2 aimStart;
    int missCount;
    int throwsDone;

    [Header("World")]
    [SerializeField] Transform cam;
    [SerializeField] Transform killer;
    [SerializeField] Animator killerAnim;
    [SerializeField] Transform killerHand;
    [SerializeField] Transform survivor;
    [SerializeField] Animator survivorAnim;
    [SerializeField] GameObject generator;
    [SerializeField] Transform[] pallets;
    [SerializeField] Transform[] palletHinges;
    [SerializeField] Vector3 palletDropEuler = new Vector3(0f, 0f, 90f);
    [SerializeField] float gateZ = 58f;
    [SerializeField] GameObject chainLinkPrefab;
    [SerializeField] Transform aimLine;
    [SerializeField] Transform targetRing;
    [SerializeField] Transform starsRoot;

    [Header("Audio")]
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioSource heartSource;
    [SerializeField] AudioSource loopSource;
    [SerializeField] AudioClip chainClip;
    [SerializeField] AudioClip hitClip;
    [SerializeField] AudioClip attackedClip;
    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioClip clickClip;
    [SerializeField] AudioClip slashClip;
    [SerializeField] AudioClip winClip;

    [Header("UI")]
    [SerializeField] GameObject rolePanel;
    [SerializeField] RectTransform survivorCard;
    [SerializeField] RectTransform killerCard;
    [SerializeField] GameObject survivorSelect;
    [SerializeField] GameObject killerSelect;
    [SerializeField] Button survivorBtn;
    [SerializeField] Button killerBtn;
    [SerializeField] Button continueBtn;
    [SerializeField] RectTransform roleTitle;
    [SerializeField] GameObject hud;
    [SerializeField] GameObject hintRoot;
    [SerializeField] Text hintText;
    [SerializeField] RectTransform hintArrow;
    [SerializeField] Button actionBtn;
    [SerializeField] Text actionText;
    [SerializeField] GameObject counterRoot;
    [SerializeField] Text counterText;
    [SerializeField] GameObject timerRoot;
    [SerializeField] Text timerText;
    [SerializeField] GameObject bannerRoot;
    [SerializeField] Text bannerText;
    [SerializeField] Image redFlash;
    [SerializeField] Image vignette;
    [SerializeField] RectTransform alertIcon;
    [SerializeField] GameObject endCard;
    [SerializeField] Button endCardBtn;
    [SerializeField] RectTransform endCardButton;
    [SerializeField] GameObject cornerLogo;
    [SerializeField] RectTransform endLogo;
    [SerializeField] RectTransform endHero;
    [SerializeField] RectTransform endText;
    [SerializeField] RectTransform hintRect;
    [SerializeField] RectTransform actionRect;
    [SerializeField] RectTransform bannerRect;
    [SerializeField] Vector3 landscapeCamExtra = new Vector3(0f, 0.9f, -2f);

    const int LinkCount = 80;
    const float LinkSpacing = 0.2f;
    const float ChainRange = 15f;

    Transform[] links;
    Camera camComp;
    bool started, ended, timerRunning, actionPressed;
    int role = -1;
    float timeLeft;
    int lastW, lastH;
    bool isLandscape;
    float lastCanvasW, lastCanvasH;
    float cardScale = 1f;
    float contBaseScale = 1f;
    float endBtnScale = 1f;
    float actionBaseScale = 1f;

    // camera
    Transform camTarget;
    Vector3 camOffset;
    Vector3 camLookOffset;
    float shake;

    // movement
    bool survRunning;
    Vector3 survDir = Vector3.forward;
    float survSpeed;
    bool killerChasing, killerStunned;
    float killerGap = 3.2f;
    float killerSpeed = 6f;
    float killerLane;

    // chain
    bool chainActive;
    Vector3 chainHead;
    Vector3 aimDir = Vector3.forward;

    float heartTarget;
    float vignetteTarget;
    float flashAlpha;
    float pulseT;

    void Start()
    {
        camComp = cam.GetComponent<Camera>();
        links = new Transform[LinkCount];
        Transform linkRoot = new GameObject("ChainLinks").transform;
        for (int i = 0; i < LinkCount; i++)
        {
            GameObject g = Instantiate(chainLinkPrefab, linkRoot);
            g.transform.localScale = Vector3.one * 2f;
            g.SetActive(false);
            links[i] = g.transform;
        }
        if (killerHand == null) killerHand = FindDeep(killer, "RightHand");
        if (killerHand == null) killerHand = killer;

        survivorBtn.onClick.AddListener(OnSurvivorCard);
        killerBtn.onClick.AddListener(OnKillerCard);
        continueBtn.onClick.AddListener(OnContinue);
        actionBtn.onClick.AddListener(OnAction);
        endCardBtn.onClick.AddListener(GoStore);

        rolePanel.SetActive(true);
        hud.SetActive(false);
        endCard.SetActive(false);
        survivorSelect.SetActive(false);
        killerSelect.SetActive(false);
        continueBtn.interactable = false;
        aimLine.gameObject.SetActive(false);
        targetRing.gameObject.SetActive(false);
        starsRoot.gameObject.SetActive(false);
        alertIcon.gameObject.SetActive(false);
        if (extraSurvivors != null)
            for (int i = 0; i < extraSurvivors.Length; i++)
                if (extraSurvivors[i] != null) extraSurvivors[i].gameObject.SetActive(false);
        SetFlash(0f);

        survivorAnim.Play("Repair", 0, 0f);
        killerAnim.Play("Idle", 0, 0f);
        camTarget = killer;
        camOffset = new Vector3(1.3f, 4.3f, -5.8f);
        camLookOffset = new Vector3(0f, 1.3f, 9f);
        heartSource.volume = 0f;
        heartSource.Play();
        if (bgmSource != null) bgmSource.Play();
        heartTarget = 0.25f;
        ApplyLayout();
    }

    static Transform FindDeep(Transform t, string part)
    {
        if (t.name.Contains(part)) return t;
        for (int i = 0; i < t.childCount; i++)
        {
            Transform r = FindDeep(t.GetChild(i), part);
            if (r != null) return r;
        }
        return null;
    }

    // ---------------- UI callbacks ----------------
    void FirstInput()
    {
        if (started) return;
        started = true;
        Luna.Unity.LifeCycle.GameStarted();
    }

    void OnSurvivorCard() { SelectRole(0); }
    void OnKillerCard() { SelectRole(1); }

    void SelectRole(int r)
    {
        FirstInput();
        PlaySfx(clickClip);
        role = r;
        survivorSelect.SetActive(r == 0);
        killerSelect.SetActive(r == 1);
        survivorCard.localScale = Vector3.one * (cardScale * (r == 0 ? 1.05f : 1f));
        killerCard.localScale = Vector3.one * (cardScale * (r == 1 ? 1.05f : 1f));
        continueBtn.interactable = true;
        if (luna != null && luna.chooseCardToStore) GoStore();
    }

    void OnContinue()
    {
        if (role < 0 || ended) return;
        FirstInput();
        PlaySfx(clickClip);
        rolePanel.SetActive(false);
        hud.SetActive(true);
        hintRoot.SetActive(false);
        actionBtn.gameObject.SetActive(false);
        bannerRoot.SetActive(false);
        counterRoot.SetActive(false);
        timeLeft = timerSeconds > 1f ? timerSeconds : 1f;
        timerRunning = useTimer;
        timerRoot.SetActive(useTimer);
        UpdateTimerText();
        timerRunning = true;
        timerRoot.SetActive(true);
        if (role == 1) StartCoroutine(KillerRoam());
        else StartCoroutine(SurvivorRoam());
    }

    void OnAction()
    {
        if (!actionPressed) PlaySfx(clickClip);
        actionPressed = true;
    }

    // Luna does not support Animator.CrossFade (animations were lost in the build); use Play instead.
    // 'blend' is kept only to document the intended transition time.
    static void PlayAnim(Animator a, string state, float blend)
    {
        if (a != null) a.Play(state, 0, 0f);
    }

    void PlaySfx(AudioClip clip)
    {
        if (clip != null && sfx != null) sfx.PlayOneShot(clip);
    }

    public void GoStore()
    {
        FirstInput();
        PlaySfx(clickClip);
        Luna.Unity.Playable.InstallFullGame();
    }

    // ---------------- Update ----------------
    void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH) ApplyLayout();
        else
        {
            float cw, ch;
            GetCanvasSize(out cw, out ch);
            if (Mathf.Abs(cw - lastCanvasW) > 1f || Mathf.Abs(ch - lastCanvasH) > 1f) ApplyLayout();
        }
        float udt = Time.unscaledDeltaTime;
        if (udt > 0.1f) udt = 0.1f;
        float dt = Time.deltaTime;
        pulseT += udt;

        if (timerRunning && !ended)
        {
            timeLeft -= udt;
            UpdateTimerText();
            if (timeLeft <= 0f)
            {
                timerRunning = false;
                StopAllCoroutines();
                Time.timeScale = 1f;
                StartCoroutine(EndRoutine(textTimeOver));
            }
        }

        if (survRunning)
        {
            Vector3 p = survivor.position + survDir * survSpeed * dt;
            if (p.z > gateZ + 6f) p.z = gateZ + 6f;
            survivor.position = p;
            survivor.rotation = Quaternion.Slerp(survivor.rotation, Quaternion.LookRotation(survDir), 10f * dt);
        }
        if (killerChasing && !killerStunned)
        {
            Vector3 k = killer.position;
            Vector3 goal = survivor.position - Vector3.forward * killerGap + Vector3.right * killerLane;
            goal.y = k.y;
            killer.position = Vector3.MoveTowards(k, goal, killerSpeed * dt);
            Vector3 look = survivor.position - killer.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f) killer.rotation = Quaternion.Slerp(killer.rotation, Quaternion.LookRotation(look), 8f * dt);
        }

        // UI pulses
        float s = 1f + Mathf.Sin(pulseT * 9f) * 0.08f;
        if (actionBtn.gameObject.activeSelf) actionBtn.transform.localScale = new Vector3(s * actionBaseScale, s * actionBaseScale, 1f);
        if (endCard.activeSelf) endCardButton.localScale = new Vector3(s * endBtnScale, s * endBtnScale, 1f);
        if (continueBtn.interactable && rolePanel.activeSelf) continueBtn.transform.localScale = new Vector3(s * contBaseScale, s * contBaseScale, 1f);
        if (hintRoot.activeSelf)
        {
            float k = (pulseT * 0.8f) % 1f;
            hintArrow.anchoredPosition = new Vector2(0f, -40f + k * 260f);
        }

        // feedback
        heartSource.volume = Mathf.MoveTowards(heartSource.volume, heartTarget, udt * 0.8f);
        heartSource.pitch = 0.9f + heartTarget * 0.4f;
        if (vignette != null)
        {
            Color vc = vignette.color;
            float beat = Mathf.Abs(Mathf.Sin(pulseT * 4f * heartSource.pitch));
            vc.a = Mathf.MoveTowards(vc.a, vignetteTarget * (0.6f + beat * 0.4f), udt * 3f);
            vignette.color = vc;
        }
        if (flashAlpha > 0f)
        {
            flashAlpha -= udt * 1.6f;
            SetFlash(flashAlpha);
        }
        if (starsRoot.gameObject.activeSelf)
        {
            starsRoot.position = killer.position + Vector3.up * 3.7f;
            starsRoot.Rotate(0f, 240f * dt, 0f);
            for (int i = 0; i < starsRoot.childCount; i++) starsRoot.GetChild(i).rotation = cam.rotation;
        }
        if (alertIcon.gameObject.activeSelf)
        {
            Vector3 sp = camComp.WorldToScreenPoint(survivor.position + Vector3.up * 2.6f);
            alertIcon.position = new Vector3(sp.x, sp.y, 0f);
        }
    }

    void LateUpdate()
    {
        if (camTarget != null)
        {
            Vector3 desired = camTarget.position + camOffset;
            if (isLandscape) desired += landscapeCamExtra;
            float dt = Time.unscaledDeltaTime;
            if (dt > 0.1f) dt = 0.1f;
            cam.position = Vector3.Lerp(cam.position, desired, 1f - Mathf.Exp(-5f * dt));
            cam.LookAt(camTarget.position + camLookOffset);
            if (shake > 0f)
            {
                shake -= dt;
                cam.position += Random.insideUnitSphere * shake * 0.35f;
            }
        }
        LayoutChain();
    }

    void LayoutChain()
    {
        int n = 0;
        if (chainActive)
        {
            Vector3 from = killerHand.position;
            Vector3 d = chainHead - from;
            float len = d.magnitude;
            if (len > 0.01f)
            {
                Vector3 dir = d / len;
                Quaternion rot = Quaternion.LookRotation(dir);
                Quaternion roll = rot * Quaternion.Euler(0f, 0f, 90f);
                n = (int)(len / LinkSpacing);
                if (n > LinkCount) n = LinkCount;
                for (int i = 0; i < n; i++)
                {
                    links[i].position = from + dir * (LinkSpacing * (i + 0.5f));
                    links[i].rotation = i % 2 == 0 ? rot : roll;
                    if (!links[i].gameObject.activeSelf) links[i].gameObject.SetActive(true);
                }
            }
        }
        for (int i = n; i < LinkCount; i++) if (links[i].gameObject.activeSelf) links[i].gameObject.SetActive(false);
    }

    // ---------------- Killer ----------------
    IEnumerator KillerFlow()
    {
        counterRoot.SetActive(true);
        counterText.text = survivorsLeft.ToString();
        heartTarget = 0.5f;
        if (loopSource != null) loopSource.Play();

        // creep toward the repairing survivor
        PlayAnim(killerAnim,"Walk", 0.15f);
        Vector3 a = killer.position;
        Vector3 b = a + Vector3.forward * 3.5f;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 2.2f;
            killer.position = Vector3.Lerp(a, b, t);
            heartTarget = 0.5f + t * 0.5f;
            yield return null;
        }
        PlayAnim(killerAnim,"Idle", 0.15f);

        // survivor notices and runs
        if (loopSource != null) loopSource.Stop();
        alertIcon.gameObject.SetActive(true);
        PlayAnim(survivorAnim,"Idle", 0.1f);
        Vector3 toK = killer.position - survivor.position;
        toK.y = 0f;
        survivor.rotation = Quaternion.LookRotation(toK);
        yield return new WaitForSeconds(0.6f);
        alertIcon.gameObject.SetActive(false);
        survDir = (new Vector3(-1.8f, 0f, 40f) - survivor.position).normalized;
        survSpeed = 3.4f;
        survRunning = true;
        PlayAnim(survivorAnim,"Run", 0.1f);
        yield return new WaitForSeconds(0.9f);

        int attempt = 0;
        bool hit = false;
        while (!hit)
        {
            attempt++;
            Time.timeScale = 0.3f;
            targetRing.gameObject.SetActive(true);
            float ringR = attempt == 1 ? 1.1f : 2.6f;
            targetRing.localScale = new Vector3(ringR * 2f, ringR * 2f, 1f);
            hintText.text = textDrag;
            hintRoot.SetActive(true);
            yield return StartCoroutine(WaitDragRelease());
            hintRoot.SetActive(false);
            Time.timeScale = 1f;

            Vector3 toS = survivor.position - killer.position;
            toS.y = 0f;
            float ang = Vector3.Angle(aimDir, toS);
            float tol = Mathf.Atan2(ringR, toS.magnitude) * Mathf.Rad2Deg;
            hit = attempt >= 2 || ang <= tol;
            if (attempt >= 2) aimDir = toS.normalized;

            killer.rotation = Quaternion.LookRotation(aimDir);
            PlayAnim(killerAnim,"Throw", 0.05f);
            PlaySfx(slashClip);
            yield return new WaitForSeconds(0.25f);
            if (chainClip != null) sfx.PlayOneShot(chainClip);
            yield return StartCoroutine(ThrowChain(hit));
            targetRing.gameObject.SetActive(false);

            if (!hit)
            {
                StartCoroutine(ShowBanner(textMissed, 1.0f));
                // survivor gets further, killer runs after
                PlayAnim(killerAnim,"Run", 0.1f);
                killerGap = 7.5f;
                killerSpeed = 5.5f;
                killerChasing = true;
                yield return new WaitForSeconds(1.3f);
                killerChasing = false;
                PlayAnim(killerAnim,"Idle", 0.15f);
            }
        }

        // pulled in front of the killer
        survRunning = false;
        PlayAnim(survivorAnim,"Idle", 0.1f);
        Vector3 back = killer.position - survivor.position;
        back.y = 0f;
        survivor.rotation = Quaternion.LookRotation(back);
        PlayAnim(killerAnim,"Idle", 0.15f);

        actionText.text = textAttack;
        actionBtn.gameObject.SetActive(true);
        actionPressed = false;
        while (!actionPressed) yield return null;
        actionBtn.gameObject.SetActive(false);

        PlayAnim(killerAnim,"Attack", 0.05f);
        yield return new WaitForSeconds(0.35f);
        PlaySfx(slashClip);
        yield return new WaitForSeconds(0.2f);
        if (hitClip != null) sfx.PlayOneShot(hitClip);
        if (attackedClip != null) sfx.PlayOneShot(attackedClip);
        shake = 0.35f;
        flashAlpha = 0.45f;
        PlayAnim(survivorAnim,"Fall", 0.05f);
        heartTarget = 0f;
        yield return new WaitForSeconds(0.4f);
        int left = survivorsLeft - 1;
        if (left < 0) left = 0;
        counterText.text = left.ToString();
        StartCoroutine(Pop(counterRoot.transform));
        PlaySfx(winClip);
        yield return new WaitForSeconds(1.4f);
        yield return StartCoroutine(EndRoutine(null));
    }

    IEnumerator WaitDragRelease()
    {
        bool down = false;
        Vector2 start = Vector2.zero;
        float yaw = 0f;
        while (true)
        {
            Vector3 toS = survivor.position - killer.position;
            toS.y = 0f;
            targetRing.position = new Vector3(survivor.position.x, 0.05f, survivor.position.z);
            if (!down)
            {
                yaw = Mathf.Atan2(toS.x, toS.z) * Mathf.Rad2Deg;
                if (Input.GetMouseButtonDown(0))
                {
                    down = true;
                    start = Input.mousePosition;
                    hintRoot.SetActive(false);
                }
            }
            if (down)
            {
                Vector2 m = Input.mousePosition;
                Vector2 d = m - start;
                float ang = 0f;
                if (d.sqrMagnitude > 400f)
                {
                    float dy = d.y > 30f ? d.y : 30f;
                    ang = Mathf.Atan2(d.x, dy) * Mathf.Rad2Deg;
                    if (ang > 40f) ang = 40f;
                    if (ang < -40f) ang = -40f;
                }
                Quaternion q = Quaternion.Euler(0f, ang, 0f);
                aimDir = q * Vector3.forward;
                aimLine.gameObject.SetActive(d.sqrMagnitude > 400f);
                aimLine.position = killer.position + Vector3.up * 0.06f;
                aimLine.rotation = q;
                if (Input.GetMouseButtonUp(0))
                {
                    aimLine.gameObject.SetActive(false);
                    if (d.sqrMagnitude > 900f) yield break;
                    down = false;
                    hintRoot.SetActive(true);
                }
            }
            yield return null;
        }
    }

    IEnumerator ThrowChain(bool hit)
    {
        chainActive = true;
        chainHead = killerHand.position;
        Vector3 target = killerHand.position + aimDir * ChainRange;
        while (true)
        {
            if (hit) target = survivor.position + Vector3.up * 1.1f;
            chainHead = Vector3.MoveTowards(chainHead, target, 32f * Time.deltaTime);
            if ((chainHead - target).sqrMagnitude < 0.04f) break;
            yield return null;
        }
        if (hit)
        {
            survRunning = false;
            PlayAnim(survivorAnim,"Idle", 0.05f);
            if (hitClip != null) sfx.PlayOneShot(hitClip);
            shake = 0.2f;
            PlayAnim(killerAnim,"Pull", 0.05f);
            Vector3 from = survivor.position;
            Vector3 fwd = aimDir;
            fwd.y = 0f;
            Vector3 to = killer.position + fwd.normalized * 1.8f;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / 0.6f;
                float e = 1f - (1f - t) * (1f - t);
                survivor.position = Vector3.Lerp(from, to, e);
                chainHead = survivor.position + Vector3.up * 1.1f;
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(0.1f);
            Vector3 from = chainHead;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / 0.3f;
                chainHead = Vector3.Lerp(from, killerHand.position, t);
                yield return null;
            }
        }
        chainActive = false;
    }

    // ---------------- Survivor ----------------
    IEnumerator SurvivorFlow()
    {
        if (generator != null) generator.SetActive(false);
        survivor.position = new Vector3(0.6f, 0f, 4f);
        survivor.rotation = Quaternion.identity;
        killer.position = new Vector3(-0.9f, 0f, 0.5f);
        killer.rotation = Quaternion.identity;
        killerLane = -1.1f;
        camTarget = survivor;
        camOffset = new Vector3(0.8f, 4.6f, -8.6f);
        camLookOffset = new Vector3(-0.5f, 1f, 4f);
        cam.position = survivor.position + camOffset;
        heartTarget = 0.9f;
        vignetteTarget = 0.55f;
        PlayAnim(survivorAnim,"Run", 0.1f);
        PlayAnim(killerAnim,"Run", 0.1f);
        survDir = Vector3.forward;
        survSpeed = 4.2f;
        survRunning = true;
        killerGap = 3.2f;
        killerSpeed = 6f;
        killerChasing = true;

        for (int p = 0; p < pallets.Length; p++)
        {
            float pz = pallets[p].position.z;
            while (survivor.position.z < pz - 2.4f) yield return null;
            Time.timeScale = 0.35f;
            actionText.text = textDrop;
            actionBtn.gameObject.SetActive(true);
            actionPressed = false;
            float t = 0f;
            float win = dropWindow > 0.3f ? dropWindow : 0.3f;
            while (t < win && !actionPressed)
            {
                float udt = Time.unscaledDeltaTime;
                if (udt > 0.1f) udt = 0.1f;
                t += udt;
                yield return null;
            }
            actionBtn.gameObject.SetActive(false);
            Time.timeScale = 1f;
            if (actionPressed)
            {
                StartCoroutine(DropPallet(p));
                yield return new WaitForSeconds(0.25f);
                StartCoroutine(StunKiller());
            }
            else
            {
                yield return StartCoroutine(LateHit());
            }
        }

        while (survivor.position.z < gateZ - 5f) yield return null;
        StartCoroutine(ShowBanner(textEscaped, 3f));
        PlaySfx(winClip);
        killerChasing = false;
        PlayAnim(killerAnim,"Idle", 0.2f);
        camTarget = null;
        heartTarget = 0f;
        vignetteTarget = 0f;
        yield return new WaitForSeconds(1.8f);
        yield return StartCoroutine(EndRoutine(null));
    }

    IEnumerator DropPallet(int p)
    {
        Transform h = palletHinges[p];
        Quaternion a = h.localRotation;
        Quaternion b = a * Quaternion.Euler(palletDropEuler);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.22f;
            h.localRotation = Quaternion.Slerp(a, b, t * t);
            yield return null;
        }
        h.localRotation = b;
        if (hitClip != null) sfx.PlayOneShot(hitClip);
        shake = 0.3f;
    }

    IEnumerator StunKiller()
    {
        killerStunned = true;
        PlayAnim(killerAnim,"Idle", 0.05f);
        starsRoot.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.8f);
        starsRoot.gameObject.SetActive(false);
        PlayAnim(killerAnim,"Run", 0.1f);
        killerStunned = false;
    }

    IEnumerator LateHit()
    {
        killerGap = 1.2f;
        killerSpeed = 9f;
        yield return new WaitForSeconds(0.25f);
        PlayAnim(killerAnim,"Attack", 0.05f);
        PlaySfx(slashClip);
        yield return new WaitForSeconds(0.35f);
        if (attackedClip != null) sfx.PlayOneShot(attackedClip);
        flashAlpha = 0.5f;
        shake = 0.35f;
        float keep = survSpeed;
        survSpeed = keep * 0.45f;
        yield return new WaitForSeconds(0.6f);
        survSpeed = keep;
        killerGap = 3.2f;
        killerSpeed = 3f;
        PlayAnim(killerAnim,"Run", 0.1f);
        yield return new WaitForSeconds(0.8f);
        killerSpeed = 6f;
    }

    // ---------------- Survivor (player controlled) ----------------
    IEnumerator SurvivorRoam()
    {
        if (generator != null) generator.SetActive(false);
        survivor.position = new Vector3(0f, 0f, 4f);
        survivor.rotation = Quaternion.identity;
        killer.position = new Vector3(0f, 0f, -3f);
        killer.rotation = Quaternion.identity;
        camTarget = null;
        // Pull back enough to show the killer chasing behind the survivor.
        roam.camHeight = 5.4f;
        roam.camDist = 10.4f;
        roam.lookHeight = 1.2f;
        roam.Begin(survivor, survivorAnim, survivorSpeed);
        if (exitMarkerRoot != null) exitMarkerRoot.SetActive(true);
        PlayAnim(survivorAnim, "Idle", 0f);
        PlayAnim(killerAnim, "Idle", 0f);
        StartCoroutine(ShowBanner(textGoalSurvivor, 1.6f));

        // tutorial: drag the joystick; the killer and the timer wait for the first move
        roam.showTutorial = true;
        timerRunning = false;
        heartTarget = 0.4f;
        while (!roam.moved) yield return null;
        timerRunning = true;
        PlayAnim(killerAnim, "Run", 0f);
        heartTarget = 0.9f;
        vignetteTarget = 0.5f;
        bool[] used = new bool[pallets.Length];
        int hits = 0;
        float hitCd = 2f;
        int maxHits = hitsToFail > 0 ? hitsToFail : 1;
        while (true)
        {
            float dt = Time.deltaTime;
            hitCd -= dt;
            Vector3 toS = survivor.position - killer.position;
            toS.y = 0f;
            float d = toS.magnitude;
            if (!killerStunned && !killerBusy && d > 0.01f)
            {
                if (d > 1.1f) killer.position += toS / d * killerChaseSpeed * dt;
                killer.rotation = Quaternion.Slerp(killer.rotation, Quaternion.LookRotation(toS), 10f * dt);
            }

            // pallet: the survivor stands next to it and the killer is still behind it
            int near = -1;
            for (int p = 0; p < pallets.Length; p++)
            {
                float pz = pallets[p].position.z;
                if (!used[p] && Mathf.Abs(survivor.position.z - pz) < 2.6f && killer.position.z < pz) near = p;
            }
            bool showDrop = near >= 0;
            if (showDrop != actionBtn.gameObject.activeSelf)
            {
                actionText.text = textDrop;
                actionBtn.gameObject.SetActive(showDrop);
                actionPressed = false;
            }
            if (showDrop && actionPressed)
            {
                actionPressed = false;
                used[near] = true;
                actionBtn.gameObject.SetActive(false);
                StartCoroutine(DropPallet(near));
                if (pallets[near].position.z - killer.position.z < 7f) StartCoroutine(StunKiller());
            }

            if (!killerStunned && !killerBusy && d < 1.6f && hitCd <= 0f)
            {
                hits++;
                hitCd = 1.6f;
                StartCoroutine(KillerSwing());
                if (hits >= maxHits)
                {
                    yield return new WaitForSeconds(0.5f);
                    PlayAnim(survivorAnim, "Fall", 0f);
                    roam.Stop();
                    lastWin = false;
                    yield return StartCoroutine(EndRoutine(textCaught));
                    yield break;
                }
            }
            if (survivor.position.z > gateZ - 4f) break;
            yield return null;
        }

        roam.Stop();
        actionBtn.gameObject.SetActive(false);
        StartCoroutine(ShowBanner(textEscaped, 2f));
        PlayAnim(survivorAnim, "Run", 0f);
        PlayAnim(killerAnim, "Idle", 0f);
        heartTarget = 0f;
        vignetteTarget = 0f;
        float t = 0f;
        while (t < 1.6f)
        {
            t += Time.deltaTime;
            survivor.rotation = Quaternion.identity;
            survivor.position += Vector3.forward * 4f * Time.deltaTime;
            yield return null;
        }
        lastWin = true;
        yield return StartCoroutine(EndRoutine(null));
    }

    IEnumerator KillerSwing()
    {
        killerBusy = true;
        PlayAnim(killerAnim, "Attack", 0f);
        PlaySfx(slashClip);
        yield return new WaitForSeconds(0.3f);
        Vector3 v = survivor.position - killer.position;
        v.y = 0f;
        if (v.magnitude < 2.2f)
        {
            PlaySfx(attackedClip);
            flashAlpha = 0.5f;
            shake = 0.35f;
        }
        yield return new WaitForSeconds(0.5f);
        PlayAnim(killerAnim, "Run", 0f);
        killerBusy = false;
    }

    // ---------------- Killer (player controlled, several survivors) ----------------
    IEnumerator KillerRoam()
    {
        int count = survivorsLeft;
        if (count < 1) count = 1;
        if (count > preySpawns.Length) count = preySpawns.Length;
        int available = 1 + (extraSurvivors != null ? extraSurvivors.Length : 0);
        if (count > available) count = available;
        prey = new Transform[count];
        preyAnim = new Animator[count];
        preyState = new int[count];
        for (int i = 0; i < count; i++)
        {
            Transform s = i == 0 ? survivor : extraSurvivors[i - 1];
            s.gameObject.SetActive(true);
            s.position = preySpawns[i];
            s.rotation = Quaternion.Euler(0f, 180f, 0f);
            prey[i] = s;
            preyAnim[i] = s.GetComponentInChildren<Animator>();
            PlayAnim(preyAnim[i], i == 0 ? "Repair" : "Idle", 0f);
        }
        int left = count;
        counterRoot.SetActive(true);
        counterText.text = left.ToString();
        killer.position = new Vector3(0f, 0f, 0f);
        killer.rotation = Quaternion.identity;
        camTarget = null;
        roam.Begin(killer, killerAnim, killerMoveSpeed);
        if (exitMarkerRoot != null) exitMarkerRoot.SetActive(false);
        heartTarget = 0.5f;
        if (loopSource != null) loopSource.Play();
        StartCoroutine(ShowBanner(textGoalKiller, 1.6f));
        StartCoroutine(FirstSurvivorNotices());

        // win after killsToWin kills (default 1: the first survivor), counter still shows everyone left
        int needKills = killsToWin < 1 ? 1 : killsToWin;
        int kills = 0;
        while (left > 0 && kills < needKills)
        {
            float dt = Time.deltaTime;
            int nearest = -1;
            float nd = 999f;
            for (int i = 0; i < count; i++)
            {
                if (preyState[i] == 2) continue;
                Transform s = prey[i];
                Vector3 v = s.position - killer.position;
                v.y = 0f;
                float dist = v.magnitude;
                if (dist < nd) { nd = dist; nearest = i; }
                if (preyState[i] == 0 && dist < 9f)
                {
                    preyState[i] = 1;
                    PlayAnim(preyAnim[i], "Run", 0f);
                    if (i == 0 && loopSource != null) loopSource.Stop();
                }
                if (preyState[i] == 1)
                {
                    if (dist > 15f && i != 0)
                    {
                        preyState[i] = 0;
                        PlayAnim(preyAnim[i], "Idle", 0f);
                        continue;
                    }
                    Vector3 dir = (dist > 0.01f ? v / dist : Vector3.forward) + Vector3.forward * 0.6f;
                    dir.y = 0f;
                    dir.Normalize();
                    Vector3 p = s.position + dir * 3.4f * dt;
                    if (p.x > 3.4f) p.x = 3.4f;
                    if (p.x < -3.4f) p.x = -3.4f;
                    if (p.z > gateZ - 2f) p.z = gateZ - 2f;
                    s.position = p;
                    s.rotation = Quaternion.Slerp(s.rotation, Quaternion.LookRotation(dir), 10f * dt);
                }
            }
            heartTarget = nd < 12f ? 1f - nd / 15f : 0.2f;

            // ---- chain: nearest free survivor in range ----
            int chainTarget = -1;
            float cd = 999f;
            bool holding = false;
            for (int i = 0; i < count; i++)
            {
                if (preyState[i] == 3) holding = true;
                if (preyState[i] == 2 || preyState[i] == 3) continue;
                Vector3 v2 = prey[i].position - killer.position;
                v2.y = 0f;
                float dd = v2.magnitude;
                if (dd < cd) { cd = dd; chainTarget = i; }
            }
            bool chainReady = !killerBusy && !holding && chainTarget >= 0 && cd < ChainRange && cd > 2.6f;
            if (aimId == -99 && chainBtn.gameObject.activeSelf != chainReady) chainBtn.gameObject.SetActive(chainReady);
            bool showHint = chainReady && aimId == -99 && throwsDone < 2;
            if (chainHint.activeSelf != showHint) chainHint.SetActive(showHint);
            if (showHint) chainHintArrow.anchoredPosition = new Vector2(0f, ((pulseT * 1.2f) % 1f) * 90f);

            if (aimId == -99 && chainReady)
            {
                int pid;
                Vector2 ppos;
                if (PointerBeganIn(chainBtn, out pid, out ppos))
                {
                    aimId = pid;
                    aimStart = ppos;
                }
            }
            if (aimId != -99)
            {
                Vector2 ppos;
                bool ended;
                if (!PointerState(aimId, out ppos, out ended)) { ended = true; ppos = aimStart; }
                if (chainTarget < 0)
                {
                    aimId = -99;
                    aimLine.gameObject.SetActive(false);
                    targetRing.gameObject.SetActive(false);
                }
                else
                {
                    Vector2 d = ppos - aimStart;
                    bool dragged = d.sqrMagnitude > 900f;
                    float ang = 0f;
                    if (dragged)
                    {
                        float dy = d.y > 30f ? d.y : 30f;
                        ang = Mathf.Atan2(d.x, dy) * Mathf.Rad2Deg;
                        if (ang > 60f) ang = 60f;
                        if (ang < -60f) ang = -60f;
                    }
                    Quaternion q = Quaternion.Euler(0f, roam.yaw + ang, 0f);
                    aimDir = q * Vector3.forward;
                    aimLine.gameObject.SetActive(dragged);
                    aimLine.position = killer.position + Vector3.up * 0.06f;
                    aimLine.rotation = q;
                    float ringR = missCount > 0 ? 2.8f : 1.3f;
                    targetRing.gameObject.SetActive(true);
                    targetRing.position = new Vector3(prey[chainTarget].position.x, 0.05f, prey[chainTarget].position.z);
                    targetRing.localScale = new Vector3(ringR * 2f, ringR * 2f, 1f);
                    if (ended)
                    {
                        aimId = -99;
                        aimLine.gameObject.SetActive(false);
                        targetRing.gameObject.SetActive(false);
                        chainBtn.gameObject.SetActive(false);
                        if (dragged)
                        {
                            Vector3 toT = prey[chainTarget].position - killer.position;
                            toT.y = 0f;
                            float tol = Mathf.Atan2(ringR, toT.magnitude) * Mathf.Rad2Deg;
                            bool hit = missCount > 0 || Vector3.Angle(aimDir, toT) <= tol;
                            if (hit) aimDir = toT.normalized;
                            throwsDone++;
                            yield return StartCoroutine(ThrowAt(chainTarget, hit));
                            if (hit) missCount = 0;
                            else
                            {
                                missCount++;
                                StartCoroutine(ShowBanner(textMissed, 0.9f));
                            }
                        }
                    }
                }
            }

            bool canHit = nearest >= 0 && nd < 2.4f && !killerBusy;
            if (canHit != actionBtn.gameObject.activeSelf)
            {
                actionText.text = textAttack;
                actionBtn.gameObject.SetActive(canHit);
                actionPressed = false;
            }
            if (canHit && actionPressed)
            {
                actionPressed = false;
                actionBtn.gameObject.SetActive(false);
                killerBusy = true;
                roam.lockAnim = true;
                int target = nearest;
                preyState[target] = 2;
                Vector3 look = prey[target].position - killer.position;
                look.y = 0f;
                if (look.sqrMagnitude > 0.01f) killer.rotation = Quaternion.LookRotation(look);
                PlayAnim(killerAnim, "Attack", 0f);
                PlaySfx(slashClip);
                yield return new WaitForSeconds(0.35f);
                PlaySfx(hitClip);
                PlaySfx(attackedClip);
                flashAlpha = 0.4f;
                shake = 0.3f;
                PlayAnim(preyAnim[target], "Fall", 0f);
                left--;
                kills++;
                counterText.text = left.ToString();
                StartCoroutine(Pop(counterRoot.transform));
                yield return new WaitForSeconds(0.4f);
                roam.lockAnim = false;
                PlayAnim(killerAnim, "Idle", 0f);
                killerBusy = false;
            }
            yield return null;
        }
        heartTarget = 0f;
        yield return new WaitForSeconds(0.8f);
        lastWin = true;
        yield return StartCoroutine(EndRoutine(null));
    }

    // Like the first version: the repairing survivor spots the killer ("!") and runs off on its own.
    IEnumerator FirstSurvivorNotices()
    {
        yield return new WaitForSeconds(1.4f);
        if (preyState == null || preyState[0] != 0) yield break;
        if (loopSource != null) loopSource.Stop();
        alertIcon.gameObject.SetActive(true);
        PlayAnim(preyAnim[0], "Idle", 0f);
        Vector3 toK = killer.position - prey[0].position;
        toK.y = 0f;
        if (toK.sqrMagnitude > 0.01f) prey[0].rotation = Quaternion.LookRotation(toK);
        yield return new WaitForSeconds(0.6f);
        alertIcon.gameObject.SetActive(false);
        if (preyState[0] == 0)
        {
            preyState[0] = 1;
            PlayAnim(preyAnim[0], "Run", 0f);
        }
    }

    IEnumerator ThrowAt(int idx, bool hit)
    {
        Transform s = prey[idx];
        killerBusy = true;
        roam.lockAnim = true;
        float keepSpeed = roam.moveSpeed;
        roam.moveSpeed = 0f;
        killer.rotation = Quaternion.LookRotation(aimDir);
        PlayAnim(killerAnim, "Throw", 0f);
        PlaySfx(slashClip);
        yield return new WaitForSeconds(0.25f);
        PlaySfx(chainClip);
        chainActive = true;
        chainHead = killerHand.position;
        Vector3 target = killerHand.position + aimDir * ChainRange;
        while (true)
        {
            if (hit) target = s.position + Vector3.up * 1.1f;
            chainHead = Vector3.MoveTowards(chainHead, target, 32f * Time.deltaTime);
            if ((chainHead - target).sqrMagnitude < 0.04f) break;
            yield return null;
        }
        if (hit)
        {
            preyState[idx] = 3;
            PlayAnim(preyAnim[idx], "Idle", 0f);
            PlaySfx(hitClip);
            shake = 0.2f;
            PlayAnim(killerAnim, "Pull", 0f);
            Vector3 from = s.position;
            Vector3 fwd = aimDir;
            fwd.y = 0f;
            Vector3 to = killer.position + fwd.normalized * 1.8f;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / 0.6f;
                float e = 1f - (1f - t) * (1f - t);
                s.position = Vector3.Lerp(from, to, e);
                chainHead = s.position + Vector3.up * 1.1f;
                yield return null;
            }
            Vector3 back = killer.position - s.position;
            back.y = 0f;
            if (back.sqrMagnitude > 0.01f) s.rotation = Quaternion.LookRotation(back);
        }
        else
        {
            yield return new WaitForSeconds(0.1f);
            Vector3 from = chainHead;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / 0.3f;
                chainHead = Vector3.Lerp(from, killerHand.position, t);
                yield return null;
            }
        }
        chainActive = false;
        roam.moveSpeed = keepSpeed;
        roam.lockAnim = false;
        PlayAnim(killerAnim, "Idle", 0f);
        killerBusy = false;
    }

    // Overlay canvas: touch (or mouse) that starts inside the rect this frame.
    static bool PointerBeganIn(RectTransform r, out int id, out Vector2 pos)
    {
        id = -99;
        pos = Vector2.zero;
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Began && RectTransformUtility.RectangleContainsScreenPoint(r, t.position, null))
                {
                    id = t.fingerId;
                    pos = t.position;
                    return true;
                }
            }
            return false;
        }
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 m = Input.mousePosition;
            if (RectTransformUtility.RectangleContainsScreenPoint(r, m, null))
            {
                id = -1;
                pos = m;
                return true;
            }
        }
        return false;
    }

    static bool PointerState(int id, out Vector2 pos, out bool ended)
    {
        pos = Vector2.zero;
        ended = false;
        if (id == -1)
        {
            pos = Input.mousePosition;
            ended = !Input.GetMouseButton(0);
            return true;
        }
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.fingerId == id)
            {
                pos = t.position;
                ended = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
                return true;
            }
        }
        return false;
    }

    // ---------------- common ----------------
    IEnumerator ShowBanner(string text, float dur)
    {
        bannerText.text = text;
        bannerRoot.SetActive(true);
        yield return StartCoroutine(Pop(bannerRoot.transform));
        yield return new WaitForSeconds(dur);
        bannerRoot.SetActive(false);
    }

    IEnumerator Pop(Transform tr)
    {
        float t = 0f;
        while (t < 1f)
        {
            float udt = Time.unscaledDeltaTime;
            if (udt > 0.1f) udt = 0.1f;
            t += udt / 0.3f;
            float k = t < 1f ? t : 1f;
            float s = 1f + Mathf.Sin(k * Mathf.PI) * 0.35f;
            tr.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        tr.localScale = Vector3.one;
    }

    IEnumerator EndRoutine(string banner)
    {
        if (ended) yield break;
        ended = true;
        timerRunning = false;
        Time.timeScale = 1f;
        survRunning = false;
        killerChasing = false;
        chainActive = false;
        actionBtn.gameObject.SetActive(false);
        hintRoot.SetActive(false);
        aimLine.gameObject.SetActive(false);
        targetRing.gameObject.SetActive(false);
        heartTarget = 0f;
        vignetteTarget = 0f;
        if (!string.IsNullOrEmpty(banner))
        {
            hud.SetActive(true);
            bannerText.text = banner;
            bannerRoot.SetActive(true);
            yield return StartCoroutine(Pop(bannerRoot.transform));
            yield return new WaitForSeconds(1.2f);
        }
        if (roam != null) roam.Stop();
        if (endText != null)
        {
            Text et = endText.GetComponent<Text>();
            if (et != null) et.text = textWin;
            endText.gameObject.SetActive(lastWin);
        }
        if (endButtonText != null) endButtonText.text = lastWin ? textPlayNow : textPlayAgain;
        if (lastWin) PlaySfx(winClip);
        Luna.Unity.LifeCycle.GameEnded();
        rolePanel.SetActive(false);
        hud.SetActive(false);
        endCard.SetActive(true);
        if (cornerLogo != null) cornerLogo.SetActive(false);
    }

    void SetFlash(float a)
    {
        if (redFlash == null) return;
        Color c = redFlash.color;
        c.a = a > 0f ? a : 0f;
        redFlash.color = c;
        redFlash.enabled = c.a > 0.001f;
    }

    void UpdateTimerText()
    {
        int s = (int)Mathf.Ceil(timeLeft > 0f ? timeLeft : 0f);
        int m = s / 60;
        s = s % 60;
        timerText.text = m + ":" + (s < 10 ? "0" : "") + s;
    }

    // Canvas size in canvas units (falls back to Screen when the canvas is not laid out yet).
    void GetCanvasSize(out float w, out float h)
    {
        w = 0f;
        h = 0f;
        RectTransform rr = rolePanel.transform.parent as RectTransform;
        if (rr != null)
        {
            w = rr.rect.width;
            h = rr.rect.height;
        }
        if (w < 1f || h < 1f)
        {
            w = Screen.width;
            h = Screen.height;
        }
    }

    // Portrait: cards stacked; landscape: side by side.
    // Every block is scaled down to fit the free space, so any aspect ratio (4:3 .. 21:9) has no overlap.
    public void ApplyLayout()
    {
        lastW = Screen.width;
        lastH = Screen.height;
        if (camComp == null) camComp = cam.GetComponent<Camera>();
        float W, H;
        GetCanvasSize(out W, out H);
        lastCanvasW = W;
        lastCanvasH = H;
        bool portrait = H >= W;
        isLandscape = !portrait;

        // ---- role select ----
        float titleY = portrait ? 150f : 85f;     // title centre from top
        float titleH = 130f;
        float contY = portrait ? 170f : 95f;      // continue centre from bottom
        float contH = 150f;
        float uiS = W / 1000f;                    // shrink title / button on narrow screens
        if (uiS > 1f) uiS = 1f;
        float hs = H / 900f;
        if (hs < uiS) uiS = hs;
        roleTitle.anchoredPosition = new Vector2(0f, -titleY * uiS);
        roleTitle.localScale = new Vector3(uiS, uiS, 1f);
        RectTransform contRt = continueBtn.transform as RectTransform;
        contRt.anchoredPosition = new Vector2(0f, contY * uiS);
        contRt.localScale = new Vector3(uiS, uiS, 1f);
        contBaseScale = uiS;

        float top = (titleY + titleH * 0.5f) * uiS + 30f;
        float bottom = (contY + contH * 0.5f) * uiS + 30f;
        float availW = W - 60f;
        float availH = H - top - bottom;
        float cw = portrait ? 860f : 740f;
        float ch = portrait ? 580f : 560f;
        float gap = 70f;
        float needW = portrait ? cw : cw * 2f + gap;
        float needH = portrait ? ch * 2f + gap : ch;
        float s = availW / needW;
        if (availH / needH < s) s = availH / needH;
        if (s > 1.15f) s = 1.15f;
        if (s < 0.2f) s = 0.2f;
        cardScale = s * 0.95f;                    // leave room for the 1.05 selected pop
        float centerY = (bottom - top) * 0.5f;
        survivorCard.sizeDelta = new Vector2(cw, ch);
        killerCard.sizeDelta = new Vector2(cw, ch);
        float off = (portrait ? (ch + gap) : (cw + gap)) * 0.5f * s;
        survivorCard.anchoredPosition = portrait ? new Vector2(0f, centerY + off) : new Vector2(-off, centerY);
        killerCard.anchoredPosition = portrait ? new Vector2(0f, centerY - off) : new Vector2(off, centerY);
        survivorCard.localScale = Vector3.one * (cardScale * (role == 0 ? 1.05f : 1f));
        killerCard.localScale = Vector3.one * (cardScale * (role == 1 ? 1.05f : 1f));

        // ---- end card: design sizes, then one uniform scale to fit ----
        if (endLogo != null)
        {
            float needEnd = portrait ? 1750f : 1000f;
            float es = H / needEnd;
            float esw = W / (portrait ? 1000f : 1100f);
            if (esw < es) es = esw;
            if (es > 1f) es = 1f;
            Vector3 e = new Vector3(es, es, 1f);
            endLogo.sizeDelta = portrait ? new Vector2(760f, 325f) : new Vector2(560f, 240f);
            endHero.sizeDelta = portrait ? new Vector2(900f, 404f) : new Vector2(720f, 323f);
            endLogo.anchoredPosition = new Vector2(0f, (portrait ? -260f : -150f) * es);
            endHero.anchoredPosition = new Vector2(0f, 40f * es);
            endText.anchoredPosition = new Vector2(0f, (portrait ? -260f : -205f) * es);
            endCardButton.anchoredPosition = new Vector2(0f, (portrait ? 300f : 115f) * es);
            endLogo.localScale = e;
            endHero.localScale = e;
            endText.localScale = e;
            endBtnScale = es;

            float hsS = H / (portrait ? 1700f : 950f);
            if (hsS > 1f) hsS = 1f;
            hintRect.anchoredPosition = new Vector2(0f, (portrait ? 520f : 300f) * hsS);
            hintRect.localScale = new Vector3(hsS, hsS, 1f);
            // bottom-right, opposite the joystick
            actionRect.anchoredPosition = new Vector2(-250f * hsS, (portrait ? 330f : 190f) * hsS);
            actionBaseScale = hsS;
            if (chainBtn != null)
            {
                chainBtn.anchoredPosition = new Vector2(-230f * hsS, (portrait ? 330f : 200f) * hsS);
                chainBtn.localScale = new Vector3(hsS, hsS, 1f);
            }
            bannerRect.anchoredPosition = new Vector2(0f, (portrait ? 280f : 40f) * hsS);
        }
        if (cornerLogo != null)
        {
            // keep the corner logo clear of the centred bottom buttons
            float ls = W / 1550f;
            if (ls > 1f) ls = 1f;
            cornerLogo.transform.localScale = new Vector3(ls, ls, 1f);
        }
        camComp.fieldOfView = portrait ? 66f : 48f;
    }
}
