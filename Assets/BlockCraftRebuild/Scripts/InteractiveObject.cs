using System.Collections.Generic;
using UnityEngine;

namespace BlockCraft
{
    public class InteractiveObject : MonoBehaviour
    {
        public static float detectionRange = 9f;

        public bool callSendToStoreOnClick;
        [Tooltip("End the game here: LunaController shows its invisible full screen CTA button.")]
        public bool endGameOnClick;
        public List<GameObject> objectsToEnableOnProximity = new List<GameObject>();
        public List<GameObject> objectsToEnableOnClick = new List<GameObject>();
        public List<GameObject> objectsTodesbleOnClick = new List<GameObject>();

        private bool isPlayerNearby;
        private GameObject player;

        private void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) Debug.LogError("[InteractiveObject] No object tagged 'Player' in the scene.");
        }

        private void Update()
        {
            if (player == null) return;
            bool near = IsPlayerWithinSquare(player.transform.position);
            if (near && !isPlayerNearby) SetAll(objectsToEnableOnProximity, true);
            else if (!near && isPlayerNearby)
            {
                foreach (GameObject obj in objectsToEnableOnProximity)
                    if (obj != null && obj != gameObject) obj.SetActive(false);
                SetAll(objectsToEnableOnClick, false);
            }
            isPlayerNearby = near;
        }

        private void OnMouseDown()
        {
            if (!gameObject.activeInHierarchy || !isPlayerNearby) return;
            if (LunaController.Instance != null && LunaController.Instance.IsEnded) return;
            SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSound);
            SetAll(objectsToEnableOnClick, true);
            SetAll(objectsTodesbleOnClick, false);
            if (endGameOnClick && LunaController.Instance != null) LunaController.Instance.EndGame();
            if (callSendToStoreOnClick) EndcardManagement.Instance.SendToStore();
        }

        private static void SetAll(List<GameObject> objects, bool active)
        {
            foreach (GameObject obj in objects)
                if (obj != null) obj.SetActive(active);
        }

        private bool IsPlayerWithinSquare(Vector3 p)
        {
            Vector3 c = transform.position;
            return Mathf.Abs(p.x - c.x) <= detectionRange && Mathf.Abs(p.z - c.z) <= detectionRange;
        }
    }
}
