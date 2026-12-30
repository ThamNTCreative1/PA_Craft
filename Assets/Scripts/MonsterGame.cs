using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Luồng chơi: tap -> monster đi tới vùng kế tiếp, đập; hết vùng -> gầm -> end + CTA trong suốt.
public class MonsterGame : MonoBehaviour
{
    public MonsterRig monster;
    public VoxelVillage castle;
    public Camera cam;
    public RectTransform progressFill;
    public RectTransform tutorial;
    public Button ctaButton;
    public Image progressFillImage;     // thanh xanh dạng Filled (ưu tiên hơn progressFill)
    public RectTransform tutorialHand;  // bàn tay chỉ vào map lúc hướng dẫn
    public RectTransform endCard;       // nền tối toàn màn hình
    public RectTransform endContent;    // tiêu đề + ảnh + nút, tự co theo màn hình
    public RectTransform playNow;
    public RectTransform canvasRect;
    public AudioSource sfx;
    public AudioSource bgmSource;
    public AudioClip footstepClip;
    public AudioClip smashClip;

    // ===== Luna Playground: tất cả nằm trong section "Default" =====
    [LunaPlaygroundField("Clicks to end", 0, "Default", false, "Số lần đập (click) để phá xong và hiện end card")]
    public int clicksToEnd = 7;
    [LunaPlaygroundAsset("BGM", 1, "Default")]
    public AudioClip bgmClip;
    [LunaPlaygroundField("BGM volume", 2, "Default")]
    public float bgmVolume = 0.5f;
    [LunaPlaygroundField("SFX volume", 3, "Default")]
    public float sfxVolume = 1f;

    [LunaPlaygroundField("Monster reach (world)", 4, "Default")]
    public float reach = 8f;
    [LunaPlaygroundField("Monster walk speed", 5, "Default")]
    public float walkSpeed = 6f;      // chậm, nặng nề
    public float turnSpeed = 70f;     // độ/giây khi quay người
    public float camDistance = 62f;   // không dùng nữa: camera tự vừa khung theo mapRadius
    public float camHeight = 6f;
    public float mapRadius = 24f;     // bán kính bao map (đơn vị world) để camera tự vừa khung
    public float fitMargin = 0.95f;   // < 1: lại gần hơn (map gần chạm mép hai bên)
    public Vector3 camDir = new Vector3(0.65f, 0.85f, -0.55f);
    public float portraitDistanceMul = 1.3f;
    public float idleHintDelay = 2f;
    public float footRadius = 1.8f;
    public float intactRadius = 2.5f; // click cách vùng còn nhà gần nhất dưới mức này = click trúng nhà
    public float mapMargin = 3f;      // lề trong mép map khi tiến lên
    public float impactDist = 7f;     // tâm cú đập cách quái (phía trước)
    [LunaPlaygroundField("Smash radius", 7, "Default")]
    public float smashRadius = 7.5f;  // bán kính vùng bị phá mỗi cú
    public float endFraction = 0.98f; // dự phòng: phá gần hết map trước khi đủ số click cũng kết thúc

    int hitIndex;
    int queued;
    Vector3 queuedPoint;
    bool busy;
    bool started;
    bool ended;
    float shake;
    float idleTimer;
    float progress;
    float progressShown;
    Transform camT;
    Transform monT;

    void Start()
    {
        camT = cam.transform;
        monT = monster.transform;
        ctaButton.gameObject.SetActive(false);
        ctaButton.onClick.AddListener(OnCTA);
        monster.onFootstep = OnFootstep;

        // quái đứng sẵn trên map (vị trí đặt trong scene), quay mặt về vùng đầu tiên
        Vector3 face = castle.NearestStructure(monT.position, 4f) - monT.position; // quay mặt vào nhà gần nhất
        face.y = 0f;
        if (face.sqrMagnitude > 0.01f) monT.rotation = Quaternion.LookRotation(face.normalized, Vector3.up);
        SetProgress(0f);
        UpdateCamera(1f);

        if (bgmSource != null && bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            bgmSource.volume = bgmVolume;
            bgmSource.Play();
        }
    }

