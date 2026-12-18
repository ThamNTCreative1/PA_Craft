using UnityEngine;

/// <summary>
/// First-person gun + two Minecraft arms. Handles idle sway, recoil kick, ADS (zoom) pose and muzzle flash.
/// </summary>
public sealed class CFZAViewModel : MonoBehaviour
{
    public bool automatic;
    public float fireInterval = 0.32f;
    public Vector3 hipPosition;
    public Vector3 hipEuler;
    public Vector3 adsPosition;
    public Vector3 adsEuler;
    public Vector3 recoilOffset = new Vector3(0f, 0.025f, -0.07f);
    public float recoilPitch = -10f;
    public float shake = 0f;
    public GameObject muzzleFlash;
    public Transform spinner;
    public Material tracerMaterial;
    [HideInInspector] public Vector3 layoutOffset;   // set by CFZAOrientation (landscape)
    public float tracerWidth = 0.02f;
    public float spinSpeed = 1440f;
    public float baseFov = 60f;          // the gun keeps its on-screen size when the camera zooms

    private float kick;
    private float flashTimer;
    private float adsT;
    private float clock;
    private float spin;
    private bool ads;
    private Vector3 flashScale = Vector3.one;
    private Camera cam;
    private Transform[] tracers;
    private float[] tracerLife;
    private int nextTracer;

    private void Awake()
    {
        cam = GetComponentInParent<Camera>();
        if (muzzleFlash != null)
        {
            flashScale = muzzleFlash.transform.localScale;
            muzzleFlash.SetActive(false);
        }
        transform.localPosition = hipPosition;
        transform.localRotation = Quaternion.Euler(hipEuler);
        if (tracerMaterial != null)
        {
            tracers = new Transform[6];
            tracerLife = new float[6];
            for (int i = 0; i < tracers.Length; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(go.GetComponent<Collider>());
                go.name = "Tracer " + i;
                go.GetComponent<Renderer>().sharedMaterial = tracerMaterial;
                go.SetActive(false);
                tracers[i] = go.transform;
            }
        }
    }

    public void SetAds(bool value) { ads = value; }

    public void Fire() { Fire(Vector3.zero, false); }

    public void Fire(Vector3 target) { Fire(target, true); }

    private void Fire(Vector3 target, bool withTracer)
    {
        if (withTracer && tracers != null && muzzleFlash != null)
        {
            // bullet streak from the muzzle to where the crosshair ray landed
            Vector3 from = muzzleFlash.transform.position;
            Vector3 dir = target - from;
            float len = Mathf.Min(dir.magnitude, 60f);
            if (len > 0.5f)
            {
                Transform t = tracers[nextTracer];
                tracerLife[nextTracer] = 0.06f;
                nextTracer = (nextTracer + 1) % tracers.Length;
                float shown = Mathf.Min(len, automatic ? 6f : 9f);
                float start = Random.Range(0.3f, 1.2f);
                t.position = from + dir.normalized * (start + shown * 0.5f);
                t.rotation = Quaternion.LookRotation(dir);
                t.localScale = new Vector3(tracerWidth, tracerWidth, shown);
                t.gameObject.SetActive(true);
            }
        }
        kick = 1f;
        flashTimer = automatic ? 0.04f : 0.06f;
        spin = 1f;
        if (muzzleFlash == null) return;
        muzzleFlash.SetActive(true);
        muzzleFlash.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        muzzleFlash.transform.localScale = flashScale * Random.Range(0.85f, 1.2f);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        clock += dt;
        adsT = Mathf.MoveTowards(adsT, ads ? 1f : 0f, dt * 5f);
        kick = Mathf.MoveTowards(kick, 0f, dt * (automatic ? 12f : 6f));
        float a = adsT * adsT * (3f - 2f * adsT);

        Vector3 pos = Vector3.Lerp(hipPosition, adsPosition, a);
        Quaternion rot = Quaternion.Slerp(Quaternion.Euler(hipEuler), Quaternion.Euler(adsEuler), a);
        float idle = 1f - a * 0.8f;
        pos += new Vector3(Mathf.Sin(clock * 1.3f) * 0.004f, Mathf.Sin(clock * 2.6f) * 0.003f, 0f) * idle;
        pos += layoutOffset * (1f - a);
        pos += recoilOffset * kick;
        if (shake > 0f && kick > 0f) pos += Random.insideUnitSphere * shake * kick;
        rot = rot * Quaternion.Euler(recoilPitch * kick, 0f, 0f);
        // zoom compensation: squashing the view model on the screen axes (x, y) by the FOV ratio
        // projects it like at baseFov, so zooming does not blow the gun + arms up on screen
        float k = 1f;
        if (cam != null && baseFov > 1f)
            k = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Tan(baseFov * 0.5f * Mathf.Deg2Rad);
        transform.localPosition = new Vector3(pos.x * k, pos.y * k, pos.z);
        transform.localRotation = rot;
        transform.localScale = new Vector3(k, k, 1f);

        if (spinner != null && spin > 0f)
        {
            spin = Mathf.MoveTowards(spin, 0f, dt * 1.5f);
            spinner.Rotate(0f, 0f, spinSpeed * spin * dt, Space.Self);
        }
        if (tracers != null)
            for (int i = 0; i < tracers.Length; i++)
            {
                if (tracerLife[i] <= 0f) continue;
                tracerLife[i] -= dt;
                tracers[i].position += tracers[i].forward * 90f * dt;
                if (tracerLife[i] <= 0f) tracers[i].gameObject.SetActive(false);
            }
        if (flashTimer > 0f)
        {
            flashTimer -= dt;
            if (flashTimer <= 0f && muzzleFlash != null) muzzleFlash.SetActive(false);
        }
    }
}
