using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Saeeh
{
    // Gameplay bindings for the unmodified layout imported from the original game.
    public class OriginalMapBindings : MonoBehaviour
    {
        private GameController session;
        [SerializeField] private Transform shops, machine, penUpgrade, treadmillUpgrade;
        [SerializeField] private MeshRenderer treadmillBoardMesh;
        [SerializeField] private SpriteRenderer treadmillNotification;
        [SerializeField] private Transform[] shopPoints;
        [SerializeField] private Button[] upgradeButtons;
        [SerializeField] private Canvas[] worldCanvases;
        [SerializeField] private WorldBillboard speedBillboard;
        [SerializeField] private MeshFilter fenceMesh;
        [SerializeField] private MeshRenderer fenceRenderer;
        [SerializeField] private TMP_Text speedText, treadmillLevel, treadmillPrice, penLevel, penDetail, penPrice;
        private static readonly string[] ShopPages = { "Inventory", "Shop", "Fuse" };
        internal bool NearUpgradeBoard([Bridge.Ref] Vector3 position)
        {
            return Near(penUpgrade, position) || (treadmillUpgrade && treadmillUpgrade.gameObject.activeInHierarchy && Near(treadmillUpgrade, position));
        }
        [SerializeField] private GameObject treadmillModel;
        private int displayedBase = -1;
        private int displayedTreadmill;
        private float refreshTime;
        public void Initialize(GameController game)
        {
            session = game;
            treadmillUpgrade.gameObject.SetActive(false);
            foreach (Canvas canvas in worldCanvases) canvas.worldCamera = game.GameplayCamera;
            foreach (Button button in upgradeButtons)
                if (button) button.enabled = false;
            if (speedBillboard) speedBillboard.Initialize(game.GameplayCamera);
            Refresh();
        }


        internal bool TutorialBoardReady { get; private set; }
        internal Vector3 BoardTopCenter { get; private set; }

        internal bool CanInteractWithTutorialBoard([Bridge.Ref] Vector3 position)
        {
            return session.Progress.tutorial == 4 && TutorialBoardReady && Near(treadmillUpgrade, position);
        }

        internal bool TryTutorialUpgrade([Bridge.Ref] Vector3 position)
        {
            return CanInteractWithTutorialBoard(position) && session.UpgradeTreadmill();
        }

        internal void RevealTreadmillBoard()
        {
            if (!treadmillUpgrade.gameObject.activeSelf) StartCoroutine(AnimateBoardReveal());
        }

        private System.Collections.IEnumerator AnimateBoardReveal()
        {
            Vector3 rest = treadmillUpgrade.localPosition;
            Vector3 size = treadmillUpgrade.localScale;
            var heightCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 4f),
                new Keyframe(0.45f, 1f, 0f, 0f), new Keyframe(1f, 0f, -2f, 0f));
            var scaleCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 3f),
                new Keyframe(0.6f, 1.12f, 0f, 0f), new Keyframe(1f, 1f, 0f, 0f));
            treadmillUpgrade.localScale = Vector3.zero;
            treadmillUpgrade.gameObject.SetActive(true);
            for (float t = 0f; t < 0.9f; t += Time.deltaTime)
            {
                treadmillUpgrade.localPosition = rest + Vector3.up * (0.6f * heightCurve.Evaluate(Mathf.Clamp01(t / 0.7f)));
                treadmillUpgrade.localScale = size * scaleCurve.Evaluate(t / 0.9f);
                yield return null;
            }
            treadmillUpgrade.localPosition = rest;
            treadmillUpgrade.localScale = size;
            treadmillNotification.transform.parent.gameObject.SetActive(true);
            Bounds board = treadmillBoardMesh.bounds;
            BoardTopCenter = new Vector3(board.center.x, Mathf.Max(board.max.y, treadmillNotification.bounds.max.y), board.center.z);
            TutorialBoardReady = true;
            session.hud.playworks.TreadmillBoardRevealed();
        }

        internal string NearbyPage([Bridge.Ref] Vector3 position)
        {
            if (NearUpgradeBoard(position) && (session.Progress.tutorial != 4 || TutorialBoardReady || Near(penUpgrade, position))) return "Upgrades";
            if (shops)
                for (int i = 0; i < shopPoints.Length; i++)
                    if (Near(shopPoints[i], position)) return ShopPages[i];
            return null;
        }
        private static bool Near(Transform target, [Bridge.Ref] Vector3 position) { return target && target.gameObject.activeInHierarchy && Vector3.Distance(target.position, position) < 3; }
        private void Update() { if (session != null && Time.time >= refreshTime) { refreshTime = Time.time + 0.25f; Refresh(); } }
        internal void Refresh()
        {
            int baseLevel = session.Progress.baseLevel;
            if (displayedBase != baseLevel)
            {
                fenceMesh.sharedMesh = session.catalog.fenceMeshes[baseLevel];
                fenceRenderer.sharedMaterial = session.catalog.fenceMaterials[baseLevel];
                displayedBase = baseLevel;
            }
            int level = session.Progress.treadmill;
            bool hasNext = level + 1 < session.Data.treadmills.Length;
            bool available = hasNext && (session.Progress.tutorial == 4 || session.Progress.coins >= session.Data.treadmills[level + 1].cost);
            treadmillNotification.transform.parent.gameObject.SetActive(available);
            if (displayedTreadmill != level)
            {
                ModelView prefab = session.catalog.ItemVisual("treadmill_" + (level + 1));
                if (prefab != null)
                {
                    if (treadmillModel != null) { treadmillModel.SetActive(false); Destroy(treadmillModel); }
                    var view = Instantiate(prefab, machine.position, machine.rotation, machine);
                    treadmillModel = view.gameObject;
                    view.DisableColliders();
                    displayedTreadmill = level;
                }
            }
            SetText(speedText, "+" + EggHud.Number(session.TrainingGain) + " Speed/Step");
            SetText(treadmillLevel, "Level " + (level + 1));
            SetText(treadmillPrice, level + 1 < session.Data.treadmills.Length ? "$" + EggHud.Number(session.Data.treadmills[level + 1].cost) : "MAX");
            SetText(penLevel, "Level " + (session.Progress.baseLevel + 1));
            SetText(penDetail, "Pets: " + session.Occupied + "/" + session.Capacity);
            SetText(penPrice, session.Progress.baseLevel + 1 < session.Data.bases.Length ? "$" + EggHud.Number(session.Data.bases[session.Progress.baseLevel].cost) : "MAX");
        }
        private static void SetText(TMP_Text text, string value)
        {
            if (text != null) text.text = value;
        }
    }
}
