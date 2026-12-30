using UnityEngine;

namespace RapidFire
{
    [ExecuteAlways]
    [RequireComponent(typeof(Canvas))]
    public sealed class RapidFireCanvasFit : MonoBehaviour
    {
        [SerializeField] private Camera renderCamera;
        [SerializeField] private Transform weaponMount;
        private Canvas canvas;

        private void OnEnable()
        {
            canvas = GetComponent<Canvas>();
        }

        private void LateUpdate()
        {
            if (Application.isPlaying && renderCamera != null)
                FitWeapon(renderCamera.aspect);
        }

        public void FitCapture(int width, int height)
        {
            if (height <= 0 || width <= 0) return;
            if (canvas != null)
                canvas.scaleFactor = Mathf.Sqrt((width / 1080f) * (height / 1920f));
            FitWeapon((float)width / height);
        }

        private void FitWeapon(float aspect)
        {
            if (weaponMount == null) return;
            Vector3 position = weaponMount.localPosition;
            float x = Mathf.Clamp(aspect * 0.42f, 0.17f, 0.62f);
            if (Mathf.Abs(x - position.x) < 0.0001f) return;
            position.x = x;
            weaponMount.localPosition = position;
        }
    }
}