    void Update()
    {
        if (!ended && Input.GetMouseButtonDown(0))
        {
            if (!introDone) introSpeed = 3.5f; // chạm lúc intro -> zoom nhanh vào quái
            else OnTap();
        }
        if (debugTrace && VoxelVillage.LastError != null && debugText != null && debugText.text != VoxelVillage.LastError)
        {
            debugText.gameObject.SetActive(true);
            debugText.text = VoxelVillage.LastError;
        }

        if (!busy && !ended)
        {
            idleTimer += Time.deltaTime;
        }
        bool showHint = introDone && !ended && !busy && (hitIndex == 0 || idleTimer > idleHintDelay);
        if (tutorial.gameObject.activeSelf != showHint) tutorial.gameObject.SetActive(showHint);
        if (showHint)
        {
            float s = 1f + Mathf.Sin(Time.time * 7f) * 0.08f;
            tutorial.localScale = new Vector3(s, s, 1f);
        }

        if (tutorialHand != null)
        {
            if (tutorialHand.gameObject.activeSelf != showHint) tutorialHand.gameObject.SetActive(showHint);
            if (showHint) UpdateHand();
        }

        progressShown = Mathf.MoveTowards(progressShown, progress, Time.deltaTime * 1.5f);
        if (progressFillImage != null) progressFillImage.fillAmount = progressShown;
        else progressFill.anchorMax = new Vector2(progressShown, 1f);

        float dt = Time.deltaTime;
        UpdateCamera(1f - Mathf.Exp(-3.5f * dt));
        if (shake > 0f)
        {
            shake -= dt * 2.2f;
            if (shake < 0f) shake = 0f;
        }
    }

    bool InMap(Vector3 p)
    {
        Transform ct = castle.transform;
        float s = ct.lossyScale.x;
        Vector3 l = p - ct.position;
        return Mathf.Abs(l.x) <= (castle.mapHalfExtents.x - mapMargin) * s && Mathf.Abs(l.z) <= (castle.mapHalfExtents.y - mapMargin) * s;
    }

    // Giữ điểm đứng trong mép map (chừa lề) để quái không bước ra ngoài
    Vector3 ClampInMap(Vector3 p)
    {
        Transform ct = castle.transform;
        float s = ct.lossyScale.x;
        float hx = (castle.mapHalfExtents.x - mapMargin) * s;
        float hz = (castle.mapHalfExtents.y - mapMargin) * s;
        Vector3 l = p - ct.position;
        if (l.x > hx) l.x = hx;
        if (l.x < -hx) l.x = -hx;
        if (l.z > hz) l.z = hz;
        if (l.z < -hz) l.z = -hz;
        Vector3 r = ct.position + l;
        r.y = monT.position.y;
        return r;
    }

    float FootHeight(Vector3 p)
    {
        float h = castle.StandHeightAt(p);
        float v = castle.StandHeightAt(p + new Vector3(footRadius, 0f, 0f)); if (v > h) h = v;
        v = castle.StandHeightAt(p - new Vector3(footRadius, 0f, 0f)); if (v > h) h = v;
        v = castle.StandHeightAt(p + new Vector3(0f, 0f, footRadius)); if (v > h) h = v;
        v = castle.StandHeightAt(p - new Vector3(0f, 0f, footRadius)); if (v > h) h = v;
        return h;
    }

