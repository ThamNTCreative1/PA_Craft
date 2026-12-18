using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>When the CTA (end card) shows. Same values as the Luna field "CTA after".</summary>
public enum CFZACtaTrigger
{
    AfterGunSelect = 0,
    AfterTarget1 = 1,
    AfterTarget2 = 2,
    AfterTarget3 = 3
}

public sealed class CFZAPlayable : MonoBehaviour
{
    [Header("Playable variant")]
    [SerializeField] private CFZACtaTrigger ctaTrigger = CFZACtaTrigger.AfterTarget3;

    [Header("Gun selection")]
    [SerializeField] private GameObject selectionScreen;
    [SerializeField] private Text instruction;
    [SerializeField] private RectTransform[] cards;
    [SerializeField] private Image[] cardBorders;
    [SerializeField] private RawImage[] cardVideos;
    [SerializeField] private VideoPlayer[] cardPlayers;   // render into the card RawImages
    [SerializeField] private VideoClip[] defaultVideos;   // placeholders (Luna Playground replaces them)
    [SerializeField] private Button[] cardButtons;
    [SerializeField] private RectTransform pointerHand;
    [SerializeField] private float highlightTime = 1.3f;
    [SerializeField] private float landscapeCardScale = 1.35f;
    [SerializeField] private Color borderIdle = new Color(0.78f, 0.78f, 0.78f);
    [SerializeField] private Color borderFlash = new Color(1f, 0.85f, 0.15f);

    [Header("Gameplay")]
    [SerializeField] private GameObject gameScreen;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private CFZAViewModel[] guns;
    [SerializeField] private Sprite[] gunIcons;
    [SerializeField] private Image hotbarIcon;
    [SerializeField] private Text progressText;
    [SerializeField] private Text hintText;
    [SerializeField] private Image crosshair;
    [SerializeField] private Button zoomButton;
    [SerializeField] private Text zoomLabel;
    [SerializeField] private CFZAHoldButton fireButton;
    [SerializeField] private RectTransform fireTutorial;
    [SerializeField] private GameObject lookTutorial;
    [SerializeField] private GameObject holdTutorial;     // minigun: dark overlay + "HOLD TO SHOOT"
    [SerializeField] private Image holdRing;              // radial ring around FIRE that fills while held
    [SerializeField] private float holdNeeded = 0.8f;
    [SerializeField] private RectTransform lookHand;
    [SerializeField] private float lookTutorialDrag = 160f;
    [SerializeField] private AudioClip[] shotClips;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip defaultMusic;
    [SerializeField] private float timeEnd = 40f;
    [SerializeField] private float normalFov = 60f;
    [SerializeField] private float zoomFov = 24f;
    [SerializeField] private float lookSpeed = 0.08f;
    [SerializeField] private float yawLimit = 30f;
    [SerializeField] private float pitchUpLimit = 14f;
    [SerializeField] private float pitchDownLimit = 12f;
    [SerializeField] private int targetCount = 3;

    [Header("End card / CTA")]
    [SerializeField] private GameObject endCard;
    [SerializeField] private RectTransform endPanel;
    [SerializeField] private Text endTitle;
    [SerializeField] private Text endSubtitle;
    [SerializeField] private RectTransform ctaRect;
    [SerializeField] private Button ctaButton;
    [SerializeField] private Button endCardTap;

    private readonly System.Collections.Generic.Dictionary<Text, int> baseFont = new System.Collections.Generic.Dictionary<Text, int>();
    private float highlightClock;
    private float clock;
    private int highlighted;
    private int selectedGun = -1;
    private int targetsHit;
    private bool started;
    private bool ended;
    private bool zoomed;
    private bool firedOnce;
    private int tutorialStage;      // 0 = drag to look, 1 = tap fire, 2 = done
    private float dragTotal;
    private float nextShot;
    private float yaw;
    private float pitch;
    private Vector3 baseEuler;
    private float crossTimer;
    private float endClock = -1f;
    private bool ctaOnCardClick;
    private float holdTime;
    private float pendingEnd = -1f;

