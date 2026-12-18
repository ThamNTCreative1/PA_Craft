using UnityEngine;

/// <summary>
/// Luna-safe audio (ported from CFZA_V01 SoundFX): AudioSource pool played with clip + Play()
/// (no PlayOneShot), BGM started on the first touch (browsers block audio before a gesture),
/// Luna mute / pause events honoured.
/// </summary>
public sealed class CFZASound : MonoBehaviour
{
    public static CFZASound Instance { get; private set; }

    public int voices = 10;
    public float musicVolume = 0.4f;

    private AudioSource[] pool;
    private AudioSource music;
    private AudioClip musicClip;
    private int next;
    private bool musicStarted;
    private bool unlocked;
    private bool muted;
    private bool paused;

    private void Awake()
    {
        Instance = this;
        pool = new AudioSource[Mathf.Max(1, voices)];
        for (int i = 0; i < pool.Length; i++)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = false;
            s.spatialBlend = 0f;
            pool[i] = s;
        }
        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.spatialBlend = 0f;
        music.loop = true;

        Luna.Unity.LifeCycle.OnMute += OnMute;
        Luna.Unity.LifeCycle.OnUnmute += OnUnmute;
        Luna.Unity.LifeCycle.OnPause += OnPause;
        Luna.Unity.LifeCycle.OnResume += OnResume;
    }

    private void OnDestroy()
    {
        Luna.Unity.LifeCycle.OnMute -= OnMute;
        Luna.Unity.LifeCycle.OnUnmute -= OnUnmute;
        Luna.Unity.LifeCycle.OnPause -= OnPause;
        Luna.Unity.LifeCycle.OnResume -= OnResume;
    }

    private void OnMute() { muted = true; AudioListener.volume = 0f; }
    private void OnUnmute() { muted = false; AudioListener.volume = 1f; TryStartMusic(); }
    private void OnPause() { paused = true; if (music != null) music.Pause(); }
    private void OnResume() { paused = false; if (music != null && musicStarted && !muted) music.UnPause(); TryStartMusic(); }

    public static void Play(AudioClip clip, float volume)
    {
        if (Instance != null) Instance.PlayInternal(clip, volume);
    }

    private void PlayInternal(AudioClip clip, float volume)
    {
        if (clip == null || pool == null) return;
        unlocked = true;
        var s = pool[next];
        next = (next + 1) % pool.Length;
        s.Stop();
        s.clip = clip;
        s.volume = Mathf.Clamp01(volume);
        s.Play();
        TryStartMusic();
    }

    public void SetMusic(AudioClip clip)
    {
        if (clip == musicClip) return;
        musicClip = clip;
        if (musicStarted && music != null)
        {
            music.Stop();
            musicStarted = false;
        }
        TryStartMusic();
    }

    private void TryStartMusic()
    {
        if (musicStarted || musicClip == null || music == null || !unlocked || muted) return;
        music.clip = musicClip;
        music.volume = musicVolume;
        music.loop = true;
        music.Play();
        musicStarted = true;
    }

    private void Update()
    {
        if (!unlocked && (Input.GetMouseButtonDown(0) || Input.touchCount > 0))
        {
            unlocked = true;
            TryStartMusic();
        }
        if (musicStarted && music != null && !music.isPlaying && !muted && !paused) music.Play();
    }
}
