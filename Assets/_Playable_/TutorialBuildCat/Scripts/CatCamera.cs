using UnityEngine;

// Camera đứng gần sau lưng nhân vật: lúc hướng dẫn thì đứng yên nhìn vào chỗ cần đặt, lúc chơi tự do thì bám theo và kéo màn hình để xoay.
// Lúc kết thúc lùi ra xa theo tỉ lệ màn hình để thấy đủ bề ngang nhà.
public class CatCamera : MonoBehaviour
{
    public Camera cam;
    public Transform hero;
    public FreeBuilder builder;
    public Vector3 followPivot = new Vector3(0.5f, 1.4f, 0f);   // lệch phải + cao so với chân nhân vật
    public float followDistance = 3.7f, followDistancePortrait = 4.6f;   // khoảng cách tới nhân vật, càng nhỏ càng gần
    public float followPitch = 8f;                              // độ cúi lúc chơi tự do
    public float guidePitch = -8f, guideYaw = 0f;               // hướng nhìn lúc hướng dẫn (âm = ngửa lên)
    public float lookSpeed = 160f;
    public Vector3 target = new Vector3(36.3f, -4.2f, -17.5f);
    public float sideOffset = 2.3f;
    public float minDistance = 13.1f;
    public float fitHalfWidth = 6.45f;                                  // nửa bề ngang cần thấy tại nhà
    public Vector3 introOffset = new Vector3(0.9f, 1.55f, -4.4f);       // so với chân nhân vật
    public Vector3 introLook = new Vector3(0.25f, 1.45f, 0f);

    float blend, from, to, dur, t = 1f;   // 0 = intro, 1 = gần sau nhân vật, 2 = cả nhà, 3 = toàn cảnh cuối

    public void Snap(float pose) { guideFeet = hero.position; blend = from = to = pose; t = 1f; Apply(); }
    public void MoveTo(float pose, float seconds) { from = blend; to = pose; dur = Mathf.Max(0.01f, seconds); t = 0f; }

    float follow, followTo, followDur = 1f, yaw, pitch, pull = 99f;
    float sideNow = 1f, sideTo = 1f;
    Transform keepOut;
    MeshRenderer[] heroParts;
    bool heroShown = true;
    bool settle;            // đang tự hạ góc nhìn về followPitch, người chơi kéo thì thôi
    Vector3 guideFeet;      // chỗ đứng ban đầu: lúc hướng dẫn camera không chạy theo nhân vật để không mất chỗ cần đặt

    public void Follow(bool on, float seconds)
    {
        if (on) { yaw = guideYaw; pitch = guidePitch; settle = true; pull = 99f; sideNow = sideTo = 1f; }
        followTo = on ? 1f : 0f; followDur = Mathf.Max(0.01f, seconds);
    }

    public void Look(Vector2 d)
    {
        if (followTo < 1f) return;
        settle = false;
        yaw += d.x * lookSpeed; pitch = Mathf.Clamp(pitch - d.y * lookSpeed * 0.7f, -35f, 60f);
    }