    private void Start()
    {
        cardButtons[0].onClick.AddListener(ChooseMinigun);
        cardButtons[1].onClick.AddListener(ChooseDesertEagle);
        zoomButton.onClick.AddListener(ToggleZoom);
        fireButton.OnPressed = OnFirePressed;
        ctaButton.onClick.AddListener(OpenStore);
        endCardTap.onClick.AddListener(OpenStore);

        selectionScreen.SetActive(true);
        gameScreen.SetActive(false);
        endCard.SetActive(false);
        for (int i = 0; i < guns.Length; i++) guns[i].gameObject.SetActive(false);
        ApplyLunaSettings();
        for (int i = 0; i < cardPlayers.Length; i++) StartVideo(i);
        gameCamera.fieldOfView = normalFov;
        baseEuler = gameCamera.transform.localEulerAngles;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        clock += dt;
        if (selectedGun < 0) UpdateSelection(dt);
        else UpdateGame(dt);

        if (timeEnd > 0f && !ended && pendingEnd < 0f && clock >= timeEnd) ShowEndCard();
        if (pendingEnd >= 0f)
        {
            pendingEnd -= dt;
            if (pendingEnd < 0f) ShowEndCard();
        }
        if (endClock >= 0f) UpdateEndCard(dt);
    }

    // ------------------------------------------------------------------ selection

    private void UpdateSelection(float dt)
    {

        highlightClock += dt;
        if (highlightClock >= highlightTime)
        {
            highlightClock -= highlightTime;
            highlighted = 1 - highlighted;
        }
        float phase = highlightClock / highlightTime;
        float pulse = Mathf.Abs(Mathf.Sin(phase * Mathf.PI * 2f));
        float baseScale = Screen.width > Screen.height ? landscapeCardScale : 1f;
        for (int i = 0; i < cards.Length; i++)
        {
            bool on = i == highlighted;
            float s = (on ? 1f + 0.045f * pulse : 1f) * baseScale;
            cards[i].localScale = Vector3.Lerp(cards[i].localScale, new Vector3(s, s, 1f), dt * 14f);
            cardBorders[i].color = on ? Color.Lerp(borderIdle, borderFlash, pulse) : borderIdle;
        }

        if (pointerHand != null)
        {
            Vector2 target = cards[highlighted].anchoredPosition + new Vector2(260f, -120f);
            pointerHand.anchoredPosition = Vector2.Lerp(pointerHand.anchoredPosition, target, dt * 9f);
            float tap = Mathf.Max(0f, Mathf.Sin(phase * Mathf.PI * 4f));
            float hs = 1f - tap * 0.14f;
            pointerHand.localScale = new Vector3(hs, hs, 1f);
        }
        if (instruction != null)
        {
            float k = (1f + Mathf.Sin(clock * 5f) * 0.05f) * (Screen.width > Screen.height ? 1.3f : 1f);
            instruction.rectTransform.localScale = new Vector3(k, k, 1f);
        }
    }

    // ------------------------------------------------------------------ Luna settings / video sheets

    private void ApplyLunaSettings()
    {
        LunaController luna = LunaController.Instance;
        if (luna == null) luna = FindObjectOfType<LunaController>();
        AudioClip music = defaultMusic;
        if (luna != null)
        {
            timeEnd = luna.timeEnd;
            ctaOnCardClick = luna.ctaOnCardClick;
            ctaTrigger = (CFZACtaTrigger)Mathf.Clamp(luna.ctaAfter, 0, 3);
            if (luna.card1Video != null) defaultVideos[0] = luna.card1Video;
            if (luna.card2Video != null) defaultVideos[1] = luna.card2Video;
            if (luna.backgroundMusic != null) music = luna.backgroundMusic;
        }
        if (CFZASound.Instance != null) CFZASound.Instance.SetMusic(music);
    }

    private void StartVideo(int card)
    {
        VideoPlayer vp = cardPlayers[card];
        if (vp == null) return;
        VideoClip clip = defaultVideos != null && card < defaultVideos.Length ? defaultVideos[card] : null;
        if (clip == null) return;
        StartCoroutine(PlayVideo(vp, clip));
    }

