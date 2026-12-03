using System;
using System.Collections.Generic;
using UnityEngine;

namespace Saeeh
{
    public partial class GameController : MonoBehaviour
    {
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] internal EggCamera tutorialCamera;
        internal Camera GameplayCamera => gameplayCamera;
        public EggGameData catalog;
        public EggWorld world;
        public EggActor player;
        public EggHud hud;
        public SkyCycle sky;
        public TreadmillSpeedBurstEffect treadmillBurst;
        public BoxCollider treadmillTrigger;
        [SerializeField] private TMPro.TextMeshPro nightWallTimer;
        private int displayedNightSecond = -1;
        public AudioClip footsteps, jumpSound, attackSound, warningSound;
        [SerializeField] private AudioClip comeHome, placeEgg, hatchEgg, upgradeSuccess, upgradeFail;
        [SerializeField] internal AudioClip crackEgg;
        [SerializeField] internal AudioClip dayMusic, nightMusic, runMusic, monsterSleep;
        [SerializeField] private AudioClip countdown, countdownDone, collectCoin;
        private AudioSource effects;
        internal bool SoundEnabled => PlayerPrefs.GetInt("SAEEH.Settings.Sound", 1) != 0;

        internal void PlayEffect(AudioClip clip)
        {
            if (clip && SoundEnabled) effects.PlayOneShot(clip);
        }
        internal void PlayPlacementSound() { PlayEffect(placeEgg); }
        public float daySeconds = 180, nightSeconds = 10, nightHatchMultiplier = 10;
        public EggProgress Progress { get; private set; }
        public BalanceData Data { get { return catalog.Balance; } }
        public bool IsNight { get; private set; }
        public float PhaseRemaining { get { return (IsNight ? nightSeconds : daySeconds) - phaseTime; } }
        public string Notice { get; private set; }
        public int Revision { get; private set; }
        public bool Training { get; private set; }
        private float phaseTime, trainTime, noticeTime;
        private const float TutorialRunDuration = 3f;
        private float tutorialRunTime;
        internal float TutorialRunProgress => Mathf.Clamp01(tutorialRunTime / TutorialRunDuration);
        public int Capacity { get { return Data.bases[Mathf.Clamp(Progress.baseLevel, 0, Data.bases.Length - 1)].capacity; } }
        public int Occupied { get { return Progress.items.FindAll(p => p.state == ItemState.EquippedPet).Count; } }
        public double Income
        {
            get
            {
                double result = 0, bonus = 0;
                foreach (OwnedItem item in Progress.items) if (item.state == ItemState.EquippedPet) result += ItemIncome(item);
                foreach (int index in Progress.completedZones) { ZoneDefinition zone = Array.Find(Data.zones, z => z.index == index); if (zone != null) bonus += zone.incomeBonus; }
                return result * (1 + bonus / 100d);
            }
        }
        public double ItemIncome(OwnedItem item) { PetDefinition pet = Data.Pet(item.petId); return pet == null ? 0 : pet.income * Data.Tier(item.tier).incomeMultiplier; }
        private void Awake()
        {
            const string legacyProgressKey = "SAEEH.Gameplay.v1";
            if (PlayerPrefs.HasKey(legacyProgressKey))
            {
                PlayerPrefs.DeleteKey(legacyProgressKey);
                PlayerPrefs.Save();
            }
            effects = gameObject.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            Progress = new EggProgress();
            IsNight = false;
            phaseTime = 0f;
            if (world.nightWall) world.nightWall.SetActive(false);
            if (sky) sky.SetPhase(false, 0f, daySeconds);
        }
        private void Start()
        {
            world.Initialize(this);
            hud.Initialize(this);
        }
        private void Update()
        {
            float dt = Time.deltaTime;
            phaseTime += dt;
            if (phaseTime >= (IsNight ? nightSeconds : daySeconds)) SetNight(!IsNight);
            if (IsNight) RefreshNightWallTimer();
            if (sky) sky.SetPhase(IsNight, phaseTime, IsNight ? nightSeconds : daySeconds);
            if (IsNight && !player.IsSafe) player.Teleport(world.playerSpawn);
            Progress.coins += Income * dt;
            foreach (OwnedItem item in Progress.items)
                if (item.state == ItemState.Incubating)
                    item.elapsed = Mathf.Min(HatchDuration(item), item.elapsed + dt * (IsNight ? nightHatchMultiplier : 1));
            Training = player != null && player.HeldEgg == null && player.StunRemaining <= 0 && OnTreadmill();
            if (Training)
            {
                trainTime += dt;
                while (trainTime >= 0.2f)
                {
                    trainTime -= 0.2f;
                    double gain = TrainingGain;
                    Progress.speedPower += gain;
                    if (treadmillBurst) treadmillBurst.Play(player.transform, gain);
                }
                if (Progress.tutorial == 3)
                {
                    tutorialRunTime += dt;
                    if (tutorialRunTime >= TutorialRunDuration)
                    {
                        Progress.tutorial = 4;
                        if (world.MapBindings) world.MapBindings.RevealTreadmillBoard();
                        Changed();
                    }
                }
            }
            else trainTime = 0;
            if (noticeTime > 0) { noticeTime -= dt; if (noticeTime <= 0) Notice = ""; }
        }
        private bool OnTreadmill()
        {
            if (!treadmillTrigger) return Vector3.Distance(player.transform.position, world.treadmillPosition) < 2.3f;
            return treadmillTrigger.bounds.Intersects(player.MovementBounds);
        }