    void LateUpdate()
    {
        follow = Mathf.MoveTowards(follow, followTo, Time.deltaTime / followDur);
        if (settle) { pitch = Mathf.MoveTowards(pitch, followPitch, Mathf.Abs(followPitch - guidePitch) / followDur * Time.deltaTime); settle = pitch != followPitch; }
        if (t < 1f) { t = Mathf.Min(1f, t + Time.deltaTime / dur); blend = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t)); }
        Apply();
        ShowHero(follow < 1f || pull > 1.3f);
        KeepNpcAway();
    }

    void Awake() { heroParts = hero.GetComponentsInChildren<MeshRenderer>(); }

    void Apply()
    {
        Vector3 p1; Quaternion r1;
        House(Mathf.Clamp01(blend - 2f), out p1, out r1);
        if (blend < 2f)
        {
            Vector3 pg; Quaternion rg; Behind(guideFeet, guidePitch, guideYaw, out pg, out rg);
            float k = Mathf.Clamp01(blend - 1f);
            p1 = Vector3.Lerp(pg, p1, k); r1 = Quaternion.Slerp(rg, r1, k);
        }
        if (blend < 1f)
        {
            Vector3 p0 = hero.position + introOffset;
            Quaternion r0 = Quaternion.LookRotation(hero.position + introLook - p0);
            p1 = Vector3.Lerp(p0, p1, blend); r1 = Quaternion.Slerp(r0, r1, blend);
        }
        if (follow > 0f)
        {
            Vector3 p2; Quaternion r2; FollowPose(out p2, out r2);
            float k = Mathf.SmoothStep(0f, 1f, follow);
            p1 = Vector3.Lerp(p1, p2, k); r1 = Quaternion.Slerp(r1, r2, k);
        }
        cam.transform.SetPositionAndRotation(p1, r1);
    }

    float HouseDistance()
    {
        float half = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * cam.aspect;
        return Mathf.Max(minDistance, fitHalfWidth / Mathf.Max(0.05f, half));
    }

    Vector3 Side(Quaternion rot) { return rot * Vector3.right * followPivot.x * Mathf.Clamp(cam.aspect, 0.55f, 1f); }

    // Vị trí sau lưng nhân vật, trả về khoảng cách. Khi ngửa lên thì không để camera chui xuống đất.
    float Behind(Vector3 feet, float pit, float yw, out Vector3 pos, out Quaternion rot)
    {
        rot = Quaternion.Euler(pit, yw, 0f);
        Vector3 back = rot * Vector3.back;
        float d = Mathf.Lerp(followDistancePortrait, followDistance, (cam.aspect - 0.6f) / 0.9f);
        if (back.y < -0.01f) d = Mathf.Min(d, (followPivot.y - 0.35f) / -back.y);
        pos = feet + Vector3.up * followPivot.y + Side(rot) + back * d;
        return d;
    }

    // Khoảng trống phía sau tính từ điểm nhìn, tối đa want
    float Clear(Vector3 pivot, Vector3 side, Vector3 back, float want)
    {
        if (side != Vector3.zero && (builder.Solid(pivot + side) || builder.Solid(pivot + side * 1.4f))) return 0f;
        pivot += side;
        float d = want;
        RaycastHit h;
        if (Physics.Raycast(pivot, back, out h, want, builder.mapMask)) d = Mathf.Max(0f, h.distance - 0.3f);
        for (float s = 0.3f; s < d; s += 0.25f) if (builder.Solid(pivot + back * s)) return Mathf.Max(0f, s - 0.4f);
        return d;
    }

    // Vùng cấm vô hình từ camera tới nhân vật: NPC chọn đường bằng Physics nên sẽ không đi ngang trước ống kính.
    // Layer Ignore Raycast: block, camera và nhân vật không dùng layer này.
    void KeepNpcAway()
    {
        if (keepOut == null)
        {
            keepOut = new GameObject("NpcKeepOut").transform; keepOut.gameObject.layer = 2;
            keepOut.gameObject.AddComponent<BoxCollider>().size = new Vector3(4.4f, 3f, 5f);
        }
        Vector3 fwd = cam.transform.forward; fwd.y = 0f;
        if (blend < 1f || blend > 1f || fwd.sqrMagnitude < 0.01f) { keepOut.gameObject.SetActive(false); return; }
        keepOut.gameObject.SetActive(true); fwd.Normalize();
        Vector3 p = cam.transform.position + fwd * 1.2f; p.y = hero.position.y + 1.5f;
        keepOut.SetPositionAndRotation(p, Quaternion.LookRotation(fwd));
    }

    // Camera bị dồn sát thì ẩn nhân vật để không che kín màn hình
    void ShowHero(bool on)
    {
        if (on == heroShown) return;
        heroShown = on;
        for (int i = 0; i < heroParts.Length; i++) heroParts[i].enabled = on;
    }

    void FollowPose(out Vector3 pos, out Quaternion rot)
    {
        float want = Behind(hero.position, pitch, yaw, out pos, out rot);
        Vector3 back = rot * Vector3.back, pivot = hero.position + Vector3.up * followPivot.y, side = Side(rot);
        // bên đang đứng bị block che nhiều thì đổi sang bên thoáng hơn (phải / giữa / trái), trượt từ từ
        float now = Clear(pivot, side * sideTo, back, want);
        if (now < want * 0.7f)
            for (int i = 1; i >= -1; i--) { float c = Clear(pivot, side * i, back, want); if (c > now + 0.6f) { now = c; sideTo = i; } }
        else if (sideTo != 1f && Clear(pivot, side, back, want) >= want) sideTo = 1f;
        sideNow = Mathf.MoveTowards(sideNow, sideTo, 4f * Time.deltaTime);
        side *= sideNow;
        float d = Mathf.Max(0.6f, Clear(pivot, side, back, want));
        if (!builder.Solid(pivot + side)) pivot += side;
        // bị che thì kéo sát ngay, hết che thì lùi ra từ từ
        pull = d < pull ? d : Mathf.MoveTowards(pull, d, 8f * Time.deltaTime);
        pos = pivot + back * pull;
        builder.lookPivot = pivot;
    }

    void House(float end, out Vector3 pos, out Quaternion rot)
    {
        float d = HouseDistance();
        float up = Mathf.Lerp(-0.4f, 1.4f, (d - 13f) / 9f);
        pos = target + new Vector3(sideOffset + end * 1.2f, up + end * 0.8f, -d - end * 0.8f);
        rot = Quaternion.LookRotation(target - pos);
    }
}
