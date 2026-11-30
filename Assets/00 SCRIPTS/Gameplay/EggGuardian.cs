using System.Collections.Generic;
using UnityEngine;

namespace Saeeh
{
    public class EggGuardian : MonoBehaviour
    {
        private EggWorld world;
        private AudioSource sleepAudio;
        private int zone;
        private ZoneDefinition config;
        private Vector3 home;
        private Quaternion homeRotation;
        private readonly List<EggActor> queue = new List<EggActor>();
        private EggActor target, tutorialHold;
        private WorldEgg recovery;
        private float chaseAt, chaseSpeed, warningUntil, lungeTime;
        internal float ChaseMusicAt { get; private set; }
        internal bool IsChasing(EggActor actor)
        {
            return target == actor && CanChase(actor) && (State == "Grace" || State == "Chasing");
        }
        private TMPro.TextMeshPro label;
        private GameObject sleepEffect, warningEffect;
        private Material warningMaterial;
        private Color baseColor;
        private bool tinted;
        private Animator guardianAnimator;
        private Transform reactionRoot;
        private Vector3 restPosition;
        private Quaternion restRotation;
        public string State { get; private set; }

        public void Initialize(EggWorld owner, int index, EggZoneLayout layout)
        {
            world = owner;
            zone = index;
            config = owner.catalog.Balance.zones[index];
            home = transform.position;
            homeRotation = transform.rotation;
            State = "Sleeping";
            sleepAudio = gameObject.AddComponent<AudioSource>();
            sleepAudio.playOnAwake = false;
            sleepAudio.loop = true;
            sleepAudio.clip = owner.Session.monsterSleep;
            if (layout == null)
            {
                owner.Visual(owner.catalog.PetView(config.petIds[0], false), home, 3.8f, transform);
                label = world.Label("GUARDIAN", home + Vector3.up * 4.5f, 0.3f, transform);
            }
            else
            {
                sleepEffect = layout.sleepEffect;
                warningEffect = layout.warningEffect;
                if (layout.warningBody)
                {
                    warningMaterial = layout.warningBody.material;
                    baseColor = warningMaterial.color;
                }
                guardianAnimator = layout.animator;
                if (guardianAnimator && guardianAnimator.transform != transform)
                {
                    reactionRoot = guardianAnimator.transform;
                    while (reactionRoot.parent != transform) reactionRoot = reactionRoot.parent;
                    restPosition = reactionRoot.localPosition;
                    restRotation = reactionRoot.localRotation;
                }
            }
            UpdateVisuals(0f);
        }

        public void Alert(EggActor actor)
        {
            if (!actor.isBot && zone == 0 && world.Session.Progress.tutorial == 0)
            {
                tutorialHold = actor;
                return;
            }
            Enqueue(actor);
        }

        public void ReleaseTutorialHold(EggActor actor)
        {
            if (tutorialHold != actor) return;
            tutorialHold = null;
            Enqueue(actor);
        }

        private void Enqueue(EggActor actor)
        {
            if (actor != target && !queue.Contains(actor)) queue.Add(actor);
        }

        private bool CanChase(EggActor actor)
        {
            return actor && !actor.IsSafe && actor.HeldEgg && actor.HeldEgg.zone == zone;
        }

        public void Recover(WorldEgg egg)
        {
            if (!CanChase(tutorialHold)) tutorialHold = null;
            if (recovery || CanChase(target)) return;
            target = null;
            if (world.ContainsEggPosition(zone, egg.transform.position)) recovery = egg;
        }

        public void ReturnHome()
        {
            queue.Clear();
            target = null;
            tutorialHold = null;
            recovery = null;
            warningUntil = 0f;
            State = "Returning";
        }

