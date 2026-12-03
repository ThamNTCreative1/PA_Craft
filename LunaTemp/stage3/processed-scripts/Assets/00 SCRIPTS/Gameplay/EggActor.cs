using UnityEngine;

namespace Saeeh
{
    [RequireComponent(typeof(CharacterController))]
    public class EggActor : MonoBehaviour
    {
        private const float Gravity = -28f;
        private const float JumpHeight = 1.35f;
        public bool isBot;
        public int botIndex;
        public WorldEgg HeldEgg { get; private set; }
        public float StunRemaining { get; private set; }
        public float HoldProgress { get; private set; }
        public float Speed { get { return session.Data.Speed(isBot ? botPower : session.Progress.speedPower) / (HeldEgg == null ? 1 : Mathf.Max(1, session.Data.Tier(HeldEgg.tier).carryPenalty)); } }
        private GameController session;
        [SerializeField] private CharacterController motor;
        [SerializeField] private ParticleSystem footstepDust, landingDust;
        private float airTime, footstepTimer;
        internal Bounds MovementBounds => new Bounds(
            transform.TransformPoint(motor.center),
            Vector3.Scale(new Vector3(2f * motor.radius, motor.height, 2f * motor.radius), transform.lossyScale));
        private AudioSource footsteps;
        private Transform body;
        private Animator animator;
        private float animatedSpeed, animatedPlayback = 1f;
        private Transform weaponHand, leftHand;
        private WorldEgg targetEgg;
        internal OwnedItem SelectedPocketItem { get; private set; }
        private Transform equippedEgg;
        internal void SelectPocketItem(OwnedItem item, Transform securedEgg = null)
        {
            if (equippedEgg)
            {
                equippedEgg.gameObject.SetActive(false);
                Destroy(equippedEgg.gameObject);
                equippedEgg = null;
            }
            SelectedPocketItem = item;
            if (item == null || item.state != ItemState.StoredEgg) return;
            equippedEgg = securedEgg;
            if (!equippedEgg)
            {
                equippedEgg = new GameObject("Equipped egg").transform;
                session.world.CreateEggVisual(item.petId, item.tier, equippedEgg);
            }
            equippedEgg.SetParent(transform, true);
        }
        private Vector3 botDestination;
        private RecordedFall fall;
        private float fallDuration, fallElapsed, airborneDropSpeed;
        private float decisionTime, holdTime, yaw, verticalSpeed;
        internal Vector3 PlacementSide => Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
        private double botPower;
        private static readonly double[] StartingPower = { 3000, 20000, 3000000, 150000000 };
        // Tiers of the 14 entries in the original VirtualPlayerStartData display egg pool.
        private static readonly int[] DisplayEggTiers = { 1, 3, 5, 4, 4, 5, 3, 2, 4, 3, 3, 4, 5, 3 };
        private static readonly string[] RivalTrails = { "ember_red", "leaf_green", "thunder", "sakura" };
        public static bool IsPlayableTrail(string id) => System.Array.IndexOf(RivalTrails, id) >= 0;
        private Vector3 Home => session.world.rivalPens[botIndex].position;
        private readonly GameObject[] displayedEggs = new GameObject[4];
        private int nextDisplaySlot;
        private bool initialized;
        private ModelView skinVisual, trailVisual;
        public bool IsSafe { get { return transform.position.z <= (session != null ? session.world.safeBoundaryZ : 0); } }
        public void Initialize(GameController game, bool bot)
        {
            session = game; isBot = bot; initialized = true;
            if (!bot)
            {
                footsteps = gameObject.AddComponent<AudioSource>();
                footsteps.playOnAwake = false;
                footsteps.mute = false;
                footsteps.loop = true;
                footsteps.clip = session.footsteps;
            }
            motor.height = 1.8f; motor.radius = 0.38f; motor.center = Vector3.up * 0.9f;
            var visualRoot = new GameObject("Character visual").transform; visualRoot.SetParent(transform, false); body = visualRoot;
            ApplyCosmetics();
            if (bot)
            {
                botPower = StartingPower[botIndex];
                int displayCount = Random.Range(botIndex < 2 ? 1 : 2, botIndex == 0 ? 3 : botIndex == 3 ? 5 : 4);
                var pool = session.Data.zones[Mathf.Min(botIndex, session.Data.zones.Length - 1)].petIds;
                int[] tiers = (int[])DisplayEggTiers.Clone();
                for (int i = 0; i < displayCount; i++)
                {
                    int pick = Random.Range(i, tiers.Length);
                    int tier = tiers[pick];
                    tiers[pick] = tiers[i];
                    DisplayEgg(pool[Random.Range(0, pool.Length)], tier);
                }
                decisionTime = Time.time + Random.Range(2f, 8f);
                session.world.Label("Rival " + (botIndex + 1), transform.position + Vector3.up * 2.5f, 0.2f, transform);
            }
        }
        public void ApplyCosmetics()
        {
            if (body == null) return;
            if (fall != null) fall.Restore();
            fall = null;
            StunRemaining = 0f;
            if (skinVisual != null) { skinVisual.gameObject.SetActive(false); Destroy(skinVisual.gameObject); }
            skinVisual = Instantiate(session.catalog.playerView, body, false);
            skinVisual.DisablePhysics();
            skinVisual.transform.localPosition = Vector3.zero;
            skinVisual.transform.localScale = Vector3.one;
            skinVisual.transform.localRotation = Quaternion.identity;
            animator = skinVisual.animator;
            if (animator)
                animator.applyRootMotion = false;
            weaponHand = skinVisual.weaponHand;
            leftHand = skinVisual.leftHand;
            if (trailVisual)
            {
                trailVisual.gameObject.SetActive(false);
                Destroy(trailVisual.gameObject);
                trailVisual = null;
            }
            string trailId = isBot ? RivalTrails[botIndex] : session.Progress.trail;
            if (!string.IsNullOrEmpty(trailId) && !IsPlayableTrail(trailId)) trailId = RivalTrails[0];
            var trailPrefab = string.IsNullOrEmpty(trailId) ? null : session.catalog.ItemVisual(trailId);
            if (trailPrefab)
            {
                trailVisual = Instantiate(trailPrefab, transform, false);
                trailVisual.transform.localPosition = Vector3.up * (isBot ? 0.5f : 0.65f);
                trailVisual.transform.localRotation = Quaternion.identity;
            }
        }
        private bool jumpRequested, grounded;
        private void OnDisable()
        {
            if (footsteps) footsteps.Stop();
        }
        public void Jump() { if (grounded && StunRemaining <= 0 && (isBot || !session.tutorialCamera.ShowingSafeZone)) jumpRequested = true; }
        private void Update()
        {
            if (!initialized) return;
            if (fall != null) fall.Restore();
            float dt = Time.deltaTime;
            if (StunRemaining > 0)
            {
                if (footsteps && footsteps.isPlaying) footsteps.Stop();
                UpdateKnockdown(dt);
                return;
            }
            Vector3 movement = isBot ? BotMovement() : PlayerMovement();
            if (!isBot && HeldEgg && movement.sqrMagnitude > 0.01f)
                session.world.guardians[HeldEgg.zone].ReleaseTutorialHold(this);
            if (movement.sqrMagnitude > 0.01f) yaw = Mathf.Atan2(movement.x, movement.z) * Mathf.Rad2Deg;
            body.localRotation = Quaternion.Slerp(body.localRotation, Quaternion.Euler(0, yaw, 0), dt * 14);
            if (grounded && verticalSpeed < 0f) verticalSpeed = -2f;
            if (!isBot && !session.hud.MenuOpen && Input.GetKeyDown(KeyCode.Space)) Jump();
            if (jumpRequested)
            {
                verticalSpeed = Mathf.Sqrt(-2f * Gravity * JumpHeight);
                jumpRequested = false;
                if (!isBot)
                {
                    session.PlayEffect(session.jumpSound);
                }
            }
            float previousY = transform.position.y;
            verticalSpeed += Gravity * dt;
            float verticalStep = verticalSpeed * dt;
            motor.Move((movement * Speed + Vector3.up * verticalSpeed) * dt);
            float movedY = transform.position.y - previousY;
            // Luna can retain its ground flag at the apex. Confirm the floor actually limited a downward move.
            grounded = verticalSpeed < -0.5f && verticalStep < 0f && movedY > verticalStep * 0.5f;
            if (verticalStep > motor.minMoveDistance && movedY < verticalStep * 0.5f)
                verticalSpeed = 0f;
            if (!isBot)
            {
                Vector3 velocity = motor.velocity;
                velocity.y = 0;
                if (movement.sqrMagnitude > 0.01f && velocity.sqrMagnitude > 0.01f)
                    session.hud.playworks.RecordMovement(dt);
                bool running = grounded && !session.Training && velocity.sqrMagnitude > 0.25f;
                UpdateMovementDust(running, dt);
                if (running && session.SoundEnabled && footsteps.clip && !footsteps.isPlaying)
                {
                    footsteps.mute = false;
                    footsteps.Play();
                }
                else if ((!running || !session.SoundEnabled) && footsteps.isPlaying) footsteps.Stop();
            }
            if (transform.position.y < -10) Teleport(isBot ? Home + Vector3.up * 0.15f : session.world.playerSpawn);
            UpdateAnimation(dt);
            if (HeldEgg != null)
            {
                if (IsSafe && (!isBot || Direction(Home) == Vector3.zero))
                {
                    WorldEgg secured = HeldEgg; HeldEgg = null; secured.carrier = null;
                    if (!isBot) session.Deliver(secured);
                    else
                    {
                        DisplayEgg(secured.petId, secured.tier);
                        session.world.RemoveEgg(secured);
                        botPower += 45;
                        decisionTime = Time.time + 3 + botIndex;
                    }
                }
            }
            if (!isBot)
            {
                HandleInteraction(session.hud.InteractHeld);
            }
        }
        private void UpdateMovementDust(bool running, float dt)
        {
            if (grounded && airTime >= 0.2f) PlayDust(landingDust);
            airTime = grounded ? 0f : airTime + dt;
            if (!running) { footstepTimer = 0f; return; }
            footstepTimer -= dt * Mathf.Max(1f, animatedPlayback);
            if (footstepTimer > 0f) return;
            footstepTimer = 0.3f;
            PlayDust(footstepDust);
        }

