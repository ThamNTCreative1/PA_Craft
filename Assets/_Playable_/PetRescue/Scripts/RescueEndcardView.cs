using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Playable.PetRescue
{
    public sealed class RescueEndcardView : MonoBehaviour
    {
        [SerializeField] private RectTransform _card, _viewport;
        [SerializeField] private TMP_Text _title, _message;
        [SerializeField] private Button _installButton;
        private Action _install;
        private bool _shown;

        public void Initialize(Action install)
        {
            if (_card == null || _viewport == null || _title == null || _message == null || _installButton == null || install == null)
                throw new InvalidOperationException("Pet Rescue endcard references are incomplete.");
            _install = install;
            _installButton.onClick.RemoveListener(OnInstall);
            _installButton.onClick.AddListener(OnInstall);
            // The card may be left enabled in the Editor while its layout is tuned; gameplay always starts without it.
            if (!_shown) gameObject.SetActive(false);
        }
        public void Show(bool won)
        {
            ShowCard(won);
        }

        public void ShowTimeout()
        {
            ShowCard(false);
        }

        private void ShowCard(bool won)
        {
            if (_shown) return;
            _shown = true;
            _title.text = won ? "HERD SAVED!" : "HERD LOST!";
            _message.text = won ? "Keep your herd together in the full game." : "Too few made it - lead them all in the full game.";
            _installButton.interactable = false;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            Resize();
        }

        private void LateUpdate()
        {
            // A drag or tap that was already in progress must never open the store.
            if (_shown && !_installButton.interactable && Input.touchCount == 0 && !Input.GetMouseButton(0))
                _installButton.interactable = true;
        }

        private void OnEnable() { Resize(); }
        private void OnRectTransformDimensionsChange() { Resize(); }
        private void Resize()
        {
            if (_card == null || _viewport == null) return;
            var size = new Vector2(Mathf.Min(860,_viewport.rect.width*.88f),Mathf.Min(500,_viewport.rect.height*.76f));
            if (_card.sizeDelta != size) _card.sizeDelta = size;
        }
        private void OnInstall()
        {
            if (_shown && _installButton.interactable) _install?.Invoke();
        }

        private void OnDestroy()
        {
            if (_installButton != null) _installButton.onClick.RemoveListener(OnInstall);
            _install = null;
        }
    }
}
