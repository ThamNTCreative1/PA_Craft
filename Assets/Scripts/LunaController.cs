using UnityEngine;

// Luna Playground settings (section "Default"): game time + background music.
public class LunaController : MonoBehaviour
{
    [Tooltip("Seconds before the game ends (GameEnded). <= 0 = no time limit.")]
    [LunaPlaygroundField("Game Time (seconds)", 0, "Default")]
    public float gameTime = 30f;

    [Tooltip("Background music. Replace this clip to change the BGM.")]
    [LunaPlaygroundAsset("BGM", 1, "Default")]
    public AudioClip bgm;

    [LunaPlaygroundField("BGM Volume", 2, "Default")]
    [Range(0f, 1f)]
    public float bgmVolume = 0.6f;

    [SerializeField] AudioSource bgmSource;
    [SerializeField] PlayableController playable;

    float elapsed;
    bool timeUp;

    void Start()
    {
        if (bgmSource == null) bgmSource = GetComponent<AudioSource>();
        if (bgmSource != null && bgm != null)
        {
            bgmSource.clip = bgm;
            bgmSource.loop = true;
            bgmSource.volume = bgmVolume;
            bgmSource.Play();
        }
    }

    void Update()
    {
        if (timeUp || gameTime <= 0f) return;
        float dt = Time.unscaledDeltaTime;
        if (dt > 0.1f) dt = 0.1f;
        elapsed += dt;
        if (elapsed >= gameTime)
        {
            timeUp = true;
            Debug.Log("[Playable] Time up -> GameEnded");
            if (playable != null) playable.EndGame();
            else Luna.Unity.LifeCycle.GameEnded();
        }
    }
}
