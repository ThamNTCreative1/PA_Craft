using UnityEngine;

// Third-person control: left half of the screen = floating joystick (move), right half = drag to turn the camera.
// Luna-safe: plain Input (touches + mouse fallback), no allocation per frame.
public class RoamController : MonoBehaviour
{
    [SerializeField] Transform cam;
    [SerializeField] RectTransform joyBase;
    [SerializeField] RectTransform joyKnob;
    public float moveSpeed = 5f;
    public float camDist = 6.5f;
    public float camHeight = 3.8f;
    public float lookHeight = 1.4f;
    public float xLimit = 3.4f;
    public float zMin = -3f;
    public float zMax = 62f;

    [HideInInspector] public Transform target;
    [HideInInspector] public Animator anim;
    [HideInInspector] public bool active;
    [HideInInspector] public bool lockAnim;
    [HideInInspector] public float yaw;
    [HideInInspector] public bool moved;        // true after the player first moves
    [HideInInspector] public bool showTutorial; // animate the joystick until the first move
    [SerializeField] GameObject tutLabel;       // "DRAG TO MOVE" text near the joystick
    [Tooltip("Touches that start on these (active) buttons are not used for move / look.")]
    public RectTransform[] blockRects;
    [Tooltip("Touches that start on these (active) rects always turn the camera, even on the left half (e.g. the centred swipe tutorial).")]
    public RectTransform[] lookRects;
    [Tooltip("Joystick stays at its home spot; touches on it move, touches anywhere else turn the camera.")]
    public bool fixedJoystick;
    float tutT;

    int joyId = -99;
    int lookId = -99;
    Vector2 joyStart;
    Vector2 lastLook;
    Vector2 move;
    Vector2 joyHome;
    bool running;

    void Start()
    {
        if (joyBase != null) joyHome = joyBase.anchoredPosition;
    }

    public void Begin(Transform t, Animator a, float speed)
    {
        target = t;
        anim = a;
        moveSpeed = speed;
        yaw = t.eulerAngles.y;
        active = true;
        running = false;
        moved = false;
        showTutorial = false;
        tutT = 0f;
        if (joyBase != null) joyBase.gameObject.SetActive(true);
    }

    // Screen rotated / resized: drop any held touch (its end event may never come) and move the joystick home.
    public void ResetInput(Vector2 home)
    {
        joyHome = home;
        joyId = -99;
        lookId = -99;
        move = Vector2.zero;
        if (joyBase != null) joyBase.anchoredPosition = home;
        if (joyKnob != null) joyKnob.anchoredPosition = Vector2.zero;
    }

    public void Stop()
    {
        active = false;
        move = Vector2.zero;
        joyId = -99;
        lookId = -99;
        if (joyBase != null) joyBase.gameObject.SetActive(false);
        if (tutLabel != null) tutLabel.SetActive(false);
    }

