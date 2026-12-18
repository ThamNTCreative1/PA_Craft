using System.Collections;
using UnityEngine;

namespace BlockCraft
{
    public class PlaySoundEverySeconds : MonoBehaviour
    {
        public AudioClip soundToPlay;
        public float interval = 5f;

        private AudioSource audioSource;
        private bool isPlaying = true;

        private void Start()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.clip = soundToPlay;
            StartCoroutine(PlaySoundRepeatedly());
        }

        private IEnumerator PlaySoundRepeatedly()
        {
            while (isPlaying)
            {
                if (soundToPlay != null) audioSource.Play();
                yield return new WaitForSeconds(interval);
            }
        }

        public void StopPlaying() { isPlaying = false; }

        public void StartPlaying()
        {
            if (isPlaying) return;
            isPlaying = true;
            StartCoroutine(PlaySoundRepeatedly());
        }
    }
}
