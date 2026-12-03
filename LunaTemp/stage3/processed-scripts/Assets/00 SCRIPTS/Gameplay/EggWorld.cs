using System.Collections.Generic;
using UnityEngine;

namespace Saeeh
{
    [System.Serializable] public class EggZoneLayout
    {
        public Vector3 center, guardianHome;
        public Vector3[] nests;
        public Transform[] spawnPoints;
        [System.NonSerialized] public Vector3[] nestScales;
        public Transform guardian;
        public BoxCollider volume;
        public GameObject sleepEffect, warningEffect;
        public Renderer warningBody;
        public TMPro.TextMeshPro recommendedSpeed, recommendedCaption;
        public Animator animator;
    }
    public class EggWorld : MonoBehaviour
    {
        public EggGameData catalog;
        [SerializeField] private TMPro.TextMeshPro labelPrefab;
        [SerializeField] private EggWorldInfo eggInfoPrefab;
        [SerializeField] private PetIncomePopup incomePopupPrefab;
        [SerializeField] private float penSurfaceY = 0.04104678f;
        [SerializeField] private GameObject penPetInfo;
        [SerializeField] private WorldBillboard labelView, penInfoView;
        [SerializeField] private OriginalMapBindings mapBindings;
        [SerializeField] private MeshRenderer tutorialDirection;
        [SerializeField] private SpriteRenderer tutorialMarker;
        [SerializeField] private Vector3 tutorialSafePoint = new Vector3(0f, 0f, 24.61f);
        internal Vector3 TutorialSafePoint => tutorialSafePoint;
        internal void GuideTo(Vector3 destination, ModelView egg = null, float markerHeight = 2.5f)
        {
            tutorialMarker.enabled = true;
            var marker = tutorialMarker.transform;
            marker.rotation = Session.GameplayCamera.transform.rotation;
            float height = markerHeight;
            if (egg)
            {
                float top = destination.y;
                foreach (var mesh in egg.meshes)
                    if (mesh && mesh.enabled) top = Mathf.Max(top, mesh.bounds.max.y);
                height = top + 0.35f - tutorialMarker.sprite.bounds.min.y * marker.lossyScale.y;
            }
            marker.position = new Vector3(destination.x, height + 0.25f * Mathf.Sin(2f * Time.time), destination.z);
            Vector3 start = Session.player.transform.position;
            // Keep the strip on the ground plane, including when the player jumps.
            start.y = 0.075f;
            destination.y = start.y;
            Vector3 direction = destination - start;
            float length = direction.magnitude;
            tutorialDirection.enabled = length > 0.2f;
            if (!tutorialDirection.enabled) return;
            Transform strip = tutorialDirection.transform;
            strip.SetPositionAndRotation((start + destination) * 0.5f,
                Quaternion.LookRotation(Vector3.up, Vector3.Cross(Vector3.up, direction)));
            strip.localScale = new Vector3(length, 1.3f, 1f);
        }
        internal void HideDirection()
        {
            tutorialDirection.enabled = false;
            tutorialMarker.enabled = false;
        }
        internal OriginalMapBindings MapBindings => mapBindings;
        [SerializeField] private EggActor[] rivalActors;
        [SerializeField] private ModelView[] residentViews;
        public Transform[] rivalPens;
        [SerializeField] private GameObject[] residentPets;
        public const string LargePenPetId = "pet_config_72";
        internal const float ReadyEggScale = 2.5f;
        public const string LavaDragonId = "pet_config_48";
        private static readonly string[] PenSpecies =
            { "pet_config_1", "pet_config_10", "pet_config_6", "pet_config_9", LargePenPetId };
        private static readonly int[] PenPetTiers = { 1, 1, 2, 2, 3 };
        public Transform environmentRoot, dynamicRoot, penRoot;
        public Vector3 treadmillPosition = new Vector3(-8, 0, -7);
        public Vector3 penPosition = new Vector3(7, 0, -8);
        public Vector3 playerSpawn = new Vector3(0, 0.1f, -4);
        public float safeBoundaryZ;
        public EggZoneLayout[] originalZones;
        public GameObject nightWall;
        public readonly List<WorldEgg> eggs = new List<WorldEgg>();
        public readonly List<EggActor> actors = new List<EggActor>();
        public readonly List<EggGuardian> guardians = new List<EggGuardian>();
        public GameController Session { get; private set; }
        public int PlayerZoneIndex { get; private set; } = -1;
        private Bounds[] zoneBounds;
        private double displayedSpeedPower = -1;
        internal bool ContainsEggPosition(int index, [Bridge.Ref] Vector3 position)
        {
            Bounds bounds = zoneBounds[index];
            return position.x >= bounds.min.x && position.x <= bounds.max.x
                && position.z >= bounds.min.z && position.z <= bounds.max.z;
        }
        private void Update()
        {
            if (zoneBounds == null || Session == null) return;
            double power = Session.Progress.speedPower;
            if (power != displayedSpeedPower && originalZones != null)
            {
                displayedSpeedPower = power;
                for (int i = 0; i < originalZones.Length; i++)
                {
                    var layout = originalZones[i];
                    if (!layout.recommendedSpeed) continue;
                    Color color = power >= catalog.Balance.zones[i].requiredSpeed ? Color.green : new Color(1f, 0.2f, 0.2f);
                    layout.recommendedSpeed.color = color;
                    layout.recommendedCaption.color = color;
                }
            }
            if (Session.player.IsSafe) { PlayerZoneIndex = -1; return; }
            Vector3 p = Session.player.transform.position;
            for (int i = 0; i < zoneBounds.Length; i++)
            {
                Bounds b = zoneBounds[i];
                if (p.z < b.min.z || p.z > b.max.z || p.x < b.min.x || p.x > b.max.x) continue;
                PlayerZoneIndex = i;
                break;
            }
        }
        public static Vector3 ZoneCenter(int index) { return new Vector3(0, 0, 13 + index * 24); }
        public Vector3 Center(int index) { return originalZones != null && index < originalZones.Length ? originalZones[index].center : ZoneCenter(index); }
        public Vector3 Nest(int index, int slot) { return originalZones != null && index < originalZones.Length ? originalZones[index].nests[slot] : EggPosition(index, slot); }
        public int NestCount(int index) { return originalZones != null && index < originalZones.Length ? originalZones[index].nests.Length : 4; }
        public int TotalNests { get { int count = 0; for (int i = 0; i < catalog.Balance.zones.Length; i++) count += NestCount(i); return count; } }
        public static Color ZoneColor(int index) { return Color.HSVToRGB(Mathf.Repeat(0.29f + index * 0.115f, 1), 0.45f, 0.75f); }
        public void Initialize(GameController session)
        {
            Session = session;
            if (environmentRoot == null) BuildEnvironment();
            dynamicRoot = new GameObject("Live gameplay").transform; dynamicRoot.SetParent(transform);
            penRoot = new GameObject("Incubating eggs and pets").transform; penRoot.SetParent(dynamicRoot);
            session.player.Initialize(session, false); actors.Add(session.player);
            if (rivalPens != null)
                for (int i = 0; i < rivalPens.Length; i++)
                {
                    if (!rivalPens[i]) continue;
                    InitializePenPets(rivalPens[i].position + Vector3.back * 2.72f, i);
                    var rival = rivalActors[i];
                    rival.transform.SetParent(dynamicRoot);
                    rival.transform.position = rivalPens[i].position + Vector3.up * 0.15f;
                    rival.botIndex = i;
                    rival.Initialize(session, true);
                    actors.Add(rival);
                }
            zoneBounds = new Bounds[catalog.Balance.zones.Length];
            if (originalZones != null)
                foreach (var layout in originalZones)
                    if (layout.spawnPoints != null)
                        layout.nestScales = System.Array.ConvertAll(layout.spawnPoints, point => point.parent.localScale);
            for (int i = 0; i < catalog.Balance.zones.Length; i++)
            {
                bool original = originalZones != null && i < originalZones.Length && originalZones[i].guardian != null;
                var zoneVolume = original ? originalZones[i].volume : null;
                if (original && originalZones[i].recommendedSpeed)
                    originalZones[i].recommendedSpeed.text = EggHud.Number(catalog.Balance.zones[i].requiredSpeed);
                zoneBounds[i] = zoneVolume ? zoneVolume.bounds : new Bounds(Center(i), new Vector3(40, 10, 24));
                var go = original ? originalZones[i].guardian.gameObject : new GameObject("Guardian - " + catalog.Balance.zones[i].name);
                if (!original) { go.transform.SetParent(dynamicRoot); go.transform.position = Center(i) + new Vector3(0, 0, 7); }
                var guardian = go.AddComponent<EggGuardian>(); guardian.Initialize(this, i, original ? originalZones[i] : null); guardians.Add(guardian);
            }
            NewDay(false); RefreshPen();
            if (originalZones != null && originalZones.Length > 0) mapBindings.Initialize(session);
        }
        public static string ResidentSpecies(int penIndex, int slot, out int tier)
        {
            int species = (penIndex + 1 + slot * 2) % PenSpecies.Length;
            tier = PenPetTiers[species];
            return PenSpecies[species] == LargePenPetId && slot == 0 ? LavaDragonId : PenSpecies[species];
        }
        private void InitializePenPets([Bridge.Ref] Vector3 center, int penIndex)
        {
            for (int slot = 0; slot < 2; slot++)
            {
                int index = penIndex * 2 + slot;
                if (residentPets == null || index >= residentPets.Length || !residentPets[index]) continue;
                var pet = residentViews[index];
                string id = ResidentSpecies(penIndex, slot, out int tier);
                ConfigurePenPet(pet, id, tier, slot, pet.transform.position, center);
            }
        }
        private PetWanderAgent CreatePenPet(string id, int tier, int index, [Bridge.Ref] Vector3 position, [Bridge.Ref] Vector3 center, Transform parent)
        {
            var prefab = catalog.PetView(id, false);
            if (!prefab) return null;
            var pet = Instantiate(prefab);
            pet.transform.SetParent(parent, true);
            pet.transform.localScale *= catalog.Balance.Tier(tier).petScale;
            pet.transform.position = position;
            return ConfigurePenPet(pet, id, tier, index, position, center);
        }
        private PetWanderAgent ConfigurePenPet(ModelView pet, string id, int tier, int index, [Bridge.Ref] Vector3 position, [Bridge.Ref] Vector3 center)
        {
            var parent = pet.transform.parent;
            var tierData = catalog.Balance.Tier(tier);
            pet.DisablePhysics();
            var art = System.Array.Find(catalog.art, entry => entry.id == id);
            Vector2 extent = art.verticalExtent * Mathf.Abs(pet.transform.lossyScale.y);
            pet.transform.position = position - Vector3.up * extent.x;
            var wander = pet.gameObject.AddComponent<PetWanderAgent>();
            wander.Configure(parent.InverseTransformPoint(center), new Vector2(18.5f, 20.5f), 1.1f + index * 0.03f, pet.animator);
            if (!penPetInfo) return wander;
            var info = Instantiate(penInfoView, parent, false);
            float labelHeight = parent == penRoot ? 0.5f : 0.08f;
            info.transform.position = pet.transform.position + Vector3.up * (extent.y + labelHeight);
            info.transform.SetParent(pet.transform, true);
            info.Initialize(Session.GameplayCamera);
            wander.IncomeAnchor = info.transform;
            var definition = catalog.Balance.Pet(id);
            info.text.text = eggInfoPrefab.RarityName(definition.name, definition.rarity) +
                "\n<size=140%><color=#1AFF33>$" + EggHud.Number(definition.income * tierData.incomeMultiplier) + "/s</color></size>";
            var star = info.star;
            for (int i = 0; i < tier; i++)
            {
                var instance = i == 0 ? star : Instantiate(star, star.transform.parent, false);
                instance.transform.localPosition = Vector3.right * ((i - (tier - 1) * 0.5f) * 0.8f);
                instance.gameObject.SetActive(true);
            }
            return wander;
        }
        public void BuildEnvironment()
        {
            environmentRoot = new GameObject("Map - safe base and zones").transform; environmentRoot.SetParent(transform);
            Box("Safe base", new Vector3(0, -0.3f, -9), new Vector3(30, 0.6f, 22), new Color(0.13f, 0.28f, 0.36f), environmentRoot);
            Box("Safe boundary", new Vector3(0, 0.025f, 0), new Vector3(30, 0.05f, 0.3f), new Color(0.2f, 1f, 0.8f), environmentRoot, false);
            Label("SAFE ZONE", new Vector3(0, 0.2f, -1.5f), 0.65f, environmentRoot);
            Box("Pet pen", penPosition + new Vector3(0, 0.02f, 0), new Vector3(10, 0.08f, 12), new Color(0.35f, 0.58f, 0.38f), environmentRoot, false);
            for (int i = 0; i < 7; i++)
            {
                Box("Fence", penPosition + new Vector3(5, 0.5f, -6 + i * 2), new Vector3(0.15f, 1, 0.15f), Color.white, environmentRoot);
                Box("Fence", penPosition + new Vector3(-5, 0.5f, -6 + i * 2), new Vector3(0.15f, 1, 0.15f), Color.white, environmentRoot);
            }
            Label("YOUR NEST", penPosition + new Vector3(0, 2.7f, -5), 0.55f, environmentRoot);
            if (catalog.treadmillModel != null) Visual(catalog.treadmillView, treadmillPosition, 2, environmentRoot);
            else Box("Treadmill", treadmillPosition + Vector3.up * 0.2f, new Vector3(3, 0.4f, 4), Color.gray, environmentRoot);
            Label("TRAIN SPEED", treadmillPosition + new Vector3(0, 2.5f, 0), 0.5f, environmentRoot);
            Label("SELL / FUSE / UPGRADES\nUse the menu at home", new Vector3(-8, 2, -14), 0.38f, environmentRoot);
            for (int i = 0; i < catalog.Balance.zones.Length; i++)
            {
                Vector3 center = ZoneCenter(i); Color color = ZoneColor(i);
                Box(catalog.Balance.zones[i].name, center + Vector3.down * 0.3f, new Vector3(30, 0.6f, 24), color, environmentRoot);
                Box("Path", center + new Vector3(0, 0.01f, 0), new Vector3(4, 0.025f, 24), Color.Lerp(color, Color.white, 0.3f), environmentRoot, false);
                Label(catalog.Balance.zones[i].name + "\nSpeed " + EggHud.Number(catalog.Balance.zones[i].requiredSpeed), center + new Vector3(0, 4, -10), 0.5f, environmentRoot);
                for (int n = 0; n < 4; n++)
                {
                    Vector3 p = EggPosition(i, n);
                    if (catalog.nestModel != null) Visual(catalog.nestView, p, 0.6f, environmentRoot);
                    else Box("Nest", p, new Vector3(2, 0.15f, 2), new Color(0.55f, 0.35f, 0.18f), environmentRoot, false);
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    Box("Boundary", center + new Vector3(side * 15, 0.6f, 0), new Vector3(0.6f, 1.2f, 24), Color.Lerp(color, Color.black, 0.3f), environmentRoot);
                    for (int n = 0; n < 3; n++)
                    {
                        Vector3 p = center + new Vector3(side * 12.5f, 0, -8 + n * 8);
                        Box("Tree trunk", p + Vector3.up, new Vector3(0.4f, 2, 0.4f), new Color(0.38f, 0.24f, 0.16f), environmentRoot);
                        Sphere("Tree crown", p + Vector3.up * 2.8f, new Vector3(2.4f, 3, 2.4f), Color.Lerp(color, Color.green, 0.2f), environmentRoot);
                    }
                }
            }
        }
        public static Vector3 EggPosition(int zone, int slot) { return ZoneCenter(zone) + new Vector3(slot % 2 == 0 ? -6 : 6, 0.35f, slot < 2 ? -5 : 3); }
        public void NewDay(bool bonus)
        {
            foreach (WorldEgg egg in new List<WorldEgg>(eggs)) if (egg != null && egg.carrier == null) RemoveEgg(egg);
            for (int z = 0; z < catalog.Balance.zones.Length; z++)
                for (int n = 0; n < NestCount(z); n++) SpawnEgg(z, Nest(z, n), null, 0, n);
            if (bonus)
            {
                int reached = 0;
                for (int z = 0; z < catalog.Balance.zones.Length; z++) if (Session.Progress.speedPower >= catalog.Balance.zones[z].requiredSpeed) reached = z;
                int zone = Mathf.Min(catalog.Balance.zones.Length - 1, reached + Random.Range(0, 3));
                string[] pool = catalog.Balance.zones[zone].petIds;
                SpawnEgg(zone, Nest(zone, 0) + Vector3.forward * 2, pool[pool.Length - 1], 5);
            }
        }
        public void BeginNight()
        {
            foreach (EggActor actor in actors)
            {
                if (actor.HeldEgg != null) actor.Drop();
                actor.Teleport(actor.isBot ? rivalPens[actor.botIndex].position + Vector3.up * 0.15f : playerSpawn + Vector3.back);
            }
            foreach (WorldEgg egg in new List<WorldEgg>(eggs)) if (egg != null) RemoveEgg(egg);
            foreach (EggGuardian guardian in guardians) guardian.ReturnHome();
        }
        public WorldEgg SpawnEgg(int zone, [Bridge.Ref] Vector3 position, string petId, int tier, int nestSlot = -1)
        {
            ZoneDefinition definition = catalog.Balance.zones[zone];
            if (string.IsNullOrEmpty(petId))
            {
                float total = 0; foreach (string id in definition.petIds) total += catalog.Balance.Pet(id).weight;
                float roll = Random.value * total; petId = definition.petIds[0];
                foreach (string id in definition.petIds) { roll -= catalog.Balance.Pet(id).weight; if (roll <= 0) { petId = id; break; } }
            }
            if (tier == 0)
            {
                float total = 0; foreach (TierDefinition t in catalog.Balance.tiers) total += t.weight;
                float roll = Random.value * total; tier = 1;
                foreach (TierDefinition t in catalog.Balance.tiers) { roll -= t.weight; if (roll <= 0) { tier = t.tier; break; } }
            }
            var layout = originalZones != null && zone < originalZones.Length ? originalZones[zone] : null;
            if (nestSlot >= 0 && layout?.spawnPoints != null && nestSlot < layout.spawnPoints.Length)
            {
                var point = layout.spawnPoints[nestSlot];
                point.parent.localScale = layout.nestScales[nestSlot] * (1.4f * catalog.Balance.Tier(tier).eggScale);
                position = point.position;
            }
            var go = new GameObject("Egg - " + catalog.Balance.Pet(petId).name); go.transform.SetParent(dynamicRoot); go.transform.position = position;
            WorldEgg egg = go.AddComponent<WorldEgg>(); egg.world = this; egg.petId = petId; egg.tier = tier; egg.zone = zone; egg.origin = position;
            egg.model = CreateEggVisual(petId, tier, go.transform);
            eggs.Add(egg); return egg;
        }
        public void RemoveEgg(WorldEgg egg) { eggs.Remove(egg); if (egg != null) Destroy(egg.gameObject); }
        internal bool CanBotTake(WorldEgg candidate)
        {
            if (!candidate || candidate.carrier || candidate.returning) return false;
            int reserve = candidate.zone == 0 ? 2 : 1;
            foreach (WorldEgg other in eggs)
            {
                if (!other || other == candidate || other.zone != candidate.zone || other.carrier || other.returning) continue;
                if (ContainsEggPosition(other.zone, other.transform.position) && --reserve == 0) return true;
            }
            return false;
        }
        public WorldEgg NearestEgg([Bridge.Ref] Vector3 p, float range, int zone = -1)
        {
            WorldEgg best = null;
            foreach (WorldEgg egg in eggs)
                if (egg != null && (zone < 0 || egg.zone == zone) && !egg.returning && egg.carrier == null) { float distance = Vector3.Distance(p, egg.transform.position); if (distance < range) { range = distance; best = egg; } }
            return best;
        }
        private readonly List<PenItemDisplay> incubators = new List<PenItemDisplay>();
        internal PenItemDisplay TutorialIncubator => incubators.Find(egg => egg.item.tutorialEgg);
        private readonly Dictionary<OwnedItem, PetWanderAgent> penPets = new Dictionary<OwnedItem, PetWanderAgent>();

