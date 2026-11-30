using System;
using System.Collections.Generic;
using UnityEngine;

namespace Saeeh
{
    internal static class GameplayJson
    {
        internal static T Read<T>(string json) where T : class
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
        }

    }

    [Serializable] public class PetDefinition
    {
        public string id, name, visualPath, eggPath;
        public int rarity;
        public double income, cashReward, speedReward;
        public float hatchSeconds, weight;
    }
    [Serializable] public class ZoneDefinition
    {
        public int index;
        public string name;
        public double requiredSpeed, guardPower;
        public float grace, incomeBonus;
        public float hitDistance, hitForce, boostRange, followRange, sprintRange;
        public string[] petIds;
    }
    [Serializable] public class TierDefinition
    {
        public int tier;
        public string name;
        public float weight, incomeMultiplier, eggScale, petScale, hatchMultiplier, carryPenalty;
    }
    [Serializable] public class SpeedDefinition { public double power; public float speed; }
    [Serializable] public class TreadmillDefinition { public int level; public double cost, gain; public string visualPath; }
    [Serializable] public class BaseDefinition { public int level, capacity; public double cost; }
    [Serializable] public class ShopDefinition { public string id, name, kind, visualPath; public double cost; public float multiplier; }
    [Serializable] public class DailyDefinition { public int type, tier; public double amount; public bool multiplier; public string petId; }
    [Serializable] public class BalanceData
    {
        public PetDefinition[] pets;
        public ZoneDefinition[] zones;
        public TierDefinition[] tiers;
        public SpeedDefinition[] speeds;
        public TreadmillDefinition[] treadmills;
        public BaseDefinition[] bases;
        public ShopDefinition[] shop;
        public DailyDefinition[] daily;
        public string playerPath, treadmillPath, nestPath;
        public PetDefinition Pet(string id) { return Array.Find(pets, p => p.id == id); }
        public TierDefinition Tier(int tier) { return tiers[Mathf.Clamp(tier - 1, 0, tiers.Length - 1)]; }
        public float Speed(double power)
        {
            if (speeds == null || speeds.Length == 0) return 5f;
            for (int i = 1; i < speeds.Length; i++)
                if (power < speeds[i].power)
                    return Mathf.Lerp(speeds[i - 1].speed, speeds[i].speed,
                        (float)((power - speeds[i - 1].power) / (speeds[i].power - speeds[i - 1].power)));
            return speeds[speeds.Length - 1].speed;
        }
    }
    [Serializable] public class PetArt
    {
        public string id;
        public GameObject pet, egg;
        [SerializeField] internal ModelView petView, eggView;
        public Sprite petIcon, eggIcon;
        public Vector2 verticalExtent;
    }
    [Serializable] public class ItemArt { public string id; public GameObject prefab; [SerializeField] internal ModelView view; }
    [CreateAssetMenu(menuName = "SAEEH/Gameplay Catalog")]
    public class EggGameData : ScriptableObject
    {
        public Sprite[] hudSprites;
        public Mesh[] fenceMeshes;
        public Material[] fenceMaterials;
        public TextAsset balanceJson;
        public PetArt[] art;
        public ItemArt[] itemArt;
        public GameObject playerModel, treadmillModel, nestModel;
        [SerializeField] internal ModelView playerView, treadmillView, nestView, sphere, cube;
        public TMPro.TMP_FontAsset labelFont;
        public GameObject rareEggEffect;
        [SerializeField] internal GameObject firstHatchFireworks;
        [NonSerialized] private BalanceData parsed;
        public BalanceData Balance
        {
            get
            {
                if (parsed == null)
                    parsed = GameplayJson.Read<BalanceData>(balanceJson.text.TrimStart('\uFEFF'));
                return parsed;
            }
        }
        public GameObject Visual(string id, bool egg)
        {
            PetArt entry = Array.Find(art, p => p.id == id);
            return entry == null ? null : egg ? entry.egg : entry.pet;
        }
        internal ModelView PetView(string id, bool egg)
        {
            PetArt entry = Array.Find(art, p => p.id == id);
            return entry == null ? null : egg ? entry.eggView : entry.petView;
        }
        internal ModelView ItemVisual(string id) { ItemArt entry = itemArt == null ? null : Array.Find(itemArt, a => a.id == id); return entry != null ? entry.view : null; }
        private void OnValidate() { parsed = null; }
    }
    public enum ItemState { StoredEgg, Incubating, StoredPet, EquippedPet }
    [Serializable] public class OwnedItem
    {
        public string uid, petId;
        public int tier;
        public ItemState state;
        public int pocket;
        public bool hasPlacement;
        public float placementX, placementZ;
        public float elapsed;
        public bool tutorialEgg;
        public OwnedItem() { }
        public OwnedItem(string pet, int eggTier) { uid = Guid.NewGuid().ToString("N"); petId = pet; tier = eggTier; }
    }
    [Serializable] public class EggProgress
    {
        public int treadmill = 0, baseLevel = 0, delivered, tutorial;
        public const int HotbarSize = 5;
        public double coins = 25, speedPower;
        public List<OwnedItem> items = new List<OwnedItem>();
        public List<string> discovered = new List<string>();
        public List<int> completedZones = new List<int>();
        public List<string> claimedPets = new List<string>();
        public List<string> purchases = new List<string>();
        public string skin = "", trail = "", dailyDate = "";
        public int dailyDay;
    }
}