    /// <summary>
    /// Luna VideoPlayer rules (from its runtime): OnEnable crashes on a null clip, and the clip setter only
    /// creates the HTML video element while the component is enabled. So: enable first (the scene keeps the
    /// placeholder clip), then assign the final clip, mute it (browsers only autoplay muted video) and play.
    /// Retried a few frames in case the component is not initialised yet.
    /// </summary>
    private System.Collections.IEnumerator PlayVideo(VideoPlayer vp, VideoClip clip)
    {
        vp.isLooping = true;
        vp.enabled = true;
        for (int attempt = 0; attempt < 6; attempt++)
        {
            if (attempt > 0) yield return null;
            if (selectedGun >= 0) yield break;
            vp.clip = null == clip ? vp.clip : clip;
            vp.SetDirectAudioMute(0, true);
            vp.Play();
            yield return null;
            if (vp.isPlaying) yield break;
        }
    }

    /// <summary>Sets a label and shrinks its font so the line never runs past maxWidth (canvas units).</summary>
    private void SetFitted(Text label, string value, float maxWidth)
    {
        if (label == null) return;
        int size;
        if (!baseFont.TryGetValue(label, out size)) { size = label.fontSize; baseFont[label] = size; }
        label.fontSize = size;
        label.text = value;
        float w = label.preferredWidth;
        if (w > maxWidth && w > 1f) label.fontSize = Mathf.Max(12, Mathf.FloorToInt(size * maxWidth / w));
    }

    public void ChooseMinigun() { ChooseGun(0); }
    public void ChooseDesertEagle() { ChooseGun(1); }

    private void MarkStarted()
    {
        if (started) return;
        started = true;
        LunaController.GameStarted();
    }

    private void ChooseGun(int card)
    {
        if (selectedGun >= 0) return;
        if (ctaOnCardClick)
        {
            // Luna option: tapping a card ends the playable and goes straight to the store (every tap)
            ended = true;
            CFZASound.Play(clickClip, 0.8f);
            LunaController.GameEnded();
            LunaController.InstallFullGame();
            return;
        }
        MarkStarted();
        selectedGun = card;
        for (int i = 0; i < guns.Length; i++) guns[i].gameObject.SetActive(i == card);
        if (hotbarIcon != null && gunIcons != null && card < gunIcons.Length) hotbarIcon.sprite = gunIcons[card];
        selectionScreen.SetActive(false);
        gameScreen.SetActive(true);
        progressText.text = "TARGETS 0/" + targetCount;
        SetTutorialStage(0);
        CFZASound.Play(clickClip, 0.8f);
        for (int i = 0; i < cardPlayers.Length; i++) if (cardPlayers[i] != null) cardPlayers[i].Stop();
        if (ctaTrigger == CFZACtaTrigger.AfterGunSelect) pendingEnd = 1.4f;
    }

    // ------------------------------------------------------------------ gameplay