        public float HatchDuration(OwnedItem item) { return item.tutorialEgg ? 3f : Data.Pet(item.petId).hatchSeconds * Data.Tier(item.tier).hatchMultiplier; }
        public void SetNight(bool night)
        {
            if (!night && IsNight) PlayEffect(countdownDone);
            IsNight = night; phaseTime = 0;
            displayedNightSecond = -1;
            if (night) RefreshNightWallTimer();
            if (world.nightWall != null) world.nightWall.SetActive(night);
            if (night) { world.BeginNight(); Notify("Night: return home. Incubation x10!"); }
            else { world.NewDay(true); Notify("A new day! Fresh eggs and a bonus giant egg."); }
        }
        private void RefreshNightWallTimer()
        {
            int seconds = Mathf.CeilToInt(PhaseRemaining);
            if (seconds == displayedNightSecond) return;
            displayedNightSecond = seconds;
            if (seconds > 0 && seconds <= 5) PlayEffect(countdown);
            if (nightWallTimer) nightWallTimer.text = seconds + "s";
        }
        public void Deliver(WorldEgg egg)
        {
            PlayEffect(comeHome);
            OwnedItem item = new OwnedItem(egg.petId, egg.tier); item.state = ItemState.StoredEgg;
            item.pocket = FirstFreePocket();
            if (item.pocket == 0)
            {
                item.pocket = EggProgress.HotbarSize;
                var displaced = PocketItem(item.pocket);
                if (displaced != null) displaced.pocket = 0;
            }
            Progress.items.Add(item); Progress.delivered++;
            world.eggs.Remove(egg);
            player.SelectPocketItem(item, egg.transform);
            if (Progress.tutorial == 0 && egg.zone == 0) Progress.tutorial = 1;
            Notify("Egg secured! Take it to your nest."); Changed();
        }
        public bool Place(OwnedItem item)
        {
            if (!Progress.items.Contains(item) || item.state != ItemState.StoredEgg) return false;
            Vector3 side = player.PlacementSide * 1.5f;
            Vector3 position = player.transform.position + side;
            for (int i = 0; i < 7; i++)
            {
                bool occupied = Progress.items.Exists(other => other.state == ItemState.Incubating && other.hasPlacement &&
                    (new Vector2(other.placementX - position.x, other.placementZ - position.z)).sqrMagnitude < 1.4f * 1.4f);
                if (!occupied) break;
                position = player.transform.position + Quaternion.Euler(0f, (i + 1) * 45f, 0f) * side;
            }
            item.placementX = position.x;
            item.placementZ = position.z;
            item.hasPlacement = true;
            item.state = ItemState.Incubating; item.elapsed = 0;
            item.tutorialEgg = Progress.tutorial == 1;
            item.pocket = 0;
            PlayPlacementSound();
            if (Progress.tutorial == 1) Progress.tutorial = 2;
            Changed(); return true;
        }
        public bool Hatch(OwnedItem item)
        {
            if (!Progress.items.Contains(item) || item.state != ItemState.Incubating || item.elapsed < HatchDuration(item)) return false;
            item.state = Occupied < Capacity ? ItemState.EquippedPet : ItemState.StoredPet;
            PlayEffect(hatchEgg);
            if (!Progress.discovered.Contains(item.petId)) Progress.discovered.Add(item.petId);
            foreach (ZoneDefinition zone in Data.zones)
            {
                if (Progress.completedZones.Contains(zone.index)) continue;
                bool complete = true;
                foreach (string id in zone.petIds) if (!Progress.discovered.Contains(id)) complete = false;
                if (complete) Progress.completedZones.Add(zone.index);
            }
            if (Progress.tutorial == 2 && item.tutorialEgg)
            {
                Progress.tutorial = 3;
            }
            Changed();
            world.RevealPet(item);
            hud.playworks.EggHatched();
            return true;
        }
        public void TogglePet(OwnedItem item)
        {
            if (!Progress.items.Contains(item)) return;
            if (item.state == ItemState.EquippedPet) item.state = ItemState.StoredPet;
            else if (item.state == ItemState.StoredPet && Occupied < Capacity) item.state = ItemState.EquippedPet;
            else { Notify("Nest full. Upgrade your base."); return; }
            item.pocket = 0;
            Changed();
        }
        internal OwnedItem PocketItem(int pocket) => Progress.items.Find(item => item.pocket == pocket &&
            (item.state == ItemState.StoredEgg || item.state == ItemState.StoredPet));

