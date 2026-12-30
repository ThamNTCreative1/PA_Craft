using UnityEngine;

namespace CherryGame
{
    /// <summary>Phát SFX (đặt khối, click UI). Gắn 1 lần trong scene.</summary>
    public class GameAudio : MonoBehaviour
    {
        public static GameAudio Instance;

        public AudioSource source;
        [Tooltip("Âm đặt khối mặc định (chọn ngẫu nhiên)")] public AudioClip[] placeClips;
        public AudioClip clickClip;
        [Range(0f, 1f)] public float sfxVolume = 0.9f;
        public Vector2 pitchRange = new Vector2(0.9f, 1.1f);

        void Awake()
        {
            Instance = this;
            if (source == null) source = GetComponent<AudioSource>();
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        public void SetMuted(bool muted) { if (source != null) source.mute = muted; }

        public void PlayPlace(AudioClip overrideClip)
        {
            AudioClip clip = overrideClip;
            if (clip == null && placeClips != null && placeClips.Length > 0) clip = placeClips[Random.Range(0, placeClips.Length)];
            Play(clip, Random.Range(pitchRange.x, pitchRange.y));
        }

        public void PlayClick() { Play(clickClip, 1f); }

        void Play(AudioClip clip, float pitch)
        {
            if (source == null || clip == null) return;
            source.pitch = pitch;
            source.PlayOneShot(clip, sfxVolume);
        }
    }
}
