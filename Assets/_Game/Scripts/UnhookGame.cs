using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// VD_UnHook: the player (Survivor) sneaks past the Butcher's vision cone and unhooks a teammate before the hook timer ends.
// Unhook core follows VD (VDSurvivor.BeginUnhook / Unhooked): range 2.1 + 0.4 m from the hooked survivor,
// ACTION starts it, moving (joystick) or being caught cancels it, progress is kept.
// Luna: only GameStarted / GameEnded / InstallFullGame are called. Coroutines only, no allocation in Update.
public class UnhookGame : MonoBehaviour
{
    [Header("Playground")]
    [LunaPlaygroundField("Hook timer seconds", 1, "Flow")] public float hookSeconds = 60f;
    [LunaPlaygroundField("Try again goes to store", 2, "Flow")] public bool tryAgainToStore = false;
    [LunaPlaygroundField("Unhook mode: 0 tap + auto, 1 tap only, 2 auto (VD)", 3, "Unhook")] public int unhookMode = 0;
    [LunaPlaygroundField("Progress per tap (0-1)", 4, "Unhook")] public float tapAdd = 0.07f;
    [LunaPlaygroundField("Auto progress per second (mode 0)", 5, "Unhook")] public float autoRate = 0.1f;
    [LunaPlaygroundField("Auto unhook seconds (mode 2)", 6, "Unhook")] public float autoUnhookTime = 1.5f;
    [LunaPlaygroundField("Second try speed multiplier", 7, "Unhook")] public float retryMul = 2.5f;
    [LunaPlaygroundField("Survivor speed", 8, "Control")] public float survivorSpeed = 4.6f;
    [LunaPlaygroundField("Butcher patrol speed", 9, "Butcher")] public float patrolSpeed = 1.7f;
    [LunaPlaygroundField("Vision length", 10, "Butcher")] public float visionLength = 6.5f;
    [LunaPlaygroundField("Vision half angle", 11, "Butcher")] public float visionHalfAngle = 26f;
    [LunaPlaygroundField("Vision sweep angle", 12, "Butcher")] public float sweepAngle = 70f;
    [LunaPlaygroundField("Vision sweep speed", 13, "Butcher")] public float sweepSpeed = 1.1f;
    [LunaPlaygroundField("Push back distance", 14, "Butcher")] public float pushBack = 4f;
    [LunaPlaygroundField("Text intro", 15, "Text")] public string textSave = "SAVE YOUR FRIEND!";
    [LunaPlaygroundField("Text unhook", 16, "Text")] public string textUnhook = "UNHOOK";
    [LunaPlaygroundField("Text tap fast", 17, "Text")] public string textTapFast = "TAP FAST!";
    [LunaPlaygroundField("Text tap button", 18, "Text")] public string textTap = "TAP!";
    [LunaPlaygroundField("Text rescued", 19, "Text")] public string textRescued = "Rescue your other teammates!";
    [LunaPlaygroundField("Text too late", 20, "Text")] public string textTooLate = "TOO LATE...";
    [LunaPlaygroundField("Text try again", 21, "Text")] public string textTryAgain = "TRY AGAIN";
    [LunaPlaygroundField("Text play now", 22, "Text")] public string textPlayNow = "PLAY NOW";

    [LunaPlaygroundField("Progress per tap near the end", 23, "Unhook")] public float tapAddEnd = 0.025f;
    [LunaPlaygroundField("Min seconds between counted taps", 24, "Unhook")] public float tapMinInterval = 0.15f;
    [LunaPlaygroundField("Drain per second when not tapping", 25, "Unhook")] public float drainRate = 0.08f;
    [LunaPlaygroundField("Notice radius (seen at any angle)", 26, "Butcher")] public float noticeRadius = 2.4f;

    [LunaPlaygroundField("Text joystick tutorial", 27, "Text")] public string textMove = "USE THE JOYSTICK TO MOVE";
    [LunaPlaygroundField("Text look tutorial", 28, "Text")] public string textLook = "SWIPE TO LOOK AROUND";
    [LunaPlaygroundField("Show path to the hook", 29, "Flow")] public bool showPath = true;

    const float DrainDelay = 0.4f;
    const float DotSpacing = 0.9f;    // no drain right after a tap
    const float BodyRadius = 0.45f;   // survivor vs obstacle boxes
    const int ConeSeg = 18;
    const float UnhookRange = 2.5f;   // VD: interactRange 2.1 + 0.4 for a hooked survivor
    const float StandDistance = 0.9f; // VD: VDHook.standDistance

    [Header("World")]
    [SerializeField] Transform cam;
    [SerializeField] RoamController roam;
    [SerializeField] Transform survivor;
    [SerializeField] Animator survivorAnim;
    [SerializeField] Transform friend;
    [SerializeField] Animator friendAnim;
    [SerializeField] Transform butcher;
    [SerializeField] Animator butcherAnim;
    [SerializeField] Transform hangPoint;      // friend root while hooked; forward = away from the post
    [SerializeField] Transform visionCone;     // flat fan mesh, rebuilt every frame and cut by obstacles
    [Tooltip("Axis-aligned cubes (no Y rotation): block the survivor and the Butcher's sight. Footprint = position + localScale.")]
    [SerializeField] Transform[] obstacles;
    [Tooltip("Ground route around the cover to the hook (last point = where to stand).")]
    [SerializeField] Vector3[] pathWaypoints = new Vector3[] { new Vector3(0.4f, 0f, 10.3f), new Vector3(2.4f, 0f, 16.8f), new Vector3(2.4f, 0f, 19.8f), new Vector3(0.3f, 0f, 21.9f) };
    [SerializeField] Transform[] pathDots;     // pre-placed flat dots (no Instantiate at runtime)
    [SerializeField] Text moveTutText;         // joystick label
    [SerializeField] GameObject lookHint;      // right side "swipe to look"
    [SerializeField] RectTransform lookDot;
    [SerializeField] Text lookText;
    [SerializeField] Vector3 survivorStart = new Vector3(0f, 0f, 0f);
    [SerializeField] Vector3 butcherStart = new Vector3(-4f, 0f, 27f);
    [SerializeField] Vector3 patrolA = new Vector3(-6f, 0f, 11f);
    [SerializeField] Vector3 patrolB = new Vector3(6f, 0f, 11f);
    [SerializeField] float exitZ = 34f;
    [SerializeField] Vector3 landscapeCamExtra = new Vector3(0f, 0.8f, -1.5f);

