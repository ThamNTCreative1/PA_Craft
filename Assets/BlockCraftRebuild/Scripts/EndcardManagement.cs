using UnityEngine;

namespace BlockCraft
{
    public class EndcardManagement : MonoBehaviour
    {
        public static EndcardManagement Instance;

        public int Config;
        public GameObject endcard;
        public float automaticRedirectTimeWindow = 6f;
        public bool autoRedirectEndcard;
        public string configName = "default";
        public GameObject bannerButton;
        public bool useBanner;

        private void Awake()
        {
            if (Instance != null && Instance != this) Destroy(Instance);
            Instance = this;
        }

        private void Start()
        {
            if (bannerButton != null) bannerButton.SetActive(useBanner);
        }

        public void SendToStore()
        {
            if (LunaController.Instance != null) LunaController.Instance.OpenStore("store button");
            else Luna.Unity.Playable.InstallFullGame();
        }
    }
}