        private static void PlayDust(ParticleSystem effect)
        {
            if (!effect) return;
            effect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            effect.Play(true);
        }

        private void UpdateAnimation(float dt)
        {
            if (!animator) return;
            Vector3 velocity = motor.velocity;
            velocity.y = 0f;
            float speed = !isBot && session.Training ? Speed : velocity.magnitude;
            animatedSpeed = Mathf.Lerp(animatedSpeed, Mathf.Clamp01(speed / Mathf.Max(0.01f, Speed)), 1f - Mathf.Exp(-dt / 0.1f));
            animator.SetFloat("MoveSpeed", animatedSpeed);
            float playback = 1f + Mathf.Max(0f, speed / 4.5f - 1f) * 0.75f;
            animatedPlayback = Mathf.Lerp(animatedPlayback, Mathf.Min(5f, playback), 1f - Mathf.Exp(-dt / 0.16f));
            animator.SetFloat("RunPlaybackSpeed", animatedPlayback);
            animator.SetBool("Ground", grounded);
            animator.SetBool("Air", !grounded);
            bool carrying = HeldEgg || equippedEgg;
            animator.SetBool("Carry2", carrying);
        }

        private void LateUpdate()
        {
            if (StunRemaining > 0f)
                fall.Pose(Mathf.Clamp01(Mathf.Min(fallElapsed, StunRemaining) / 0.08f));
            Transform carried = HeldEgg ? HeldEgg.transform : equippedEgg;
            if (!carried) return;
            carried.SetPositionAndRotation(CarryPosition, body.rotation);
        }

