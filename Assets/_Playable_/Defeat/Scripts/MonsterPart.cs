using UnityEngine;

namespace DefeatPlayable
{
    /// <summary>One limb: forwards weapon hits and acid contact to its monster.</summary>
    public class MonsterPart : MonoBehaviour
    {
        [SerializeField] private Monster _owner;
        [SerializeField] private Rigidbody2D _rb;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            CheckWeapon(collision.collider);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            CheckWeapon(collision.collider);
        }

        private void CheckWeapon(Collider2D other)
        {
            if (_owner == null || other == null) return;
            Weapon weapon = other.GetComponentInParent<Weapon>();
            if (weapon != null) _owner.OnWeaponHit(weapon.Velocity, _rb);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_owner == null || other == null) return;
            if (other.GetComponent<AcidPool>() != null) _owner.OnAcid(transform.position);
        }
    }
}
