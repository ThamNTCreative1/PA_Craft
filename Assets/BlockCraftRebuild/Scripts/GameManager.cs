using System.Collections.Generic;
using UnityEngine;

namespace BlockCraft
{
    public class GameManager : MonoBehaviour
    {
        public List<GameObject> trackedObjects = new List<GameObject>();
        public GameObject victoryObject;
        [Tooltip("The original playable uses double gravity. Applied at runtime so project settings stay untouched.")]
        public Vector3 gravity = new Vector3(0f, -19.62f, 0f);

        private bool victoryTriggered;

        private void Awake()
        {
            Physics.gravity = gravity;
        }

        private void Start()
        {
            if (victoryObject != null) victoryObject.SetActive(false);
        }

        private void Update()
        {
            if (!victoryTriggered && AreAllTrackedObjectsDisabled()) TriggerVictory();
        }

        private bool AreAllTrackedObjectsDisabled()
        {
            foreach (GameObject obj in trackedObjects)
                if (obj != null && obj.activeSelf) return false;
            return true;
        }

        private void TriggerVictory()
        {
            victoryTriggered = true;
            // The original jumped to the store here by itself; now the next tap does it.
            if (LunaController.Instance != null) LunaController.Instance.EndGame();
        }
    }
}
