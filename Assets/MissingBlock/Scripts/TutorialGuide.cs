using UnityEngine;
using UnityEngine.UI;

namespace MissingBlock
{
    /// Tutorial hints. Move: joystick handle orbits inside the frame. Tap: hand points at the target chest.
    public class TutorialGuide : MonoBehaviour
    {
        public enum Phase { None, Move, Tap, Block, Collect, Look }

        public MBAssets assets;
        public Camera cam;
        public MBJoystick joystick;   // Move hint: the knob circles inside the joystick
        public float idleReshow = 3f;
        public float arrowHeight = 1.05f;   // world height of the arrow tip above the chest pivot
        public float handleOrbitRadius = 70f;
        public Vector2 handOffset = new Vector2(10f, -10f);
        [Tooltip("Size of the tutorial hand (1 = sprite rect size).")]
        public float handScale = 0.65f;
        [Header("Look hint (figure 8)")]
        [Tooltip("Dashed horizontal figure 8 in the middle of the screen; the hand traces it. Move/scale this object to change the path.")]
        public RectTransform lookPath;
        public Sprite lookPathSprite;
        [Tooltip("Dark full-screen overlay shown behind the figure 8 during the look hint.")]
        public Image lookDim;
        public float lookDimAlpha = 0.55f;
        [Tooltip("Half width / half height of the traced curve, as a fraction of the LookPath rect (matches the drawn line).")]
        public Vector2 lookCurve = new Vector2(0.461f, 0.411f);
        public float lookSpeed = 2.2f;

        [Header("Scene refs (filled by Build UI)")]
        public RectTransform hand;
        public RectTransform textRect;
        [Tooltip("Gap between the top of the joystick and the \"Drag to move\" text (canvas units).")]
        public float textAboveJoystick = -10f;
        [Tooltip("Screen height fraction of the \"Tap to open\" text.")]
        public float tapTextY = 0.68f;
        Vector2 textAnchorMin, textAnchorMax, textPos; bool textSaved;
        public Text text;
        [Tooltip("\"Drag to move\" text above the joystick. Shown together with other hints until the player walks.")]
        public RectTransform moveTextRect;
        public bool MoveHint { get; private set; }
        public RectTransform arrow;   // UI arrow that follows the target chest on screen (SpriteRenderer isn't reliable in Luna)

        public Phase Current { get; private set; }
        public Transform TargetChest { get; set; }

        float hiddenAt = -1f; Phase pending;
        float t;
        RectTransform blockRect;

        void Awake() { if (hand) Set(Phase.None); }

        public void Build(Transform canvas)
        {
            text = UIKit.ShadowText("TutoText", canvas, "", assets.font, 48, Color.white, new Vector2(1000, 140), Vector2.zero, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.27f), new Vector2(0.5f, 0.5f));
            textRect = (RectTransform)text.transform.parent;   // container (label + black border copies)
            // fingertip of the hand sprite is near its top-left corner
            hand = UIKit.Image("Hand", canvas, assets.hand, new Vector2(230, 270), Vector2.zero, null, new Vector2(0.12f, 0.95f)).rectTransform;
            hand.SetAsLastSibling();

            // arrow above the target chest (UI, pointing down)
            arrow = UIKit.Image("ChestArrow", canvas, assets.arrow, new Vector2(110, 110), Vector2.zero, null, new Vector2(0.5f, 1f)).rectTransform;   // pivot = arrow tip
            arrow.localEulerAngles = new Vector3(0, 0, 180f);
            arrow.SetSiblingIndex(hand.GetSiblingIndex());
            BuildLookPath(canvas);
            BuildLookDim(canvas);
            BuildMoveText(canvas);
            Set(Phase.None);
        }

        public void BuildLookPath(Transform canvas)
        {
            if (lookPath || !lookPathSprite) return;
            var img = UIKit.Image("LookPath", canvas, lookPathSprite, new Vector2(620, 271), Vector2.zero, null, new Vector2(0.5f, 0.5f));
            img.raycastTarget = false;
            lookPath = img.rectTransform;
            lookPath.anchorMin = lookPath.anchorMax = new Vector2(0.5f, 0.5f);
            lookPath.anchoredPosition = Vector2.zero;
            lookPath.SetSiblingIndex(hand.GetSiblingIndex());
        }

