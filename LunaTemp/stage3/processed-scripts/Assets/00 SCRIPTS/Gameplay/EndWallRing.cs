using UnityEngine;

namespace Saeeh
{
    public class EndWallRing : MonoBehaviour
    {
        [SerializeField] private CharacterController player;
        [SerializeField] private EggHud hud;

        private void OnTriggerEnter(Collider other)
        {
            if (other == player) hud.OpenEndWallPopup();
        }
    }
}
