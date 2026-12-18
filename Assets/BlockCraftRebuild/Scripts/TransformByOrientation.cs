using UnityEngine;

namespace BlockCraft
{
    public class TransformByOrientation : MonoBehaviour
    {
        public Transform portraitTrans;
        public Transform landscapeTrans;
        public bool tossOut;

        private void Start()
        {
            OrientationManager.OrientationChangeEvent += ChangeTransformOrientation;
            ChangeTransformOrientation(OrientationManager.Instance.IsCurrentlyPortrait);
        }

        private void OnDestroy() { OrientationManager.OrientationChangeEvent -= ChangeTransformOrientation; }

        private void ChangeTransformOrientation(bool portrait)
        {
            transform.SetParent(portrait ? portraitTrans : landscapeTrans);
            transform.localScale = Vector3.one;
            transform.localPosition = Vector3.zero;
            if (tossOut) transform.SetParent(null);
        }
    }
}
