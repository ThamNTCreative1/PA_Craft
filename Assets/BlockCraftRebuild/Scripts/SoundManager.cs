using UnityEngine;

namespace BlockCraft
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance;

        public AudioClip jumpSound;
        public AudioClip clickSound;
        public AudioClip moveLoopSound;
        public AudioClip wallHitSound;
        public float sfxVolume = 1f;

        private AudioSource sfxAudioSource;
        private AudioSource loopAudioSource;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            sfxAudioSource = gameObject.AddComponent<AudioSource>();
            loopAudioSource = gameObject.AddComponent<AudioSource>();
            loopAudioSource.loop = true;
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip != null) sfxAudioSource.PlayOneShot(clip, sfxVolume);
        }

        public void PlayLoop(AudioClip clip)
        {
            if (clip == null || loopAudioSource.clip == clip) return;
            loopAudioSource.clip = clip;
            loopAudioSource.volume = sfxVolume;
            loopAudioSource.Play();
        }

        public void StopLoop()
        {
            if (loopAudioSource.clip == null) return;
            loopAudioSource.Stop();
            loopAudioSource.clip = null;
        }
    }
}