    private void UpdateGame(float dt)
    {
        CFZAViewModel gun = guns[selectedGun];
        if (!ended && gun.automatic && fireButton.Held && clock >= nextShot)
        {
            Vector2 spread = Random.insideUnitCircle * 0.006f;
            Shoot(gameCamera.ViewportPointToRay(new Vector3(0.5f + spread.x, 0.5f + spread.y, 0f)));
        }

        float fov = zoomed ? zoomFov : normalFov;
        gameCamera.fieldOfView = Mathf.Lerp(gameCamera.fieldOfView, fov, dt * 10f);

        if (crossTimer > 0f)
        {
            crossTimer -= dt;
            float k = Mathf.Clamp01(crossTimer / 0.3f);
            crosshair.color = Color.Lerp(Color.white, new Color(1f, 0.15f, 0.1f), k);
            crosshair.rectTransform.localScale = Vector3.one * (1f + 0.4f * k);
        }

        if (tutorialStage == 0 && lookHand != null)
        {
            // V01 style: hand swiping left/right under "DRAG TO LOOK AROUND"
            float s = Mathf.Sin(clock * 2.6f);
            lookHand.anchoredPosition = new Vector2(s * 230f, Mathf.Abs(s) * -25f);
            lookHand.localRotation = Quaternion.Euler(0f, 0f, 15f - s * 12f);
        }
        bool holdTut = tutorialStage == 1 && selectedGun == 0;
        if (holdTut)
        {
            // hand presses FIRE and keeps it down; the ring fills - the real hold fills it for real
            if (fireButton.Held) holdTime += dt;
            float demo = clock % 1.6f;
            float pressed = demo < 0.25f ? demo / 0.25f : (demo < 1.25f ? 1f : Mathf.Max(0f, 1f - (demo - 1.25f) / 0.2f));
            if (fireTutorial != null)
            {
                fireTutorial.anchoredPosition = Vector2.Lerp(new Vector2(70f, -90f), new Vector2(10f, -15f), pressed);
                float hs = 1f - pressed * 0.12f;
                fireTutorial.localScale = new Vector3(hs, hs, 1f);
            }
            if (holdRing != null)
            {
                float demoFill = demo < 0.25f ? 0f : Mathf.Clamp01((demo - 0.25f) / 1f);
                holdRing.fillAmount = fireButton.Held ? Mathf.Clamp01(holdTime / holdNeeded) : demoFill;
            }
            if (holdTime >= holdNeeded) SetTutorialStage(2);
        }
        else if (fireTutorial != null && fireTutorial.gameObject.activeSelf)
        {
            float t = (clock % 1f);
            float press = t < 0.5f ? Mathf.Sin(t / 0.5f * Mathf.PI) : 0f;
            fireTutorial.anchoredPosition = new Vector2(40f, -60f) * (1f - press * 0.6f);
            float s = 1f - press * 0.12f;
            fireTutorial.localScale = new Vector3(s, s, 1f);
        }
    }

    public void Look(Vector2 screenDelta)
    {
        if (selectedGun < 0 || ended) return;
        dragTotal += screenDelta.magnitude;
        if (tutorialStage == 0 && dragTotal >= lookTutorialDrag) SetTutorialStage(1);
        float speed = lookSpeed * (zoomed ? 0.5f : 1f);
        yaw = Mathf.Clamp(yaw + screenDelta.x * speed, -yawLimit, yawLimit);
        pitch = Mathf.Clamp(pitch - screenDelta.y * speed, -pitchUpLimit, pitchDownLimit);
        gameCamera.transform.localRotation = Quaternion.Euler(baseEuler.x + pitch, baseEuler.y + yaw, 0f);
    }

