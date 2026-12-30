using UnityEngine;
using UnityEngine.UI;

namespace RapidFire
{
    public sealed class RapidFireGame : MonoBehaviour
    {
        [SerializeField] private int ammunition = 90;
        [SerializeField] private float shotsPerSecond = 9f;
        [SerializeField] private RapidFireZombie[] zombies;
        [SerializeField] private Transform weapon;
        [SerializeField] private GameObject muzzleFlash;
        [SerializeField] private AudioSource shotAudio;
        [SerializeField] private AudioSource reloadAudio;
        [SerializeField] private AudioSource backgroundAudio;
        [SerializeField] private LunaController lunaController;
        public bool WaitingForCTA { get { return lunaController != null && lunaController.CTAReady; } }
        private bool audioStarted;
        [SerializeField] private GameObject tutorial;
        [SerializeField] private RapidFireTutorial guidedTutorial;
        public bool WaitingForTutorial { get { return guidedTutorial != null && !guidedTutorial.Completed; } }
        [SerializeField] private GameObject endCard;
        [SerializeField] private Text ammunitionLabel;
        [SerializeField] private Text killsLabel;
        [SerializeField] private Text resultLabel;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Image healthFill;
        [SerializeField] private Image damageOverlay;
        [SerializeField, HideInInspector] private Text waveLabel;
        [SerializeField] private Text reloadLabel;
        [SerializeField] private Transform reloadHand;
        [SerializeField] private Transform reloadMagazine;
        [SerializeField] private int magazineCapacity = 30;
        [SerializeField] private int maximumHealth = 100;
        [SerializeField] private float reloadDuration = 1.6f;
        [SerializeField, HideInInspector] private float waveDelay = 3f;
        private string[] numbers;
        private string[] results;
        private string[] ammoText;
        private Vector3 weaponRest;
        private Quaternion weaponRotation;
        private Vector3 handRest;
        private Quaternion handRotation;
        private Vector3 magazineRest;
        private int remaining;
        private int magazine;
        private int kills;
        private int health;
        private float cooldown;
        private float recoil;
        private float flashTime;
        private float damageTime;
        private float reloadTime = -1f;
        private bool holding;
        private bool finished;
        public int Remaining { get { return remaining; } }
        public int Magazine { get { return magazine; } }
        public int Kills { get { return kills; } }
        public int Health { get { return health; } }
        public bool Reloading { get { return reloadTime >= 0f; } }
        public bool Finished { get { return finished; } }

        private void Awake()
        {
            if (ammunition < 1) ammunition = 90;
            if (shotsPerSecond <= 0f) shotsPerSecond = 9f;
            if (magazineCapacity < 1) magazineCapacity = 30;
            if (maximumHealth < 1) maximumHealth = 100;
            if (reloadDuration <= 0f) reloadDuration = 1.6f;
            remaining = ammunition;
            magazine = remaining < magazineCapacity ? remaining : magazineCapacity;
            health = maximumHealth;
            if (healthFill != null) healthFill.fillAmount = 1f;
            if (waveLabel != null) waveLabel.gameObject.SetActive(false);
            numbers = new string[ammunition + 1];
            results = new string[ammunition + 1];
            ammoText = new string[(magazineCapacity + 1) * (ammunition + 1)];
            for (int i = 0; i <= ammunition; i++)
            {
                numbers[i] = i.ToString();
                results[i] = i + " ZOMBIES  /  " + ammunition + " SHOTS";
                for (int j = 0; j <= magazineCapacity; j++) ammoText[j * (ammunition + 1) + i] = j + "/" + i;
            }
            if (weapon != null) { weaponRest = weapon.localPosition; weaponRotation = weapon.localRotation; }
            if (reloadHand != null) { handRest = reloadHand.localPosition; handRotation = reloadHand.localRotation; }
            if (reloadMagazine != null) magazineRest = reloadMagazine.localPosition;
            if (endCard != null) endCard.SetActive(false);
            if (muzzleFlash != null) muzzleFlash.SetActive(false);
            if (reloadMagazine != null) reloadMagazine.gameObject.SetActive(false);
            if (reloadLabel != null) reloadLabel.gameObject.SetActive(false);
            if (damageOverlay != null) damageOverlay.color = Color.clear;
            RefreshLabels();
        }

