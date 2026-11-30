using UnityEngine;

public sealed class CameraObstacleAvoider : MonoBehaviour
{
    [SerializeField] private LayerMask obstacleMask = ~0;
    [SerializeField] private string obstacleTag = "Wall";
    [SerializeField, Min(0f)] private float cameraRadius = 0.25f;
    [SerializeField, Min(0f)] private float obstaclePadding = 0.1f;
    [SerializeField, Min(0f)] private float minimumDistance = 0.6f;
    [SerializeField, Min(0f)] private float returnSharpness = 4f;

    private readonly RaycastHit[] hits = new RaycastHit[16];
    private float smoothedDistance = float.MaxValue;

    public float Resolve([Bridge.Ref] Vector3 pivot, [Bridge.Ref] Vector3 backwards, float wantedDistance, Transform ignoreRoot)
    {
        float clearDistance = GetClearDistance(pivot, backwards, wantedDistance, ignoreRoot);

        smoothedDistance = clearDistance < smoothedDistance
            ? clearDistance
            : Mathf.Lerp(smoothedDistance, clearDistance, 1f - Mathf.Exp(-returnSharpness * Time.deltaTime));

        return Mathf.Min(wantedDistance, smoothedDistance);
    }

    private float GetClearDistance([Bridge.Ref] Vector3 pivot, [Bridge.Ref] Vector3 backwards, float wantedDistance, Transform ignoreRoot)
    {
        int count = Physics.SphereCastNonAlloc(pivot, cameraRadius, backwards, hits,
            wantedDistance, obstacleMask, QueryTriggerInteraction.Ignore);

        float nearest = wantedDistance;
        for (int i = 0; i < count; i++)
        {
            RaycastHit hit = hits[i];
            if (hit.distance <= 0f) continue;
            if (!string.IsNullOrEmpty(obstacleTag) && !hit.collider.CompareTag(obstacleTag)) continue;
            if (ignoreRoot != null && hit.transform.IsChildOf(ignoreRoot)) continue;
            if (hit.distance < nearest) nearest = hit.distance;
        }

        return nearest < wantedDistance
            ? Mathf.Max(minimumDistance, nearest - obstaclePadding)
            : wantedDistance;
    }
}
