using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace RapidFire
{
    public sealed class RapidFireTutorial : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private RapidFireLook look;
        [SerializeField] private Image dimmer;
        [SerializeField] private RapidFireInfinity path;
        [SerializeField] private RectTransform hand;
        [SerializeField] private Text prompt;
        [SerializeField] private RectTransform fireButton;
        [SerializeField] private Image fireHighlight;
        [SerializeField] private bool skipLookTutorial;
        [SerializeField] private bool dimFireTutorial = true;
        private int phase;
        private int pointer;
        private bool forwarding;
        private float elapsed;
        public bool Completed { get { return phase == 2; } }
        public int Step { get { return phase; } }
        private void Awake()
        {
            phase = 0; dimmer.raycastTarget = true;
            path.gameObject.SetActive(true); fireHighlight.gameObject.SetActive(false);
            prompt.text = "DRAG TO LOOK AROUND";
            if (skipLookTutorial) { ShowFireTutorial(); dimmer.raycastTarget = false; }
        }
        public void OnPointerDown(PointerEventData data)
        {
            if (phase != 0 || data.button != PointerEventData.InputButton.Left) return;
            pointer = data.pointerId; forwarding = true;
            look.OnPointerDown(data);
            ShowFireTutorial();
        }
        private void ShowFireTutorial()
        {
            phase = 1; elapsed = 0f; path.gameObject.SetActive(false);
            fireHighlight.gameObject.SetActive(true);
            if (!dimFireTutorial) dimmer.color = Color.clear;
            prompt.text = skipLookTutorial ? "TAP FIRE TO START\nTHEN HOLD ANYWHERE" : "TAP OR HOLD TO FIRE";
        }
        public void OnDrag(PointerEventData data) { if (forwarding && pointer == data.pointerId) look.OnDrag(data); }
        public void OnPointerUp(PointerEventData data)
        {
            if (!forwarding || pointer != data.pointerId) return;
            look.OnPointerUp(data); ReleasePointer();
        }
        private void ReleasePointer() { forwarding = false; if (phase == 1) dimmer.raycastTarget = false; }
        private void OnApplicationFocus(bool focus) { if (!focus) ReleasePointer(); }
        private void OnApplicationPause(bool pause) { if (pause) ReleasePointer(); }
        public bool AcceptFire()
        {
            if (phase == 0) return false;
            phase = 2; gameObject.SetActive(false); return true;
        }
        private void Update()
        {
            elapsed += Time.unscaledDeltaTime;
            if (phase == 0)
            {
                hand.anchorMin = hand.anchorMax = new Vector2(.5f, .5f);
                hand.anchoredPosition = path.rectTransform.anchoredPosition + path.Point(elapsed * 1.6f);
                hand.localScale = Vector3.one;
            }
            else if (phase == 1)
            {
                fireHighlight.rectTransform.anchorMin = fireButton.anchorMin;
                fireHighlight.rectTransform.anchorMax = fireButton.anchorMax;
                fireHighlight.rectTransform.pivot = fireButton.pivot;
                fireHighlight.rectTransform.anchoredPosition = fireButton.anchoredPosition;
                fireHighlight.rectTransform.sizeDelta = fireButton.sizeDelta;
                fireHighlight.rectTransform.localScale = fireButton.localScale;
                hand.anchorMin = fireButton.anchorMin; hand.anchorMax = fireButton.anchorMax;
                hand.anchoredPosition = fireButton.anchoredPosition + fireButton.rect.center;
                hand.localScale = Vector3.one * (1f + .07f * Mathf.Sin(elapsed * 6f));
            }
        }
    }
}
