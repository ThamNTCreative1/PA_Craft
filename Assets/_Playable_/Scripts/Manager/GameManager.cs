using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Playable
{
    // Luna Playground layout: 1 Game Settings, 2 Character (NoelSkinSelector), 3 Mission Order (MissionsJournalController).
    [LunaPlaygroundSection("Game Settings", 1)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [Header("Luna Field")] [LunaPlaygroundField("Total Event For CTA", 2, "Game Settings")] [SerializeField]
        private int _totalEvent;

        [LunaPlaygroundField("End Time", 1, "Game Settings")] [SerializeField]
        private int _endTime = 30;

        [LunaPlaygroundAsset("Background Music", 4, "Game Settings")] [SerializeField]
        private AudioClip _backgroundMusic;

        [SerializeField] private Texture2D _backgroundTexture;
 
        [SerializeField] private Button _btnBlock;
        [SerializeField] private Image _background;

        [Header("UI Field")] [SerializeField] private FailPanel _failPanel;
        [SerializeField] private WinPanel _winPanel;

        private int _quantityEvent;
        private bool _ended;

        // Raised once when the game ends (click or timer), before the store opens.
        public event System.Action Ended;
        public int EndTime => _endTime;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            _btnBlock.onClick.AddListener(ShowCta);
            _btnBlock.gameObject.SetActive(false);
            if (_backgroundTexture) _background.sprite = CreateSprite(_backgroundTexture);
            if (_backgroundMusic) AudioManager.Instance.PlayMusic(_backgroundMusic);
            CountdownEndGame();
        }

        private void OnDestroy()
        {
            if (_btnBlock != null) _btnBlock.onClick.RemoveListener(ShowCta);
            if (Instance == this) Instance = null;
        }

        public void EndGame()
        {
            // Timer and the picker can both end the game; only the first call counts.
            if (_ended) return;
            _ended = true;
            StopAllCoroutines();
            Debug.Log("End Game");
            if (Ended != null) Ended();
            _btnBlock.interactable = false;
            _btnBlock.gameObject.SetActive(true);
            Luna.Unity.LifeCycle.GameEnded();
        }

        private void LateUpdate()
        {
            if (_ended && !_btnBlock.interactable && Input.touchCount == 0 && !Input.GetMouseButton(0))
                _btnBlock.interactable = true;
        }

        private void ShowCta()
        {
            if (_ended && _btnBlock.interactable) Luna.Unity.Playable.InstallFullGame();
        }

        protected void CountEvent()
        {
            _quantityEvent++;
            if (_quantityEvent >= _totalEvent)
            {
                EndGame();
            }
        }

        public void CountdownEndGame()
        {
            StartCoroutine(IECountdownEndGame());
        }

        private IEnumerator IECountdownEndGame()
        {
            while (Input.touchCount == 0 && !Input.GetMouseButtonDown(0)) yield return null;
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
            if (_ended) return;
            if (_winPanel != null) _winPanel.Show();
            EndGame();
        }

        public void ShowFailPanel()
        {
            if (_ended) return;
            if (_failPanel != null) _failPanel.Show();
            EndGame();
        }
    }
}