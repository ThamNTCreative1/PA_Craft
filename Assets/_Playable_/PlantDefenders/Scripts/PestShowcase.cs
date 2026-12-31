using UnityEngine;

namespace PlantDefenders
{
    /// <summary>Test scene driver: walk, attack, get hit, special move, die, revive. A tap skips to the next step.</summary>
    public class PestShowcase : MonoBehaviour
    {
        [SerializeField] private GardenPest[] pests;
        [SerializeField] private float stepTime = 2.2f;
        [SerializeField] private float reach = 2.5f;

        private Vector3[] _home;
        private float _time;
        private int _step = -1;
        private int _impacts, _deaths;

        private void Start()
        {
            _home = new Vector3[pests.Length];
            for (int i = 0; i < pests.Length; i++)
            {
                _home[i] = pests[i].transform.position;
                pests[i].Impact += OnImpact;
                pests[i].Died += OnDied;
            }
        }

        private void OnImpact(GardenPest pest, ArcProjectile shot)
        {
            _impacts++;
            Debug.Log("[Pests] impact " + pest.name + " total " + _impacts);
        }

        private void OnDied(GardenPest pest)
        {
            _deaths++;
            Debug.Log("[Pests] died " + pest.name + " total " + _deaths);
        }

        private void Update()
        {
            _time += Time.deltaTime;
            if (_time < stepTime && !Input.GetMouseButtonDown(0)) return;
            _time = 0f;
            _step = (_step + 1) % 6;
            for (int i = 0; i < pests.Length; i++) Run(pests[i], _home[i]);
        }

        private void Run(GardenPest pest, Vector3 home)
        {
            switch (_step)
            {
                case 0:
                    pest.transform.position = home;
                    pest.Revive();
                    pest.SetWalking(true);
                    break;
                case 1:
                    pest.SetWalking(false);
                    pest.Attack(pest.transform.position + pest.transform.forward * reach);
                    break;
                case 2:
                    pest.Hit();
                    break;
                case 3:
                    pest.BreakShell();
                    pest.Leap(1.2f);
                    break;
                case 4:
                    pest.Attack(pest.transform.position + pest.transform.forward * reach);
                    break;
                default:
                    pest.Die();
                    break;
            }
        }
    }
}
