using UnityEngine;

namespace BlockCraft
{
    public class DisableOnTap : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetMouseButtonDown(0)) gameObject.SetActive(false);
        }
    }
}
