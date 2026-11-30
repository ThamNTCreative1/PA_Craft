using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Saeeh
{
    public sealed class InventoryTabButton : Button
    {
        private Coroutine pressAnimation;
        [SerializeField] private GameObject highlight;

        public void SetSelected(bool value)
        {
            if (highlight && highlight.activeSelf != value) highlight.SetActive(value);
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (!IsInteractable()) return;
            AnimateScale(1.1f);
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            if (IsInteractable()) AnimateScale(1f);
        }

        private void AnimateScale(float scale)
        {
            if (pressAnimation != null) StopCoroutine(pressAnimation);
            pressAnimation = StartCoroutine(ScaleTo(Vector3.one * scale));
        }

        private IEnumerator ScaleTo([Bridge.Ref] Vector3 target)
        {
            Vector3 start = transform.localScale;
            for (float elapsed = 0; elapsed < 0.1f; elapsed += Time.deltaTime)
            {
                float remaining = 1f - elapsed / 0.1f;
                transform.localScale = Vector3.Lerp(start, target, 1f - remaining * remaining);
                yield return null;
            }
            transform.localScale = target;
            pressAnimation = null;
        }

        protected override void OnDisable()
        {
            if (pressAnimation != null) StopCoroutine(pressAnimation);
            pressAnimation = null;
            transform.localScale = Vector3.one;
            base.OnDisable();
        }
    }
}
