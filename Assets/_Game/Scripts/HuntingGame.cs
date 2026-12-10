using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// VD_Hunting: the player is the Killer. Find the hidden survivor (shaking bushes, tracks, path), then chase him
// through a winding crate maze. He throws 4 pallets down behind him; tap BREAK to smash each one. Catch him before the timer ends.
// Luna: only GameStarted / GameEnded / InstallFullGame are called. Coroutines only, no allocation in Update.
public class HuntingGame : MonoBehaviour
{
    [Header("Playground")]
    [LunaPlaygroundField("Timer seconds", 1, "Flow")] public float timeSeconds = 60f;
    [LunaPlaygroundField("Try again goes to store", 2, "Flow")] public bool tryAgainToStore = false;
    [LunaPlaygroundField("Tries before the button goes to store", 3, "Flow")] public int maxTries = 3;
    [LunaPlaygroundField("Show path to the hiding spot", 4, "Flow")] public bool showPath = true;
    [LunaPlaygroundField("Killer speed", 5, "Chase")] public float killerSpeed = 6.2f;
    [LunaPlaygroundField("Survivor speed", 6, "Chase")] public float survivorSpeed = 5.2f;
    [LunaPlaygroundField("Survivor speed after the last pallet", 7, "Chase")] public float tiredSpeed = 3.8f;
    [LunaPlaygroundField("Break pallet seconds", 8, "Chase")] public float breakSeconds = 0.9f;
    [LunaPlaygroundField("Catch distance", 9, "Chase")] public float catchDistance = 1.9f;
    [LunaPlaygroundField("Spot distance (survivor starts running)", 10, "Chase")] public float spotDistance = 7f;
    [LunaPlaygroundField("Pallet drop distance (killer this close)", 11, "Chase")] public float palletTrigger = 8f;
    [LunaPlaygroundField("Text intro", 12, "Text")] public string textIntro = "YOU ARE THE KILLER.\nDON'T LET HIM ESCAPE!";
    [LunaPlaygroundField("Text find", 13, "Text")] public string textFind = "FOLLOW THE TRACKS";
    [LunaPlaygroundField("Text chase", 14, "Text")] public string textChase = "CATCH HIM!";
    [LunaPlaygroundField("Text break button", 15, "Text")] public string textBreak = "BREAK!";
    [LunaPlaygroundField("Text break hint", 16, "Text")] public string textBreakHint = "TAP TO BREAK THE PALLET!";
    [LunaPlaygroundField("Text win", 17, "Text")] public string textWin = "YOU WIN.\nHUNT THEM ALL";
    [LunaPlaygroundField("Text lose", 18, "Text")] public string textLose = "HE GOT AWAY...";
    [LunaPlaygroundField("Text try again", 19, "Text")] public string textTryAgain = "TRY AGAIN";
    [LunaPlaygroundField("Text play now", 20, "Text")] public string textPlayNow = "PLAY NOW";
    [LunaPlaygroundField("Text distance", 21, "Text")] public string textDistance = "DISTANCE ";
    [LunaPlaygroundField("Text joystick tutorial", 22, "Text")] public string textMove = "USE THE JOYSTICK TO MOVE";
    [LunaPlaygroundField("Text look tutorial", 23, "Text")] public string textLook = "SWIPE TO LOOK AROUND";
    [LunaPlaygroundField("First person view (off = behind the killer)", 24, "Flow")] public bool firstPerson = true;

    const float EyeHeight = 1.9f;
    [Tooltip("Killer body renderers hidden in first person (the weapon stays visible).")]
    [SerializeField] Renderer[] killerBody;
    [Tooltip("First person arm + weapon, child of the camera.")]
    [SerializeField] Transform viewModel;
    [SerializeField] Text distanceShadow;
    [SerializeField] RectTransform joystickRect;
    [SerializeField] Transform guideArrow;      // flat arrow quad pointing down at the guide footprints
    Vector3[] footPos, footBase;
    const int ArrowFoot = 7; // footprint the start arrow points at (far enough to stay small and above the HUD)
    float hintBottomY, hintTopY;
    bool hintAtTop;

    // "FOLLOW THE TRACKS" sits at the top; the BREAK hint stays low, near the button
    void SetHintTop(bool top)
    {
        hintAtTop = top;
        float y = top ? 1f : 0f;
        hintRect.anchorMin = new Vector2(0.5f, y);
        hintRect.anchorMax = new Vector2(0.5f, y);
        hintRect.anchoredPosition = new Vector2(0f, top ? hintTopY : hintBottomY);
    }
    int footCount;
    Vector3 vmBase = new Vector3(0.3f, -0.2f, 0.62f);
    Quaternion vmBaseRot;
    float vmScale = 1f, swingT, bobT, survStepT;
    int lastTickSec = -1;

    const float BodyRadius = 0.45f;
    const float DotSpacing = 0.9f;
    const float DropAhead = 1.6f;    // survivor drops the pallet this far past it (out of reach across it)
    const float BreakRange = 1.3f;   // killer this close to a down pallet = BREAK
    const float DistanceMax = 25f;

    [Header("World")]
    [SerializeField] Transform cam;
    [SerializeField] RoamController roam;
    [SerializeField] Transform killer;
    [SerializeField] Animator killerAnim;
    [SerializeField] Transform survivor;
    [SerializeField] Animator survivorAnim;
    [Tooltip("Survivor route: [0] = hiding spot, last = exit.")]
    [SerializeField] Vector3[] route;
    [SerializeField] float hideYaw = 90f;
    [Tooltip("Pallet roots: stand at the corridor side, local +X points across the corridor.")]
    [SerializeField] Transform[] pallets;
    [SerializeField] Transform[] palletHinges;
    [SerializeField] float palletSpan = 3f;
    [Tooltip("Axis-aligned boxes (no Y rotation) that block the killer. Footprint = position + lossyScale.")]
    [SerializeField] Transform[] obstacles;
    [SerializeField] Transform[] bushes;       // shake while the killer searches
    [SerializeField] Transform[] chips;        // pooled plank pieces for the pallet break
    [SerializeField] Vector3[] findPath;       // guide from the start to the hiding spot
    [SerializeField] Transform[] pathDots;
    [SerializeField] Vector3 killerStart = new Vector3(0f, 0f, -1f);
    [SerializeField] Text moveTutText;
    [SerializeField] GameObject lookHint;
    [SerializeField] RectTransform lookDot;
    [SerializeField] Text lookText;

