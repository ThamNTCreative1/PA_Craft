using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Playable.Shooter
{
    /// <summary>
    /// Thanh máu boss kiểu minecraft (progressBar_HP): fill chạy ngay, ghost fill tụt theo sau, text "cur/max".
    /// </summary>
    public class BossHealthBar : MonoBehaviour
    {
        [SerializeField] private Image _fill;
        [SerializeField] private Image _ghostFill;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private float _ghostDelay = 0.25f;
        [SerializeField] private float _ghostDuration = 0.35f;
        [SerializeField] private float _hitPunch = 0.04f;

        private Tween _ghostTween;
        private Tween _punchTween;

        public void SetHealth(float current, float max, bool instant = false)
        {
            float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;

            if (_fill != null)
            {
                _fill.fillAmount = ratio;
            }

            if (_text != null)
            {
                _text.text = Mathf.CeilToInt(current) + "/" + Mathf.CeilToInt(max);
            }

            if (_ghostFill == null)
            {
                return;
            }

            _ghostTween?.Kill();

            if (instant)
            {
                _ghostFill.fillAmount = ratio;
                return;
            }

            _ghostTween = _ghostFill.DOFillAmount(ratio, _ghostDuration).SetDelay(_ghostDelay);

            if (_hitPunch > 0f && (_punchTween == null || !_punchTween.IsActive()))
            {
                transform.localScale = Vector3.one;
                _punchTween = transform.DOPunchScale(Vector3.one * _hitPunch, 0.15f, 1, 0f);
            }
        }

        private void OnDisable()
        {
            _ghostTween?.Kill();
            _punchTween?.Kill();
        }
    }
}