    // Chỗ đứng để đập: điểm thấp nhất (sân trống) trên vòng quanh mục tiêu, ưu tiên gần quái
    Vector3 ChooseStand(Vector3 target)
    {
        Vector3 m = monT.position;
        Vector3 to = target - m;
        to.y = 0f;
        Vector3 best = m;
        float bestScore = float.MaxValue;
        // đứng tại chỗ nếu đã trong tầm và chỗ đứng thấp
        if (to.magnitude <= reach)
        {
            best = m;
            bestScore = FootHeight(m) * 3f;
        }
        for (int ring = 0; ring < 2; ring++)
        {
            float rad = ring == 0 ? reach : reach * 0.7f;
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI / 8f;
                Vector3 p = ClampInMap(target + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * rad);
                float score = FootHeight(p) * 3f + (p - m).magnitude * 0.3f;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = p;
                }
            }
        }
        best.y = m.y;
        return best;
    }

    // Chân quái luôn đứng trên mặt cao nhất dưới bàn chân (đất hoặc mái nhà), không xuyên nhà; leo/xuống chậm
    void LateUpdate()
    {
        Vector3 p = monT.position;
        float h = FootHeight(p);
        p.y = Mathf.MoveTowards(p.y, h, Time.deltaTime * (h > p.y ? 12f : 15f));
        monT.position = p;
    }

    // ===== Camera góc ngang sau lưng quái (kiểu Minecraft góc thứ ba) + intro toàn cảnh rồi zoom vào =====
    public float introHold = 1.0f;      // giữ góc toàn cảnh (giây)
    public float introDuration = 2.6f;  // thời gian bay xuống sau lưng quái
    public float introRadius = 60f;     // bán kính vùng thấy được ở góc toàn cảnh
    public float followDist = 17f;      // lùi sau lưng quái
    public float followHeight = 7f;     // cao hơn chân quái
    public float lookHeight = 6f;       // nhìn vào ngang ngực quái
    public float lookAhead = 6f;        // nhìn lố về trước (thấy nhà đang đập)
    public float sideAngle = 28f;       // lệch sang phải (góc 3/4 như ảnh mẫu)
    public float camYawSpeed = 3.5f;
    public float camClearance = 3f;     // bán kính trống quanh camera
    float introT;
    bool introDone;
    float introSpeed = 1f;
    float camYaw;
    bool camYawInit;

    float sideCur;
    bool sideInit;
    float sideTimer;

    Vector3 CamPos(float yaw, Vector3 mp, float mul)
    {
        Vector3 back = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        Vector3 p = mp - back * followDist * mul + Vector3.up * followHeight * mul;
        // giữ khoảng trống quanh camera (không sát tường/tháp bên cạnh)
        float under = castle.HeightAt(p);
        float r = camClearance;
        float v = castle.HeightAt(p + new Vector3(r, 0f, 0f)); if (v > under) under = v;
        v = castle.HeightAt(p - new Vector3(r, 0f, 0f)); if (v > under) under = v;
        v = castle.HeightAt(p + new Vector3(0f, 0f, r)); if (v > under) under = v;
        v = castle.HeightAt(p - new Vector3(0f, 0f, r)); if (v > under) under = v;
        under += 2f;
        if (p.y < under) p.y = under;
        return p;
    }

    // số nấc nâng (mỗi nấc 2.5) để nhìn thấy quái không bị nhà che
    int RaiseNeeded(Vector3 p, Vector3 seeTo)
    {
        // nhìn thấy đầu, ngực quái và chỗ sắp đập
        Vector3 mp = monT.position;
        Vector3 fwd = monT.forward; fwd.y = 0f;
        Vector3 t0 = mp + Vector3.up * 9f, t1 = seeTo, t2 = mp + fwd.normalized * (lookAhead + 2f) + Vector3.up * 4f;
        for (int it = 0; it < 8; it++)
        {
            if (!Blocked(t0, p) && !Blocked(t1, p)) return it;
            p.y += 2.5f;
        }
        return 8;
    }

    bool Blocked(Vector3 from, Vector3 to)
    {
        for (int k = 1; k < 12; k++)
        {
            Vector3 q = Vector3.Lerp(from, to, k / 12f);
            if (q.y < castle.HeightAt(q) + 0.3f) return true;
        }
        return false;
    }

    void UpdateCamera(float lerp)
    {
        float aspect = (float)Screen.width / Screen.height;
        Vector3 mf = monT.forward;
        mf.y = 0f;
        if (mf.sqrMagnitude < 0.0001f) mf = Vector3.forward;
        mf.Normalize();
        float aspectMul = aspect < 1f ? portraitDistanceMul : 1f;
        Vector3 mp = monT.position;
        Vector3 seeTo = mp + Vector3.up * (lookHeight + 1f);
        float monYaw = Mathf.Atan2(mf.x, mf.z) * Mathf.Rad2Deg;
        // chọn góc lệch không bị nhà che (ưu tiên góc đang dùng), cùng mức thì giữ góc cũ
        sideTimer -= Time.deltaTime;
        if (!sideInit) { sideCur = sideAngle; sideInit = true; }
        if (sideTimer <= 0f)
        {
            sideTimer = 0.2f;
            float bestSide = sideCur;
            int bestRaise = RaiseNeeded(CamPos(monYaw + sideCur, mp, aspectMul), seeTo);
            if (bestRaise > 0)
            {
                float[] cands = { sideAngle, -sideAngle, 0f, sideAngle * 1.8f, -sideAngle * 1.8f, sideAngle * 2.8f, -sideAngle * 2.8f };
                for (int c = 0; c < cands.Length; c++)
                {
                    int r = RaiseNeeded(CamPos(monYaw + cands[c], mp, aspectMul), seeTo);
                    if (r < bestRaise) { bestRaise = r; bestSide = cands[c]; }
                }
            }
            sideCur = bestSide;
        }
        float wantYaw = monYaw + sideCur;
        if (!camYawInit) { camYaw = wantYaw; camYawInit = true; }
        camYaw = Mathf.LerpAngle(camYaw, wantYaw, 1f - Mathf.Exp(-camYawSpeed * Time.deltaTime));
        Vector3 playPos = CamPos(camYaw, mp, aspectMul);
        playPos.y += RaiseNeeded(playPos, seeTo) * 2.5f;
        Vector3 look = mp + Vector3.up * lookHeight + mf * lookAhead;
        Quaternion playRot = Quaternion.LookRotation(look - playPos, Vector3.up);

        if (!introDone)
        {
            introT += Time.deltaTime * introSpeed;
            float halfV = cam.fieldOfView * 0.5f * Mathf.Deg2Rad;
            float halfH = Mathf.Atan(Mathf.Tan(halfV) * aspect);
            float half = halfH < halfV ? halfH : halfV;
            float dist = introRadius * fitMargin / Mathf.Sin(half);
            Vector3 focus = castle.transform.position + Vector3.up * camHeight;
            Vector3 introPos = focus + camDir.normalized * dist;
            Quaternion introRot = Quaternion.LookRotation(-camDir.normalized, Vector3.up);
            float k = Mathf.Clamp01((introT - introHold) / introDuration);
            float e = k * k * (3f - 2f * k);
            camT.position = Vector3.Lerp(introPos, playPos, e) + Vector3.up * (Mathf.Sin(e * Mathf.PI) * 0.12f * dist);
            camT.rotation = Quaternion.Slerp(introRot, playRot, e);
            if (k >= 1f) introDone = true;
        }
        else
        {
            camT.position = Vector3.Lerp(camT.position, playPos, lerp);
            camT.rotation = Quaternion.Slerp(camT.rotation, playRot, lerp);
        }
        if (shake > 0f)
        {
            camT.position += new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f) * shake * 0.45f;
        }
    }

    // Bàn tay chỉ vào map ngay trước mặt quái, nhấp xuống như đang tap
    void UpdateHand()
    {
        Vector3 fwd = monT.forward;
        fwd.y = 0f;
        Vector3 world = monT.position + fwd.normalized * impactDist;
        world.y = castle.HeightAt(world);
        Vector3 sp = cam.WorldToScreenPoint(world);
        float cycle = Mathf.Repeat(Time.time * 1.2f, 1f);
        float press = cycle < 0.5f ? Mathf.Sin(cycle * 2f * Mathf.PI) : 0f; // nhấn rồi nhả
        float k = tutorialHand.lossyScale.x;
        tutorialHand.position = new Vector3(sp.x + 30f * k * (1f - press), sp.y - 30f * k * (1f - press), 0f);
        float s = 1f - press * 0.15f;
        tutorialHand.localScale = new Vector3(s, s, 1f);
    }

    void SetProgress(float v)
    {
        progress = v;
    }

    // Điểm click trên map: dò tia camera theo heightmap (không cần collider/Physics)
    Vector3 PickPoint(Vector3 screenPos)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        float step = 0.5f;
        for (float t = 0f; t < 400f; t += step)
        {
            Vector3 p = ray.GetPoint(t);
            if (p.y <= castle.HeightAt(p)) return p;
        }
        // trượt ra ngoài map: lấy giao với mặt sân
        float groundY = castle.transform.position.y + castle.groundHeight * castle.transform.lossyScale.y;
        if (Mathf.Abs(ray.direction.y) > 0.001f)
        {
            float k = (groundY - ray.origin.y) / ray.direction.y;
            if (k > 0f) return ray.GetPoint(k);
        }
        return monT.position + monT.forward * reach;
    }

    void OnTap()
    {
        Vector3 p;
        try
        {
            p = PickPoint(Input.mousePosition);
        }
        catch (System.Exception e)
        {
            ShowError("pick", e);
            p = monT.position + monT.forward * reach;
        }
        OnTapAt(p);
    }

    // Hiện lỗi runtime lên màn hình (để chẩn đoán trên build Luna không cần mở console)
    public Text debugText;
    void ShowError(string where, System.Exception e)
    {
        string msg = "ERR " + where + ": " + e.Message;
        Debug.LogError(msg);
        errorText = msg;
        Trace(msg);
    }

    // Theo dõi từng bước trên màn hình (chẩn đoán build Luna). Tắt bằng debugTrace = false khi xong.
    public bool debugTrace = false;
    string errorText = "";
    void Trace(string step)
    {
        if (debugText == null || !debugTrace) return;
        debugText.gameObject.SetActive(true);
        debugText.text = step + (errorText.Length > 0 ? "\n" + errorText : "");
    }

    public void OnTapAt(Vector3 point)
    {
        idleTimer = 0f;
        if (!started)
        {
            started = true;
            Luna.Unity.LifeCycle.GameStarted();
        }
        if (busy)
        {
            // nhớ chỗ click gần nhất, đập tiếp sau khi xong cú hiện tại
            queued = 1;
            queuedPoint = point;
            return;
        }
        Trace("0 tap");
        StartCoroutine(Attack(point));
    }

    IEnumerator Attack(Vector3 click)
    {
        busy = true;
        while (true)
        {
            // Dò theo hướng click: nhà còn nguyên đầu tiên chắn đường là mục tiêu.
            // Quái không đi xuyên nhà: chỉ bước lên phần đã bị phá phía trước.
            Vector3 m = monT.position;
            Vector3 dir = click - m;
            dir.y = 0f;
            float clickDist = dir.magnitude;
            if (clickDist < 0.01f) break;
            dir /= clickDist;

            int region = -1;
            float hitS = 0f;
            float freeS = 0f; // quãng đường trống (đã phá / sân) đi được, còn trong map
            try
            {
                for (float s = 1f; s <= clickDist + reach; s += 0.5f)
                {
                    Vector3 p = m + dir * s;
                    if (!InMap(p)) break;
                    int r = castle.RegionAt(p);
                    if (r >= 0)
                    {
                        region = r;
                        hitS = s;
                        break;
                    }
                    freeS = s;
                }
            }
            catch (System.Exception e)
            {
                ShowError("scan", e);
                region = 0; // lỗi dò -> vẫn đập tại chỗ theo hướng click
                hitS = reach * 0.5f;
            }
            Trace("1 scan region=" + region + " hit=" + hitS);

            if (region < 0)
            {
                // hướng click trống hết -> chỉ tiến lên tới chỗ click (trong map), chưa có gì để đập
                float go = clickDist < freeS ? clickDist : freeS;
                yield return monster.StartCoroutine(monster.WalkTo(m + dir * go, m + dir * (go + 1f), walkSpeed, turnSpeed));
            }
            else
            {
                // nhà chắn trong tầm tay -> đứng yên quay rồi đập; xa hơn -> tiến lên phần đã phá cho tới khi trong tầm
                Vector3 stand = m;
                if (hitS > reach * 0.8f) stand = m + dir * (hitS - reach * 0.7f);
                yield return monster.StartCoroutine(monster.WalkTo(stand, m + dir * hitS, walkSpeed, turnSpeed));
                Trace("2 walked");
                yield return monster.StartCoroutine(monster.SmashDown());
                Trace("3 smashed");
                // chỉ phá vùng tròn PHÍA TRƯỚC mặt quái (nơi 2 tay đập xuống)
                Vector3 fwd = monT.forward;
                fwd.y = 0f;
                fwd.Normalize();
                try
                {
                    int nb = castle.BreakArea(monT.position + fwd * impactDist, smashRadius, monT.position, fwd);
                    Trace("4 broken=" + nb + " total=" + castle.Count);
                }
                catch (System.Exception e)
                {
                    ShowError("break", e);
                }
                try
                {
                    if (sfx != null && smashClip != null) sfx.PlayOneShot(smashClip, sfxVolume);
                }
                catch (System.Exception e)
                {
                    ShowError("sfx", e);
                }
            }

            if (region < 0)
            {
                if (queued > 0)
                {
                    queued = 0;
                    click = queuedPoint;
                    continue;
                }
                break;
            }
            shake = 1f;
            hitIndex++;
            int need = clicksToEnd < 1 ? 1 : clicksToEnd;
            float frac = (float)hitIndex / need;
            SetProgress(frac > 1f ? 1f : frac);

            yield return monster.StartCoroutine(monster.SmashRecover());
            Trace("5 recovered hits=" + hitIndex);

            if (hitIndex >= need || castle.BrokenFraction >= endFraction)
            {
                // phá đủ -> phần còn lại sụp nốt rồi kết thúc
                castle.BreakAll(monT.position);
                if (sfx != null && smashClip != null) sfx.PlayOneShot(smashClip, sfxVolume); // phần còn lại sụp nốt
                shake = 1f;
                yield return StartCoroutine(EndGame());
                yield break;
            }
            if (queued > 0)
            {
                queued = 0;
                click = queuedPoint;
                continue;
            }
            break;
        }
        busy = false;
        idleTimer = 0f;
    }

    IEnumerator EndGame()
    {
        ended = true;
        busy = true;
        yield return new WaitForSeconds(0.3f);
        yield return monster.StartCoroutine(monster.Roar());
        Luna.Unity.LifeCycle.GameEnded();
        if (endCard != null)
        {
            if (progressFillImage != null) progressFillImage.transform.parent.gameObject.SetActive(false);
            endCard.gameObject.SetActive(true);
        }
        ctaButton.gameObject.SetActive(true); // chạm bất kỳ đâu (kể cả Play Now) -> CTA
    }

    void OnFootstep()
    {
        if (shake < 0.3f) shake = 0.3f; // bước chân nặng rung nhẹ màn hình
        if (sfx != null && footstepClip != null) sfx.PlayOneShot(footstepClip, sfxVolume * 0.75f);
    }

    void OnCTA()
    {
        Luna.Unity.Playable.InstallFullGame();
    }
}
