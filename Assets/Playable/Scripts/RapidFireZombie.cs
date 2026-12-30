using UnityEngine;

namespace RapidFire
{
    public sealed class RapidFireZombie : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;
        [SerializeField] private Transform impact;
        [SerializeField] private float approachDistance = 25f;
        [SerializeField] private float speed = 1.5f;
        [SerializeField] private float respawnDelay = 1.75f;
        [SerializeField] private float attackInterval = 2.2f;
        [SerializeField] private int attackDamage = 20;
        [SerializeField] private Vector2 obstacleMinimum;
        [SerializeField] private Vector2 obstacleMaximum;
        private float attackPosition;
        private Collider[] hitboxes;
        private Transform[] parts;
        private Vector3[] positions;
        private Quaternion[] rotations;
        private Vector3[] scales;
        private Vector3[] velocities;
        private Material[][] materials;
        private Vector3 spawn;
        private Vector3 visualRest;
        private float deathTime;
        private float walkTime;
        private float attackTime;
        private bool attackApplied;
        private bool alive;
        private bool settled = true;
        private bool frozen;
        private bool canRespawn = true;
        private RapidFireGame game;
        public bool IsAlive { get { return alive && !frozen; } }
        public bool IsSettled { get { return settled; } }

        private void Awake()
        {
            hitboxes = GetComponentsInChildren<Collider>(true);
            spawn = transform.localPosition;
            attackPosition = spawn.z - approachDistance;
            if (visual == null) visual = transform;
            visualRest = visual.localPosition;
            int count = visual.childCount;
            parts = new Transform[count];
            positions = new Vector3[count];
            rotations = new Quaternion[count];
            scales = new Vector3[count];
            velocities = new Vector3[count];
            materials = new Material[count][];
            for (int i = 0; i < count; i++)
            {
                parts[i] = visual.GetChild(i);
                positions[i] = parts[i].localPosition;
                rotations[i] = parts[i].localRotation;
                scales[i] = parts[i].localScale;
                velocities[i] = new Vector3(Mathf.Sin(i * 2.3f) * 1.5f, 2.4f + i * 0.16f, Mathf.Cos(i * 2.3f) * 1.5f);
                Renderer renderer = parts[i].GetComponent<Renderer>();
                materials[i] = renderer != null ? renderer.materials : new Material[0];
            }
        }

        public void Prepare(RapidFireGame owner)
        {
            game = owner;
            canRespawn = true;
            if (respawnDelay < 1.4f) respawnDelay = 1.4f;
            alive = false;
            settled = true;
            visual.gameObject.SetActive(false);
            foreach (Collider hitbox in hitboxes) hitbox.enabled = false;
            if (impact != null) impact.gameObject.SetActive(false);
        }

        public void Spawn()
        {
            if (frozen || !canRespawn || (game != null && game.Finished)) return;
            if (game != null) spawn = game.ChooseSpawn(this);
            transform.localPosition = spawn;
            visual.localPosition = visualRest;
            visual.gameObject.SetActive(true);
            alive = true;
            settled = false;
            attackTime = 0f;
            attackApplied = false;
            walkTime = spawn.x;
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i].localPosition = positions[i];
                parts[i].localRotation = rotations[i];
                parts[i].localScale = scales[i];
                foreach (Material material in materials[i]) material.SetFloat("_Hit", 0f);
            }
            foreach (Collider hitbox in hitboxes) hitbox.enabled = true;
        }

        public void Hit()
        {
            if (!IsAlive) return;
            alive = false;
            deathTime = 0f;
            foreach (Collider hitbox in hitboxes) hitbox.enabled = false;
            for (int i = 0; i < parts.Length; i++)
                foreach (Material material in materials[i]) material.SetFloat("_Hit", 1f);
        }

        public void StopRespawning() { canRespawn = false; }
        public void Freeze()
        {
            frozen = true;
            canRespawn = false;
            if (impact != null) impact.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (frozen || settled || (game != null && (game.WaitingForTutorial || game.WaitingForCTA))) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (!alive) { BreakApart(dt); return; }
            Vector3 position = transform.localPosition;
            float destination = attackPosition;
            if (position.z > destination)
            {
                float step = dt * speed;
                // Turn into the clear lane before crossing the parked vehicle's rear edge.
                bool behindCar = position.z > obstacleMinimum.y &&
                    position.z - step < obstacleMaximum.y + 1f;
                bool inCarLane = position.x > obstacleMinimum.x && position.x < obstacleMaximum.x;
                if (behindCar && inCarLane)
                    position.x = Mathf.MoveTowards(position.x, obstacleMaximum.x + 0.05f, step);
                else
                    position.z = Mathf.MoveTowards(position.z, destination, step);
                transform.localPosition = position;
                walkTime += dt;
                PoseWalk(Mathf.Sin(walkTime * 7.5f));
                return;
            }
            attackTime += dt;
            float lunge = Mathf.Sin(Mathf.Clamp01(attackTime / 0.8f) * Mathf.PI);
            visual.localPosition = visualRest;
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(-100f + lunge * 70f, 0f, 0f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-100f + lunge * 70f, 0f, 0f);
            if (attackTime >= 0.4f && !attackApplied)
            {
                attackApplied = true;
                if (game != null) game.TakeDamage(attackDamage);
            }
            if (attackTime >= attackInterval) { attackTime = 0f; attackApplied = false; }
        }

        private void PoseWalk(float stride)
        {
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(-66f - stride * 9f, 0f, 3f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-66f + stride * 9f, 0f, -3f);
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(stride * 19f, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(-stride * 19f, 0f, 0f);
        }

        private void BreakApart(float dt)
        {
            deathTime += dt;
            if (deathTime < 0.12f) return;
            float time = deathTime - 0.12f;
            for (int i = 0; i < parts.Length; i++)
            {
                Vector3 position = positions[i] + velocities[i] * time + Vector3.down * (5f * time * time);
                if (position.y < 0.2f) position.y = 0.2f;
                parts[i].localPosition = position;
                parts[i].localRotation = rotations[i] * Quaternion.Euler(time * (140f + i * 33f), time * 90f, time * 130f);
                parts[i].localScale = scales[i] * (1f - Mathf.Clamp01((time - 0.8f) / 0.45f));
                foreach (Material material in materials[i]) material.SetFloat("_Hit", Mathf.Clamp01(1f - time * 3f));
            }
            if (deathTime >= 1.37f) visual.gameObject.SetActive(false);
            if (deathTime < respawnDelay) return;
            settled = true;
            if (canRespawn && game != null && !game.Finished) Spawn();
        }

        private void OnDestroy()
        {
            if (materials == null) return;
            foreach (Material[] group in materials)
                foreach (Material material in group) Destroy(material);
        }
    }
}
