using System;
using UnityEngine;

namespace PlantDefenders
{
    /// <summary>Drives one plant: plays its clips, fires the projectile / leaps on the release frame, swaps damage stages.</summary>
    public class PlantDefender : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [Tooltip("Seconds from Attack() to the shot / impact, matches the Attack clip")]
        [SerializeField] private float releaseTime = 0.5f;

        [Header("Projectile (optional)")]
        [SerializeField] private ArcProjectile projectile;
        [SerializeField] private Transform muzzle;
        [SerializeField] private float flightTime = 0.8f;
        [SerializeField] private float arcHeight = 1.5f;

        [Header("Leap (optional)")]
        [SerializeField] private bool leaps;
        [SerializeField] private float leapStart = 0.35f;

        [Header("Damage stages (optional)")]
        [SerializeField] private GameObject[] damageStages;

        private bool _attacking;
        private float _time;
        private Vector3 _start, _target;

        /// <summary>Shot fired (projectile given) or smash impact (projectile null).</summary>
        public event Action<PlantDefender, ArcProjectile> Released;

        public bool IsAttacking { get { return _attacking; } }

        /// <summary>Attack towards a world position. Ignored while the previous action has not been released yet.</summary>
        public void Attack(Vector3 target)
        {
            if (_attacking) return;
            _attacking = true;
            _time = 0f;
            _start = transform.position;
            _target = target;
            animator.SetTrigger("Attack");
        }

        public void Hit()
        {
            if (!_attacking) animator.SetTrigger("Hit");
        }

        /// <summary>0 = intact, last = nearly destroyed.</summary>
        public void SetDamage(int stage)
        {
            if (damageStages == null || damageStages.Length == 0) return;
            stage = Mathf.Clamp(stage, 0, damageStages.Length - 1);
            for (int i = 0; i < damageStages.Length; i++) damageStages[i].SetActive(i == stage);
        }

        private void Update()
        {
            if (!_attacking) return;
            _time += Time.deltaTime;
            if (leaps)
            {
                float k = Mathf.Clamp01((_time - leapStart) / Mathf.Max(0.01f, releaseTime - leapStart));
                transform.position = Vector3.Lerp(_start, _target, k * k * (3f - 2f * k));
            }

            if (_time < releaseTime) return;
            _attacking = false;
            ArcProjectile shot = null;
            if (projectile != null)
            {
                shot = Instantiate(projectile, muzzle.position, transform.rotation);
                shot.Launch(muzzle.position, _target, arcHeight, flightTime);
            }

            if (Released != null) Released(this, shot);
        }
    }
}
