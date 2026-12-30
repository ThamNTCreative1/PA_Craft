using UnityEngine;
using UnityEngine.UI;

namespace RapidFire
{
    // Ordinary Text layers are exported by Luna; no Outline/BaseMeshEffect dependency.
    [ExecuteAlways]
    public sealed class RapidFireTextBorder : MonoBehaviour
    {
        [SerializeField] private Text source;
        [SerializeField] private RectTransform borderRoot;
        [SerializeField] private Text[] layers;
        private void OnEnable() { Sync(); }
        private void LateUpdate() { Sync(); }
        private void OnDisable() { if (borderRoot != null) borderRoot.gameObject.SetActive(false); }
        private void Sync()
        {
            if (source == null || borderRoot == null || layers == null) return;
            bool visible = source.enabled && source.gameObject.activeInHierarchy;
            if (borderRoot.gameObject.activeSelf != visible) borderRoot.gameObject.SetActive(visible);
            if (!visible) return;
            RectTransform rt = source.rectTransform;
            borderRoot.anchorMin = rt.anchorMin; borderRoot.anchorMax = rt.anchorMax;
            borderRoot.pivot = rt.pivot; borderRoot.sizeDelta = rt.sizeDelta;
            borderRoot.anchoredPosition = rt.anchoredPosition;
            borderRoot.localRotation = rt.localRotation; borderRoot.localScale = rt.localScale;
            for (int i = 0; i < layers.Length; i++)
            {
                Text layer = layers[i];
                if (layer == null) continue;
                layer.text = source.text;
                layer.font = source.font; layer.fontSize = source.fontSize; layer.fontStyle = source.fontStyle;
                layer.alignment = source.alignment;
                layer.supportRichText = source.supportRichText;
                layer.horizontalOverflow = source.horizontalOverflow; layer.verticalOverflow = source.verticalOverflow;
                layer.resizeTextForBestFit = source.resizeTextForBestFit;
                layer.resizeTextMinSize = source.resizeTextMinSize; layer.resizeTextMaxSize = source.resizeTextMaxSize;
                layer.color = new Color(.025f, .035f, .02f, source.color.a);
            }
        }
    }
}
