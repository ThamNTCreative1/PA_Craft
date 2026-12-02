using DG.Tweening;
using UnityEngine;

namespace Playable
{
    // Shows eggs brought home / eggs needed to win; pops when the count changes.
    public class EggCounterHud : MonoBehaviour
    {
        [SerializeField] private StealHatchController _stealHatch;
        [SerializeField] private TMPro.TMP_Text _label;
        [SerializeField, Min(0)] private int _totalOverride;
        private int _shown = -1;
        private Vector3 _labelScale;

        private void Start()
        {
            _labelScale = _label.transform.localScale;
            Refresh();
        }

        private void Update() => Refresh();

        private void Refresh()
        {
            if (_stealHatch == null || _label == null) return;
            int count = _stealHatch.CollectedCount;
            if (count == _shown) return;
            bool changed = _shown >= 0;
            _shown = count;
            int total = _totalOverride > 0 ? _totalOverride : _stealHatch.TotalEggs;
            _label.text = count + "/" + total;
            if (!changed) return;
            _label.transform.DOKill();
            _label.transform.localScale = _labelScale;
            _label.transform.DOPunchScale(_labelScale * .35f, .35f, 6).SetUpdate(true);
        }

        private void OnDestroy()
        {
            if (_label != null) _label.transform.DOKill();
        }
    }
}
