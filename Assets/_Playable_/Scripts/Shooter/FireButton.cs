using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Playable.Shooter
{
    /// <summary>
    /// Nút bắn: giữ nút thì bắn liên tục, nhả ra thì ngừng. Kéo ngón tay trên nút thì xoay camera (vừa bắn vừa ngắm).
    /// </summary>
    public class FireButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private Transform _visual;
        [SerializeField] private float _pressedScale = 0.9f;
        [SerializeField] private float _dragSensitivity = 1f;

        private int _pointerId = int.MinValue;
        private Vector2 _lastPointerPosition;

        /// <summary>Delta kéo đã chuẩn hoá giống TouchController, truyền thẳng vào CameraController.AddLookInput.</summary>
        public event Action<Vector2> OnLookDelta;

        public bool IsHeld => _pointerId != int.MinValue;

        private bool _pressPending;

        /// <summary>
        /// Có lần nhấn chưa được xử lý. Tap nhanh (nhấn-nhả trong 1-2 frame) vẫn phải ra ít nhất 1 phát,
        /// nên ShooterController đọc cờ này ngoài IsHeld. Gọi xong cờ tự reset.
        /// </summary>
        public bool ConsumePress()
        {
            bool pending = _pressPending;
            _pressPending = false;
            return pending;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _pointerId = eventData.pointerId;
            _lastPointerPosition = eventData.position;
            _pressPending = true;
            ScaleTo(_pressedScale);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _pointerId)
            {
                return;
            }

            Vector2 pointerDelta = eventData.position - _lastPointerPosition;
            _lastPointerPosition = eventData.position;

            float deltaTime = Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
            OnLookDelta?.Invoke(pointerDelta * (_dragSensitivity / (deltaTime * 60f)));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _pointerId)
            {
                return;
            }

            Release();
        }

        /// <summary>
        /// Chốt an toàn: có lúc mất sự kiện PointerUp (mất focus, ngón tay trượt khỏi màn hình...) làm nút
        /// kẹt ở trạng thái giữ và bắn mãi. Ngón tay/chuột đó không còn nhấn thì tự nhả.
        /// </summary>
        private void Update()
        {
            if (!IsHeld || IsPointerStillDown(_pointerId))
            {
                return;
            }

            Release();
        }

        private static bool IsPointerStillDown(int pointerId)
        {
            if (pointerId < 0)
            {
                // Chuột: -1 trái, -2 phải, -3 giữa.
                return Input.GetMouseButton(-pointerId - 1);
            }

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.fingerId == pointerId)
                {
                    return touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled;
                }
            }

            return false;
        }

        private void OnDisable()
        {
            Release();
        }

        private void Release()
        {
            _pointerId = int.MinValue;
            ScaleTo(1f);
        }

        private void ScaleTo(float scale)
        {
            Transform target = _visual != null ? _visual : transform;
            target.DOKill();
            target.DOScale(scale, 0.08f);
        }
    }
}
