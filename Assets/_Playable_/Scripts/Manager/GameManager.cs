using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Playable
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [Header("Luna Field")] [LunaPlaygroundField("Total Event For CTA")] [SerializeField]
        private int _totalEvent;

        [LunaPlaygroundField("End Time")] [SerializeField]
        private int _endTime = 30;

        [LunaPlaygroundAsset("Background Music")] [SerializeField]
        private AudioClip _backgroundMusic;

        [LunaPlaygroundAsset("Background Texture")] [SerializeField]
        private Texture2D _backgroundTexture;

        [SerializeField] private Button _btnBlock;
        [SerializeField] private Image _background;

        [Header("UI Field")] [SerializeField] private FailPanel _failPanel;
        [SerializeField] private WinPanel _winPanel;
        [SerializeField] private EndCard _endCard;

        private int _quantityEvent = 0;
        private bool _isGameEnded;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            _btnBlock.onClick.AddListener(OnBlockClick);

            if (_backgroundTexture) _background.sprite = CreateSprite(_backgroundTexture);
            if (_backgroundMusic) AudioManager.Instance.PlayMusic(_backgroundMusic);

            StartCoroutine(IECountdownEndGame());
        }

        private void OnDestroy()
        {
            if (_btnBlock != null) _btnBlock.onClick.RemoveListener(OnBlockClick);
            if (Instance == this) Instance = null;
        }

        public void EndGame()
        {
            if (_isGameEnded || !_endCard) return;
            _isGameEnded = true;
            StopAllCoroutines();

            _btnBlock.interactable = false;
            _endCard.Show();
            _btnBlock.transform.SetAsLastSibling();
            _btnBlock.gameObject.SetActive(true);
            Luna.Unity.LifeCycle.GameEnded();
        }

        private void LateUpdate()
        {
            // Let the EventSystem finish the gameplay gesture before accepting a new tap.
            if (_isGameEnded && !_btnBlock.interactable && Input.touchCount == 0 && !Input.GetMouseButton(0))
                _btnBlock.interactable = true;
        }

        private void OnBlockClick()
        {
            // The opening screen uses the same full-screen button to reveal the endcard.
            if (!_isGameEnded)
            {
                EndGame();
                return;
            }

            if (!_btnBlock.interactable) return;
            Luna.Unity.Playable.InstallFullGame();
        }

        protected void CountEvent()
        {
            _quantityEvent++;
            if (_quantityEvent >= _totalEvent)
            {
                EndGame();
            }
        }

        private IEnumerator IECountdownEndGame()
        {
            yield return new WaitForSeconds(_endTime);
            EndGame();
        }

        protected Sprite CreateSprite(Texture2D texture)
        {
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f));
        }

        public void ShowWinPanel()
        {
            if (_isGameEnded) return;
            if (_winPanel) _winPanel.Show();
            EndGame();
        }

        public void ShowFailPanel()
        {
            if (_isGameEnded) return;
            if (_failPanel) _failPanel.Show();
            EndGame();
        }
    }
}