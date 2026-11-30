using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Saeeh
{
    public partial class EggHud : MonoBehaviour
    {
        private GameController session;
        [SerializeField] internal LunaController playworks;
        [SerializeField] private RectTransform root;
        [SerializeField] private TMPro.TMP_Text stats, phase, notice, guide;
        [SerializeField] private RawImage holdBar;
        private Material holdStroke;
        [SerializeField] private Button[] hudButtons;
        [SerializeField] private VirtualStick stick;
        [SerializeField] private HoldButton interact;
        [SerializeField] private PortableLookArea lookArea;
        [SerializeField] private GameObject chaseWarning;
        [SerializeField] private RawImage chaseVignette;
        [SerializeField] private Image runTitleFill;
        [SerializeField] private AudioSource chaseMusic;
        internal PortableLookArea LookArea => lookArea;
        private string tab = "Inventory";
        [SerializeField] private Button[] bagTabs;
        private readonly string[] bagPages = { "Pets", "Eggs" };
        private void ToggleBag()
        {
            if (bagPanel.activeSelf) ClosePanels();
            else Open("Pets");
        }
        private int lastRevision = -1;
        public bool MenuOpen { get { return (bagPanel && bagPanel.activeSelf) || FeaturePopupOpen || playworks.EndCardVisible; } }
        public Vector2 MoveInput { get { return stick != null ? stick.Value : Vector2.zero; } }
        public bool InteractHeld { get { return interact != null && interact.Held; } }
        public void ReleaseInteract() { if (interact != null) interact.Held = false; }
        public void Initialize(GameController game)
        {
            session = game;
            playworks.Initialize(game);
            holdStroke = new Material(holdBar.material);
            holdBar.material = holdStroke;
            if (tutorialHand.parent != root) tutorialHand.SetParent(root, false);
            tutorialHand.SetAsLastSibling();
            foreach (var sprite in session.catalog.hudSprites) if (sprite) icons[sprite.name] = sprite;
            BindFullVersionPopup();
            Bind(hudButtons[0], () => Open("Settings"));
            Bind(hudButtons[1], () => Open("Daily"));
            Bind(hudButtons[2], () => session.player.Jump());
            Bind(hudButtons[4], OnDropPressed);
            Bind(hudButtons[10], ToggleBag);
            InitializeBag();
            for (int i = 0; i < bagTabs.Length; i++)
            {
                string target = bagPages[i];
                Bind(bagTabs[i], () =>
                {
                    if (tab != target) Open(target);
                    PlayPopupSound();
                });
            }
        }
        private void OnDropPressed()
        {
            var player = session.player;
            if (MenuOpen || player.StunRemaining > 0f) return;
            if (player.HeldEgg)
            {
                player.Drop();
                return;
            }
            var egg = player.EggToPlace;
            if (egg != null && !playworks.TryIncubateCTA()) session.Place(egg);
        }

        private void OnDestroy()
        {
            if (holdStroke) Destroy(holdStroke);
        }

        private static void Bind(Button button, Action action)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => action());
        }
        private void Update()
        {
            if (session == null) return;
            RefreshGameHud();
            RefreshChaseWarning();
            if (bagPanel.activeSelf && lastRevision != session.Revision) RefreshBag();
        }
        private void RefreshChaseWarning()
        {
            var egg = session.player.HeldEgg;
            var boss = egg ? session.world.guardians[egg.zone] : null;
            bool chased = boss && boss.IsChasing(session.player);
            bool show = chased && session.Progress.tutorial >= tutorialHints.Length;
            if (chaseWarning.activeSelf != show) chaseWarning.SetActive(show);
            if (show)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);
                chaseVignette.color = new Color(1f, 0.05f, 0.05f, 0.55f * Mathf.Lerp(0.6f, 1f, pulse));
                runTitleFill.color = Color.Lerp(new Color32(114, 0, 1, 255), new Color32(200, 0, 2, 255), pulse);
            }
            AudioClip music = chased && Time.time >= boss.ChaseMusicAt ? session.runMusic
                : !session.player.IsSafe ? null : session.IsNight ? session.nightMusic : session.dayMusic;
            if (chaseMusic.clip != music)
            {
                chaseMusic.Stop();
                chaseMusic.clip = music;
            }
            if (session.SoundEnabled && music && !chaseMusic.isPlaying) chaseMusic.Play();
            else if (!session.SoundEnabled && chaseMusic.isPlaying) chaseMusic.Stop();
        }
        public void Open(string name)
        {
            if (Array.IndexOf(bagPages, name) >= 0)
            {
                if (!bagPanel.activeSelf)
                {
                    ClosePanels();
                    PlayPopupSound();
                    bagPanel.SetActive(true);
                }
                ReleaseInteract();
                tab = name;
                RefreshBag();
                bagScroll.StopMovement();
                bagScroll.verticalNormalizedPosition = 1;
                return;
            }
            if (!featurePanels.TryGetValue(name, out var panel)) return;
            if (name != "Daily" && name != "Settings" && !session.player.IsSafe)
            {
                session.Notify("Return to the safe zone to manage your base.");
                return;
            }
            ShowFeaturePopup(panel);
        }
        public static string Number(double value)
        {
            if (value >= 1e15) return (value / 1e15).ToString("0.##") + "Q";
            if (value >= 1e12) return (value / 1e12).ToString("0.##") + "T";
            if (value >= 1e9) return (value / 1e9).ToString("0.##") + "B";
            if (value >= 1e6) return (value / 1e6).ToString("0.##") + "M";
            if (value >= 1000) return (value / 1000).ToString("0.##") + "K";
            return Math.Floor(value).ToString("0");
        }
        public static string Rarity(int value) { string[] names = { "Common", "Uncommon", "Rare", "Epic", "Legendary", "Mythic", "Secret", "Cosmic", "Eternal", "Divine" }; return names[Mathf.Clamp(value, 0, names.Length - 1)]; }
    }
}
