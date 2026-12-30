using System;
using System.Collections;
using UnityEngine;

namespace MissingBlock
{
    /// A large chest in the world. Lid swings open around LidPivot like Minecraft.
    public class Chest : MonoBehaviour
    {
        public Transform lidPivot;
        public float openAngle = -90f;
        public float openDuration = 0.35f;
        public float closeDuration = 0.25f;
        [Tooltip("Cobwebs inside the chest, shown when it turns out to be empty.")]
        public GameObject emptyDecor;

        public bool IsOpen { get; private set; }
        public bool WasOpened { get; private set; }
        Coroutine anim;

        void Reset() { lidPivot = transform.Find("Model/LidPivot"); }

        /// Front of the chest faces -Z of the prefab; "interact point" is a bit in front of it.
        public Vector3 InteractPoint => transform.position + transform.forward * -1.2f;

        public void ShowEmpty() { if (emptyDecor != null) emptyDecor.SetActive(true); }

        public void Open(Action onOpened = null)
        {
            if (IsOpen) return;
            IsOpen = true; WasOpened = true;
            if (anim != null) StopCoroutine(anim);
            anim = StartCoroutine(Swing(openAngle, openDuration, Tween.EaseOutBack, onOpened));
        }

        public void Close(Action onClosed = null)
        {
            if (!IsOpen) return;
            if (emptyDecor != null) emptyDecor.SetActive(false);   // webs only while the chest is open
            IsOpen = false;
            if (anim != null) StopCoroutine(anim);
            anim = StartCoroutine(Swing(0f, closeDuration, Tween.EaseInCubic, onClosed));
        }

        IEnumerator Swing(float target, float duration, Func<float, float> ease, Action done)
        {
            float from = lidPivot.localEulerAngles.x; if (from > 180f) from -= 360f;
            yield return Tween.Run(duration, k => lidPivot.localRotation = Quaternion.Euler(Mathf.LerpUnclamped(from, target, k), 0, 0), ease);
            done?.Invoke();
        }
    }
}
