using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class TreadmillSpeedBurstEffect : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private TreadmillSpeedBurstItem burstItemPrefab;
    [SerializeField, Min(1)] private int poolCapacity = 30;
    [SerializeField] private Vector3 playerOffset = new Vector3(0f, 0.95f, 0f);

    [Header("2D Cone")]
    [SerializeField, Range(10f, 180f)] private float coneAngle = 135f;
    [SerializeField, Min(0f)] private float minimumSpreadDistance = 1.15f;
    [SerializeField, Min(0f)] private float maximumSpreadDistance = 2.25f;

    [Header("Timing")]
    [SerializeField, Min(0.01f)] private float spreadDuration = 0.24f;
    [SerializeField, Min(0f)] private float holdDuration = 0.08f;
    [SerializeField, Min(0.01f)] private float attractDuration = 0.55f;
    [SerializeField, Range(0f, 0.98f)] private float attractFadeStart = 0.82f;
    [SerializeField, Range(0.05f, 1f)] private float attractEndScale = 0.4f;

    private readonly List<TreadmillSpeedBurstItem> pool = new List<TreadmillSpeedBurstItem>();
    public Material iconMaterial;
    private Transform poolRoot;
    [SerializeField] private Camera viewCamera;

    public void Play(Transform player, double amount)
    {
        if (player == null || amount <= 0d || burstItemPrefab == null) return;
        EnsurePoolRoot();

        TreadmillSpeedBurstItem item = Acquire();
        if (item == null) return;

        float halfAngle = coneAngle * 0.5f;
        Vector3 origin = player.position + playerOffset;
        Vector3 cameraRight = viewCamera != null ? viewCamera.transform.right : Vector3.right;
        Vector3 cameraUp = viewCamera != null ? viewCamera.transform.up : Vector3.up;
        float angle = Random.Range(-halfAngle, halfAngle);
        Vector2 direction = Rotate(Vector2.up, angle);
        float distance = Random.Range(
            Mathf.Min(minimumSpreadDistance, maximumSpreadDistance),
            Mathf.Max(minimumSpreadDistance, maximumSpreadDistance));
        Vector3 destination = origin
            + cameraRight * (direction.x * distance)
            + cameraUp * (direction.y * distance);

        item.Play(player, origin, destination, amount);
    }

    private void Update()
    {
        Quaternion billboardRotation = viewCamera != null
            ? viewCamera.transform.rotation
            : Quaternion.identity;
        float deltaTime = Time.deltaTime;

        for (int i = 0; i < pool.Count; i++)
        {
            TreadmillSpeedBurstItem item = pool[i];
            if (!item.Active) continue;
            item.Tick(deltaTime, spreadDuration, holdDuration, attractDuration,
                attractFadeStart, attractEndScale, playerOffset, billboardRotation);
        }
    }

    private TreadmillSpeedBurstItem Acquire()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].Active) return pool[i];
        }

        if (pool.Count >= Mathf.Max(1, poolCapacity)) return null;
        TreadmillSpeedBurstItem created = Instantiate(burstItemPrefab, poolRoot);
        created.name = $"SpeedBurst_{pool.Count + 1:00}";
        created.SetIconMaterial(iconMaterial);
        created.Recycle();
        pool.Add(created);
        return created;
    }

    private void EnsurePoolRoot()
    {
        if (poolRoot != null) return;
        GameObject root = new GameObject("TreadmillSpeedBurstPool");
        poolRoot = root.transform;
        poolRoot.SetParent(transform, false);
    }

    private void OnDisable()
    {
        for (int i = 0; i < pool.Count; i++)
            if (pool[i] != null) pool[i].Recycle();
    }

    private static Vector2 Rotate([Bridge.Ref] Vector2 vector, float degrees)
    {
        float radians = degrees * Mathf.Deg2Rad;
        float sine = Mathf.Sin(radians);
        float cosine = Mathf.Cos(radians);
        return new Vector2(
            vector.x * cosine - vector.y * sine,
            vector.x * sine + vector.y * cosine);
    }

}
