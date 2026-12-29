using UnityEngine;

namespace BlastTNT
{
    /// <summary>Round-robin pool of pre-built particle effects (explosion, smoke puff, muzzle smoke).</summary>
    public class FxPool : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] _items;

        private int _next;

        public void Play(Vector3 position, float scale)
        {
            if (_items == null || _items.Length == 0) return;
            ParticleSystem ps = _items[_next];
            _next = (_next + 1) % _items.Length;
            if (ps == null) return;
            // cosmetic only: never let a particle issue break the game flow
            try
            {
                Transform t = ps.transform;
                t.position = position;
                t.localScale = new Vector3(scale, scale, scale);
                if (!ps.gameObject.activeSelf) ps.gameObject.SetActive(true);
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ps.Play(true);
            }
            catch (System.Exception)
            {
            }
        }

        public void SetPaused(bool paused)
        {
            if (_items == null) return;
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i] == null) continue;
                try
                {
                    if (paused && _items[i].isPlaying) _items[i].Pause(true);
                    else if (!paused && _items[i].isPaused) _items[i].Play(true);
                }
                catch (System.Exception)
                {
                }
            }
        }
    }
}
