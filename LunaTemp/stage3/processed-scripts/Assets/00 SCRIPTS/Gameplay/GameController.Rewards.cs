using System;
using UnityEngine;

namespace Saeeh
{
    public partial class GameController
    {
        public double TrainingGain
        {
            get
            {
                double gain = Data.treadmills[Progress.treadmill].gain;
                foreach (ShopDefinition item in Data.shop)
                    if (item.id == Progress.skin || item.id == Progress.trail) gain *= item.multiplier;
                return gain;
            }
        }
        public bool ClaimPetReward(string id)
        {
            PetDefinition pet = Data.Pet(id);
            if (pet == null || !Progress.discovered.Contains(id) || Progress.claimedPets.Contains(id)) return false;
            Progress.claimedPets.Add(id); Progress.coins += pet.cashReward; Progress.speedPower += pet.speedReward;
            if (pet.cashReward > 0) PlayEffect(collectCoin);
            Notify("Collection reward: +$" + EggHud.Number(pet.cashReward) + " / +" + EggHud.Number(pet.speedReward) + " speed"); Changed(); return true;
        }
        public bool BuyOrEquip(ShopDefinition item)
        {
            if (item == null || Array.IndexOf(Data.shop, item) < 0) return false;
            if (item.kind == "Trails" && !string.IsNullOrEmpty(item.id) && !EggActor.IsPlayableTrail(item.id)) return false;
            if (!Progress.purchases.Contains(item.id))
            {
                if (!Spend(item.cost)) return false;
                Progress.purchases.Add(item.id);
            }
            if (item.kind == "Skin") Progress.skin = item.id; else Progress.trail = item.id;
            player.ApplyCosmetics();
            Changed(); Notify(item.name + " equipped."); return true;
        }
        public bool CanClaimDaily { get { return Progress.dailyDate != DateTime.Today.ToString("yyyy-MM-dd"); } }
        public DailyDefinition NextDaily { get { return Data.daily[Progress.dailyDay % Data.daily.Length]; } }
        public double DailyAmount(DailyDefinition reward)
        {
            return reward.amount * (reward.multiplier ? reward.type == 0 ? Income : reward.type == 1 ? TrainingGain : 1 : 1);
        }
        public string DailyLabel(DailyDefinition reward)
        {
            if (reward.type == 0) return "$ " + EggHud.Number(DailyAmount(reward));
            if (reward.type == 1) return "+ " + EggHud.Number(DailyAmount(reward)) + " Speed";
            PetDefinition pet = Data.Pet(reward.petId); return pet == null ? "Pet" : pet.name;
        }
        public bool ClaimDaily()
        {
            if (!CanClaimDaily) { Notify("Today's reward has already been claimed."); return false; }
            DailyDefinition reward = NextDaily;
            if (reward.type == 0)
            {
                Progress.coins += DailyAmount(reward);
                PlayEffect(collectCoin);
            }
            if (reward.type == 1) Progress.speedPower += DailyAmount(reward);
            if (reward.type == 3 && Data.Pet(reward.petId) != null) GrantPet(reward.petId, reward.tier);
            Progress.dailyDay = (Progress.dailyDay + 1) % Data.daily.Length;
            Progress.dailyDate = DateTime.Today.ToString("yyyy-MM-dd"); Notify("Daily reward claimed!"); Changed(); return true;
        }
        private void GrantPet(string id, int tier)
        {
            Progress.items.Add(new OwnedItem(id, tier) { state = ItemState.StoredPet });
            if (!Progress.discovered.Contains(id)) Progress.discovered.Add(id);
        }
    }
}