        public void BuildLookDim(Transform canvas)
        {
            if (lookDim) return;
            var go = new GameObject("LookDim", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(canvas, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            lookDim = go.GetComponent<Image>();
            lookDim.color = new Color(0f, 0f, 0f, lookDimAlpha);
            lookDim.raycastTarget = false;
            rt.SetSiblingIndex(lookPath ? lookPath.GetSiblingIndex() : hand.GetSiblingIndex());
        }

        public void BuildMoveText(Transform canvas)
        {
            if (moveTextRect) return;
            var t = UIKit.ShadowText("MoveText", canvas, "Drag to move", assets.font, 48, Color.white, new Vector2(1000, 140), Vector2.zero, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.27f), new Vector2(0.5f, 0.5f));
            moveTextRect = (RectTransform)t.transform.parent;
            moveTextRect.SetSiblingIndex(textRect.GetSiblingIndex());
            moveTextRect.gameObject.SetActive(false);
        }

        /// Joystick hint (knob orbit + "Drag to move"), independent of the other hints.
        public void SetMoveHint(bool on)
        {
            if (MoveHint == on) return;
            MoveHint = on;
            if (moveTextRect)
            {
                moveTextRect.gameObject.SetActive(on);
                if (on && joystick != null)
                {
                    var j = (RectTransform)joystick.transform;
                    moveTextRect.anchorMin = j.anchorMin; moveTextRect.anchorMax = j.anchorMax;
                    // left-aligned with the joystick's left edge so the text never runs off screen
                    float left = j.anchoredPosition.x - j.rect.width * j.pivot.x;
                    moveTextRect.anchoredPosition = new Vector2(left + moveTextRect.rect.width * 0.5f,
                        j.anchoredPosition.y + j.rect.height * (1f - j.pivot.y) + textAboveJoystick + moveTextRect.rect.height * 0.5f);
                    foreach (var tx in moveTextRect.GetComponentsInChildren<Text>(true)) tx.alignment = TextAnchor.MiddleLeft;
                }
            }
            if (!on && joystick != null) joystick.ShowKnob(Vector2.zero);
        }

        public void Set(Phase p)
        {
            Current = p; t = 0;
            bool any = p != Phase.None;
            hand.gameObject.SetActive(p == Phase.Tap || p == Phase.Block || p == Phase.Collect || p == Phase.Look);
            textRect.gameObject.SetActive(any && p != Phase.Move);
            PlaceText(p);
            if (arrow) arrow.gameObject.SetActive(p == Phase.Move || p == Phase.Tap);
            if (lookPath) lookPath.gameObject.SetActive(p == Phase.Look);
            if (lookDim) { lookDim.gameObject.SetActive(p == Phase.Look); var c = lookDim.color; c.a = lookDimAlpha; lookDim.color = c; }
            text.text = p == Phase.Look ? "Drag to look around" : p == Phase.Move ? "Drag to move" : p == Phase.Tap ? "Tap to open" : p == Phase.Collect ? "Tap to collect!" : p == Phase.Block ? "Tap the block!" : "";
            hiddenAt = -1f;
        }

        /// "Drag to move" sits just above the joystick; other hints use the text's own place in the scene.
        void PlaceText(Phase p)
        {
            if (!textSaved) { textAnchorMin = textRect.anchorMin; textAnchorMax = textRect.anchorMax; textPos = textRect.anchoredPosition; textSaved = true; }
            if (p == Phase.Tap)
            {
                // above the chest so it doesn't collide with "Drag to move" over the joystick
                textRect.anchorMin = textRect.anchorMax = new Vector2(0.5f, tapTextY);
                textRect.anchoredPosition = Vector2.zero;
            }
            else
            {
                textRect.anchorMin = textAnchorMin; textRect.anchorMax = textAnchorMax; textRect.anchoredPosition = textPos;
            }
        }

        /// Hide for now; it comes back after `idleReshow` seconds unless the phase changes.
        public void HideTemporarily()
        {
            if (Current == Phase.None) return;
            pending = Current; Set(Phase.None); hiddenAt = Time.time;
        }

        public void SetBlockTarget(RectTransform r) { blockRect = r; }

        void Update()
        {
            t += Time.deltaTime;
            if (hiddenAt >= 0 && Time.time - hiddenAt > idleReshow) { hiddenAt = -1f; Set(pending); }

            if (arrow && arrow.gameObject.activeSelf && TargetChest)
            {
                Vector3 sp = cam.WorldToScreenPoint(TargetChest.position + Vector3.up * (arrowHeight + Mathf.Sin(Time.time * 4f) * 0.12f));
                bool visible = sp.z > 0f;
                arrow.localScale = visible ? Vector3.one : Vector3.zero;
                if (visible) arrow.position = new Vector3(Mathf.Clamp(sp.x, Screen.width * 0.08f, Screen.width * 0.92f), Mathf.Clamp(sp.y, Screen.height * 0.32f, Screen.height * 0.85f), 0f);
            }

            if (MoveHint && joystick != null)
            {
                float a = Time.time * 3.2f + Mathf.PI / 2f;
                joystick.ShowKnob(new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
            }

            switch (Current)
            {
                case Phase.Look:
                    {
                        if (lookPath)
                        {
                            float a = t * lookSpeed;
                            Rect r = lookPath.rect;
                            hand.position = lookPath.TransformPoint(new Vector3(r.center.x + r.width * lookCurve.x * Mathf.Sin(a),
                                                                                r.center.y + r.height * lookCurve.y * Mathf.Sin(2f * a), 0f));
                        }
                        hand.localScale = Vector3.one * handScale;
                        break;
                    }
                case Phase.Tap:
                case Phase.Collect:
                    if (TargetChest)
                    {
                        Vector3 sp = cam.WorldToScreenPoint(TargetChest.position + Vector3.up * (Current == Phase.Collect ? 0f : 0.45f));
                        if (sp.z > 0)
                        {
                            sp.x = Mathf.Clamp(sp.x, Screen.width * 0.1f, Screen.width * 0.85f);
                            sp.y = Mathf.Clamp(sp.y, Screen.height * 0.3f, Screen.height * 0.8f);   // keep the hand on screen when the chest is very close
                            hand.position = sp + (Vector3)handOffset * canvasScale;
                        }
                        hand.localScale = Vector3.one * handScale * (1f - 0.15f * Mathf.Abs(Mathf.Sin(t * 5f)));
                    }
                    break;
                case Phase.Block:
                    if (blockRect)
                    {
                        hand.position = blockRect.position + new Vector3(55f, -70f, 0) * canvasScale;
                        hand.localScale = Vector3.one * handScale * (1f - 0.15f * Mathf.Abs(Mathf.Sin(t * 5f)));
                    }
                    break;
            }
        }

        float canvasScale => hand && hand.parent ? hand.parent.lossyScale.x : 1f;
    }
}
