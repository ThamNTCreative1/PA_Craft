using System.Collections;
using UnityEngine;

/// <summary>
/// Minecraft target block on a stack of oak planks. When hit the whole stack tips over backwards
/// (pivot = back bottom edge) and a few block chips pop out.
/// </summary>
public sealed class CFZATarget : MonoBehaviour
{
    [SerializeField] private Transform fallRoot;
    [SerializeField] private Material chipMaterial;
    [SerializeField] private float fallTime = 0.55f;
    [SerializeField] private AudioClip fallClip;
    private bool hit;

    public bool IsHit { get { return hit; } }

    public void SetFallRoot(Transform value) { fallRoot = value; }
    public void SetChipMaterial(Material value) { chipMaterial = value; }
    public void SetFallClip(AudioClip value) { fallClip = value; }

    public bool Hit(Vector3 point)
    {
        if (hit) return false;
        hit = true;
        if (fallRoot != null) StartCoroutine(Fall());
        if (chipMaterial != null) StartCoroutine(Chips(point));
        return true;
    }

    private IEnumerator Fall()
    {
        // small push back first, then gravity-like tip over with a little bounce
        Quaternion start = fallRoot.localRotation;
        float t = 0f;
        while (t < fallTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / fallTime);
            float angle = 90f * k * k;
            fallRoot.localRotation = start * Quaternion.Euler(angle, 0f, 0f);
            yield return null;
        }
        PlayFallSound();   // thud when the stack hits the ground
        float b = 0f;
        while (b < 0.25f)
        {
            b += Time.deltaTime;
            float angle = 90f - Mathf.Sin(Mathf.Clamp01(b / 0.25f) * Mathf.PI) * 9f;
            fallRoot.localRotation = start * Quaternion.Euler(angle, 0f, 0f);
            yield return null;
        }
        fallRoot.localRotation = start * Quaternion.Euler(90f, 0f, 0f);
    }

    private void PlayFallSound() { CFZASound.Play(fallClip, 0.9f); }

    private IEnumerator Chips(Vector3 point)
    {
        const int count = 8;
        var chips = new Transform[count];
        var velocity = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = chipMaterial;
            go.transform.position = point;
            go.transform.localScale = Vector3.one * Random.Range(0.08f, 0.14f);
            go.transform.rotation = Random.rotation;
            chips[i] = go.transform;
            velocity[i] = new Vector3(Random.Range(-2.2f, 2.2f), Random.Range(2f, 4.5f), Random.Range(-2.5f, 0.5f));
        }
        float t = 0f;
        while (t < 0.8f)
        {
            float dt = Time.deltaTime;
            t += dt;
            for (int i = 0; i < count; i++)
            {
                velocity[i] += Vector3.down * 12f * dt;
                chips[i].position += velocity[i] * dt;
                chips[i].localScale = Vector3.MoveTowards(chips[i].localScale, Vector3.zero, dt * 0.15f);
            }
            yield return null;
        }
        for (int i = 0; i < count; i++) Destroy(chips[i].gameObject);
    }
}