        internal Vector3 CarryPosition
        {
            get
            {
                if (!weaponHand || !leftHand) return transform.position + Vector3.up * 1.6f + body.forward * 0.7f;
                Vector3 position = (weaponHand.position + leftHand.position) * 0.5f;
                position.y = weaponHand.position.y;
                return position;
            }
        }

        private Vector3 PlayerMovement()
        {
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")) + session.hud.MoveInput;
            input = Vector2.ClampMagnitude(input, 1);
            if (session.hud.MenuOpen || session.tutorialCamera.ShowingSafeZone) return Vector3.zero;
            Transform cam = session.GameplayCamera.transform;
            Vector3 forward = cam.forward; forward.y = 0; forward.Normalize(); Vector3 right = cam.right; right.y = 0; right.Normalize();
            return right * input.x + forward * input.y;
        }
        internal WorldEgg NearbyStealableEgg => !IsSafe && !HeldEgg && !session.IsNight && StunRemaining <= 0f
            ? session.world.NearestEgg(transform.position, 2.7f) : null;

        internal OwnedItem EggToPlace
        {
            get
            {
                if (!IsSafe || HeldEgg || Vector3.Distance(transform.position, session.world.penPosition) >= 8f) return null;
                if (equippedEgg && SelectedPocketItem.state == ItemState.StoredEgg) return SelectedPocketItem;
                return session.Progress.items.Find(p => p.state == ItemState.StoredEgg);
            }
        }