        private void Start()
        {
            if (zombies == null) return;
            int count = 0;
            foreach (RapidFireZombie zombie in zombies)
            {
                if (zombie == null) continue;
                zombie.Prepare(this);
                if (count < 4) zombie.Spawn();
                else zombie.StopRespawning();
                count++;
            }
        }

        public Vector3 ChooseSpawn(RapidFireZombie owner)
        {
            Vector3 best = owner.transform.localPosition;
            float bestSpacing = -1f;
            for (int attempt = 0; attempt < 16; attempt++)
            {
                Vector3 candidate = new Vector3(Random.Range(-2.8f, 2.7f), best.y, Random.Range(25f, 32f));
                float spacing = 10000f;
                bool sameDepth = false;
                foreach (RapidFireZombie zombie in zombies)
                {
                    if (zombie == null || zombie == owner || !zombie.IsAlive) continue;
                    Vector3 offset = candidate - zombie.transform.localPosition;
                    spacing = Mathf.Min(spacing, offset.sqrMagnitude);
                    if (Mathf.Abs(offset.z) < 0.8f) sameDepth = true;
                }
                if (spacing > bestSpacing) { best = candidate; bestSpacing = spacing; }
                if (spacing >= 2.56f && !sameDepth) return candidate;
            }
            return best;
        }

        public void BeginFire() { TryBeginFire(); }
        public bool TryBeginFire()
        {
            if (holding || finished || WaitingForCTA || remaining == 0) return false;
            if (guidedTutorial != null && !guidedTutorial.AcceptFire()) return false;
            StartAudio();
            holding = true;
            if (lunaController != null) lunaController.BeginGameplay();
            if (tutorial != null) tutorial.SetActive(false);
            if (cooldown <= 0f && !Reloading) { cooldown = 0f; Shoot(); }
            return true;
        }

        public void StartAudio()
        {
            if (finished || audioStarted) return;
            audioStarted = true;
            if (backgroundAudio != null)
            {
                if (lunaController != null) backgroundAudio.clip = lunaController.BGM;
                if (backgroundAudio.clip != null) backgroundAudio.Play();
            }
        }

        public void StopFire() { holding = false; }
        private void OnDisable() { StopFire(); }
        private void OnApplicationFocus(bool focused) { if (!focused) StopFire(); }
        private void OnApplicationPause(bool paused) { if (paused) StopFire(); }

        private void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (holding && !Reloading) cooldown -= Time.deltaTime;
            else cooldown = Mathf.Max(0f, cooldown - Time.deltaTime);
            recoil = Mathf.MoveTowards(recoil, 0f, dt * 8f);
            if (damageTime > 0f) damageTime = Mathf.Max(0f, damageTime - dt);
            if (damageOverlay != null) damageOverlay.color = new Color(1f, 1f, 1f, Mathf.Clamp01(damageTime / 0.35f) * 0.85f);
            if (flashTime > 0f)
            {
                flashTime -= dt;
                if (flashTime <= 0f && muzzleFlash != null) muzzleFlash.SetActive(false);
            }
            if (finished || WaitingForCTA) return;
            UpdateWeapon(dt);
            if (holding && cooldown <= 0f && !Reloading) Shoot();
        }

