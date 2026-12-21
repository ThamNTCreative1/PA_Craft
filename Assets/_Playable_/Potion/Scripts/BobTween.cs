using DG.Tweening;
using UnityEngine;

namespace PotionPlayable
{
    /// <summary>Hint arrow bobbing, starting from the authored local position.</summary>
    public class BobTween : MonoBehaviour
    {
        [SerializeField] private float _distance = 0.35f;
        [SerializeField] private float _duration = 0.5f;

        private Vector3 _start;
        private bool _cached;

        private void OnEnable()
        {
            if (!_cached)
            {
                _start = transform.localPosition;
                _cached = true;
            }

            transform.DOKill();
            transform.localPosition = _start;
            transform.DOLocalMoveY(_start.y + _distance, _duration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject);
        }

        private void OnDisable()
        {
            transform.DOKill();
        }
    }
}
