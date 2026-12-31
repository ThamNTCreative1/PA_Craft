using UnityEngine;

namespace PlantDefenders
{
    /// <summary>Test scene driver: all plants attack on a loop, then get hit. A tap restarts the loop at once.</summary>
    public class PlantShowcase : MonoBehaviour
    {
        [SerializeField] private PlantDefender[] plants;
        [SerializeField] private float cycle = 3f;
        [SerializeField] private float hitAt = 2f;
        [SerializeField] private float reach = 1.6f;

        private Vector3[] _home;
        private ArcProjectile[] _shots;
        private float _time;
        private bool _hitDone;
        private int _round;
        private int _released;
        private int _landed;

        private void Start()
        {
            _home = new Vector3[plants.Length];
            _shots = new ArcProjectile[plants.Length];
            for (int i = 0; i < plants.Length; i++)
            {
                _home[i] = plants[i].transform.position;
                plants[i].Released += OnReleased;
            }

            _time = cycle - 1f;
            _hitDone = true;
        }

        private void OnReleased(PlantDefender plant, ArcProjectile shot)
        {
            _released++;
            Debug.Log("[Plants] released " + plant.name + " total " + _released);
            if (shot == null) return;
            for (int i = 0; i < plants.Length; i++)
                if (plants[i] == plant) _shots[i] = shot;
            shot.Landed += OnLanded;
        }

        private void OnLanded(ArcProjectile shot)
        {
            _landed++;
            Debug.Log("[Plants] landed total " + _landed);
        }

        private void Update()
        {
            _time += Time.deltaTime;
            if (!_hitDone && _time >= hitAt)
            {
                _hitDone = true;
                for (int i = 0; i < plants.Length; i++) plants[i].Hit();
            }

            if (_time < cycle && !(Input.GetMouseButtonDown(0) && _hitDone)) return;
            _time = 0f;
            _hitDone = false;
            for (int i = 0; i < plants.Length; i++)
            {
                if (_shots[i] != null) Destroy(_shots[i].gameObject);
                _shots[i] = null;
                plants[i].transform.position = _home[i];
                plants[i].SetDamage(_round % 3);
                plants[i].Attack(_home[i] + plants[i].transform.forward * reach);
            }

            _round++;
        }
    }
}