        private void Update()
        {
            if (!world) return;
            float speed = world.catalog.Balance.Speed(config.guardPower);
            float moveSpeed = 0f;
            if (!CanChase(target)) target = null;
            if (recovery && recovery.carrier) recovery = null;
            if (!recovery && !target && !world.Session.IsNight)
            {
                while (queue.Count > 0 && !target)
                {
                    var next = queue[0];
                    queue.RemoveAt(0);
                    if (!CanChase(next)) continue;
                    target = next;
                    chaseAt = Time.time + config.grace;
                    chaseSpeed = 0f;
                    warningUntil = Time.time + 1f;
                    ChaseMusicAt = Time.time + (world.Session.warningSound ? world.Session.warningSound.length : 0f);
                    if (!next.isBot) world.Session.PlayEffect(world.Session.warningSound);
                }
            }

            if (target)
            {
                State = "Grace";
                if (Time.time >= chaseAt)
                {
                    State = "Chasing";
                    Vector3 offset = target.transform.position - transform.position;
                    offset.y = 0f;
                    float d = offset.magnitude;
                    float factor = d > config.followRange
                        ? Mathf.Lerp(1f, 1.6f, Mathf.InverseLerp(config.followRange, config.sprintRange, d))
                        : Mathf.Lerp(1.2f, 1f, Mathf.InverseLerp(config.boostRange, config.followRange, d));
                    chaseSpeed = Mathf.MoveTowards(chaseSpeed, speed * factor, speed * 3f * Time.deltaTime);
                    moveSpeed = chaseSpeed;
                    var thief = target;
                    Move(thief.transform.position, moveSpeed);
                    offset = thief.transform.position - transform.position;
                    offset.y = 0f;
                    if (offset.sqrMagnitude <= config.hitDistance * config.hitDistance && thief.StunRemaining <= 0f)
                    {
                        lungeTime = 0.34f;
                        if (!thief.isBot) world.Session.PlayEffect(world.Session.attackSound);
                        thief.Hit(offset, config.hitForce);
                    }
                }
            }
            else if (recovery)
            {
                moveSpeed = speed;
                State = recovery.returning ? "ReturningEgg" : "Recovering";
                if (recovery.returning)
                {
                    bool arrived = Move(recovery.origin, speed);
                    recovery.transform.position = transform.position + transform.forward + Vector3.up;
                    if (arrived)
                    {
                        recovery.transform.position = recovery.origin;
                        recovery.returning = false;
                        recovery = null;
                    }
                }
                else if (Move(recovery.transform.position, speed)) recovery.returning = true;
            }
            else if (Move(home, speed * 1.6f))
            {
                transform.rotation = homeRotation;
                State = "Sleeping";
            }
            else
            {
                State = "Returning";
                moveSpeed = speed * 1.6f;
            }
            UpdateVisuals(moveSpeed);
        }

        private void UpdateVisuals(float speed)
        {
            bool asleep = State == "Sleeping";
            float distance = Vector3.Distance(world.Session.GameplayCamera.transform.position, transform.position);
            sleepAudio.volume = 1f - Mathf.InverseLerp(1f, 8f, distance);
            bool audible = asleep && world.Session.SoundEnabled && sleepAudio.clip && distance < 8f;
            if (audible && !sleepAudio.isPlaying) sleepAudio.Play();
            else if (!audible && sleepAudio.isPlaying) sleepAudio.Stop();
            bool visible = asleep && Mathf.Abs(zone - world.PlayerZoneIndex) <= 1;
            if (sleepEffect && sleepEffect.activeSelf != visible) sleepEffect.SetActive(visible);
            bool warning = Time.time < warningUntil;
            if (warningEffect && warningEffect.activeSelf != warning) warningEffect.SetActive(warning);
            if (warningMaterial && (warning || tinted))
            {
                float pulse = warning ? Mathf.Abs(Mathf.Sin((warningUntil - Time.time) * 2f * Mathf.PI)) : 0f;
                warningMaterial.color = Color.Lerp(baseColor, Color.red, pulse);
                tinted = warning;
            }
            if (guardianAnimator)
            {
                guardianAnimator.SetBool("Sleep", asleep);
                guardianAnimator.SetBool("Run", !asleep && State != "Grace");
                guardianAnimator.speed = Mathf.Clamp(speed * 0.2f, 1f, 5f);
            }
            if (reactionRoot && lungeTime > 0f)
            {
                lungeTime = Mathf.Max(0f, lungeTime - Time.deltaTime);
                float weight = Mathf.SmoothStep(0f, 1f, lungeTime > 0.22f ? (0.34f - lungeTime) / 0.12f : lungeTime / 0.22f);
                reactionRoot.localPosition = restPosition + Vector3.forward * (0.38f * weight);
                reactionRoot.localRotation = restRotation * Quaternion.Euler(-18f * weight, 0f, 0f);
            }
            if (label) label.text = State == "Chasing" ? "! CHASING !" : State.ToUpperInvariant();
        }

        private bool Move(Vector3 destination, float speed)
        {
            destination.y = transform.position.y;
            Vector3 direction = destination - transform.position;
            if (direction.sqrMagnitude <= 0.04f) return true;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 1f - Mathf.Exp(-12f * Time.deltaTime));
            transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.deltaTime);
            return false;
        }

        private void OnDestroy()
        {
            if (warningMaterial) Destroy(warningMaterial);
        }
    }
}