        internal PenItemDisplay ReadyEggNearby([Bridge.Ref] Vector3 position)
        {
            PenItemDisplay closest = null;
            float distance = 3f;
            foreach (var egg in incubators)
            {
                float d = Vector3.Distance(position, egg.transform.position);
                if (d < distance && egg.Ready) { distance = d; closest = egg; }
            }
            return closest;
        }
        public bool HatchNearby([Bridge.Ref] Vector3 position)
        {
            var egg = ReadyEggNearby(position);
            return egg && egg.BeginHatch();
        }
        private bool playedHatchFireworks;
        public void RevealPet(OwnedItem item)
        {
            PetWanderAgent pet;
            bool fly = item.state == ItemState.StoredPet;
            if (fly)
                pet = CreatePenPet(item.petId, item.tier, 0, new Vector3(item.placementX, penSurfaceY, item.placementZ), penPosition, penRoot);
            else if (!penPets.TryGetValue(item, out pet)) return;
            if (!pet) return;
            pet.Reveal(fly ? Session.player : null);
            if (!playedHatchFireworks && catalog.firstHatchFireworks)
            {
                playedHatchFireworks = true;
                var fireworks = Instantiate(catalog.firstHatchFireworks, pet.transform.position, Quaternion.identity);
                Destroy(fireworks, 1.5f);
            }
        }
        public void RefreshPen()
        {
            if (Session == null || penRoot == null) return;
            for (int i = incubators.Count - 1; i >= 0; i--)
            {
                var egg = incubators[i];
                if (egg.item.state == ItemState.Incubating && Session.Progress.items.Contains(egg.item)) continue;
                Destroy(egg.gameObject);
                incubators.RemoveAt(i);
            }
            foreach (var key in new List<OwnedItem>(penPets.Keys))
            {
                if (key.state == ItemState.EquippedPet && Session.Progress.items.Contains(key)) continue;
                Destroy(penPets[key].gameObject);
                penPets.Remove(key);
            }
            int slot = 0;
            foreach (OwnedItem item in Session.Progress.items)
            {
                if (item.state != ItemState.Incubating && item.state != ItemState.EquippedPet) continue;
                Vector3 pos = penPosition + new Vector3(-3 + slot % 4 * 2, 0.15f, -4 + slot / 4 * 2);
                slot++;
                if (item.hasPlacement) pos = new Vector3(item.placementX, penSurfaceY, item.placementZ);
                pos.y = penSurfaceY;
                if (item.state == ItemState.EquippedPet)
                {
                    if (!penPets.ContainsKey(item))
                    {
                        var pet = CreatePenPet(item.petId, item.tier, slot - 1, pos, penPosition, penRoot);
                        if (pet)
                        {
                            penPets.Add(item, pet);
                            double income = Session.ItemIncome(item);
                            if (incomePopupPrefab && pet.IncomeAnchor && income > 0)
                            {
                                var popup = Instantiate(incomePopupPrefab, penRoot, false);
                                popup.Initialize(pet.transform, pet.IncomeAnchor, Session.GameplayCamera, income);
                            }
                        }
                    }
                    continue;
                }
                if (incubators.Exists(egg => egg.item == item)) continue;
                GameObject root = new GameObject("Owned " + item.uid); root.transform.SetParent(penRoot); root.transform.position = pos;
                var pivot = new GameObject("Egg visual").transform;
                pivot.SetParent(root.transform, false);
                var model = CreateEggVisual(item.petId, item.tier, pivot);
                var label = Instantiate(eggInfoPrefab, root.transform, false);
                var display = root.AddComponent<PenItemDisplay>();
                display.Initialize(Session, item, model, label);
                incubators.Add(display);
            }
        }
        internal ModelView CreateEggVisual(string petId, int tier, Transform parent)
        {
            var prefab = catalog.PetView(petId, true);
            var model = Instantiate(prefab ? prefab : catalog.sphere, parent, false);
            model.transform.SetParent(parent, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = (prefab ? prefab.transform.localScale : new Vector3(.75f, 1, .75f)) * catalog.Balance.Tier(tier).eggScale;
            model.DisablePhysics();
            float bottom = float.PositiveInfinity;
            foreach (var mesh in model.meshes)
                if (mesh is MeshRenderer || mesh is SkinnedMeshRenderer) bottom = Mathf.Min(bottom, mesh.bounds.min.y);
            if (!float.IsPositiveInfinity(bottom)) model.transform.position += Vector3.up * (parent.position.y - bottom);
            if (catalog.Balance.Pet(petId).rarity >= 4 && catalog.rareEggEffect)
                Instantiate(catalog.rareEggEffect, model.transform, false).transform.localPosition = Vector3.up;
            return model;
        }

        internal ModelView Visual(ModelView prefab, [Bridge.Ref] Vector3 position, float height, Transform parent)
        {
            ModelView instance = Instantiate(prefab ? prefab : catalog.sphere, parent);
            instance.transform.SetParent(parent); instance.transform.position = position; instance.transform.rotation = Quaternion.identity;
            instance.DisablePhysics();
            Renderer[] renderers = System.Array.FindAll(instance.meshes, r => r.gameObject.activeInHierarchy);
            if (renderers.Length > 0)
            {
                Bounds bounds = renderers[0].bounds;
                foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);
                if (bounds.size.y > 0.001f) instance.transform.localScale *= height / bounds.size.y;
                bounds = renderers[0].bounds; foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);
                instance.transform.position += new Vector3(position.x - bounds.center.x, position.y - bounds.min.y, position.z - bounds.center.z);
            }
            return instance;
        }
        private GameObject Box(string name, [Bridge.Ref] Vector3 p, [Bridge.Ref] Vector3 scale, [Bridge.Ref] Color color, Transform parent, bool solid = true)
        { return Shape(PrimitiveType.Cube, name, p, scale, color, parent, solid); }
        private GameObject Sphere(string name, [Bridge.Ref] Vector3 p, [Bridge.Ref] Vector3 scale, [Bridge.Ref] Color color, Transform parent)
        { return Shape(PrimitiveType.Sphere, name, p, scale, color, parent, false); }
        private GameObject Shape(PrimitiveType primitive, string name, [Bridge.Ref] Vector3 p, [Bridge.Ref] Vector3 scale, [Bridge.Ref] Color color, Transform parent, bool solid)
        {
            ModelView shape = Instantiate(primitive == PrimitiveType.Cube ? catalog.cube : catalog.sphere);
            GameObject obj = shape.gameObject; obj.name = name; obj.transform.SetParent(parent); obj.transform.position = p; obj.transform.localScale = scale;
            shape.colliders[0].enabled = solid;
            Material material = new Material(shape.meshes[0].sharedMaterial); material.color = color; material.SetFloat("_Glossiness", 0.1f); shape.meshes[0].sharedMaterial = material;
            return obj;
        }
        public TMPro.TextMeshPro Label(string text, [Bridge.Ref] Vector3 p, float size, Transform parent)
        {
            var view = Instantiate(labelView, p, Quaternion.identity);
            view.Initialize(Session.GameplayCamera);
            var label = view.text;
            label.name = "Label";
            label.transform.SetParent(parent, true);
            label.fontSize = size * 7.68f;
            label.text = text;
            return label;
        }
    }
    public class WorldEgg : MonoBehaviour
    {
        public EggWorld world;
        public string petId;
        public int tier, zone;
        public Vector3 origin;
        public EggActor carrier;
        public bool returning;
        public ModelView model;
    }
    public class PenItemDisplay : MonoBehaviour
    {
        public OwnedItem item;
        public ModelView model;
        private GameController session;
        private EggWorldInfo label;
        private Transform pivot;
        private float placedAt, readyAt = -1f, hatchAt = -1f;
        private int lastBeat = -1, lastSecond = -1;
        private float modelHeight;
        private readonly List<Material> flashMaterials = new List<Material>();
        private float lastFlash;

        private void SetFlash(float blend)
        {
            if (blend == lastFlash) return;
            lastFlash = blend;
            if (flashMaterials.Count == 0)
            {
                foreach (var mesh in model.meshes)
                {
                    if (!(mesh is MeshRenderer || mesh is SkinnedMeshRenderer)) continue;
                    foreach (var material in mesh.materials)
                    {
                        if (!material) continue;
                        flashMaterials.Add(material);
                    }
                }
            }
            for (int i = 0; i < flashMaterials.Count; i++)
                flashMaterials[i].SetFloat("_EggFlash", blend);
        }

        private void OnDestroy()
        {
            foreach (var material in flashMaterials) Destroy(material);
        }
        public bool Ready => hatchAt < 0f && item.elapsed >= session.HatchDuration(item);
        public void Initialize(GameController game, OwnedItem egg, ModelView view, EggWorldInfo caption)
        {
            session = game; item = egg; model = view; label = caption;
            pivot = view.transform.parent;
            placedAt = Time.time;
            label.SetRarity(game.Data.Pet(egg.petId).rarity);
            foreach (var mesh in model.meshes)
                if (mesh && mesh.enabled) modelHeight = Mathf.Max(modelHeight, mesh.bounds.max.y - transform.position.y);
            Update();
        }
        public bool BeginHatch()
        {
            if (!Ready) return false;
            hatchAt = Time.time;
            return true;
        }
        private void Update()
        {
            if (item.state != ItemState.Incubating) return;
            float duration = session.HatchDuration(item);
            float scale = Mathf.Lerp(1f, EggWorld.ReadyEggScale, item.elapsed / duration);
            float angle = 0f;
            float flashBlend = 0f;
            if (hatchAt >= 0f)
            {
                float t = Time.time - hatchAt;
                if (t >= 1.58f) { session.Hatch(item); return; }
                int beat = Mathf.Min(2, Mathf.FloorToInt(t / 0.61f));
                if (beat != lastBeat) { lastBeat = beat; session.PlayEffect(session.crackEgg); }
                float phase = t - beat * 0.61f;
                if (phase < 0.36f)
                {
                    angle = ShakeAngle(phase % 0.12f, 12f);
                    if (phase % 0.12f < 0.03f) flashBlend = 1f;
                }
            }
            else if (Ready)
            {
                if (readyAt < 0f) readyAt = Time.time + Random.Range(0f, 3f);
                float phase = Mathf.Max(0f, Time.time - readyAt) % 3.71f;
                if (phase < 0.12f) angle = ShakeAngle(phase, 6f);
                float pulse = Mathf.Min(Mathf.Clamp01((phase - 0.12f) / 0.09f), Mathf.Clamp01((0.71f - phase) / 0.09f));
                scale *= 1f + 0.2f * Mathf.SmoothStep(0f, 1f, pulse);
                if (phase >= 0.12f && phase < 0.62f)
                    flashBlend = phase < 0.20f ? Mathf.SmoothStep(0f, 1f, (phase - 0.12f) / 0.08f)
                        : Mathf.SmoothStep(1f, 0f, (phase - 0.20f) / 0.42f);
            }
            SetFlash(flashBlend);
            float fall = Mathf.Clamp01((Time.time - placedAt) / 0.35f);
            pivot.localPosition = Vector3.up * (1.2f * (1f - fall * fall));
            pivot.localScale = Vector3.one * scale;
            pivot.localRotation = Quaternion.Euler(0f, 0f, angle);
            label.transform.position = pivot.position + Vector3.up * (modelHeight * scale + 0.35f);
            int seconds = Mathf.Max(0, Mathf.CeilToInt(duration - item.elapsed));
            if (lastSecond == seconds) return;
            lastSecond = seconds;
            label.SetRemaining(seconds);
        }
        private static float ShakeAngle(float phase, float peak)
        {
            if (phase < 0.03f) return Mathf.SmoothStep(0f, peak, phase / 0.03f);
            if (phase < 0.09f) return Mathf.SmoothStep(peak, -peak, (phase - 0.03f) / 0.06f);
            return Mathf.SmoothStep(-peak, 0f, (phase - 0.09f) / 0.03f);
        }

        private void LateUpdate() { label.transform.rotation = session.GameplayCamera.transform.rotation; }
    }
}