        public void HandleInteraction(bool held)
        {
            if (HeldEgg != null || !held || session.hud.MenuOpen) { holdTime = 0; HoldProgress = 0; targetEgg = null; return; }
            if (IsSafe)
            {
                targetEgg = null; holdTime = 0; HoldProgress = 0;
                var mapBindings = session.world.MapBindings;
                if (mapBindings && mapBindings.TryTutorialUpgrade(transform.position)) { session.hud.ReleaseInteract(); return; }
                if (session.world.HatchNearby(transform.position)) { session.hud.ReleaseInteract(); return; }
                string page = mapBindings ? mapBindings.NearbyPage(transform.position) : null;
                if (page != null) { session.hud.Open(page); session.hud.ReleaseInteract(); return; }
                return;
            }
            WorldEgg egg = NearbyStealableEgg;
            if (egg != targetEgg) { targetEgg = egg; holdTime = 0; }
            if (egg == null || session.IsNight) { holdTime = 0; HoldProgress = 0; return; }
            holdTime += Time.deltaTime; HoldProgress = Mathf.Clamp01(holdTime / 1.25f);
            if (HoldProgress >= 1f) { HoldProgress = PickUp(egg) ? 1f : 0f; holdTime = 0; }
        }
        public bool PickUp(WorldEgg egg)
        {
            if (egg == null || egg.returning || egg.carrier != null || HeldEgg != null || session.IsNight || StunRemaining > 0) return false;
            if (isBot && !session.world.CanBotTake(egg)) return false;
            SelectPocketItem(null);
            HeldEgg = egg; egg.carrier = this; targetEgg = null;
            session.world.guardians[egg.zone].Alert(this);
            if (!isBot && session.Progress.tutorial == 0 && egg.zone == 0)
            {
                session.hud.ReleaseInteract();
                session.tutorialCamera.ShowSafeZone(session.world.TutorialSafePoint);
            }
            return true;
        }
        public void Drop()
        {
            if (HeldEgg == null) return;
            WorldEgg egg = HeldEgg; HeldEgg = null; egg.carrier = null;
            egg.transform.position = new Vector3(transform.position.x, 0.35f, Mathf.Max(session.world.safeBoundaryZ + 1, transform.position.z));
            session.world.guardians[egg.zone].Recover(egg);
        }
        public void Hit(Vector3 direction, float force)
        {
            if (IsSafe || StunRemaining > 0) return;
            bool dropped = HeldEgg;
            Drop();
            SelectPocketItem(null);
            if (animator)
            {
                animator.SetBool("Carry2", false);
                animator.SetBool("Air", false);
                animator.SetBool("Ground", true);
                animator.SetFloat("MoveSpeed", 0f);
            }
            direction.y = 0f;
            direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : body.forward;
            if (fall == null) fall = skinVisual.CreateFall();
            fallDuration = fall.Begin(direction, force);
            StunRemaining = fallDuration;
            fallElapsed = 0f;
            airborneDropSpeed = 0f;
            verticalSpeed = 0f;
            jumpRequested = false;
            holdTime = HoldProgress = 0f;
            if (!isBot && dropped) session.Notify("You dropped the egg! Recover it or train more speed.");
        }
        private void UpdateKnockdown(float dt)
        {
            fallElapsed = Mathf.Min(fallElapsed + dt, fallDuration);
            fall.Sample(fallElapsed);
            Vector3 step = fall.RootStep();
            // The recording includes lift above the floor. Add gravity when hit on a ledge or mid-jump.
            if (!grounded && fall.OnRecordedFloor)
            {
                airborneDropSpeed += Physics.gravity.y * dt;
                step.y += airborneDropSpeed * dt;
            }
            CollisionFlags contact = motor.Move(step + Vector3.down * (0.001f * dt));
            grounded = (contact & CollisionFlags.Below) != 0;
            if (grounded) airborneDropSpeed = 0f;
            StunRemaining = fallDuration - fallElapsed;
            if (transform.position.y < -10f) Teleport(isBot ? Home : session.world.playerSpawn);
        }
        private void DisplayEgg(string petId, int tier)
        {
            int slot = nextDisplaySlot;
            if (displayedEggs[slot]) Destroy(displayedEggs[slot]);
            var stand = new GameObject("Display egg").transform;
            stand.SetParent(session.world.rivalPens[botIndex], false);
            stand.localPosition = new Vector3(-3 + slot * 2, 0.15f, -3);
            stand.localScale = Vector3.one * EggWorld.ReadyEggScale;
            session.world.CreateEggVisual(petId, tier, stand);
            displayedEggs[slot] = stand.gameObject;
            nextDisplaySlot = (slot + 1) % displayedEggs.Length;
        }
        private Vector3 BotMovement()
        {
            if (session.IsNight || session.Progress.tutorial == 0)
            {
                if (Time.time >= decisionTime)
                {
                    botDestination = Home + new Vector3(Random.Range(-7f, 7f), 0, Random.Range(-5f, 8f));
                    decisionTime = Time.time + Random.Range(3f, 8f);
                }
                return Direction(botDestination == Vector3.zero ? Home : botDestination);
            }
            if (HeldEgg != null) return Direction(IsSafe ? Home : session.world.playerSpawn);
            if (Time.time < decisionTime) return Vector3.zero;
            if (!session.world.CanBotTake(targetEgg))
            {
                float best = float.MaxValue; targetEgg = null;
                foreach (WorldEgg egg in session.world.eggs)
                {
                    if (!session.world.CanBotTake(egg) || session.Data.zones[egg.zone].requiredSpeed > botPower + 1000) continue;
                    float distance = Vector3.Distance(transform.position, egg.transform.position) * Random.Range(0.65f, 1.35f);
                    if (distance < best) { best = distance; targetEgg = egg; }
                }
                holdTime = 0;
            }
            if (targetEgg == null) return Direction(Home);
            if (IsSafe && transform.position.z < session.world.playerSpawn.z - 1f)
                return Direction(session.world.playerSpawn + Vector3.right * (botIndex - 1.5f));
            if (Vector3.Distance(transform.position, targetEgg.transform.position) < 1.7f)
            {
                holdTime += Time.deltaTime;
                if (holdTime > 1.25f) { PickUp(targetEgg); holdTime = 0; }
                return Vector3.zero;
            }
            return Direction(targetEgg.transform.position);
        }
        private Vector3 Direction(Vector3 destination) { Vector3 d = destination - transform.position; d.y = 0; return d.magnitude < 0.4f ? Vector3.zero : d.normalized; }
        public void Teleport([Bridge.Ref] Vector3 p)
        {
            if (StunRemaining > 0f)
            {
                if (fall != null) fall.Restore();
                StunRemaining = 0f;
            }
            if (motor != null) motor.enabled = false;
            transform.position = p;
            if (motor != null) motor.enabled = true;
            verticalSpeed = 0;
            grounded = false;
            jumpRequested = false;
            if (trailVisual)
                foreach (var trail in trailVisual.trails) trail.Clear();
        }
    }
}
