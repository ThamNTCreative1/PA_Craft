using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Playable
{
    // Corner store button available during the whole playable.
    [RequireComponent(typeof(Button))]
    public class DownloadButton : MonoBehaviour
    {
        [SerializeField] private bool _pulse = true;
        private Vector3 _scale;

        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(OnClick);
            _scale = transform.localScale;
            if (_pulse)
                transform.DOScale(_scale * 1.08f, .6f).SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
        }

        private void OnClick()
        {
            if (GameManager.Instance != null) GameManager.Instance.ShowCTA();
            else Luna.Unity.Playable.InstallFullGame();
        }

        private void OnDestroy() => transform.DOKill();
    }
}
