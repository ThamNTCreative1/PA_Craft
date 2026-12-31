using System;
using UnityEngine;

namespace PlantDefenders
{
    /// <summary>Flies along an arc. With shards it bursts on landing and removes itself, without shards it stays (pickup).</summary>
    public class ArcProjectile : MonoBehaviour
    {
        [SerializeField] private Transform body;
        [SerializeField] private Transform[] shards;
        [SerializeField] private float spin = 360f;
        [SerializeField] private float burstTime = 0.45f;
        [SerializeField] private float burstSpeed = 1.6f;

        private Vector3 _from, _to;
        private float _height, _duration, _time;
        private int _phase; // 0 idle, 1 flying, 2 bursting

        public event Action<ArcProjectile> Landed;

        public void Launch(Vector3 from, Vector3 to, float height, float duration)
        {
            _from = from;
            _to = to;
            _height = height;
            _duration = Mathf.Max(0.01f, duration);
            _time = 0f;
            _phase = 1;
            transform.position = from;
        }

        private void Update()
        {
            if (_phase == 0) return;
            _time += Time.deltaTime;
            if (_phase == 1) Fly();
            else Burst();
        }

        private void Fly()
        {
            float k = Mathf.Clamp01(_time / _duration);
            Vector3 p = Vector3.Lerp(_from, _to, k);
            p.y += 4f * _height * k * (1f - k);
            transform.position = p;
            body.localRotation = Quaternion.Euler(spin * _time, 0f, 0f);
            if (k < 1f) return;

            bool bursts = shards != null && shards.Length > 0;
            _phase = bursts ? 2 : 0;
            _time = 0f;
            body.localRotation = Quaternion.identity;
            if (bursts)
            {
                body.gameObject.SetActive(false);
                for (int i = 0; i < shards.Length; i++) shards[i].gameObject.SetActive(true);
            }

            if (Landed != null) Landed(this);
        }

        private void Burst()
        {
            float k = Mathf.Clamp01(_time / burstTime);
            for (int i = 0; i < shards.Length; i++)
            {
                float a = i * Mathf.PI * 2f / shards.Length;
                float reach = burstSpeed * _time;
                float up = 2.6f * _time - 6f * _time * _time;
                shards[i].localPosition = new Vector3(Mathf.Cos(a) * reach, Mathf.Max(0f, up), Mathf.Sin(a) * reach);
                shards[i].localScale = Vector3.one * (1f - k);
            }

            if (k >= 1f) Destroy(gameObject);
        }
    }
}
