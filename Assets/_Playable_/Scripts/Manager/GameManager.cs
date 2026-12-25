using System.Collections;
using System.Collections.Generic;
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

        [LunaPlaygroundField("Color Light")] [SerializeField]
        private Color _colorLight;

        [SerializeField] private Button _btnBlock;
        [SerializeField] private Image _background;
        [SerializeField] private List<Light> _lights;

        [SerializeField] private EndCard _endCard;

        private int _quantityEvent;
        public bool IsEnded { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            foreach (var l in _lights)
            {
                l.color = _colorLight;
            }

            _btnBlock.onClick.AddListener(OnEndCardClick);
            _btnBlock.gameObject.SetActive(false);

            if (_backgroundTexture) _background.sprite = CreateSprite(_backgroundTexture);
            if (_backgroundMusic) AudioManager.Instance.PlayMusic(_backgroundMusic);

            StartCoroutine(IECountdownEndGame());
        }

        private void OnDestroy()
        {
            if (_btnBlock != null) _btnBlock.onClick.RemoveListener(OnEndCardClick);
            if (Instance == this) Instance = null;
        }

        public void ShowWinPanel() { EndGame(); }
        public void ShowFailPanel() { EndGame(); }

        public void EndGame()
        {
            if (IsEnded) return;
            IsEnded = true;
            StopAllCoroutines();
            _endCard.Show();
            _btnBlock.interactable = false;
            _btnBlock.gameObject.SetActive(true);
            Luna.Unity.LifeCycle.GameEnded();
        }

        private void LateUpdate()
        {
            // Wait until the gameplay gesture has been released and processed by the EventSystem.
            if (IsEnded && !_btnBlock.interactable && Input.touchCount == 0 && !Input.GetMouseButton(0))
                _btnBlock.interactable = true;
        }

        private void OnEndCardClick()
        {
            if (!IsEnded || !_btnBlock.interactable) return;
            Luna.Unity.Playable.InstallFullGame();
        }

        public void CountEvent()
        {
            if (IsEnded) return;
            _quantityEvent++;
            if (_quantityEvent >= _totalEvent)
            {
                EndGame();
            }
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
    }
}