    [Header("Audio")]
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioSource heartSource;
    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioClip clickClip;
    [SerializeField] AudioClip slashClip;
    [SerializeField] AudioClip hitClip;
    [SerializeField] AudioClip attackedClip;
    [SerializeField] AudioClip winClip;
    [SerializeField] AudioClip footstepClip;
    [SerializeField] AudioClip dropClip;
    [SerializeField] AudioClip loseClip;
    [SerializeField] AudioClip alertClip;
    [SerializeField] AudioClip introClip;        // chain rattle under the intro banner
    [SerializeField] AudioClip goClip;           // chase starts
    [SerializeField] AudioClip tickClip;         // last seconds of the timer
    [SerializeField] AudioClip survivorStepClip; // his steps, louder when close
    [SerializeField] AudioClip palletClip;       // optional dedicated pallet slam (else drop + hit)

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
    [SerializeField] RectTransform distanceRoot;
    [SerializeField] Text distanceText;
    [SerializeField] RectTransform distanceFill;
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

    // phase: 0 intro, 1 search, 2 chase, 3 over
    int phase;
    Camera camComp;
    bool started, ended, timerRunning, survivorBusy, breaking, stunned;
    int attempt = 1;
    float timeLeft, pulseT, shake, flashAlpha, darkTarget, heartTarget, vignetteTarget, stepT;
    float sDist, survSpeedNow, lastDistShown = -1f;
    string survAnimNow = "";
    float[] cum;
    float routeLen;
    float[] palletS;
    Vector3[] palletC, palletDir;
    bool[] palletDown, palletBroken;
    float[] obMinX, obMaxX, obMinZ, obMaxZ;
    float[] pbMinX, pbMaxX, pbMinZ, pbMaxZ;   // pallet blocker boxes (used while down and not broken)
    Quaternion[] bushBase;
    Vector3[] chipVel;
    Vector3[] routePts = new Vector3[8];
    Vector3 lastKillerPos;
    float lookStartYaw, lookHintT;
    bool lookPending;
    int lastW, lastH;
    float lastCanvasW, lastCanvasH, actionBaseScale = 1f, endBtnScale = 1f, tryBaseScale = 1f;
    bool isLandscape;
    Transform camTarget;
    Vector3 camOffset, camLook;
    static readonly Quaternion PalletUp = Quaternion.Euler(0f, 0f, 8f);     // leaning on the wall
    static readonly Quaternion PalletDown = Quaternion.Euler(0f, 0f, -80f); // across the corridor, far end resting a bit up so it reads as a barrier

    void Start()
    {
        camComp = cam.GetComponent<Camera>();
        if (firstPerson)
        {
            camComp.nearClipPlane = 0.05f;
            for (int i = 0; killerBody != null && i < killerBody.Length; i++) if (killerBody[i] != null) killerBody[i].enabled = false;
        }
        if (viewModel != null)
        {
            vmBaseRot = viewModel.localRotation;
            viewModel.gameObject.SetActive(firstPerson);
        }
        CacheObstacles();
        CacheRoute();
        CachePallets();
        CacheFootprints();
        roam.fixedJoystick = true;
        bushBase = new Quaternion[bushes != null ? bushes.Length : 0];
        for (int i = 0; i < bushBase.Length; i++) bushBase[i] = bushes[i].localRotation;
        chipVel = new Vector3[chips != null ? chips.Length : 0];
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
        roam.xLimit = 1000f; // the maze walls are handled here
        roam.zMin = -1000f;
        roam.zMax = 1000f;
        ApplyLayout();
        ResetRound();
        StartCoroutine(Round());
    }

    // ---------------- flow ----------------
    IEnumerator Round()
    {
        hud.SetActive(true);
        timerRoot.SetActive(true);
        float ts = timeSeconds > 1f ? timeSeconds : 1f;
        timeLeft = ts;
        UpdateTimerText();
        UpdateDistance(true);

        // intro: dark graveyard behind the killer
        camTarget = killer;
        camOffset = firstPerson ? new Vector3(0f, EyeHeight, 0.2f) : new Vector3(0f, 3.2f, -5.5f);
        camLook = firstPerson ? new Vector3(0f, EyeHeight - 0.5f, 6f) : new Vector3(0f, 1.2f, 6f);
        cam.position = killer.position + camOffset;
        PlayAnim(killerAnim, "Idle");
        heartTarget = 0.3f;
        PlaySfx(introClip);
        if (attempt == 1) yield return StartCoroutine(ShowBanner(textIntro, 1.8f));
        else yield return new WaitForSeconds(0.4f);

        // search
        camTarget = null;
        SetRoamCamera();
        roam.Begin(killer, killerAnim, killerSpeed);
        roam.showTutorial = attempt == 1;
        SetLabel(moveTutText, textMove);
        if (lookHint != null && attempt == 1)
        {
            SetLabel(lookText, textLook);
            lookPending = true;
            lookHintT = 0f;
        }
        hintText.text = textFind;
        SetHintTop(true);
        hintRoot.SetActive(true);
        phase = 1;
        timerRunning = true;
        vignetteTarget = 0.25f;
        yield return new WaitForSeconds(2.5f);
        if (phase == 1) hintRoot.SetActive(false);
    }

