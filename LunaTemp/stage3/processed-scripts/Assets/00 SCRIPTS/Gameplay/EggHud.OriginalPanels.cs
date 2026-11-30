using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Saeeh
{
    public partial class EggHud
    {
        private readonly Dictionary<string, GameObject> featurePanels = new Dictionary<string, GameObject>();
        private GameObject activeFeaturePanel;
        [SerializeField] private RawImage endWallLogo;
        [SerializeField] private TMPro.TMP_Text endWallTitle;
        [SerializeField] private AudioClip popupOpenClip;
        [SerializeField] private AudioSource popupAudio;
        private bool FeaturePopupOpen => activeFeaturePanel && activeFeaturePanel.activeSelf;

        [System.Serializable]
        private class PopupBinding
        {
            public string key;
            public GameObject panel;
            public Button background, close;
        }
        [SerializeField] private PopupBinding[] popupBindings;

        private void BindFullVersionPopup()
        {
            foreach (PopupBinding popup in popupBindings)
            {
                featurePanels.Add(popup.key, popup.panel);
                Bind(popup.background, ClosePanels);
                Bind(popup.close, ClosePanels);
            }
        }

        public void OpenEndWallPopup()
        {
            if (playworks.AppLogo) endWallLogo.texture = playworks.AppLogo;
            if (!string.IsNullOrEmpty(playworks.AppName)) endWallTitle.text = playworks.AppName;
            ShowFeaturePopup(featurePanels["EndWall"]);
        }

        private void ShowFeaturePopup(GameObject panel)
        {
            if (panel.activeSelf) return;
            ClosePanels();
            ReleaseInteract();
            activeFeaturePanel = panel;
            panel.SetActive(true);
            PlayPopupSound();
        }

        private void PlayPopupSound()
        {
            if (popupOpenClip && PlayerPrefs.GetInt("SAEEH.Settings.Sound", 1) != 0)
                popupAudio.PlayOneShot(popupOpenClip);
        }

        private void ClosePanels()
        {
            bagPanel.SetActive(false);
            dragPreview.gameObject.SetActive(false);
            if (activeFeaturePanel) activeFeaturePanel.SetActive(false);
            activeFeaturePanel = null;
        }
    }
}