        private void UpdateWeapon(float dt)
        {
            float reloadPose = 0f;
            if (Reloading)
            {
                reloadTime += dt;
                reloadPose = Mathf.Sin(Mathf.Clamp01(reloadTime / reloadDuration) * Mathf.PI);
                if (reloadTime >= reloadDuration)
                {
                    magazine = remaining < magazineCapacity ? remaining : magazineCapacity;
                    reloadTime = -1f;
                    reloadPose = 0f;
                    if (reloadLabel != null) reloadLabel.gameObject.SetActive(false);
                    if (reloadMagazine != null) reloadMagazine.gameObject.SetActive(false);
                    RefreshLabels();
                }
            }
            if (weapon != null)
            {
                weapon.localPosition = weaponRest + Vector3.back * recoil * 0.055f + Vector3.down * reloadPose * 0.10f;
                weapon.localRotation = weaponRotation * Quaternion.Euler(-recoil * 4f + reloadPose * 12f, reloadPose * -12f, reloadPose * 28f);
            }
            if (reloadHand != null)
            {
                reloadHand.localPosition = handRest + new Vector3(-0.04f, -0.30f, -0.12f) * reloadPose;
                reloadHand.localRotation = handRotation * Quaternion.Euler(0f, 0f, reloadPose * -22f);
            }
            if (reloadMagazine != null) reloadMagazine.localPosition = magazineRest + Vector3.down * reloadPose * 0.22f;
        }

        public void Reload()
        {
            if (finished || WaitingForCTA || Reloading || remaining <= magazine || magazine >= magazineCapacity) return;
            StartAudio();
            reloadTime = 0f;
            if (reloadAudio != null) reloadAudio.Play();
            if (muzzleFlash != null) muzzleFlash.SetActive(false);
            if (reloadLabel != null) reloadLabel.gameObject.SetActive(true);
            if (reloadMagazine != null) reloadMagazine.gameObject.SetActive(true);
        }

        private void Shoot()
        {
            if (remaining <= 0) return;
            if (magazine == 0) { Reload(); return; }
            remaining--;
            magazine--;
            cooldown = Mathf.Max(cooldown, -1f / shotsPerSecond) + 1f / shotsPerSecond;
            recoil = 1f;
            flashTime = 0.055f;
            if (shotAudio != null && shotAudio.clip != null) shotAudio.PlayOneShot(shotAudio.clip);
            if (muzzleFlash != null)
            {
                muzzleFlash.transform.localRotation = Quaternion.Euler(0f, 0f, (remaining % 6) * 30f);
                muzzleFlash.SetActive(true);
            }
            RaycastHit hit;
            if (aimCamera != null && Physics.Raycast(aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), out hit, 150f))
            {
                RapidFireZombie target = hit.collider.GetComponentInParent<RapidFireZombie>();
                if (target != null && target.IsAlive) { target.Hit(); kills++; }
            }
            RefreshLabels();
            if (remaining == 0)
            {
                holding = false;
            }
            else if (magazine == 0) Reload();
        }

        public void TakeDamage(int damage)
        {
            if (finished || WaitingForTutorial || WaitingForCTA || damage <= 0) return;
            health -= damage;
            if (health < 0) health = 0;
            damageTime = 0.65f;
            if (healthFill != null) healthFill.fillAmount = (float)health / maximumHealth;
            if (health == 0) Finish();
        }

        private void RefreshLabels()
        {
            if (ammunitionLabel != null) ammunitionLabel.text = ammoText[magazine * (ammunition + 1) + remaining];
            if (killsLabel != null) killsLabel.text = numbers[kills];
        }

        public void EndFromCTA()
        {
            Finish();
        }

        private void Finish()
        {
            if (finished) return;
            finished = true;
            if (backgroundAudio != null) backgroundAudio.Stop();
            if (reloadAudio != null) reloadAudio.Stop();
            if (shotAudio != null) shotAudio.Stop();
            holding = false;
            reloadTime = -1f;
            if (muzzleFlash != null) muzzleFlash.SetActive(false);
            if (reloadMagazine != null) reloadMagazine.gameObject.SetActive(false);
            if (reloadLabel != null) reloadLabel.gameObject.SetActive(false);
            if (waveLabel != null) waveLabel.gameObject.SetActive(false);
            if (zombies != null) foreach (RapidFireZombie zombie in zombies)
                if (zombie != null) zombie.Freeze();
            if (resultLabel != null) resultLabel.text = health == 0 ? "OUT OF HEALTH  /  " + kills + " ZOMBIES" : results[kills];
            Luna.Unity.LifeCycle.GameEnded();
            if (endCard != null) endCard.SetActive(true);
        }

        public void Install()
        {
            if (finished) Luna.Unity.Playable.InstallFullGame();
        }
    }
}
