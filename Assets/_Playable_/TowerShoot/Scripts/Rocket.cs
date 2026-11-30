using System;
using UnityEngine;

namespace Playable.TowerShoot
{
    /// <summary>Đạn bazooka bay theo đường hơi vồng từ nòng tới điểm đích, tới nơi thì báo onHit rồi tự huỷ.</summary>
    public sealed class Rocket : MonoBehaviour
    {
        private Vector3 _from;
        private Vector3 _to;
        private float _arc;
        private float _duration;
        private float _clock;
        private Action<Vector3> _onHit;
        private bool _done;

        public void Launch(Vector3 from, Vector3 to, float speed, float arc, Action<Vector3> onHit)
        {
            _from = from;
            _to = to;
            _arc = arc;
            _duration = Mathf.Max(0.05f, Vector3.Distance(from, to) / Mathf.Max(1f, speed));
            _clock = 0f;
            _onHit = onHit;
            transform.position = from;
            transform.rotation = Quaternion.LookRotation(to - from);
        }

        private void Update()
        {
            if (_done) return;
            _clock += Time.deltaTime;
            float t = Mathf.Clamp01(_clock / _duration);
            Vector3 p = Position(t);
            Vector3 ahead = Position(Mathf.Min(1f, t + 0.02f)) - p;
            if (ahead.sqrMagnitude > 0.000001f) transform.rotation = Quaternion.LookRotation(ahead);
            transform.position = p;
            if (t < 1f) return;
            _done = true;
            if (_onHit != null) _onHit(_to);
            Destroy(gameObject);
        }

        private Vector3 Position(float t)
        {
            return Vector3.Lerp(_from, _to, t) + Vector3.up * (_arc * 4f * t * (1f - t));
        }
    }
}
