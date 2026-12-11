using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LunaController : MonoBehaviour
{
    [LunaPlaygroundField("Limit Time Play?")] public bool LimitTimePlay;
    [LunaPlaygroundField("Time Play")] public float TimePlay;
    [LunaPlaygroundField("Complete Count")] public int CompleteCount = 8;
    [LunaPlaygroundField("Count Play")] public int CountPlay;
    [LunaPlaygroundAsset("BGM")] public AudioClip BGM;
    [LunaPlaygroundField("BGM Volume"), Range(0f, 1f)] public float BGMVolume = 0.5f;
    [SerializeField] private AudioSource bgmSource;
    [LunaPlaygroundAsset("BG Image (1920x1080)")] public Texture BGTexture;
    [LunaPlaygroundAsset("Build Image (700x700)")] public Texture BuildTexture;
    [LunaPlaygroundField("Shadow Color")] public Color ShadowColor;
    [LunaPlaygroundAsset("Logo Image (300x180)")] public Texture LogoTexture;
    [SerializeField] private RawImage BGImage;
    [SerializeField] private List<RawImage> logoImage;
    [SerializeField] private RawImage shadowImage;
    [SerializeField] private RawImage buildImage;
    [SerializeField] private GameObject endCard;
    [SerializeField] private List<Button> CTA;
    private int blockClickCount;

    public void RegisterBlockClick()
    {
        blockClickCount++;
        if (blockClickCount >= CountPlay) ShowEndCard();
    }
    private void Awake()
    {
        BGImage.texture = BGTexture;
        shadowImage.texture = BuildTexture;
        shadowImage.color = ShadowColor;
        buildImage.texture = BuildTexture;
        logoImage.ForEach(img => img.texture = LogoTexture);
        CTA.ForEach(b => b.onClick.AddListener(ClickCTA));
    }
    private void Start()
    {
        bgmSource.clip = BGM;
        bgmSource.volume = Mathf.Clamp01(BGMVolume);
        bgmSource.Play();
        StartCoroutine(EndGame());
        if (CountPlay <= 0) ShowEndCard();
    }
    private void ClickCTA()
    {
        Luna.Unity.Playable.InstallFullGame();
    }
    private void ShowEndCard()
    {
        endCard.SetActive(true);
    }
    private IEnumerator EndGame()
    {
        yield return new WaitForSeconds(TimePlay);
        Luna.Unity.LifeCycle.GameEnded();
        if (LimitTimePlay) ShowEndCard();
    }
}