    [Header("Audio")]
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioSource heartSource;
    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioClip clickClip;
    [SerializeField] AudioClip slashClip;
    [SerializeField] AudioClip hitClip;
    [SerializeField] AudioClip attackedClip;
    [SerializeField] AudioClip winClip;
    [SerializeField] AudioSource tapSource;         // unhook taps, pitch rises with progress
    [SerializeField] AudioSource alertSource;       // long warning clip, cut after the push back
    [SerializeField] AudioSource butcherStepSource; // looping steps, louder when the Butcher is close
    [SerializeField] AudioClip footstepClip;
    [SerializeField] AudioClip chainClip;
    [SerializeField] AudioClip dropClip;
    [SerializeField] AudioClip loseClip;
    [SerializeField] AudioClip alertClip;

    [Header("UI")]
    [SerializeField] RectTransform canvasRect;
    [SerializeField] GameObject hud;
    [SerializeField] GameObject timerRoot;
    [SerializeField] Text timerText;
    [SerializeField] GameObject bannerRoot;
    [SerializeField] Text bannerText;
    [SerializeField] RectTransform bannerRect;
    [SerializeField] GameObject hintRoot;
    [SerializeField] Text hintText;
    [SerializeField] RectTransform hintRect;
    [SerializeField] Button actionBtn;
    [SerializeField] Text actionText;
    [SerializeField] RectTransform actionRect;
    [SerializeField] RectTransform barRoot;
    [SerializeField] RectTransform barFill;
    [SerializeField] Image redFlash;
    [SerializeField] Image vignette;
    [SerializeField] Image darkOverlay;
    [SerializeField] RectTransform alertIcon;
    [SerializeField] Button tryAgainBtn;
    [SerializeField] Text tryAgainText;
    [SerializeField] GameObject endCard;
    [SerializeField] Button endCardBtn;
    [SerializeField] RectTransform endCardButton;
    [SerializeField] Text endButtonText;
    [SerializeField] RectTransform endLogo;
    [SerializeField] RectTransform endHero;
    [SerializeField] RectTransform endText;
    [SerializeField] GameObject cornerLogo;

    Camera camComp;
    bool started, ended, playing, timerRunning, patrolling, pushing, unhooking, outcome;
    int attempt = 1;
    float timeLeft, progress, detectCd, sweepT, pulseT, shake, flashAlpha, darkTarget, heartTarget, vignetteTarget;
    Vector3 patrolGoal, unhookPos, coneDir = Vector3.back;
    Vector3 lastSurvPos;
    float stepT, tapClock, lastTap;
    float[] obMinX, obMaxX, obMinZ, obMaxZ;
    Vector3[] routePts = new Vector3[8];
    bool everUnhooked;      // second try only auto-wins if the player actually reached the hook
    float lookStartYaw, lookHintT;
    bool lookPending;
    Mesh coneMesh;
    Vector3[] coneVerts;
    int lastW, lastH;
    float lastCanvasW, lastCanvasH, actionBaseScale = 1f, endBtnScale = 1f, tryBaseScale = 1f;
    bool isLandscape;
    // own camera when the roam camera is off
    Transform camTarget;
    Vector3 camOffset, camLook;

    void Start()
    {
        camComp = cam.GetComponent<Camera>();
        BuildCone();
        actionBtn.onClick.AddListener(OnAction);
        tryAgainBtn.onClick.AddListener(OnTryAgain);
        endCardBtn.onClick.AddListener(GoStore);
        endCard.SetActive(false);
        tryAgainBtn.gameObject.SetActive(false);
        SetFlash(0f);
        SetDark(0f);
        heartSource.volume = 0f;
        heartSource.Play();
        if (bgmSource != null) bgmSource.Play();
        ApplyLayout();
        ResetRound();
        StartCoroutine(Round());
    }

    // ---------------- flow ----------------
    // call ResetRound() first (it stops every coroutine, so it cannot run inside this one)
    IEnumerator Round()
    {
        hud.SetActive(true);
        timerRoot.SetActive(true);
        timeLeft = hookSeconds > 1f ? hookSeconds : 1f;
        UpdateTimerText();

        // intro: teammate on the hook, Butcher walking away from it
        camTarget = friend;
        camOffset = new Vector3(1.8f, 3.4f, -7.5f);
        camLook = new Vector3(0f, 1.2f, 0f);
        cam.position = hangPoint.position + camOffset;
        PlayAnim(butcherAnim, "Walk");
        patrolling = true;
        timerRunning = true;
        heartTarget = 0.4f;
        if (attempt == 1) yield return StartCoroutine(ShowBanner(textSave, 1.4f));
        else yield return new WaitForSeconds(0.6f);

        // play
        camTarget = null;
        // low over-the-shoulder camera: walls and cover block the view like in the game
        SetRoamCamera();
        roam.Begin(survivor, survivorAnim, survivorSpeed);
        roam.showTutorial = attempt == 1;
        SetLabel(moveTutText, textMove);
        if (lookHint != null && attempt == 1)
        {
            SetLabel(lookText, textLook);
            lookPending = true; // shown once, after the first move (one tutorial at a time)
            lookHintT = 0f;
        }
        playing = true;
        heartTarget = 0.7f;
        vignetteTarget = 0.35f;
    }