    void Update()
    {
        if (!active || target == null) return;
        ReadInput();
        UpdateTutorial();
        if (lockAnim) running = false;
        float dt = Time.deltaTime;
        Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y);
        float mag = dir.magnitude;
        if (mag > 1f) { dir /= mag; mag = 1f; }
        if (mag > 0.12f)
        {
            Vector3 p = target.position + dir * moveSpeed * mag * dt;
            if (p.x > xLimit) p.x = xLimit;
            if (p.x < -xLimit) p.x = -xLimit;
            if (p.z < zMin) p.z = zMin;
            if (p.z > zMax) p.z = zMax;
            target.position = p;
            moved = true;
            target.rotation = Quaternion.Slerp(target.rotation, Quaternion.LookRotation(dir), 12f * dt);
            if (!running && !lockAnim && anim != null) anim.Play("Run", 0, 0f);
            // while the animation is locked (hit / push back) Run was not played: keep 'running' false
            // so it is played as soon as the lock is released
            if (!lockAnim) running = true;
        }
        else
        {
            if (running && !lockAnim && anim != null) anim.Play("Idle", 0, 0f);
            running = false;
        }
    }

    void LateUpdate()
    {
        if (!active || target == null) return;
        Quaternion q = Quaternion.Euler(0f, yaw, 0f);
        // pull the camera in when it would go through the corridor walls
        Vector3 back = q * new Vector3(0f, 0f, -camDist);
        float wallX = xLimit + 0.2f;
        float cx = target.position.x + back.x;
        if (cx > wallX || cx < -wallX)
        {
            float edge = cx > 0f ? wallX : -wallX;
            float k = Mathf.Abs(back.x) > 0.001f ? (edge - target.position.x) / back.x : 1f;
            if (k < 0.3f) k = 0.3f;
            if (k > 1f) k = 1f;
            back *= k;
        }
        Vector3 want = target.position + back + Vector3.up * camHeight;
        float dt = Time.unscaledDeltaTime;
        if (dt > 0.1f) dt = 0.1f;
        cam.position = Vector3.Lerp(cam.position, want, 1f - Mathf.Exp(-10f * dt));
        cam.LookAt(target.position + Vector3.up * lookHeight + q * Vector3.forward * 2.5f);
    }

    // knob circles inside the base and the label pulses until the first real move
    void UpdateTutorial()
    {
        bool on = showTutorial && !moved && joyId == -99;
        if (tutLabel != null && tutLabel.activeSelf != on) tutLabel.SetActive(on);
        if (!on)
        {
            if (showTutorial && moved)
            {
                showTutorial = false;
                if (joyKnob != null && joyId == -99) joyKnob.anchoredPosition = Vector2.zero;
            }
            return;
        }
        tutT += Time.unscaledDeltaTime;
        float r = joyBase != null ? joyBase.rect.width * 0.3f : 60f;
        if (joyKnob != null) joyKnob.anchoredPosition = new Vector2(Mathf.Sin(tutT * 3f) * r, Mathf.Abs(Mathf.Cos(tutT * 1.5f)) * r);
        if (tutLabel != null)
        {
            float s = 1f + Mathf.Sin(tutT * 6f) * 0.06f;
            tutLabel.transform.localScale = new Vector3(s, s, 1f);
        }
    }

    void ReadInput()
    {
        float radius = Screen.height * 0.08f;
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                Pointer(t.fingerId, t.position, t.phase == TouchPhase.Began, t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled, radius);
            }
        }
        else
        {
            bool down = Input.GetMouseButtonDown(0);
            bool up = Input.GetMouseButtonUp(0);
            if (down || up || Input.GetMouseButton(0)) Pointer(-1, Input.mousePosition, down, up, radius);
        }
        // keyboard fallback for the editor
        float kx = Input.GetAxisRaw("Horizontal");
        float ky = Input.GetAxisRaw("Vertical");
        if (joyId == -99 && (kx != 0f || ky != 0f)) move = new Vector2(kx, ky);
        else if (joyId == -99) move = Vector2.zero;
    }

    bool InBlock(Vector2 pos)
    {
        return InRects(blockRects, pos);
    }

    static bool InRects(RectTransform[] rects, Vector2 pos)
    {
        if (rects == null) return false;
        for (int i = 0; i < rects.Length; i++)
        {
            RectTransform r = rects[i];
            if (r != null && r.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(r, pos, null)) return true;
        }
        return false;
    }

    void Pointer(int id, Vector2 pos, bool began, bool ended, float radius)
    {
        if (began && InBlock(pos)) return;
        if (began && fixedJoystick)
        {
            // fixed stick: grab it only near its centre (a bit bigger than the ring); everything else looks around
            Vector2 c = joyBase != null ? (Vector2)joyBase.position : Vector2.zero;
            float r = joyBase != null ? joyBase.rect.width * 0.5f * joyBase.lossyScale.x * 1.5f : radius;
            if (joyId == -99 && joyBase != null && (pos - c).magnitude <= r)
            {
                joyId = id;
                joyStart = c;
            }
            else if (lookId == -99)
            {
                lookId = id;
                lastLook = pos;
            }
        }
        else if (began)
        {
            if (pos.x < Screen.width * 0.5f && joyId == -99 && !InRects(lookRects, pos))
            {
                joyId = id;
                joyStart = pos;
                if (joyBase != null) joyBase.position = new Vector3(pos.x, pos.y, 0f);
            }
            else if (lookId == -99)
            {
                lookId = id;
                lastLook = pos;
            }
        }
        if (id == joyId)
        {
            Vector2 d = pos - joyStart;
            if (fixedJoystick && joyBase != null) radius = joyBase.rect.width * 0.5f * joyBase.lossyScale.x; // knob travel = ring size
            if (d.magnitude > radius) d = d.normalized * radius;
            move = d / radius;
            if (joyKnob != null) joyKnob.position = new Vector3(joyStart.x + d.x, joyStart.y + d.y, 0f);
            if (ended)
            {
                joyId = -99;
                move = Vector2.zero;
                if (joyBase != null) joyBase.anchoredPosition = joyHome;
                if (joyKnob != null) joyKnob.anchoredPosition = Vector2.zero;
            }
        }
        else if (id == lookId)
        {
            yaw += (pos.x - lastLook.x) * 200f / Screen.width;
            lastLook = pos;
            if (ended) lookId = -99;
        }
    }
}
