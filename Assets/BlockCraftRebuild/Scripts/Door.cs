using System.Collections;
using UnityEngine;

namespace BlockCraft
{
    public class Door : MonoBehaviour
    {
        [Header("Object Settings")]
        public GameObject objectToShow;
        public float displayTime = 2f;
        [Header("Sound Settings")]
        public AudioClip soundToPlay;

        private AudioSource audioSource;

        private void Start()
        {
            if (objectToShow != null) objectToShow.SetActive(false);
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        private void OnMouseDown()
        {
            if (LunaController.Instance != null && LunaController.Instance.IsEnded) return;
            if (objectToShow != null) StartCoroutine(ShowObjectTemporarily());
            PlaySound();
        }

        private IEnumerator ShowObjectTemporarily()
        {
            objectToShow.SetActive(true);
            yield return new WaitForSeconds(displayTime);
            objectToShow.SetActive(false);
        }

        private void PlaySound()
        {
            if (soundToPlay == null || audioSource == null) return;
            audioSource.clip = soundToPlay;
            audioSource.Play();
        }
    }
}
