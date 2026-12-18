using UnityEngine;
using UnityEngine.UI;

namespace BlockCraft
{
    public class CrosshairCreator : MonoBehaviour
    {
        [Header("Crosshair Settings")]
        public Canvas canvas;
        public Color defaultColor = Color.white;
        public Color interactiveColor = Color.red;
        public float lineWidth = 2f;
        public float crosshairSize = 20f;
        public float raycastDistance = 100f;

        private GameObject crosshair;
        private Image verticalImage;
        private Image horizontalImage;

        private void Start()
        {
            if (canvas == null) { Debug.LogError("Canvas is not assigned!"); enabled = false; return; }
            CreateCrosshair();
            raycastDistance = InteractiveObject.detectionRange;
        }

        private void Update()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            RaycastHit hit;
            bool onInteractive = Physics.Raycast(new Ray(cam.transform.position, cam.transform.forward), out hit, raycastDistance)
                                 && hit.collider.CompareTag("Interactive");
            Color c = onInteractive ? interactiveColor : defaultColor;
            verticalImage.color = c;
            horizontalImage.color = c;
        }

        private void CreateCrosshair()
        {
            crosshair = new GameObject("Crosshair");
            crosshair.transform.SetParent(canvas.transform);
            crosshair.transform.localPosition = Vector3.zero;
            verticalImage = CreateLine("VerticalLine", new Vector2(lineWidth, crosshairSize));
            horizontalImage = CreateLine("HorizontalLine", new Vector2(crosshairSize, lineWidth));
        }

        private Image CreateLine(string lineName, Vector2 size)
        {
            GameObject line = new GameObject(lineName);
            line.transform.SetParent(crosshair.transform);
            RectTransform rt = line.AddComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            Image image = line.AddComponent<Image>();
            image.color = defaultColor;
            image.raycastTarget = false;
            return image;
        }
    }
}