    // low over-the-shoulder camera; a bit further back in portrait so the survivor does not fill the screen
    void SetRoamCamera()
    {
        roam.camHeight = isLandscape ? 2.3f : 2.7f;
        roam.camDist = isLandscape ? 4.4f : 6.3f;
        roam.lookHeight = 1.7f;
    }

    // label = white Text + its TextShadow sibling: set both
    static void SetLabel(Text t, string s)
    {
        if (t == null) return;
        Text[] all = t.transform.parent.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < all.Length; i++) all[i].text = s;
    }

    void ResetRound()
    {
        StopAllCoroutines();
        playing = false;
        pushing = false;
        unhooking = false;
        progress = 0f;
        detectCd = 1f;
        sweepT = 0f;
        survivor.position = survivorStart;
        survivor.rotation = Quaternion.identity;
        butcher.position = butcherStart;
        patrolGoal = patrolA;
        friend.position = hangPoint.position;
        friend.rotation = Quaternion.LookRotation(Flat(hangPoint.forward), Vector3.up);
        PlayAnim(friendAnim, "Hang");
        PlayAnim(survivorAnim, "Idle");
        roam.lockAnim = false;
        actionBtn.gameObject.SetActive(false);
        hintRoot.SetActive(false);
        barRoot.gameObject.SetActive(false);
        bannerRoot.SetActive(false);
        alertIcon.gameObject.SetActive(false);
        tryAgainBtn.gameObject.SetActive(false);
        visionCone.gameObject.SetActive(true);
        darkTarget = 0f;
        everUnhooked = false;
        if (lookHint != null) lookHint.SetActive(false);
        lookPending = false;
        HideDots(0);
        if (alertSource != null) alertSource.Stop();
        lastSurvPos = survivor.position;
    }

    void FirstInput()
    {
        if (started) return;
        started = true;
        Luna.Unity.LifeCycle.GameStarted();
    }

    void OnAction()
    {
        FirstInput();
        if (!playing || pushing) return;
        if (!unhooking)
        {
            if (!InUnhookRange()) return;
            PlaySfx(clickClip);
            BeginUnhook();
            return;
        }
        if (unhookMode == 2)
        {
            CancelUnhook(); // VD: pressing ACTION again stops the interaction
            return;
        }
        if (tapClock - lastTap < tapMinInterval) return; // spam faster than this is not counted
        lastTap = tapClock;
        float mul = attempt >= 2 ? retryMul : 1f;
        float p01 = progress < 1f ? progress : 1f;
        progress += (tapAdd + (tapAddEnd - tapAdd) * p01) * mul; // heavier near the end
        if (tapSource != null)
        {
            tapSource.pitch = 0.9f + (progress < 1f ? progress : 1f) * 0.8f;
            tapSource.PlayOneShot(chainClip != null ? chainClip : clickClip, 0.8f);
        }
        StartCoroutine(Pop(actionRect, actionBaseScale));
    }

    void BeginUnhook()
    {
        unhooking = true;
        everUnhooked = true;
        lastTap = tapClock;
        unhookPos = survivor.position;
        Vector3 d = Flat(friend.position - survivor.position);
        if (d.sqrMagnitude > 0.0001f) survivor.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        roam.lockAnim = true;
        PlayAnim(survivorAnim, "Idle");
        PlaySfx(chainClip);
        barRoot.gameObject.SetActive(true);
        actionText.text = unhookMode == 2 ? textUnhook : textTap;
        hintText.text = textTapFast;
        hintRoot.SetActive(unhookMode != 2);
    }

    void CancelUnhook()
    {
        if (!unhooking) return;
        unhooking = false; // progress is kept, like VD
        roam.lockAnim = false;
        hintRoot.SetActive(false);
        barRoot.gameObject.SetActive(false);
    }

    bool InUnhookRange()
    {
        return Flat(friend.position - survivor.position).sqrMagnitude <= UnhookRange * UnhookRange;
    }

    IEnumerator Caught()
    {
        pushing = true;
        CancelUnhook();
        patrolling = false;
        Vector3 look = Flat(survivor.position - butcher.position);
        if (look.sqrMagnitude > 0.01f) butcher.rotation = Quaternion.LookRotation(look.normalized, Vector3.up);
        coneDir = look.normalized;
        StartCoroutine(Lunge());
        alertIcon.gameObject.SetActive(true);
        StartCoroutine(Pop(alertIcon, 1f));
        flashAlpha = 0.55f;
        shake = 0.3f;
        if (alertSource != null && alertClip != null)
        {
            alertSource.clip = alertClip;
            alertSource.Play();
        }
        PlaySfx(attackedClip);
        heartTarget = 1f;
        float keepSpeed = roam.moveSpeed;
        roam.moveSpeed = 0f;
        roam.lockAnim = true;
        PlayAnim(survivorAnim, "Idle");

        // pushed back toward the start
        Vector3 from = survivor.position;
        Vector3 to = from + Vector3.back * pushBack;
        if (to.z < survivorStart.z) to.z = survivorStart.z;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.45f;
            float k = t < 1f ? t : 1f;
            survivor.position = Vector3.Lerp(from, to, 1f - (1f - k) * (1f - k));
            yield return null;
        }
        yield return new WaitForSeconds(0.45f);
        if (alertSource != null) alertSource.Stop();
        alertIcon.gameObject.SetActive(false);
        roam.moveSpeed = keepSpeed;
        roam.lockAnim = false;
        PlayAnim(butcherAnim, "Walk");
        patrolling = true;
        detectCd = 1.5f;
        heartTarget = 0.7f;
        pushing = false;
    }

    IEnumerator Win()
    {
        playing = false;
        timerRunning = false;
        unhooking = false;
        outcome = true;
        roam.Stop();
        roam.lockAnim = false;
        patrolling = false;
        actionBtn.gameObject.SetActive(false);
        hintRoot.SetActive(false);
        barRoot.gameObject.SetActive(false);
        visionCone.gameObject.SetActive(false);
        PlaySfx(hitClip);

        // teammate drops in front of the hook (VD: VDHook.StandPoint, facing away from the post)
        Vector3 fwd = Flat(hangPoint.forward).normalized;
        Vector3 drop = hangPoint.position + fwd * StandDistance;
        drop.y = 0f;
        Vector3 from = friend.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.3f;
            float k = t < 1f ? t : 1f;
            friend.position = Vector3.Lerp(from, drop, k * k);
            yield return null;
        }
        PlayAnim(friendAnim, "Idle");
        PlaySfx(dropClip);
        shake = 0.15f;
        yield return new WaitForSeconds(0.25f);

        // both run to the exit, the Butcher lunges from behind and misses
        camTarget = survivor;
        camOffset = new Vector3(2.4f, 4.4f, -7.5f);
        camLook = new Vector3(0f, 1.2f, 4f);
        Vector3 runDir = Vector3.forward;
        survivor.rotation = Quaternion.LookRotation(runDir);
        friend.rotation = Quaternion.LookRotation(runDir);
        friend.position = new Vector3(survivor.position.x + 1.1f, 0f, survivor.position.z + 0.6f);
        PlayAnim(survivorAnim, "Run");
        PlayAnim(friendAnim, "Run");
        PlayAnim(butcherAnim, "Run");
        Vector3 bStart = survivor.position + new Vector3(-1.5f, 0f, -6f);
        butcher.position = new Vector3(bStart.x, 0f, butcher.position.z < bStart.z ? butcher.position.z : bStart.z);
        StartCoroutine(ShowBanner(textRescued, 2.4f));
        heartTarget = 0.9f;
        bool swung = false;
        t = 0f;
        while (t < 2.4f)
        {
            float dt = Time.deltaTime;
            t += dt;
            float runSpeed = 5f;
            survivor.position += runDir * runSpeed * dt;
            friend.position += runDir * runSpeed * dt;
            stepT -= dt;
            if (stepT <= 0f)
            {
                stepT = 0.28f;
                PlaySfx(footstepClip);
            }
            Vector3 goal = survivor.position - runDir * 1.6f + Vector3.left * 1.8f; // off to the side, not between camera and runners
            Vector3 bd = Flat(goal - butcher.position);
            float bs = swung ? 3.5f : 8f;
            if (bd.sqrMagnitude > 0.01f)
            {
                butcher.position += bd.normalized * bs * dt;
                butcher.rotation = Quaternion.Slerp(butcher.rotation, Quaternion.LookRotation(bd.normalized), 10f * dt);
            }
            if (!swung && bd.magnitude < 0.6f)
            {
                swung = true;
                PlayAnim(butcherAnim, "Attack");
                PlaySfx(slashClip);
                shake = 0.2f;
            }
            yield return null;
        }
        PlaySfx(winClip);
        heartTarget = 0f;
        vignetteTarget = 0f;
        yield return StartCoroutine(EndRoutine());
    }

    IEnumerator Lose()
    {
        playing = false;
        timerRunning = false;
        CancelUnhook();
        roam.Stop();
        patrolling = false;
        actionBtn.gameObject.SetActive(false);
        visionCone.gameObject.SetActive(false);
        alertIcon.gameObject.SetActive(false);
        camTarget = friend;
        camOffset = new Vector3(3f, 2.8f, -7f);
        camLook = new Vector3(0f, 1.4f, 0f);

        // the Butcher reaches the hook
        Vector3 stand = hangPoint.position + Flat(hangPoint.forward).normalized * 1.6f;
        stand.y = 0f;
        PlayAnim(butcherAnim, "Run");
        Vector3 from = butcher.position;
        float dur = Flat(stand - from).magnitude / 9f;
        if (dur < 0.4f) dur = 0.4f;
        Vector3 lk = Flat(stand - from);
        if (lk.sqrMagnitude > 0.01f) butcher.rotation = Quaternion.LookRotation(lk.normalized);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            butcher.position = Vector3.Lerp(from, stand, t < 1f ? t : 1f);
            yield return null;
        }
        Vector3 face = Flat(friend.position - butcher.position);
        if (face.sqrMagnitude > 0.01f) butcher.rotation = Quaternion.LookRotation(face.normalized);
        PlayAnim(butcherAnim, "Pull");
        PlaySfx(slashClip);
        yield return new WaitForSeconds(0.3f);
        PlaySfx(attackedClip);
        flashAlpha = 0.5f;
        shake = 0.3f;
        heartTarget = 0f;
        vignetteTarget = 0f;
        darkTarget = 0.6f;
        PlaySfx(loseClip);
        yield return new WaitForSeconds(0.4f);
        bannerText.text = textTooLate;
        bannerRoot.SetActive(true);
        yield return StartCoroutine(Pop(bannerRoot.transform, 1f));
        yield return new WaitForSeconds(0.5f);
        tryAgainText.text = textTryAgain;
        tryAgainBtn.gameObject.SetActive(true);
    }

    void OnTryAgain()
    {
        FirstInput();
        PlaySfx(clickClip);
        if (tryAgainToStore || attempt >= 2)
        {
            EndGameOnce();
            Luna.Unity.Playable.InstallFullGame();
            return;
        }
        attempt = 2; // second try: faster bar, and running out of time still ends in a rescue
        ResetRound();
        StartCoroutine(Round());
    }

    public void GoStore()
    {
        FirstInput();
        PlaySfx(clickClip);
        Luna.Unity.Playable.InstallFullGame();
    }

    void EndGameOnce()
    {
        if (ended) return;
        ended = true;
        Luna.Unity.LifeCycle.GameEnded();
    }

    IEnumerator EndRoutine()
    {
        EndGameOnce();
        roam.Stop();
        hud.SetActive(false);
        darkTarget = 0f;
        if (endText != null)
        {
            Text et = endText.GetComponent<Text>();
            if (et != null) et.text = textRescued;
        }
        if (endButtonText != null) endButtonText.text = textPlayNow;
        endCard.SetActive(true);
        if (cornerLogo != null) cornerLogo.SetActive(false);
        yield break;
    }

    // ---------------- Update ----------------
    void Update()
    {
        CheckLayout();
        if (!started && (Input.GetMouseButtonDown(0) || Input.touchCount > 0)) FirstInput();
        float udt = Time.unscaledDeltaTime;
        if (udt > 0.1f) udt = 0.1f;
        float dt = Time.deltaTime;
        if (dt > 0.1f) dt = 0.1f;
        pulseT += udt;
        tapClock += udt;

        if (timerRunning)
        {
            timeLeft -= dt;
            if (timeLeft < 0f) timeLeft = 0f;
            UpdateTimerText();
            if (timeLeft <= 0f)
            {
                timerRunning = false;
                StopAllCoroutines();
                // second try: rescued anyway only if the player got to the hook (AFK still loses)
                if (attempt >= 2 && everUnhooked) StartCoroutine(Win());
                else StartCoroutine(Lose());
            }
        }

        UpdateButcher(dt);
        UpdateSteps(dt);
        UpdatePath();
        UpdateLookHint(udt);

        if (playing && !pushing)
        {
            if (detectCd > 0f) detectCd -= dt;
            else if (SeesSurvivor()) StartCoroutine(Caught());
        }

        if (playing && unhooking)
        {
            if (Flat(survivor.position - unhookPos).sqrMagnitude > 0.0025f) CancelUnhook(); // moved = cancel
            else
            {
                float mul = attempt >= 2 ? retryMul : 1f;
                if (unhookMode == 2) progress += dt * mul / (autoUnhookTime > 0.1f ? autoUnhookTime : 0.1f);
                else
                {
                    if (unhookMode == 0) progress += dt * mul * autoRate;
                    // stop tapping and the bar slides back (not on the second try)
                    if (attempt < 2 && tapClock - lastTap > DrainDelay) progress -= dt * drainRate;
                    if (progress < 0f) progress = 0f;
                }
                if (progress >= 1f)
                {
                    progress = 1f;
                    StopAllCoroutines();
                    StartCoroutine(Win());
                }
            }
        }

        bool showAction = playing && !pushing && (unhooking || InUnhookRange());
        if (showAction != actionBtn.gameObject.activeSelf)
        {
            actionBtn.gameObject.SetActive(showAction);
            if (showAction && !unhooking) actionText.text = textUnhook;
        }
        if (showAction && !unhooking && actionText.text != textUnhook) actionText.text = textUnhook;
        if (showAction && !unhooking)
        {
            float s = actionBaseScale * (1f + Mathf.Sin(pulseT * 9f) * 0.08f);
            actionRect.localScale = new Vector3(s, s, 1f);
        }
        if (barRoot.gameObject.activeSelf)
        {
            float p = progress < 1f ? progress : 1f;
            barFill.localScale = new Vector3(p, 1f, 1f);
        }
        if (hintRoot.activeSelf)
        {
            float hs = 1f + Mathf.Sin(pulseT * 12f) * 0.08f;
            hintText.transform.localScale = new Vector3(hs, hs, 1f);
        }
        if (tryAgainBtn.gameObject.activeSelf)
        {
            float s = tryBaseScale * (1f + Mathf.Sin(pulseT * 7f) * 0.07f);
            tryAgainBtn.transform.localScale = new Vector3(s, s, 1f);
        }
        if (endCard.activeSelf)
        {
            float s = endBtnScale * (1f + Mathf.Sin(pulseT * 9f) * 0.08f);
            endCardButton.localScale = new Vector3(s, s, 1f);
        }
        if (alertIcon.gameObject.activeSelf)
        {
            Vector3 sp = camComp.WorldToScreenPoint(butcher.position + Vector3.up * 3.3f);
            alertIcon.position = new Vector3(sp.x, sp.y, 0f);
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
        if (darkOverlay != null)
        {
            float a = Mathf.MoveTowards(darkOverlay.color.a, darkTarget, udt * 1.5f);
            SetDark(a);
        }
    }

    void UpdateButcher(float dt)
    {
        if (patrolling)
        {
            Vector3 d = Flat(patrolGoal - butcher.position);
            float dist = d.magnitude;
            if (dist < 0.15f)
            {
                patrolGoal = (patrolGoal - patrolA).sqrMagnitude < 0.01f ? patrolB : patrolA;
            }
            else
            {
                Vector3 dir = d / dist;
                butcher.position += dir * patrolSpeed * dt;
                butcher.rotation = Quaternion.Slerp(butcher.rotation, Quaternion.LookRotation(dir), 6f * dt);
            }
            // the head sweeps left / right around the walking direction
            sweepT += dt * sweepSpeed;
            coneDir = Quaternion.Euler(0f, Mathf.Sin(sweepT) * sweepAngle, 0f) * Flat(butcher.forward).normalized;
        }
        if (visionCone.gameObject.activeSelf) UpdateCone();
    }

    // Fan in world XZ around the Butcher; every ray stops at the first obstacle (cover hides the survivor).
    void UpdateCone()
    {
        if (coneMesh == null) return;
        visionCone.position = new Vector3(butcher.position.x, 0.06f, butcher.position.z);
        visionCone.rotation = Quaternion.identity;
        visionCone.localScale = Vector3.one;
        float len = visionLength > 0.5f ? visionLength : 0.5f;
        float baseYaw = Mathf.Atan2(coneDir.x, coneDir.z);
        float half = visionHalfAngle * Mathf.Deg2Rad;
        coneVerts[0] = Vector3.zero;
        for (int i = 0; i <= ConeSeg; i++)
        {
            float a = baseYaw - half + 2f * half * i / ConeSeg;
            float dx = Mathf.Sin(a);
            float dz = Mathf.Cos(a);
            float t = RayToObstacle(butcher.position.x, butcher.position.z, dx, dz, len);
            coneVerts[i + 1] = new Vector3(dx * t, 0f, dz * t);
        }
        coneMesh.vertices = coneVerts;
        coneMesh.RecalculateBounds();
    }

    // Distance along (dx, dz) to the first obstacle box, or maxT.
    float RayToObstacle(float ox, float oz, float dx, float dz, float maxT)
    {
        float best = maxT;
        if (obMinX == null) return best;
        for (int i = 0; i < obMinX.Length; i++)
        {
            float tmin = 0f;
            float tmax = best;
            if (!Slab(ox, dx, obMinX[i], obMaxX[i], ref tmin, ref tmax)) continue;
            if (!Slab(oz, dz, obMinZ[i], obMaxZ[i], ref tmin, ref tmax)) continue;
            if (tmin < best) best = tmin;
        }
        return best;
    }

    static bool Slab(float o, float d, float min, float max, ref float tmin, ref float tmax)
    {
        if (d > -0.0001f && d < 0.0001f) return o >= min && o <= max;
        float t1 = (min - o) / d;
        float t2 = (max - o) / d;
        if (t1 > t2) { float s = t1; t1 = t2; t2 = s; }
        if (t1 > tmin) tmin = t1;
        if (t2 < tmax) tmax = t2;
        return tmin <= tmax;
    }

    void CacheObstacles()
    {
        int n = obstacles != null ? obstacles.Length : 0;
        obMinX = new float[n];
        obMaxX = new float[n];
        obMinZ = new float[n];
        obMaxZ = new float[n];
        for (int i = 0; i < n; i++)
        {
            Vector3 p = obstacles[i].position;
            Vector3 s = obstacles[i].lossyScale;
            obMinX[i] = p.x - s.x * 0.5f;
            obMaxX[i] = p.x + s.x * 0.5f;
            obMinZ[i] = p.z - s.z * 0.5f;
            obMaxZ[i] = p.z + s.z * 0.5f;
        }
    }

    // Push the survivor out of the obstacle boxes (the roam controller moves freely).
    void ResolveObstacles()
    {
        if (obMinX == null) return;
        Vector3 p = survivor.position;
        bool changed = false;
        for (int i = 0; i < obMinX.Length; i++)
        {
            float minX = obMinX[i] - BodyRadius;
            float maxX = obMaxX[i] + BodyRadius;
            float minZ = obMinZ[i] - BodyRadius;
            float maxZ = obMaxZ[i] + BodyRadius;
            if (p.x <= minX || p.x >= maxX || p.z <= minZ || p.z >= maxZ) continue;
            float l = p.x - minX;
            float r = maxX - p.x;
            float b = p.z - minZ;
            float f = maxZ - p.z;
            float m = l;
            if (r < m) m = r;
            if (b < m) m = b;
            if (f < m) m = f;
            if (m == l) p.x = minX;
            else if (m == r) p.x = maxX;
            else if (m == b) p.z = minZ;
            else p.z = maxZ;
            changed = true;
        }
        if (changed) survivor.position = p;
    }

    // Dotted route on the ground: from the survivor to the furthest waypoint in clear line, then along the route.
    void UpdatePath()
    {
        if (pathDots == null || pathDots.Length == 0) return;
        bool show = showPath && playing && !unhooking && !InUnhookRange() && pathWaypoints != null && pathWaypoints.Length > 0;
        if (!show)
        {
            HideDots(0);
            return;
        }
        Vector3 s = survivor.position;
        int start = 0;
        for (int i = pathWaypoints.Length - 1; i >= 0; i--)
        {
            Vector3 v = Flat(pathWaypoints[i] - s);
            float d = v.magnitude;
            if (d < 0.01f || RayToObstacle(s.x, s.z, v.x / d, v.z / d, d) >= d - 0.01f)
            {
                start = i;
                break;
            }
        }
        int n = 0;
        routePts[n++] = s;
        for (int i = start; i < pathWaypoints.Length && n < routePts.Length; i++) routePts[n++] = pathWaypoints[i];

        float offset = (pulseT * 1.6f) % DotSpacing; // dots crawl toward the hook
        float walked = 0f;
        float next = 0.9f + offset;
        int dot = 0;
        for (int i = 0; i < n - 1 && dot < pathDots.Length; i++)
        {
            Vector3 a = routePts[i];
            Vector3 b = routePts[i + 1];
            Vector3 ab = Flat(b - a);
            float len = ab.magnitude;
            if (len < 0.01f) continue;
            Vector3 dir = ab / len;
            while (next <= walked + len && dot < pathDots.Length)
            {
                Vector3 p = a + dir * (next - walked);
                Transform t = pathDots[dot++];
                t.position = new Vector3(p.x, 0.05f, p.z);
                if (!t.gameObject.activeSelf) t.gameObject.SetActive(true);
                next += DotSpacing;
            }
            walked += len;
        }
        HideDots(dot);
    }

    void HideDots(int from)
    {
        if (pathDots == null) return;
        for (int i = from; i < pathDots.Length; i++)
            if (pathDots[i] != null && pathDots[i].gameObject.activeSelf) pathDots[i].gameObject.SetActive(false);
    }

    // "Swipe to look": shown once, in the middle of the screen, after the player has moved a little.
    // The dot traces an infinity sign; hidden when the camera is turned (or after 6 s).
    void UpdateLookHint(float udt)
    {
        if (lookHint == null) return;
        if (lookPending)
        {
            if (!playing) return;
            if (roam.moved) lookHintT += udt;
            if (lookHintT < 1f) return; // let the joystick tutorial finish first
            lookPending = false;
            lookHint.SetActive(true);
            lookStartYaw = roam.yaw;
            lookHintT = 0f;
        }
        if (!lookHint.activeSelf) return;
        lookHintT += udt;
        // a light drag (camera turned a couple of degrees) is enough to dismiss it
        if (!playing || Mathf.Abs(Mathf.DeltaAngle(lookStartYaw, roam.yaw)) > 2f || lookHintT > 6f)
        {
            lookHint.SetActive(false);
            return;
        }
        if (lookDot != null) lookDot.anchoredPosition = new Vector2(Mathf.Sin(pulseT * 2.5f) * 110f, 0f); // slide left / right
    }

    // Butcher steps in and swings when he spots the survivor.
    IEnumerator Lunge()
    {
        PlayAnim(butcherAnim, "Attack");
        PlaySfx(slashClip);
        Vector3 from = butcher.position;
        Vector3 v = Flat(survivor.position - from);
        float d = v.magnitude;
        float step = d - 1.3f;
        if (step > 2.5f) step = 2.5f;
        if (step < 0f) step = 0f;
        Vector3 to = d > 0.01f ? from + v / d * step : from;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.3f;
            butcher.position = Vector3.Lerp(from, to, t < 1f ? t : 1f);
            yield return null;
        }
        yield return new WaitForSeconds(0.5f);
        PlayAnim(butcherAnim, "Idle");
    }

    // player footsteps while running; Butcher steps + heartbeat louder the closer he is
    void UpdateSteps(float dt)
    {
        if (playing && !pushing && dt > 0f)
        {
            float moved = Flat(survivor.position - lastSurvPos).magnitude;
            if (moved > survivorSpeed * 0.3f * dt)
            {
                stepT -= dt;
                if (stepT <= 0f)
                {
                    stepT = 0.3f;
                    PlaySfx(footstepClip);
                }
            }
        }
        lastSurvPos = survivor.position;

        float near = 0f;
        if (patrolling)
        {
            float d = Flat(butcher.position - survivor.position).magnitude;
            near = 1f - d / 14f;
            if (near < 0f) near = 0f;
        }
        if (butcherStepSource != null)
        {
            if (patrolling && !butcherStepSource.isPlaying) butcherStepSource.Play();
            butcherStepSource.volume = Mathf.MoveTowards(butcherStepSource.volume, near * 0.9f, dt * 2f);
            if (!patrolling && butcherStepSource.volume <= 0.01f && butcherStepSource.isPlaying) butcherStepSource.Stop();
        }
        if (playing && !pushing) heartTarget = 0.35f + near * 0.65f;
    }

    bool SeesSurvivor()
    {
        if (!patrolling) return false;
        Vector3 v = Flat(survivor.position - butcher.position);
        float d = v.magnitude;
        if (d < noticeRadius) return true; // right next to him: noticed at any angle
        if (d > visionLength || d < 0.01f) return false;
        if (Vector3.Angle(coneDir, v) > visionHalfAngle) return false;
        return RayToObstacle(butcher.position.x, butcher.position.z, v.x / d, v.z / d, d) >= d - 0.01f; // hidden behind cover
    }

    void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;
        if (dt > 0.1f) dt = 0.1f;
        if (playing || pushing) ResolveObstacles();
        if (camTarget != null)
        {
            Vector3 desired = camTarget.position + camOffset;
            if (isLandscape) desired += landscapeCamExtra;
            cam.position = Vector3.Lerp(cam.position, desired, 1f - Mathf.Exp(-5f * dt));
            cam.LookAt(camTarget.position + camLook);
        }
        if (shake > 0f)
        {
            shake -= dt;
            cam.position += Random.insideUnitSphere * shake * 0.35f;
        }
    }

    // ---------------- helpers ----------------
    // Fan mesh allocated once; UpdateCone() rewrites the vertices every frame.
    void BuildCone()
    {
        CacheObstacles();
        MeshFilter mf = visionCone.GetComponent<MeshFilter>();
        if (mf == null) return;
        coneVerts = new Vector3[ConeSeg + 2];
        int[] tri = new int[ConeSeg * 3];
        for (int i = 0; i < ConeSeg; i++)
        {
            tri[i * 3] = 0;
            tri[i * 3 + 1] = i + 1;
            tri[i * 3 + 2] = i + 2;
        }
        coneMesh = new Mesh();
        coneMesh.MarkDynamic();
        coneMesh.vertices = coneVerts;
        coneMesh.triangles = tri;
        Vector3[] n = new Vector3[ConeSeg + 2];
        for (int i = 0; i < n.Length; i++) n[i] = Vector3.up;
        coneMesh.normals = n;
        mf.mesh = coneMesh;
    }

    static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v;
    }

    static void PlayAnim(Animator a, string state)
    {
        if (a != null) a.Play(state, 0, 0f);
    }

    void PlaySfx(AudioClip clip)
    {
        if (clip != null && sfx != null) sfx.PlayOneShot(clip);
    }

    IEnumerator ShowBanner(string text, float dur)
    {
        bannerText.text = text;
        bannerRoot.SetActive(true);
        yield return StartCoroutine(Pop(bannerRoot.transform, 1f));
        yield return new WaitForSeconds(dur);
        bannerRoot.SetActive(false);
    }

    IEnumerator Pop(Transform tr, float baseScale)
    {
        float t = 0f;
        while (t < 1f)
        {
            float udt = Time.unscaledDeltaTime;
            if (udt > 0.1f) udt = 0.1f;
            t += udt / 0.25f;
            float k = t < 1f ? t : 1f;
            float s = baseScale * (1f + Mathf.Sin(k * Mathf.PI) * 0.25f);
            tr.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        tr.localScale = new Vector3(baseScale, baseScale, 1f);
    }

    void SetFlash(float a)
    {
        if (redFlash == null) return;
        Color c = redFlash.color;
        c.a = a > 0f ? a : 0f;
        redFlash.color = c;
        redFlash.enabled = c.a > 0.001f;
    }

    void SetDark(float a)
    {
        if (darkOverlay == null) return;
        Color c = darkOverlay.color;
        c.a = a > 0f ? a : 0f;
        darkOverlay.color = c;
        darkOverlay.enabled = c.a > 0.001f;
    }

    void UpdateTimerText()
    {
        int s = (int)Mathf.Ceil(timeLeft > 0f ? timeLeft : 0f);
        int m = s / 60;
        s = s % 60;
        timerText.text = m + ":" + (s < 10 ? "0" : "") + s;
    }

    void CheckLayout()
    {
        float w = canvasRect.rect.width;
        float h = canvasRect.rect.height;
        if (Screen.width != lastW || Screen.height != lastH || Mathf.Abs(w - lastCanvasW) > 1f || Mathf.Abs(h - lastCanvasH) > 1f) ApplyLayout();
    }

    public void ApplyLayout()
    {
        lastW = Screen.width;
        lastH = Screen.height;
        if (camComp == null) camComp = cam.GetComponent<Camera>();
        float W = canvasRect.rect.width;
        float H = canvasRect.rect.height;
        if (W < 1f || H < 1f)
        {
            W = Screen.width;
            H = Screen.height;
        }
        lastCanvasW = W;
        lastCanvasH = H;
        bool portrait = H >= W;
        isLandscape = !portrait;

        float hs = H / (portrait ? 1700f : 950f);
        if (hs > 1f) hs = 1f;
        // ACTION bottom-right, opposite the joystick
        actionRect.anchoredPosition = new Vector2(-250f * hs, (portrait ? 330f : 190f) * hs);
        actionRect.localScale = new Vector3(hs, hs, 1f);
        actionBaseScale = hs;
        // unhook bar low in the screen, TAP FAST just above it
        float barY = (portrait ? 570f : 230f) * hs; // portrait: stays above the ACTION button
        barRoot.anchoredPosition = new Vector2(0f, barY);
        barRoot.localScale = new Vector3(hs, hs, 1f);
        hintRect.anchoredPosition = new Vector2(0f, barY + 95f * hs);
        hintRect.localScale = new Vector3(hs, hs, 1f);
        // banners hang under the timer so the characters in the middle stay visible
        bannerRect.anchorMin = new Vector2(0.5f, 1f);
        bannerRect.anchorMax = new Vector2(0.5f, 1f);
        bannerRect.pivot = new Vector2(0.5f, 1f);
        float bw = W - 40f;
        bannerRect.sizeDelta = new Vector2(bw < 900f ? bw : 900f, 170f);
        bannerRect.anchoredPosition = new Vector2(0f, -175f);
        // TRY AGAIN: bottom centre, under the scene, like the end card button
        RectTransform tr = tryAgainBtn.transform as RectTransform;
        tr.anchorMin = new Vector2(0.5f, 0f);
        tr.anchorMax = new Vector2(0.5f, 0f);
        tr.pivot = new Vector2(0.5f, 0.5f);
        tr.anchoredPosition = new Vector2(0f, (portrait ? 540f : 230f) * hs); // clear of the corner logo
        tryBaseScale = hs;
        tr.localScale = new Vector3(hs, hs, 1f);
        // swipe hint: middle of the screen
        if (lookHint != null)
        {
            RectTransform lr = lookHint.transform as RectTransform;
            lr.anchorMin = new Vector2(0.5f, 0.5f);
            lr.anchorMax = new Vector2(0.5f, 0.5f);
            lr.anchoredPosition = new Vector2(0f, 150f * hs); // centred, just above the survivor's head
            lr.localScale = new Vector3(hs, hs, 1f);
        }
        if (roam != null) SetRoamCamera();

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
        }
        if (cornerLogo != null)
        {
            float ls = W / 1550f;
            if (ls > 1f) ls = 1f;
            cornerLogo.transform.localScale = new Vector3(ls, ls, 1f);
        }
        camComp.fieldOfView = portrait ? 66f : 48f;
    }
}
