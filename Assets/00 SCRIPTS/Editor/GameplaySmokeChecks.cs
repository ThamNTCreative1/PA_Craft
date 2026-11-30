using System;
using System.Collections.Generic;
using Saeeh;
using UnityEngine;

public static class GameplaySmokeChecks
{
    public static string Run()
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Run in Play Mode.");
        GameController s = UnityEngine.Object.FindFirstObjectByType<GameController>();
        string snapshot = JsonUtility.ToJson(s.Progress);
        var passed = new List<string>();
        Action<bool, string> check = (ok, name) => { if (!ok) throw new Exception("FAILED: " + name); passed.Add(name); };
        try
        {
            check(s.Data.pets.Length == 87 && s.Data.zones.Length == 3, "pet and playable zone counts");
            check(s.Data.zones[0].name == "Green Hill" && s.Data.zones[1].name == "Ancient Forest" && s.Data.zones[2].name == "Sandy Dunes", "zone order");
            check(s.Data.tiers[0].name == "Normal" && s.Data.tiers[4].name == "Titan", "tier order");
            check(Math.Abs(s.Data.Speed(45) - 6) < 0.001f && Math.Abs(s.Data.Speed(22.5) - 5.5f) < 0.001f, "speed interpolation");
            s.Progress.items.Clear(); s.Progress.baseLevel = 0; s.Progress.coins = 25;
            check(!s.Spend(26) && s.Progress.coins == 25, "reject unaffordable purchase");
            s.Progress.treadmill = 0;
            check(s.UpgradeTreadmill() && s.Progress.treadmill == 1 && s.Progress.coins == 25, "original free first treadmill upgrade");
            var egg = new OwnedItem("pet_config_1", 1) { state = ItemState.StoredEgg };
            s.Progress.items.Add(egg);
            check(s.Place(egg), "place secured egg");
            check(!s.Hatch(egg), "reject premature hatch");
            egg.elapsed = s.HatchDuration(egg);
            check(s.Hatch(egg) && egg.state == ItemState.EquippedPet && s.Income > 0, "hatch and passive income");
            while (s.Occupied < s.Capacity) s.Progress.items.Add(new OwnedItem("pet_config_1", 1) { state = ItemState.EquippedPet });
            var overflow = new OwnedItem("pet_config_1", 1) { state = ItemState.StoredEgg }; s.Progress.items.Add(overflow);
            check(s.Place(overflow), "full pen still allows incubation"); overflow.elapsed = s.HatchDuration(overflow);
            check(s.Hatch(overflow) && overflow.state == ItemState.StoredPet, "full pen sends hatched pet to inventory");
            s.Progress.items.Clear();
            var trio = new List<OwnedItem>();
            for (int i = 0; i < 3; i++) { var pet = new OwnedItem("pet_config_1", 1) { state = ItemState.StoredPet }; trio.Add(pet); s.Progress.items.Add(pet); }
            s.Progress.coins = 199;
            check(!s.Fuse(trio) && s.Progress.items.Count == 3, "failed fusion keeps ingredients");
            s.Progress.coins = 200;
            check(s.Fuse(trio) && s.Progress.items.Count == 1 && s.Progress.items[0].state == ItemState.StoredEgg && s.Progress.coins == 0, "atomic fusion produces egg");
            var invalid = new List<OwnedItem> { trio[0], trio[0], trio[0] };
            check(!s.Fuse(invalid), "reject duplicate fusion ingredients");
            s.Progress.claimedPets.Clear();
            if (!s.Progress.discovered.Contains("pet_config_1")) s.Progress.discovered.Add("pet_config_1");
            double before = s.Progress.speedPower;
            check(s.ClaimPetReward("pet_config_1") && s.Progress.speedPower == before + 420, "original collection speed reward");
            check(!s.ClaimPetReward("pet_config_1"), "collection reward is single claim");
            s.Progress.dailyDate = ""; s.Progress.dailyDay = 0;
            check(s.ClaimDaily() && !s.ClaimDaily(), "daily reward cannot double claim");
            s.Progress.coins = 10000;
            check(s.UpgradeBase() && s.Capacity == 6 && s.Progress.coins == 0, "original base upgrade cost and capacity");
            s.SetNight(true); check(s.world.eggs.Count == 0 && s.player.IsSafe, "night clears eggs and returns player");
            s.SetNight(false); check(s.world.eggs.Count == s.world.TotalNests + 1, "new day respawns eggs plus bonus");
            Vector3 stealPosition = s.world.Nest(0, 0);
            WorldEgg stolen = s.world.SpawnEgg(0, stealPosition, "pet_config_1", 1);
            s.player.Teleport(stealPosition);
            check(s.player.PickUp(stolen) && stolen.carrier == s.player, "carry ownership transfer");
            s.player.Hit(Vector3.back, 10);
            check(s.player.HeldEgg == null && stolen.carrier == null && s.player.StunRemaining > 0, "hit drops egg and stuns carrier");
            return passed.Count + " checks passed: " + string.Join(", ", passed.ToArray());
        }
        finally
        {
            JsonUtility.FromJsonOverwrite(snapshot, s.Progress);
            s.player.Teleport(s.world.playerSpawn);
            s.Changed();
        }
    }
}