    IEnumerator Spotted()
    {
        phase = 2;
        hintRoot.SetActive(false);
        HideDots(0);
        survivorBusy = true;
        alertIcon.gameObject.SetActive(true);
        StartCoroutine(Pop(alertIcon, 1f));
        PlaySfx(alertClip);
        shake = 0.15f;
        heartTarget = 1f;
        vignetteTarget = 0.4f;
        Vector3 look = Flat(killer.position - survivor.position);
        if (look.sqrMagnitude > 0.01f) survivor.rotation = Quaternion.LookRotation(look.normalized);
        SurvAnim("Idle");
        StartCoroutine(ShowBanner(textChase, 1.2f));
        PlaySfx(goClip);
        yield return new WaitForSeconds(0.45f);
        alertIcon.gameObject.SetActive(false);
        survSpeedNow = survivorSpeed;
        survivorBusy = false;
    }

    // DBD pallet: he slips past, turns and slams it down. A killer right on it gets stunned and pushed back.
    IEnumerator DropPallet(int i)
    {
        survivorBusy = true;
        Vector3 at = PalletCenter(i);
        Vector3 face = Flat(at - survivor.position);
        if (face.sqrMagnitude > 0.01f) survivor.rotation = Quaternion.LookRotation(face.normalized);
        SurvAnim("Idle");
        yield return new WaitForSeconds(0.12f);
        Transform h = palletHinges[i];
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.25f;
            float k = t < 1f ? t : 1f;
            h.localRotation = Quaternion.Slerp(PalletUp, PalletDown, k * k);
            yield return null;
        }
        h.localRotation = PalletDown;
        palletDown[i] = true;
        if (palletClip != null) PlaySfx(palletClip);
        else
        {
            PlaySfx(dropClip);
            if (hitClip != null && sfx != null) sfx.PlayOneShot(hitClip, 0.45f); // wood crack on top of the thud
        }
        float kd = Flat(killer.position - at).magnitude;
        shake = kd < 6f ? 0.25f : 0.1f;
        if (Inside(killer.position, pbMinX[i], pbMaxX[i], pbMinZ[i], pbMaxZ[i], BodyRadius + 0.3f)) StartCoroutine(Stun(i));
        yield return new WaitForSeconds(0.1f);
        survivorBusy = false; // the BREAK hint is shown together with the button only, when the killer reaches the pallet
    }

    IEnumerator Stun(int i)
    {
        stunned = true;
        PlaySfx(hitClip);
        flashAlpha = 0.45f;
        shake = 0.35f;
        // push back to the killer's side of the pallet
        Vector3 c = PalletCenter(i);
        Vector3 dir = -AlongCorridor(i); // always back toward where the killer came from (the route runs toward him)
        Vector3 from = killer.position;
        Vector3 to = new Vector3(from.x, 0f, from.z);
        float alongNow = Vector3.Dot(Flat(from - c), dir);
        to += dir * (1.4f - alongNow);
        float keep = roam.moveSpeed;
        roam.moveSpeed = 0f;
        roam.lockAnim = true;
        PlayAnim(killerAnim, "Idle");
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.25f;
            killer.position = Vector3.Lerp(from, to, t < 1f ? t : 1f);
            yield return null;
        }
        yield return new WaitForSeconds(0.5f);
        roam.moveSpeed = keep;
        roam.lockAnim = false;
        stunned = false;
    }

    void OnAction()
    {
        FirstInput();
        if (phase != 2 || breaking || stunned) return;
        int i = BreakablePallet();
        if (i < 0) return;
        PlaySfx(clickClip);
        StartCoroutine(Break(i));
    }

    IEnumerator Break(int i)
    {
        breaking = true;
        actionBtn.gameObject.SetActive(false);
        hintRoot.SetActive(false);
        float keep = roam.moveSpeed;
        roam.moveSpeed = 0f;
        roam.lockAnim = true;
        Vector3 c = PalletCenter(i);
        Vector3 face = Flat(c - killer.position);
        if (face.sqrMagnitude > 0.01f) killer.rotation = Quaternion.LookRotation(face.normalized);
        PlayAnim(killerAnim, "Pull");
        if (firstPerson && face.sqrMagnitude > 0.01f) roam.yaw = Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg; // look at the pallet
        swingT = 1f;
        float bt = breakSeconds > 0.3f ? breakSeconds : 0.3f;
        yield return new WaitForSeconds(bt * 0.4f);
        PlaySfx(hitClip);
        PlaySfx(slashClip);
        shake = 0.3f;
        palletBroken[i] = true;
        pallets[i].gameObject.SetActive(false);
        StartCoroutine(Chips(c));
        yield return new WaitForSeconds(bt * 0.6f);
        PlayAnim(killerAnim, "Idle");
        roam.moveSpeed = keep;
        roam.lockAnim = false;
        breaking = false;
    }

    // pooled plank pieces fly out and drop
    IEnumerator Chips(Vector3 c)
    {
        int n = chips != null ? chips.Length : 0;
        for (int i = 0; i < n; i++)
        {
            float a = i * 2.39996f;
            chips[i].position = c + new Vector3(Mathf.Cos(a) * 0.5f, 0.3f + (i % 3) * 0.2f, Mathf.Sin(a) * 0.5f);
            chips[i].rotation = Quaternion.Euler(i * 37f, i * 71f, i * 13f);
            chipVel[i] = new Vector3(Mathf.Cos(a) * 3f, 4f + (i % 4) * 0.8f, Mathf.Sin(a) * 3f);
            chips[i].gameObject.SetActive(true);
        }
        float t = 0f;
        while (t < 1.4f)
        {
            float dt = Time.deltaTime;
            t += dt;
            for (int i = 0; i < n; i++)
            {
                Vector3 p = chips[i].position;
                if (p.y > 0.05f)
                {
                    chipVel[i] += Vector3.down * 14f * dt;
                    p += chipVel[i] * dt;
                    if (p.y < 0.05f) p.y = 0.05f;
                    chips[i].position = p;
                    chips[i].Rotate(400f * dt, 250f * dt, 0f);
                }
            }
            yield return null;
        }
        for (int i = 0; i < n; i++) chips[i].gameObject.SetActive(false);
    }

    IEnumerator Win()
    {
        phase = 3;
        timerRunning = false;
        roam.Stop();
        actionBtn.gameObject.SetActive(false);
        hintRoot.SetActive(false);
        Vector3 face = Flat(survivor.position - killer.position);
        if (face.sqrMagnitude > 0.01f) killer.rotation = Quaternion.LookRotation(face.normalized);
        PlayAnim(killerAnim, "Attack");
        PlaySfx(slashClip);
        swingT = 1f;
        yield return new WaitForSeconds(0.25f);
        PlaySfx(attackedClip);
        flashAlpha = 0.5f;
        shake = 0.35f;
        SurvAnim("Fall");
        if (firstPerson)
        {
            // killer's eyes looking down at him
            camTarget = killer;
            camOffset = new Vector3(0f, EyeHeight, 0f);
            camLook = Flat(survivor.position - killer.position) + Vector3.up * 0.3f;
        }
        else
        {
            camTarget = survivor;
            // over the killer's shoulder, along the corridor (a side view would end up inside the crate walls)
            camOffset = -face.normalized * 4f + Vector3.up * 3.2f;
            camLook = new Vector3(0f, 0.4f, 0f);
        }
        heartTarget = 0f;
        vignetteTarget = 0f;
        yield return new WaitForSeconds(0.5f);
        PlaySfx(winClip);
        bannerText.text = textWin;
        bannerRoot.SetActive(true);
        yield return StartCoroutine(Pop(bannerRoot.transform, 1f));
        yield return new WaitForSeconds(1.3f);
        yield return StartCoroutine(EndRoutine());
    }

    IEnumerator Lose()
    {
        phase = 3;
        timerRunning = false;
        roam.Stop();
        actionBtn.gameObject.SetActive(false);
        hintRoot.SetActive(false);
        HideDots(0);
        PlayAnim(killerAnim, "Idle");
        // he runs out through the exit fog
        if (firstPerson)
        {
            // watch him run off from where the killer stands
            camTarget = killer;
            camOffset = new Vector3(0f, EyeHeight, 0f);
            camLook = Flat(survivor.position - killer.position) + Vector3.up * 1.2f;
        }
        else
        {
            camTarget = survivor;
            camOffset = new Vector3(0f, 3f, -5f);
            camLook = new Vector3(0f, 1.2f, 3f);
        }
        float t = 0f;
        while (t < 1.4f && sDist < routeLen + 6f)
        {
            float dt = Time.deltaTime;
            t += dt;
            sDist += 6f * dt;
            PlaceSurvivor();
            SurvAnim("Run");
            yield return null;
        }
        PlaySfx(loseClip);
        heartTarget = 0f;
        vignetteTarget = 0f;
        darkTarget = 0.6f;
        bannerText.text = textLose;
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
        if (tryAgainToStore || attempt >= maxTries)
        {
            EndGameOnce();
            Luna.Unity.Playable.InstallFullGame();
            return;
        }
        attempt += 1;
        ResetRound();
        StartCoroutine(Round());
    }

    public void GoStore()
    {
        FirstInput();
        PlaySfx(clickClip);
        Luna.Unity.Playable.InstallFullGame();
    }

    void FirstInput()
    {
        if (started) return;
        started = true;
        Luna.Unity.LifeCycle.GameStarted();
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
            if (et != null) et.text = textWin;
        }
        if (endButtonText != null) endButtonText.text = textPlayNow;
        endCard.SetActive(true);
        if (cornerLogo != null) cornerLogo.SetActive(false);
        yield break;
    }

    void ResetRound()
    {
        StopAllCoroutines();
        phase = 0;
        timerRunning = false;
        survivorBusy = false;
        breaking = false;
        stunned = false;
        roam.Stop();
        roam.lockAnim = false;
        roam.moveSpeed = killerSpeed;
        killer.position = killerStart;
        killer.rotation = Quaternion.identity;
        lastKillerPos = killerStart;
        sDist = 0f;
        survSpeedNow = 0f;
        survivor.position = route[0];
        survivor.rotation = Quaternion.Euler(0f, hideYaw, 0f);
        survAnimNow = "";
        SurvAnim("Repair"); // crouched, hiding
        for (int i = 0; i < pallets.Length; i++)
        {
            pallets[i].gameObject.SetActive(true);
            palletHinges[i].localRotation = PalletUp;
            palletDown[i] = false;
            palletBroken[i] = false;
        }
        for (int i = 0; chips != null && i < chips.Length; i++) chips[i].gameObject.SetActive(false);
        actionBtn.gameObject.SetActive(false);
        hintRoot.SetActive(false);
        bannerRoot.SetActive(false);
        alertIcon.gameObject.SetActive(false);
        tryAgainBtn.gameObject.SetActive(false);
        darkTarget = 0f;
        if (lookHint != null) lookHint.SetActive(false);
        lookPending = false;
        HideDots(0);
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

        if (timerRunning)
        {
            timeLeft -= dt;
            if (timeLeft < 0f) timeLeft = 0f;
            UpdateTimerText();
            // tick every second during the last 10 s
            int sec = (int)Mathf.Ceil(timeLeft);
            if (sec != lastTickSec)
            {
                lastTickSec = sec;
                if (sec <= 10 && sec > 0) PlaySfx(tickClip);
            }
            if (timeLeft <= 0f)
            {
                StopAllCoroutines();
                StartCoroutine(Lose());
            }
        }

        if (phase == 1)
        {
            UpdateBushes();
            if (Flat(killer.position - survivor.position).magnitude < spotDistance) StartCoroutine(Spotted());
        }
        else if (phase == 2)
        {
            UpdateSurvivor(dt);
            if (phase == 2 && !breaking && !stunned && !survivorBusy && Flat(killer.position - survivor.position).magnitude < catchDistance && !PalletBetween())
            {
                StopAllCoroutines();
                StartCoroutine(Win());
            }
        }
        UpdateDistance(false);
        UpdatePath();
        UpdateLookHint(udt);
        UpdateSteps(dt);

        bool showAction = phase == 2 && !breaking && !stunned && BreakablePallet() >= 0;
        if (showAction != actionBtn.gameObject.activeSelf)
        {
            actionBtn.gameObject.SetActive(showAction);
            if (showAction)
            {
                actionText.text = textBreak;
                // the "tap to break" line only teaches the first pallet; after that the button alone
                if (!palletBroken[0])
                {
                    hintText.text = textBreakHint;
                    SetHintTop(false);
                    hintRoot.SetActive(true);
                }
            }
        }
        // the break hint only ever shows together with the button
        if (!showAction && hintRoot.activeSelf && hintText.text == textBreakHint) hintRoot.SetActive(false);
        if (showAction)
        {
            float s = actionBaseScale * (1f + Mathf.Sin(pulseT * 10f) * 0.1f);
            actionRect.localScale = new Vector3(s, s, 1f);
        }
        if (hintRoot.activeSelf)
        {
            float hs = 1f + Mathf.Sin(pulseT * 8f) * 0.06f;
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
            Vector3 sp = camComp.WorldToScreenPoint(survivor.position + Vector3.up * 2.3f);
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

    // Scripted survivor: runs the route, keeps his lead while he still has pallets, waits for the killer at each pallet,
    // slows down after the last one so a chasing player catches him.
    void UpdateSurvivor(float dt)
    {
        if (survivorBusy) return;
        float d = Flat(killer.position - survivor.position).magnitude;
        int np = NextPallet();
        float want;
        if (np >= 0)
        {
            if (d < 5.5f) want = killerSpeed + 0.6f; // keep a lead while he still has pallets
            else if (d > 13f) want = 2.2f;
            else want = survivorSpeed;
        }
        else want = d > 13f ? 2.2f : tiredSpeed;
        survSpeedNow = Mathf.MoveTowards(survSpeedNow, want, dt * 8f);

        float limit = np >= 0 ? palletS[np] + DropAhead : routeLen;
        float s = sDist + survSpeedNow * dt;
        if (s >= limit)
        {
            s = limit;
            if (np >= 0)
            {
                sDist = s;
                PlaceSurvivor();
                if (d < palletTrigger) StartCoroutine(DropPallet(np));
                else
                {
                    // wait at the pallet, watching the killer
                    SurvAnim("Idle");
                    Vector3 look = Flat(killer.position - survivor.position);
                    if (look.sqrMagnitude > 0.01f) survivor.rotation = Quaternion.Slerp(survivor.rotation, Quaternion.LookRotation(look.normalized), 8f * dt);
                }
                return;
            }
            // reached the exit
            sDist = s;
            StopAllCoroutines();
            StartCoroutine(Lose());
            return;
        }
        sDist = s;
        PlaceSurvivor();
        SurvAnim(survSpeedNow > 0.5f ? "Run" : "Idle");
        // his footsteps: faster when sprinting, fade with distance
        if (survSpeedNow > 0.5f && survivorStepClip != null && sfx != null)
        {
            survStepT -= dt;
            if (survStepT <= 0f)
            {
                survStepT = survSpeedNow > 4f ? 0.27f : 0.38f;
                float vol = 1f - d / 18f;
                if (vol > 0.05f) sfx.PlayOneShot(survivorStepClip, vol * 0.7f);
            }
        }
    }

    void PlaceSurvivor()
    {
        Vector3 dir;
        survivor.position = PointOnRoute(sDist, out dir);
        if (dir.sqrMagnitude > 0.01f) survivor.rotation = Quaternion.Slerp(survivor.rotation, Quaternion.LookRotation(dir), 0.35f);
    }

    int NextPallet()
    {
        for (int i = 0; i < pallets.Length; i++) if (!palletDown[i]) return i;
        return -1;
    }

    // a down, unbroken pallet between the killer and him (no catching through it)
    bool PalletBetween()
    {
        float ks = ProjectOnRoute(killer.position);
        for (int i = 0; i < pallets.Length; i++)
        {
            if (!palletDown[i] || palletBroken[i]) continue;
            if (palletS[i] > ks && palletS[i] < sDist) return true;
        }
        return false;
    }

    int BreakablePallet()
    {
        for (int i = 0; i < pallets.Length; i++)
        {
            if (!palletDown[i] || palletBroken[i]) continue;
            if (Inside(killer.position, pbMinX[i], pbMaxX[i], pbMinZ[i], pbMaxZ[i], BodyRadius + BreakRange)) return i;
            if (Flat(killer.position - palletC[i]).magnitude < 2.6f) return i; // plain distance, in case the box test misses
        }
        return -1;
    }

    void UpdateBushes()
    {
        for (int i = 0; i < bushBase.Length; i++)
        {
            float burst = Mathf.Sin(pulseT * 1.4f + i * 2.1f);
            burst = burst > 0f ? burst * burst * burst * burst : 0f;
            float a = Mathf.Sin(pulseT * 28f + i) * 9f * burst;
            bushes[i].localRotation = bushBase[i] * Quaternion.Euler(a, 0f, a * 0.6f);
        }
    }

    void UpdateDistance(bool force)
    {
        if (distanceRoot == null) return;
        float d = Flat(killer.position - survivor.position).magnitude;
        if (phase == 0 || phase == 1) d = d > 15f ? 15f : d; // "DISTANCE 15m" while he hides
        float r = Mathf.Round(d);
        if (force || r != lastDistShown)
        {
            lastDistShown = r;
            distanceText.text = textDistance + (int)r + "m";
            if (distanceShadow != null) distanceShadow.text = distanceText.text;
        }
        if (distanceFill != null)
        {
            float f = 1f - d / DistanceMax;
            if (f < 0.05f) f = 0.05f;
            if (f > 1f) f = 1f;
            distanceFill.localScale = new Vector3(f, 1f, 1f);
        }
    }

    // Guide footprints: laid once along killerStart -> findPath (left / right, pointing the way), fixed in the world.
    void CacheFootprints()
    {
        int n = pathDots != null ? pathDots.Length : 0;
        if (n == 0 || findPath == null || findPath.Length == 0) return;
        int m = findPath.Length + 1;
        Vector3[] pts = new Vector3[m];
        pts[0] = killerStart;
        for (int i = 0; i < findPath.Length; i++) pts[i + 1] = findPath[i];
        float total = 0f;
        for (int i = 1; i < m; i++) total += Flat(pts[i] - pts[i - 1]).magnitude;
        float step = total / (n + 1);
        footPos = new Vector3[n];
        footBase = new Vector3[n];
        float want = step * 1.5f;
        float walked = 0f;
        int k = 0;
        for (int i = 1; i < m && k < n; i++)
        {
            Vector3 a = pts[i - 1];
            Vector3 ab = Flat(pts[i] - a);
            float len = ab.magnitude;
            if (len < 0.01f) continue;
            Vector3 dir = ab / len;
            Vector3 side = new Vector3(dir.z, 0f, -dir.x);
            while (want <= walked + len && k < n)
            {
                bool left = k % 2 == 0;
                Vector3 p = a + dir * (want - walked) + side * (left ? -0.13f : 0.13f);
                Transform t = pathDots[k];
                t.position = new Vector3(p.x, 0.04f, p.z);
                t.rotation = Quaternion.LookRotation(Vector3.down, dir); // flat, toes along the path
                footBase[k] = new Vector3(left ? -0.24f : 0.24f, 0.44f, 1f); // mirrored for the left foot
                t.localScale = footBase[k];
                footPos[k] = t.position;
                k++;
                want += step;
            }
            walked += len;
        }
        footCount = k;
    }

    void UpdatePath()
    {
        bool show = showPath && phase == 1 && footCount > 0;
        if (!show)
        {
            HideDots(0);
            if (guideArrow != null && guideArrow.gameObject.activeSelf) guideArrow.gameObject.SetActive(false);
            return;
        }
        // footprints behind the killer disappear; a glow wave runs ahead along the trail
        int near = 0;
        float best = 1e9f;
        Vector3 kp = killer.position;
        for (int i = 0; i < footCount; i++)
        {
            float d = Flat(footPos[i] - kp).sqrMagnitude;
            if (d < best)
            {
                best = d;
                near = i;
            }
        }
        for (int i = 0; i < footCount; i++)
        {
            Transform t = pathDots[i];
            bool on = i > near;
            if (t.gameObject.activeSelf != on) t.gameObject.SetActive(on);
            if (!on) continue;
            float w = Mathf.Sin(pulseT * 5f - i * 0.6f);
            float s = 1f + (w > 0f ? w * w * 0.3f : 0f);
            t.localScale = new Vector3(footBase[i].x * s, footBase[i].y * s, 1f);
        }
        HideDots(footCount);
        // arrow only at the start: stays over the first footprints, gone once the killer walks onto the trail
        if (guideArrow != null)
        {
            int ai = ArrowFoot < footCount ? ArrowFoot : footCount - 1;
            bool arrowOn = near < ai;
            if (guideArrow.gameObject.activeSelf != arrowOn) guideArrow.gameObject.SetActive(arrowOn);
            if (!arrowOn) return;
            Vector3 fp = footPos[ai];
            guideArrow.position = new Vector3(fp.x, 0.55f + Mathf.Abs(Mathf.Sin(pulseT * 3.5f)) * 0.2f, fp.z);
            Vector3 face = Flat(guideArrow.position - cam.position);
            if (face.sqrMagnitude > 0.01f) guideArrow.rotation = Quaternion.LookRotation(face.normalized, Vector3.up);
        }
    }

    void HideDots(int from)
    {
        if (pathDots == null) return;
        for (int i = from; i < pathDots.Length; i++)
            if (pathDots[i] != null && pathDots[i].gameObject.activeSelf) pathDots[i].gameObject.SetActive(false);
    }

    void UpdateLookHint(float udt)
    {
        if (lookHint == null) return;
        bool playing = phase == 1 || phase == 2;
        if (lookPending)
        {
            if (!playing) return;
            if (roam.moved) lookHintT += udt;
            if (lookHintT < 1f) return;
            lookPending = false;
            lookHint.SetActive(true);
            lookStartYaw = roam.yaw;
            lookHintT = 0f;
        }
        if (!lookHint.activeSelf) return;
        lookHintT += udt;
        if (!playing || Mathf.Abs(Mathf.DeltaAngle(lookStartYaw, roam.yaw)) > 2f || lookHintT > 5f)
        {
            lookHint.SetActive(false);
            return;
        }
        if (lookDot != null) lookDot.anchoredPosition = new Vector2(Mathf.Sin(pulseT * 2.5f) * 110f, 0f);
    }

    void UpdateSteps(float dt)
    {
        if ((phase == 1 || phase == 2) && dt > 0f)
        {
            float moved = Flat(killer.position - lastKillerPos).magnitude;
            if (moved > killerSpeed * 0.3f * dt)
            {
                stepT -= dt;
                if (stepT <= 0f)
                {
                    stepT = 0.32f;
                    PlaySfx(footstepClip);
                }
            }
        }
        if (phase == 2)
        {
            float d = Flat(killer.position - survivor.position).magnitude;
            float near = 1f - d / 16f;
            if (near < 0f) near = 0f;
            heartTarget = 0.5f + near * 0.5f;
        }
        else if (phase == 1)
        {
            float d = Flat(killer.position - survivor.position).magnitude;
            float near = 1f - d / 20f;
            if (near < 0f) near = 0f;
            heartTarget = 0.2f + near * 0.6f;
        }
    }

    void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;
        if (dt > 0.1f) dt = 0.1f;
        if (phase == 1 || phase == 2) ResolveObstacles();
        UpdateViewModel(dt);
        lastKillerPos = killer.position;
        if (camTarget != null)
        {
            Vector3 desired = camTarget.position + camOffset;
            cam.position = Vector3.Lerp(cam.position, desired, 1f - Mathf.Exp(-5f * dt));
            cam.LookAt(camTarget.position + camLook);
        }
        if (shake > 0f)
        {
            shake -= dt;
            cam.position += Random.insideUnitSphere * shake * 0.35f;
        }
    }

    // First person arm: bobs while running, swings down on BREAK / the final hit.
    void UpdateViewModel(float dt)
    {
        if (viewModel == null || !firstPerson) return;
        float speed = dt > 0f ? Flat(killer.position - lastKillerPos).magnitude / dt : 0f;
        if (speed > 0.5f) bobT += dt * (6f + speed * 0.8f);
        float amt = speed > 0.5f ? 1f : 0.25f;
        float bx = Mathf.Sin(bobT) * 0.018f * amt;
        float by = -Mathf.Abs(Mathf.Cos(bobT)) * 0.022f * amt + Mathf.Sin(pulseT * 1.6f) * 0.004f;
        float k = 0f;
        if (swingT > 0f)
        {
            swingT -= dt / 0.4f;
            if (swingT < 0f) swingT = 0f;
            k = Mathf.Sin((1f - swingT) * Mathf.PI); // up and back
        }
        viewModel.localPosition = new Vector3(vmBase.x + bx - k * 0.12f, vmBase.y + by - k * 0.06f, vmBase.z + k * 0.12f);
        viewModel.localRotation = vmBaseRot * Quaternion.Euler(k * 75f, 0f, k * 30f);
        viewModel.localScale = new Vector3(vmScale, vmScale, vmScale);
    }

    // ---------------- geometry ----------------
    void CacheRoute()
    {
        int n = route.Length;
        cum = new float[n];
        cum[0] = 0f;
        for (int i = 1; i < n; i++) cum[i] = cum[i - 1] + Flat(route[i] - route[i - 1]).magnitude;
        routeLen = cum[n - 1];
    }

    Vector3 PointOnRoute(float s, out Vector3 dir)
    {
        int n = route.Length;
        if (s <= 0f)
        {
            dir = Flat(route[1] - route[0]).normalized;
            return route[0];
        }
        for (int i = 1; i < n; i++)
        {
            if (s <= cum[i])
            {
                float seg = cum[i] - cum[i - 1];
                float k = seg > 0.001f ? (s - cum[i - 1]) / seg : 0f;
                dir = Flat(route[i] - route[i - 1]).normalized;
                return Vector3.Lerp(route[i - 1], route[i], k);
            }
        }
        dir = Flat(route[n - 1] - route[n - 2]).normalized;
        return route[n - 1] + dir * (s - routeLen);
    }

    float ProjectOnRoute(Vector3 p)
    {
        float best = 1e9f;
        float bestS = 0f;
        for (int i = 1; i < route.Length; i++)
        {
            Vector3 a = Flat(route[i - 1]);
            Vector3 ab = Flat(route[i]) - a;
            float len2 = ab.sqrMagnitude;
            float k = len2 > 0.0001f ? Vector3.Dot(Flat(p) - a, ab) / len2 : 0f;
            if (k < 0f) k = 0f;
            if (k > 1f) k = 1f;
            float d = (Flat(p) - (a + ab * k)).sqrMagnitude;
            if (d < best)
            {
                best = d;
                bestS = cum[i - 1] + (cum[i] - cum[i - 1]) * k;
            }
        }
        return bestS;
    }

    // Pallet geometry comes from the route only (plain data, no transform.right at runtime):
    // the pallet sits on the corridor centre line at palletS, the corridor runs along palletDir.
    Vector3 PalletCenter(int i)
    {
        return palletC[i];
    }

    Vector3 AlongCorridor(int i)
    {
        return palletDir[i];
    }

    void CachePallets()
    {
        int n = pallets.Length;
        palletS = new float[n];
        palletC = new Vector3[n];
        palletDir = new Vector3[n];
        palletDown = new bool[n];
        palletBroken = new bool[n];
        pbMinX = new float[n];
        pbMaxX = new float[n];
        pbMinZ = new float[n];
        pbMaxZ = new float[n];
        for (int i = 0; i < n; i++)
        {
            palletS[i] = ProjectOnRoute(pallets[i].position);
            Vector3 dir;
            Vector3 c = PointOnRoute(palletS[i], out dir);
            c.y = 0f;
            palletC[i] = c;
            palletDir[i] = dir;
            float across = palletSpan * 0.5f + 0.1f;
            float along = 0.55f;
            bool alongX = Mathf.Abs(dir.x) > 0.5f; // corridor runs along X: pallet spans Z
            float ex = alongX ? along : across;
            float ez = alongX ? across : along;
            pbMinX[i] = c.x - ex;
            pbMaxX[i] = c.x + ex;
            pbMinZ[i] = c.z - ez;
            pbMaxZ[i] = c.z + ez;
        }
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

    static bool Inside(Vector3 p, float minX, float maxX, float minZ, float maxZ, float pad)
    {
        return p.x > minX - pad && p.x < maxX + pad && p.z > minZ - pad && p.z < maxZ + pad;
    }

    // push the killer out of walls and down pallets (the roam controller moves freely)
    void ResolveObstacles()
    {
        Vector3 p = killer.position;
        bool changed = false;
        for (int i = 0; i < obMinX.Length; i++)
            if (PushOut(ref p, obMinX[i], obMaxX[i], obMinZ[i], obMaxZ[i])) changed = true;
        for (int i = 0; i < pallets.Length; i++)
        {
            if (!palletDown[i] || palletBroken[i]) continue;
            if (PushOut(ref p, pbMinX[i], pbMaxX[i], pbMinZ[i], pbMaxZ[i])) changed = true;
        }
        if (changed) killer.position = p;
    }

    static bool PushOut(ref Vector3 p, float bMinX, float bMaxX, float bMinZ, float bMaxZ)
    {
        float minX = bMinX - BodyRadius;
        float maxX = bMaxX + BodyRadius;
        float minZ = bMinZ - BodyRadius;
        float maxZ = bMaxZ + BodyRadius;
        if (p.x <= minX || p.x >= maxX || p.z <= minZ || p.z >= maxZ) return false;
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
        return true;
    }

    // ---------------- helpers ----------------
    void SetRoamCamera()
    {
        if (firstPerson)
        {
            // eye of the killer, looking a little down the corridor (pallets on the floor stay in view)
            roam.camHeight = EyeHeight;
            roam.camDist = -0.2f;
            roam.lookHeight = EyeHeight - 0.45f;
            return;
        }
        roam.camHeight = isLandscape ? 2.6f : 3.0f;
        roam.camDist = isLandscape ? 3.8f : 4.8f;
        roam.lookHeight = 1.5f;
    }

    static void SetLabel(Text t, string s)
    {
        if (t == null) return;
        Text[] all = t.transform.parent.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < all.Length; i++) all[i].text = s;
    }

    void SurvAnim(string state)
    {
        if (survAnimNow == state) return;
        survAnimNow = state;
        PlayAnim(survivorAnim, state);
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
        // BREAK bottom-right, opposite the joystick
        actionRect.anchoredPosition = new Vector2(-250f * hs, (portrait ? 330f : 190f) * hs);
        actionRect.localScale = new Vector3(hs, hs, 1f);
        actionBaseScale = hs;
        hintBottomY = (portrait ? 620f : 300f) * hs;
        hintTopY = -300f * hs; // under the timer, clear of the joystick label and the guide arrow
        SetHintTop(hintAtTop);
        hintRect.localScale = new Vector3(hs, hs, 1f);
        // distance bar on top, timer under it, banners under the timer
        if (distanceRoot != null)
        {
            distanceRoot.anchorMin = new Vector2(0.5f, 1f);
            distanceRoot.anchorMax = new Vector2(0.5f, 1f);
            distanceRoot.pivot = new Vector2(0.5f, 1f);
            distanceRoot.anchoredPosition = new Vector2(0f, -88f * hs); // label sits above the bar
            distanceRoot.localScale = new Vector3(hs, hs, 1f);
        }
        RectTransform tr0 = timerRoot.transform as RectTransform;
        tr0.anchorMin = new Vector2(0.5f, 1f);
        tr0.anchorMax = new Vector2(0.5f, 1f);
        tr0.pivot = new Vector2(0.5f, 1f);
        tr0.anchoredPosition = new Vector2(0f, -140f * hs);
        tr0.localScale = new Vector3(hs, hs, 1f);
        bannerRect.anchorMin = new Vector2(0.5f, 1f);
        bannerRect.anchorMax = new Vector2(0.5f, 1f);
        bannerRect.pivot = new Vector2(0.5f, 1f);
        float bw = W - 40f;
        bannerRect.sizeDelta = new Vector2(bw < 1000f ? bw : 1000f, 210f);
        bannerRect.anchoredPosition = new Vector2(0f, -290f * hs);
        // keep the text inside the ribbon (clear of the notched ends and the red border)
        RectTransform btr = bannerText.rectTransform;
        btr.anchorMin = Vector2.zero;
        btr.anchorMax = Vector2.one;
        btr.offsetMin = new Vector2(130f, 42f);
        btr.offsetMax = new Vector2(-130f, -42f);
        // fixed size + overflow: Luna may not honour best fit, and Truncate dropped the second line
        bannerText.resizeTextForBestFit = false;
        bannerText.fontSize = 50;
        bannerText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bannerText.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform tr = tryAgainBtn.transform as RectTransform;
        tr.anchorMin = new Vector2(0.5f, 0f);
        tr.anchorMax = new Vector2(0.5f, 0f);
        tr.pivot = new Vector2(0.5f, 0.5f);
        tr.anchoredPosition = new Vector2(0f, (portrait ? 540f : 230f) * hs);
        tryBaseScale = hs;
        tr.localScale = new Vector3(hs, hs, 1f);
        if (lookHint != null)
        {
            RectTransform lr = lookHint.transform as RectTransform;
            // landscape: on the right half (the look side), away from the joystick
            float ax = portrait ? 0.5f : 0.7f;
            lr.anchorMin = new Vector2(ax, 0.5f);
            lr.anchorMax = new Vector2(ax, 0.5f);
            lr.anchoredPosition = new Vector2(0f, (portrait ? 150f : 60f) * hs);
            lr.localScale = new Vector3(hs, hs, 1f);
        }
        if (roam != null)
        {
            SetRoamCamera();
            // joystick home per orientation; also releases a touch held through the rotation
            if (joystickRect != null)
            {
                joystickRect.localScale = new Vector3(hs, hs, 1f);
                roam.ResetInput(portrait ? new Vector2(240f, 330f) * hs : new Vector2(260f, 340f) * hs);
            }
        }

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
        if (firstPerson) camComp.fieldOfView = portrait ? 72f : 55f;
        else camComp.fieldOfView = portrait ? 66f : 50f;
        // arm in the lower right of the view, whatever the aspect
        float half = Mathf.Tan(camComp.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float depth = 0.62f;
        float aspect = W / H;
        vmScale = portrait ? 0.6f : 0.8f;
        vmBase = new Vector3(depth * half * aspect * (portrait ? 0.6f : 0.66f), -depth * half * (portrait ? 0.66f : 0.62f), depth);
    }
}
