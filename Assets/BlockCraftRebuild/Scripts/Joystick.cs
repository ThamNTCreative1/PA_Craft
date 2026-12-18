using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlockCraft
{
    // Same behaviour as the original; its DOTween tweens are replaced by small coroutines.
    public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public float handleRange = 1f;
        public float deadZone;
        public AxisOptions axisOptions = AxisOptions.Both;
        public bool snapX;
        public bool snapY;
        public RectTransform background;
        public RectTransform joystickHandle;
        public float handleScaleOnTouch = 1.2f;
        public float handleScaleOnRelease = 1f;
        public float animationDuration = 0.2f;

        private Canvas canvas;
        private Vector2 input;
        private Coroutine moveRoutine;
        private Coroutine scaleRoutine;

        public float Horizontal { get { return snapX ? Snap(input.x) : input.x; } }
        public float Vertical { get { return snapY ? Snap(input.y) : input.y; } }

        private static float Snap(float v) { return v > 0f ? 1f : v < 0f ? -1f : 0f; }

        private void Start()
        {
            canvas = GetComponentInParent<Canvas>();
            if (canvas == null || joystickHandle == null || background == null)
            {
                Debug.LogError("Joystick needs a parent Canvas, a background and a handle.");
                return;
            }
            Vector2 center = new Vector2(0.5f, 0.5f);
            background.pivot = center;
            joystickHandle.anchorMin = center;
            joystickHandle.anchorMax = center;
            joystickHandle.pivot = center;
            joystickHandle.anchoredPosition = Vector2.zero;
            joystickHandle.localScale = Vector3.one;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            ScaleTo(handleScaleOnTouch);
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            Camera cam = canvas.renderMode == RenderMode.ScreenSpaceCamera ? canvas.worldCamera : null;
            Vector2 position = RectTransformUtility.WorldToScreenPoint(cam, background.position);
            Vector2 radius = background.sizeDelta * 0.5f;
            Vector2 delta = eventData.position - position;
            input = new Vector2(delta.x / (radius.x * canvas.scaleFactor), delta.y / (radius.y * canvas.scaleFactor));
            if (axisOptions == AxisOptions.Horizontal) input.y = 0f;
            else if (axisOptions == AxisOptions.Vertical) input.x = 0f;
            float magnitude = input.magnitude;
            if (magnitude <= deadZone) input = Vector2.zero;
            else if (magnitude > 1f) input = input.normalized;
            MoveTo(new Vector2(input.x * radius.x, input.y * radius.y) * handleRange, 0.1f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            input = Vector2.zero;
            ScaleTo(handleScaleOnRelease);
            MoveTo(Vector2.zero, animationDuration);
        }

        private void MoveTo(Vector2 target, float duration)
        {
            if (moveRoutine != null) StopCoroutine(moveRoutine);
            moveRoutine = StartCoroutine(MoveRoutine(target, duration));
        }

        private void ScaleTo(float target)
        {
            if (scaleRoutine != null) StopCoroutine(scaleRoutine);
            scaleRoutine = StartCoroutine(ScaleRoutine(new Vector3(target, target, 1f), animationDuration));
        }

        private static float EaseOut(float t) { return 1f - (1f - t) * (1f - t); }

        private IEnumerator MoveRoutine(Vector2 target, float duration)
        {
            Vector2 from = joystickHandle.anchoredPosition;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                joystickHandle.anchoredPosition = Vector2.Lerp(from, target, EaseOut(t / duration));
                yield return null;
            }
            joystickHandle.anchoredPosition = target;
        }

        private IEnumerator ScaleRoutine(Vector3 target, float duration)
        {
            Vector3 from = joystickHandle.localScale;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                joystickHandle.localScale = Vector3.Lerp(from, target, EaseOut(t / duration));
                yield return null;
            }
            joystickHandle.localScale = target;
        }
    }
}
