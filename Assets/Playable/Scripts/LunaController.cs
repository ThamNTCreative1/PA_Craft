using UnityEngine;
using UnityEngine.Video;

/// <summary>
/// Values exposed in the Luna Playground (all in the default section).
/// </summary>
public sealed class LunaController : MonoBehaviour
{
    public static LunaController Instance { get; private set; }

    [LunaPlaygroundField("Time end (seconds, 0 = off) - show CTA after this time")]
    public float timeEnd = 40f;

    [LunaPlaygroundAsset("Card 1 video - Minigun (mp4, 16:9)")]
    public VideoClip card1Video;

    [LunaPlaygroundAsset("Card 2 video - Desert Eagle (mp4, 16:9)")]
    public VideoClip card2Video;

    [LunaPlaygroundField("CTA on card click (checked = tap a card -> end + store)")]
    public bool ctaOnCardClick = false;

    [LunaPlaygroundField("CTA after (0 = choose gun, 1 = target 1, 2 = target 2, 3 = target 3)")]
    public int ctaAfter = 3;

    [LunaPlaygroundAsset("Background music (BGM)")]
    public AudioClip backgroundMusic;

    private static bool started;
    private static bool ended;

    private void Awake()
    {
        Instance = this;
        started = false;
        ended = false;
    }

    // ---- Luna lifecycle (called directly, like CFZA_V01 - no #if, so it is never compiled out)

    public static void GameStarted()
    {
        if (started) return;
        started = true;
        Luna.Unity.LifeCycle.GameStarted();
    }

    /// <summary>End card shown.</summary>
    public static void GameEnded()
    {
        GameStarted();
        if (ended) return;
        ended = true;
        Luna.Unity.LifeCycle.GameEnded();
    }

    /// <summary>CTA tapped: open the store.</summary>
    public static void InstallFullGame()
    {
        GameStarted();
        Luna.Unity.Playable.InstallFullGame();
    }
}