        internal void MoveHotbarItem(OwnedItem item, int target)
        {
            if (target < 0 || target > EggProgress.HotbarSize || item == null) return;
            int source = item.pocket;
            if (source == target) return;
            var displaced = target > 0 ? PocketItem(target) : null;
            if (displaced != null) displaced.pocket = source;
            item.pocket = target;
            Changed();
        }

        internal int FirstFreePocket()
        {
            for (int pocket = 1; pocket <= EggProgress.HotbarSize; pocket++)
                if (PocketItem(pocket) == null) return pocket;
            return 0;
        }
        public void EquipBest()
        {
            var pets = Progress.items.FindAll(p => p.state == ItemState.StoredPet || p.state == ItemState.EquippedPet);
            pets.Sort((a, b) => ItemIncome(b).CompareTo(ItemIncome(a)));
            foreach (OwnedItem p in pets) p.state = ItemState.StoredPet;
            int slots = Capacity;
            for (int i = 0; i < Mathf.Min(slots, pets.Count); i++)
            {
                pets[i].state = ItemState.EquippedPet;
                pets[i].pocket = 0;
            }
            Changed(); Notify("Best pets equipped.");
        }
        public bool Sell(OwnedItem item)
        {
            if (!Progress.items.Contains(item) || item.state == ItemState.Incubating) return false;
            Progress.coins += Data.Pet(item.petId).income * 10;
            PlayEffect(collectCoin);
            Progress.items.Remove(item); Changed(); return true;
        }
        public bool Fuse(List<OwnedItem> items)
        {
            if (items == null || items.Count != 3 || new HashSet<OwnedItem>(items).Count != 3) return false;
            double price = 0; int low = 5, high = 1;
            PetDefinition pet = null;
            foreach (OwnedItem item in items)
            {
                if (!Progress.items.Contains(item) || item.state != ItemState.StoredPet) return false;
                if (item.petId != items[0].petId) { Notify("Fuse requires three pets of the same species."); return false; }
                PetDefinition def = Data.Pet(item.petId);
                if (pet == null || def.rarity > pet.rarity) pet = def;
                price = Math.Max(price, def.income * 200); low = Math.Min(low, item.tier); high = Math.Max(high, item.tier);
            }
            if (!Spend(price)) return false;
            ZoneDefinition zone = Array.Find(Data.zones, z => Array.IndexOf(z.petIds, pet.id) >= 0);
            if (zone != null && UnityEngine.Random.value < 0.3f)
            {
                PetDefinition next = null;
                foreach (string id in zone.petIds) { PetDefinition p = Data.Pet(id); if (p.rarity > pet.rarity && (next == null || p.rarity < next.rarity)) next = p; }
                if (next != null) pet = next;
            }
            float roll = UnityEngine.Random.value;
            int tier = roll < 0.6f ? Mathf.Min(5, high + 1) : roll < 0.9f ? high : low;
            foreach (OwnedItem item in items) Progress.items.Remove(item);
            Progress.items.Add(new OwnedItem(pet.id, tier) { state = ItemState.StoredEgg });
            PlayEffect(upgradeSuccess);
            Notify("Fusion complete! New egg added to inventory."); Changed(); return true;
        }
        public bool Spend(double amount)
        {
            if (amount < 0 || Progress.coins < amount) { Notify("Not enough coins."); return false; }
            Progress.coins -= amount; return true;
        }
        public bool UpgradeTreadmill()
        {
            int next = Progress.treadmill + 1;
            if (next >= Data.treadmills.Length || (Progress.tutorial != 4 && !Spend(Data.treadmills[next].cost))) { PlayEffect(upgradeFail); return false; }
            PlayEffect(upgradeSuccess);
            Progress.treadmill = next;
            bool completedTutorial = Progress.tutorial == 4;
            if (completedTutorial) Progress.tutorial = 5;
            if (world.MapBindings) world.MapBindings.Refresh();
            if (completedTutorial) hud.playworks.TutorialCompleted();
            Notify("Treadmill upgraded!"); Changed(); return true;
        }
        public bool UpgradeBase()
        {
            if (Progress.baseLevel + 1 >= Data.bases.Length || !Spend(Data.bases[Progress.baseLevel].cost)) { PlayEffect(upgradeFail); return false; }
            PlayEffect(upgradeSuccess);
            Progress.baseLevel++; Notify("Base upgraded! More pet slots."); Changed(); return true;
        }
        public void Notify(string message) { Notice = message; noticeTime = 4; }
        public void Changed() { Revision++; if (world != null) world.RefreshPen(); }
    }
}
