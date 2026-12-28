using UnityEngine;

// Đi bằng joystick + nhảy quanh nhà mèo; không xuyên nhà / cây, đứng được lên block đã đặt.
public class HeroMover : MonoBehaviour
{
    public CharacterWalker walker;
    public VirtualJoystick joystick;
    public Camera cam;
    public FreeBuilder builder;
    public float speed = 2.6f;
    public float turnSpeed = 720f;
    public float jumpHeight = 0.9f, jumpTime = 0.5f;
    public Vector2 minXZ = new Vector2(27f, -27f), maxXZ = new Vector2(46f, -9f);

    float groundY, velY;
    bool on;

    public void Begin() { groundY = transform.position.y; walker.Stop(); walker.externalControl = true; walker.externalMoving = false; on = true; }
    public void End() { on = false; walker.externalMoving = false; }
    public void Jump() { if (on && transform.position.y <= builder.FloorY(transform.position, groundY) + 0.02f) velY = 4f * jumpHeight / jumpTime; }

    public void Face(Vector3 p)
    {
        Vector3 d = p - transform.position; d.y = 0f;
        if (d.sqrMagnitude > 0.01f && joystick.Value.sqrMagnitude < 0.01f) transform.rotation = Quaternion.LookRotation(d);
    }

    void Update()
    {
        if (!on) return;
        Vector3 p = transform.position;
        Vector2 j = joystick.Value;
        bool moving = j.sqrMagnitude > 0.02f;
        if (moving)
        {
            Vector3 dir = Quaternion.Euler(0f, cam.transform.eulerAngles.y, 0f) * new Vector3(j.x, 0f, j.y);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
            Vector3 step = dir * speed * Time.deltaTime;
            // thử từng trục để trượt dọc theo tường
            Vector3 q = new Vector3(Mathf.Clamp(p.x + step.x, minXZ.x, maxXZ.x), p.y, p.z);
            if (!builder.Blocked(q)) p = q;
            q = new Vector3(p.x, p.y, Mathf.Clamp(p.z + step.z, minXZ.y, maxXZ.y));
            if (!builder.Blocked(q)) p = q;
        }
        float floor = builder.FloorY(p, groundY);
        if (velY > 0f || p.y > floor)
        {
            velY -= 8f * jumpHeight / (jumpTime * jumpTime) * Time.deltaTime;
            p.y += velY * Time.deltaTime;
            if (velY <= 0f && p.y <= floor) { p.y = floor; velY = 0f; }
        }
        else { p.y = floor; velY = 0f; }
        transform.position = p;
        walker.externalMoving = moving;
    }
}
