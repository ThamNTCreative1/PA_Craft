using System.Collections;
using UnityEngine;

// Animation procedural cho monster ghép từ bộ phận rời: idle, đi bộ, đập 2 tay, gầm.
public class MonsterRig : MonoBehaviour
{
    public Transform body;   // pivot ở hông: thân + đầu + tay
    public Transform head;
    public Transform armL;
    public Transform armR;
    public Transform legL;
    public Transform legR;

    // tham số tư thế (độ)
    float lean;       // + là cúi về trước
    float armRaise;   // + là giơ tay về trước/lên
    float armSpread;  // dang tay sang ngang
    float headPitch;
    float crouch;     // hạ thân (theo chiều cao bind)
    float walkAmount;
    float walkPhase;
    float idleTime;

    Quaternion bodyR, headR, armLR, armRR, legLR, legRR;
    Vector3 bodyP, baseScale;
    float punch;

    void Awake()
    {
        bodyR = body.localRotation; bodyP = body.localPosition;
        headR = head.localRotation;
        armLR = armL.localRotation; armRR = armR.localRotation;
        legLR = legL.localRotation; legRR = legR.localRotation;
        baseScale = transform.localScale;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        idleTime += dt;
        float breathe = Mathf.Sin(idleTime * 2.4f);
        float swing = Mathf.Sin(walkPhase) * walkAmount;

        body.localRotation = bodyR * Quaternion.Euler(lean + breathe * 2f + walkAmount * 6f, swing * 6f, swing * 5f);
        // dồn trọng lượng: thân hạ xuống khi chân chạm đất (swing ~ 0)
        body.localPosition = bodyP + Vector3.up * (breathe * 0.015f - crouch + (Mathf.Abs(Mathf.Sin(walkPhase)) - 0.6f) * 0.06f * walkAmount);
        head.localRotation = headR * Quaternion.Euler(headPitch + breathe * 3f, 0f, 0f);
        float idleArm = breathe * 4f;
        armL.localRotation = armLR * Quaternion.Euler(-(armRaise + idleArm) + swing * 30f, 0f, -armSpread - 6f);
        armR.localRotation = armRR * Quaternion.Euler(-(armRaise + idleArm) - swing * 30f, 0f, armSpread + 6f);
        legL.localRotation = legLR * Quaternion.Euler(-swing * 28f, 0f, 0f);
        legR.localRotation = legRR * Quaternion.Euler(swing * 28f, 0f, 0f);

        if (punch > 0f)
        {
            punch -= dt * 2.5f;
            if (punch < 0f) punch = 0f;
        }
        transform.localScale = baseScale * (1f + Mathf.Sin(punch * Mathf.PI) * 0.08f);
    }

    IEnumerator Pose(float toLean, float toArm, float toSpread, float toHead, float toCrouch, float time)
    {
        float l0 = lean, a0 = armRaise, s0 = armSpread, h0 = headPitch, c0 = crouch;
        time /= Mathf.Max(0.1f, poseSpeed); // >1 = động tác nhanh hơn
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            float k = t / time;
            if (k > 1f) k = 1f;
            k = k * k * (3f - 2f * k);
            lean = Mathf.Lerp(l0, toLean, k);
            armRaise = Mathf.Lerp(a0, toArm, k);
            armSpread = Mathf.Lerp(s0, toSpread, k);
            headPitch = Mathf.Lerp(h0, toHead, k);
            crouch = Mathf.Lerp(c0, toCrouch, k);
            yield return null;
        }
    }

    // Giơ 2 tay lên rồi khom lưng đập xuống; kết thúc đúng lúc va chạm.
    public IEnumerator SmashDown()
    {
        // nặng nề: giơ tay chậm, gồng một nhịp rồi mới giáng xuống
        yield return StartCoroutine(Pose(-14f, 170f, 12f, -12f, 0f, 0.5f));
        yield return StartCoroutine(Pose(-18f, 178f, 14f, -16f, -0.02f, 0.18f));
        yield return StartCoroutine(Pose(38f, 55f, 4f, 10f, 0.12f, 0.14f));
    }

    public IEnumerator SmashRecover()
    {
        yield return StartCoroutine(Pose(40f, 50f, 4f, 10f, 0.14f, 0.25f));
        yield return StartCoroutine(Pose(0f, 0f, 0f, 0f, 0f, 0.5f));
    }

    public IEnumerator Roar()
    {
        punch = 1f;
        yield return StartCoroutine(Pose(-18f, 150f, 45f, -25f, 0f, 0.3f));
        punch = 1f;
        yield return new WaitForSeconds(0.6f);
        yield return StartCoroutine(Pose(0f, 0f, 0f, 0f, 0f, 0.4f));
    }

    public float poseSpeed = 1.4f; // tốc độ động tác đập/hồi/gầm

    public System.Action onFootstep; // mỗi bước chân nặng (rung camera)
    public float stepRate = 4.5f;    // rad/s của nhịp bước, thấp = chậm chạp

    // Quay người chậm tới hướng dir (độ/giây), có nhấc chân nhẹ
    IEnumerator TurnTo(Vector3 dir, float turnSpeed)
    {
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) yield break;
        Quaternion r1 = Quaternion.LookRotation(dir.normalized, Vector3.up);
        while (Quaternion.Angle(transform.rotation, r1) > 0.5f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, r1, turnSpeed * Time.deltaTime);
            walkAmount = Mathf.MoveTowards(walkAmount, 0.45f, Time.deltaTime * 2f);
            StepPhase();
            yield return null;
        }
        transform.rotation = r1;
    }

    void StepPhase()
    {
        float before = Mathf.Sin(walkPhase);
        walkPhase += Time.deltaTime * stepRate;
        float after = Mathf.Sin(walkPhase);
        if ((before < 0f) != (after < 0f) && walkAmount > 0.3f && onFootstep != null) onFootstep();
    }

    // Quay chậm -> bước nặng nề tới target -> quay mặt về lookAt
    public IEnumerator WalkTo(Vector3 target, Vector3 lookAt, float speed, float turnSpeed)
    {
        Vector3 move = target - transform.position;
        move.y = 0f;
        float dist = move.magnitude;
        if (dist > 0.3f)
        {
            yield return StartCoroutine(TurnTo(move, turnSpeed));
            float travelled = 0f;
            float v = 0f;
            Vector3 dir = move / dist;
            while (travelled < dist)
            {
                float remain = dist - travelled;
                // tăng tốc / hãm chậm như vật nặng
                float want = remain < speed * 0.6f ? speed * 0.45f : speed;
                v = Mathf.MoveTowards(v, want, speed * 1.2f * Time.deltaTime);
                float stepLen = v * Time.deltaTime;
                if (stepLen > remain) stepLen = remain;
                travelled += stepLen;
                transform.position += dir * stepLen; // y do MonsterGame bám mặt đất
                walkAmount = Mathf.MoveTowards(walkAmount, 1f, Time.deltaTime * 2f);
                StepPhase();
                yield return null;
            }
        }
        yield return StartCoroutine(TurnTo(lookAt - transform.position, turnSpeed));
        while (walkAmount > 0f)
        {
            walkAmount = Mathf.MoveTowards(walkAmount, 0f, Time.deltaTime * 3f);
            yield return null;
        }
    }
}
