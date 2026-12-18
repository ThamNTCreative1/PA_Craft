using System;
using System.Collections;
using UnityEngine;

namespace BlockCraft
{
    public class OrientationManager : MonoBehaviour
    {
        public static OrientationManager Instance;
        public static event Action<bool> OrientationChangeEvent;

        private float lastScreenRatio;
        private bool isCurrentlyPortrait;

        public bool IsCurrentlyPortrait { get { CheckIfPortrait(); return isCurrentlyPortrait; } }

        private void Awake()
        {
            if (Instance != null && Instance != this) Destroy(this);
            else Instance = this;
        }

        private void Start() { StartCoroutine(InitializeOrientation()); }

        private IEnumerator InitializeOrientation()
        {
            yield return null;
            CheckIfPortrait();
            Notify();
        }

        private void Update() { if (CheckIfPortrait()) Notify(); }

        private void Notify()
        {
            if (OrientationChangeEvent != null) OrientationChangeEvent(isCurrentlyPortrait);
        }

        private bool CheckIfPortrait()
        {
            float ratio = (float)Screen.width / Screen.height;
            bool changed = ratio != lastScreenRatio;
            if (changed) isCurrentlyPortrait = ratio < 1f;
            lastScreenRatio = ratio;
            return changed;
        }
    }
}
