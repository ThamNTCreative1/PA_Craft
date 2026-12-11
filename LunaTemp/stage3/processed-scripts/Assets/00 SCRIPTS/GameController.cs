using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] private LunaController settings;
    [SerializeField] private RawImage build;
    [SerializeField] private RectTransform xpBar;
    [SerializeField] private Image xpFill;
    [SerializeField] private Text xpGainTemplate;
    [SerializeField] private Text levelTwoLabel;
    [SerializeField] private Button[] blockButtons;
    [SerializeField] private RectTransform effectLayer;
    [SerializeField] private Image blockTemplate;
    [SerializeField] private Image sparkleTemplate;
    [SerializeField] private Image impactDotTemplate;
    [SerializeField] private RectTransform impactBurstTemplate;
    [SerializeField] private Button nextBuildButton;
    [SerializeField] private RectTransform tapToBuildPrompt;
    [SerializeField] private BlockTapGuide tapGuide;
    [SerializeField] private Button[] clickSoundButtons;
    [SerializeField] private AudioSource buttonClickSound;
    [SerializeField] private AudioSource blockReceivedSound;
    [SerializeField] private AudioSource buildCompleteSound;

    private Material reveal;
    private Material xpMaterial;
    private int requiredClicks;
    private int launched;
    private int delivered;
    private float progress;
    private const float GuideIdleDelay = 5f;
    private float showGuideAt;
    private int heldBlocks;

    private void Start()
    {
        nextBuildButton.gameObject.SetActive(false);
        StartCoroutine(Pulse(tapToBuildPrompt));
        requiredClicks = Mathf.Max(1, settings.CompleteCount);
        reveal = new Material(build.material);
        build.material = reveal;
        xpMaterial = new Material(xpFill.material);
        xpFill.material = xpMaterial;
        Rect xpRect = xpFill.sprite.rect;
        xpMaterial.SetFloat("_Aspect", xpRect.width / xpRect.height);
        SetBuildProgress(0f);
        foreach (Button button in clickSoundButtons)
            button.onClick.AddListener(buttonClickSound.Play);
        foreach (Button button in blockButtons)
        {
            Button source = button;
            BlockButtonPress press = source.GetComponent<BlockButtonPress>();
            press.HoldChanged += OnBlockHoldChanged;
            source.onClick.AddListener(() => Launch(source, press));
        }
    }

    private void Update()
    {
        bool showGuide = launched < requiredClicks
            && heldBlocks == 0 && Time.unscaledTime >= showGuideAt;
        SetGuideVisible(showGuide);
        float target = (float)delivered / requiredClicks;
        if (progress >= target) return;
        SetBuildProgress(Mathf.MoveTowards(progress, target, Time.deltaTime * Mathf.Max(1f, 5f / requiredClicks)));
        if (progress >= 1f) StartCoroutine(CompletionSparkles());
    }

    private void SetBuildProgress(float value)
    {
        progress = value;
        reveal.SetFloat("_Progress", value);
        xpFill.fillAmount = value;
        xpMaterial.SetFloat("_Progress", value);
    }

    private void OnBlockHoldChanged(bool held)
    {
        heldBlocks += held ? 1 : -1;
        ResetGuideTimer();
    }

    private void ResetGuideTimer()
    {
        showGuideAt = Time.unscaledTime + GuideIdleDelay;
        SetGuideVisible(false);
    }

    private void SetGuideVisible(bool visible)
    {
        if (tapGuide.gameObject.activeSelf != visible) tapGuide.gameObject.SetActive(visible);
        if (tapToBuildPrompt.gameObject.activeSelf == visible) return;
        tapToBuildPrompt.gameObject.SetActive(visible);
        if (visible) StartCoroutine(Pulse(tapToBuildPrompt));
    }

    private void Launch(Button source, BlockButtonPress press)
    {
        settings.RegisterBlockClick();
        ResetGuideTimer();
        if (launched >= requiredClicks) return;
        launched++;
        RectTransform rect = source.image.rectTransform;
        Vector3 origin = effectLayer.InverseTransformPoint(rect.TransformPoint(rect.rect.center));
        float height = (launched - 0.5f) / requiredClicks;
        const int blockCount = 5;
        int remaining = blockCount;
        System.Action<Vector3> landed = position =>
        {
            blockReceivedSound.PlayOneShot(blockReceivedSound.clip);
            StartCoroutine(Sparkle(position));
            remaining--;
            if (remaining == 0)
            {
                int before = TotalXpHundredths(delivered);
                delivered++;
                int gain = TotalXpHundredths(delivered) - before;
                if (gain > 0) StartCoroutine(ShowXpGain(gain));
            }
        };

        int firstSlot = Random.Range(0, blockCount);
        for (int i = 0; i < blockCount; i++)
        {
            // One immediate block gives tap feedback. The rest follow in a short scatter.
            float delay = i == 0 ? 0f : Random.Range(0.015f, 0.13f);
            int slot = (firstSlot + i) % blockCount;
            float across = (slot + Random.Range(0.2f, 0.8f)) / blockCount;
            Vector2 target = new Vector2(Mathf.Lerp(0.15f, 0.85f, across),
                Mathf.Clamp01(height + Random.Range(-0.35f, 0.35f) / requiredClicks));
            StartCoroutine(FlyBlock(origin, press.PickBlockSprite(), target, delay, landed));
        }
    }

    private int TotalXpHundredths(int completed)
    {
        return Mathf.RoundToInt(10000f * ((float)completed / requiredClicks));
    }

    private IEnumerator ShowXpGain(int hundredths)
    {
        Text label = Instantiate(xpGainTemplate, xpGainTemplate.transform.parent, false);
        label.text = "+" + (hundredths / 100f).ToString("0.##") + " XP";
        label.gameObject.SetActive(true);
        RectTransform rect = label.rectTransform;
        Vector2 start = rect.anchoredPosition;
        Color tint = label.color;
        const float fadeStart = 0.5f;
        const float fadeTime = 0.35f;
        for (float time = 0f; time < fadeStart + fadeTime; time += Time.deltaTime)
        {
            rect.anchoredPosition = start + Vector2.up * (76f * time);
            label.color = new Color(tint.r, tint.g, tint.b,
                tint.a * (1f - Mathf.SmoothStep(0f, 1f, (time - fadeStart) / fadeTime)));
            yield return null;
        }
        Destroy(label.gameObject);
    }

    private IEnumerator FlyBlock([Bridge.Ref] Vector3 origin, Sprite sprite, [Bridge.Ref] Vector2 target, float delay, System.Action<Vector3> landed)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);
        Image image = Instantiate(blockTemplate, effectLayer, false);
        image.sprite = sprite;
        RectTransform block = image.rectTransform;
        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector3 direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
        Vector3 offset = direction * Random.Range(42f, 128f);
        Vector3 bend = new Vector3(-direction.y, direction.x, 0f) * Random.Range(-70f, 70f);
        float burstTime = Random.Range(0.10f, 0.25f);
        float flightTime = Random.Range(0.31f, 0.54f);
        float initialSize = Random.Range(0.70f, 1.18f);
        image.gameObject.SetActive(true);

        for (float time = 0f; time < burstTime + flightTime; time += Time.deltaTime)
        {
            float burst = Mathf.Clamp01(time / burstTime);
            float fly = Mathf.Clamp01((time - burstTime) / flightTime);
            Vector3 start = origin + offset * (burst * (2f - burst));
            block.localPosition = Vector3.Lerp(start, ImpactPosition(target), fly * fly)
                + bend * (4f * fly * (1f - fly));
            block.localScale = Vector3.one * initialSize * Mathf.Lerp(1f, 0.45f, fly);
            yield return null;
        }
        block.localPosition = ImpactPosition(target);
        landed(block.localPosition);
        Destroy(image.gameObject);
    }

    private Vector3 ImpactPosition([Bridge.Ref] Vector2 target)
    {
        RectTransform rect = build.rectTransform;
        Vector3 local = new Vector3(Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, target.x),
            Mathf.Lerp(rect.rect.yMin, rect.rect.yMax, target.y), 0f);
        return effectLayer.InverseTransformPoint(rect.TransformPoint(local));
    }

    private IEnumerator Sparkle([Bridge.Ref] Vector3 position)
    {
        const int count = 9;
        const float fadeStart = 1f;
        const float fadeDuration = 0.4f;
        RectTransform burst = Instantiate(impactBurstTemplate, effectLayer, false);
        burst.localPosition = position;
        burst.gameObject.SetActive(true);
        Image[] stars = new Image[count];
        Color[] colors = new Color[count];
        Vector3[] velocities = new Vector3[count];
        float phase = Random.Range(0f, 2f * Mathf.PI);
        for (int i = 0; i < count; i++)
        {
            Image template = i % 2 == 1 ? impactDotTemplate : sparkleTemplate;
            Image star = Instantiate(template, burst, false);
            star.gameObject.SetActive(true);
            stars[i] = star;
            colors[i] = star.color;
            float angle = phase + (i + Random.Range(-0.2f, 0.2f)) * 2f * Mathf.PI / count;
            velocities[i] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f)
                * Random.Range(90f, 165f) + Vector3.up * 90f;
        }
        for (float time = 0f; time < fadeStart + fadeDuration; time += Time.deltaTime)
        {
            float opacity = 1f - Mathf.SmoothStep(0f, 1f, (time - fadeStart) / fadeDuration);
            for (int i = 0; i < count; i++)
            {
                RectTransform rect = stars[i].rectTransform;
                rect.localPosition = velocities[i] * time + Vector3.down * (190f * time * time);
                rect.localScale = Vector3.one * (0.8f + 0.2f * Mathf.Cos(12f * time + i));
                if (time > fadeStart)
                {
                    Color color = colors[i];
                    color.a *= opacity;
                    stars[i].color = color;
                }
            }
            yield return null;
        }
        Destroy(burst.gameObject);
    }

    private IEnumerator ShowLevelTwo()
    {
        Vector3 scale = xpBar.localScale;
        levelTwoLabel.gameObject.SetActive(true);
        const float duration = 0.45f;
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float pulse = Mathf.Sin(Mathf.PI * time / duration);
            xpBar.localScale = scale * (1f + 0.2f * pulse);
            yield return null;
        }
        xpBar.localScale = scale;
    }

    private IEnumerator CompletionSparkles()
    {
        StartCoroutine(ShowLevelTwo());
        buildCompleteSound.Play();
        const int count = 16;
        for (int i = 0; i < count; i++)
        {
            RectTransform glint = Instantiate(sparkleTemplate, build.rectTransform, false).rectTransform;
            glint.gameObject.SetActive(true);
            StartCoroutine(TwinkleAroundBuild(glint));
        }

        yield return new WaitForSeconds(1.35f);
        nextBuildButton.gameObject.SetActive(true);
        StartCoroutine(Pulse(nextBuildButton.transform));
    }

    private IEnumerator TwinkleAroundBuild(RectTransform glint)
    {
        float initialPhase = Random.Range(0f, 0.85f);
        while (glint != null)
        {
            Vector2 anchor = new Vector2(Random.Range(-0.04f, 1.04f), Random.Range(-0.04f, 1.04f));
            glint.anchorMin = glint.anchorMax = anchor;
            glint.anchoredPosition = Vector2.zero;
            glint.localRotation = Quaternion.Euler(0f, 0f, Random.Range(35f, 55f));
            float size = Random.Range(0.55f, 1.2f);
            float duration = Random.Range(0.55f, 1.35f);
            for (float time = initialPhase * duration; time < duration; time += Time.deltaTime)
            {
                glint.localScale = Vector3.one * (size * Mathf.Sin(Mathf.PI * time / duration));
                yield return null;
            }
            initialPhase = 0f;
            glint.localScale = Vector3.zero;
            yield return new WaitForSeconds(Random.Range(0.06f, 0.45f));
        }
    }

    private IEnumerator Pulse(Transform target)
    {
        Vector3 restScale = target.localScale;
        const float period = 1.2f;
        float elapsed = 0f;
        while (target.gameObject.activeInHierarchy)
        {
            float pulse = 0.5f - 0.5f * Mathf.Cos(elapsed * 2f * Mathf.PI / period);
            target.localScale = restScale * (1f + 0.1f * pulse);
            yield return null;
            elapsed = (elapsed + Time.unscaledDeltaTime) % period;
        }
        target.localScale = restScale;
    }

    private void OnDestroy()
    {
        if (reveal != null) Destroy(reveal);
        if (xpMaterial != null) Destroy(xpMaterial);
    }
}