    private void OnFirePressed()
    {
        if (selectedGun < 0 || ended) return;
        Shoot(gameCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)));
    }

    public void FireAtScreenCenter() { OnFirePressed(); }

    public void FireAtScreenPoint(Vector2 screenPoint)
    {
        if (selectedGun < 0 || ended) return;
        Shoot(gameCamera.ScreenPointToRay(screenPoint));
    }

    private void Shoot(Ray ray)
    {
        if (clock < nextShot) return;
        CFZAViewModel gun = guns[selectedGun];
        nextShot = clock + gun.fireInterval;
        RaycastHit hit;
        bool didHit = Physics.Raycast(ray, out hit, 200f);
        gun.Fire(didHit ? hit.point : ray.GetPoint(120f));
        if (shotClips != null && selectedGun < shotClips.Length)
            CFZASound.Play(shotClips[selectedGun], gun.automatic ? 0.7f : 0.55f);
        if (!firedOnce)                         // any press on FIRE closes the fire / hold tutorial
        {
            firedOnce = true;
            SetTutorialStage(2);
        }
        if (!didHit) return;
        CFZATarget target = hit.collider.GetComponent<CFZATarget>();
        if (target == null || !target.Hit(hit.point)) return;
        OnTargetHit();
    }

    private void SetTutorialStage(int stage)
    {
        tutorialStage = stage;
        if (lookTutorial != null) lookTutorial.SetActive(stage == 0);
        if (fireTutorial != null) fireTutorial.gameObject.SetActive(stage == 1);
        bool hold = stage == 1 && selectedGun == 0;
        if (holdTutorial != null) holdTutorial.SetActive(hold);
        if (holdRing != null) { holdRing.gameObject.SetActive(hold); holdRing.fillAmount = 0f; }
        holdTime = 0f;
        if (stage == 0) hintText.text = "";          // the look tutorial shows its own label over the dark overlay
        else if (stage == 1) SetFitted(hintText, selectedGun == 0 ? "" : "TAP FIRE TO SHOOT!", 1000f);
        else SetFitted(hintText, "ZOOM FOR FAR TARGETS!", 1000f);
    }

    private void OnTargetHit()
    {
        targetsHit++;
        crossTimer = 0.3f;
        CFZASound.Play(hitClip, 0.8f);
        progressText.text = "TARGETS " + targetsHit + "/" + targetCount;
        hintText.text = targetsHit >= targetCount ? "PERFECT!" : "NICE SHOT!";
        if (ended) return;
        int needed = ctaTrigger == CFZACtaTrigger.AfterGunSelect ? 0 : (int)ctaTrigger;
        if (needed > 0 && targetsHit >= Mathf.Min(needed, targetCount)) pendingEnd = 0.9f;
    }

    public void ToggleZoom()
    {
        if (selectedGun < 0 || ended) return;
        zoomed = !zoomed;
        CFZASound.Play(clickClip, 0.7f);
        guns[selectedGun].SetAds(zoomed);
        if (zoomLabel != null) zoomLabel.text = zoomed ? "BACK" : "ZOOM";
    }

    // ------------------------------------------------------------------ end card

    private void ShowEndCard()
    {
        if (ended) return;
        ended = true;
        pendingEnd = -1f;
        if (zoomed && selectedGun >= 0) ToggleZoomOff();
        // The PLAY NOW popup only shows after all targets are down. Any other CTA moment (choose gun,
        // target 1/2, time end) only adds the transparent full-screen catcher: a tap opens the store.
        bool popup = selectedGun >= 0 && targetsHit >= targetCount;
        if (endPanel != null) endPanel.gameObject.SetActive(popup);
        if (popup)
        {
            SetFitted(endTitle, "PERFECT SHOT!", 780f);
            SetFitted(endSubtitle, "UNLOCK MORE GUNS", 780f);
            gameScreen.SetActive(false);
        }
        else
        {
            if (lookTutorial != null) lookTutorial.SetActive(false);
            if (holdTutorial != null) holdTutorial.SetActive(false);
            if (holdRing != null) holdRing.gameObject.SetActive(false);
            if (fireTutorial != null) fireTutorial.gameObject.SetActive(false);
        }
        endCard.SetActive(true);
        endClock = 0f;
        LunaController.GameEnded();
    }

    private void ToggleZoomOff()
    {
        zoomed = false;
        guns[selectedGun].SetAds(false);
    }

    private void UpdateEndCard(float dt)
    {
        endClock += dt;
        if (endPanel != null)
        {
            float k = Mathf.Clamp01(endClock / 0.3f);
            float s = (Mathf.Lerp(0.4f, 1f, k) + Mathf.Sin(k * Mathf.PI) * 0.1f) * (Screen.width > Screen.height ? 1.35f : 1f);
            endPanel.localScale = new Vector3(s, s, 1f);
        }
        if (ctaRect != null)
        {
            float s = 1f + Mathf.Sin(endClock * 6f) * 0.07f;
            ctaRect.localScale = new Vector3(s, s, 1f);
        }
        float fov = Mathf.Lerp(gameCamera.fieldOfView, normalFov, dt * 6f);
        gameCamera.fieldOfView = fov;
    }

    public void OpenStore()
    {
        MarkStarted();
        CFZASound.Play(clickClip, 0.8f);
        LunaController.InstallFullGame();
    }
}
