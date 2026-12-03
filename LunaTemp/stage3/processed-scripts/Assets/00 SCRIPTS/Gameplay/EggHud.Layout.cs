using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Saeeh
{
    public partial class EggHud
    {
        private readonly Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
        [SerializeField] private Image[] pocketIcons = new Image[4];
        [SerializeField] private TMPro.TMP_Text speed;
        [SerializeField] private Image sun, firstPocketIcon;
        [SerializeField] private GameObject dropControl, guideBanner;
        [SerializeField] private Slider tutorialRunBar;
        [SerializeField] private GameObject dailyBadge;
        [SerializeField] private Image phaseFrame;
        [SerializeField] private GameObject moveHand, holdHand, dropHand, tapHand;
        private GameObject activeTutorialHand;
        private bool moved;
        private string lastGuide;
        private float guideStart;

        [SerializeField] private GameObject bagPanel;
        [SerializeField] private Button blockPanel;
        [SerializeField] private Image[] tabFaces;
        [SerializeField] private GameObject[] tabLabels;
        [SerializeField] private EventTrigger[] slotDragEvents;
        [SerializeField] private BagCardView cardPrefab;
        private readonly List<BagCardView> cards = new List<BagCardView>();
        [SerializeField] private ScrollRect bagScroll;
        [SerializeField] private Image dragPreview;
        private int pocketRevision = -1;
        private readonly InventoryTabButton[] slotButtons = new InventoryTabButton[EggProgress.HotbarSize];

        private void InitializeBag()
        {
            Bind(blockPanel, ClosePanels);
            for (int i = 0; i < EggProgress.HotbarSize; i++)
            {
                int slot = i + 1;
                slotButtons[i] = (InventoryTabButton)hudButtons[5 + i];
                Bind(hudButtons[5 + i], () => UsePocket(slot));
                ConfigureBagDrag(slotDragEvents[i], () => session.PocketItem(slot));
            }
        }

        private Sprite ItemSprite(OwnedItem item)
        {
            var art = Array.Find(session.catalog.art, entry => entry.id == item.petId);
            return art == null ? null : item.state == ItemState.StoredEgg ? art.eggIcon : art.petIcon;
        }

        private void UsePocket(int slot)
        {
            var item = session.PocketItem(slot);
            PlayPopupSound();
            if (item == null) return;
            if (bagPanel.activeSelf) session.MoveHotbarItem(item, 0);
            else if (item.state == ItemState.StoredPet && session.player.IsSafe &&
                Vector3.Distance(session.player.transform.position, session.world.penPosition) < 8)
            {
                session.TogglePet(item);
            }
            else
            {
                session.player.SelectPocketItem(session.player.SelectedPocketItem == item ? null : item);
            }
        }

        private void RefreshBag()
        {
            lastRevision = session.Revision;
            foreach (Transform child in bagScroll.content)
                child.gameObject.SetActive(false);
            for (int i = 0; i < bagTabs.Length; i++)
            {
                bool selectedTab = tab == bagPages[i];
                var face = tabFaces[i];
                face.sprite = icons[selectedTab ? "btn_fr_inventory_on" : "btn_fr_inventory_off"];
                face.transform.localScale = Vector3.one * (selectedTab ? 1.3f : 1f);
                tabLabels[i].SetActive(selectedTab);
            }
            int index = 0;
            ItemState state = tab == "Eggs" ? ItemState.StoredEgg : ItemState.StoredPet;
            var items = session.Progress.items.FindAll(item => item.state == state && item.pocket == 0);
            items.Sort((a, b) =>
            {
                int tier = b.tier.CompareTo(a.tier);
                if (tier != 0) return tier;
                var left = session.Data.Pet(a.petId);
                var right = session.Data.Pet(b.petId);
                int rarity = right.rarity.CompareTo(left.rarity);
                return rarity != 0 ? rarity : string.CompareOrdinal(left.name, right.name);
            });
            foreach (var item in items) ShowBagCard(index++, item);
        }

        private void ShowBagCard(int index, OwnedItem item)
        {
            if (index == cards.Count) cards.Add(Instantiate(cardPrefab, bagScroll.content, false));
            BagCardView card = cards[index];
            Sprite sprite = ItemSprite(item);
            var icon = card.icon;
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            card.itemName.text = session.Data.Pet(item.petId).name;
            card.weight.text = $"({item.tier * 20}kg)";
            var button = card.button;
            Bind(button, () =>
            {
                PlayPopupSound();
                int slot = session.FirstFreePocket();
                if (slot > 0) session.MoveHotbarItem(item, slot);
            });
            ConfigureBagDrag(card.dragEvents, () => item);
            card.gameObject.SetActive(true);
        }

        private void ConfigureBagDrag(EventTrigger events, Func<OwnedItem> item)
        {
            events.triggers.Clear();
            AddDragEvent(events, EventTriggerType.BeginDrag, pointer =>
            {
                pointer.eligibleForClick = false;
                if (!bagPanel.activeSelf) return;
                var owned = item();
                if (owned == null) return;
                dragPreview.sprite = ItemSprite(owned);
                dragPreview.gameObject.SetActive(true);
                UpdatePreview(pointer);
            });
            AddDragEvent(events, EventTriggerType.Drag, UpdatePreview);
            AddDragEvent(events, EventTriggerType.EndDrag, pointer =>
            {
                if (!dragPreview.gameObject.activeSelf) return;
                dragPreview.gameObject.SetActive(false);
                for (int i = 0; i < EggProgress.HotbarSize; i++)
                    if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)hudButtons[5 + i].transform, pointer.position, pointer.pressEventCamera))
                    {
                        session.MoveHotbarItem(item(), i + 1);
                        return;
                    }
                if (RectTransformUtility.RectangleContainsScreenPoint(bagScroll.viewport, pointer.position, pointer.pressEventCamera))
                    session.MoveHotbarItem(item(), 0);
            });
            AddDragEvent(events, EventTriggerType.Scroll, pointer => bagScroll.OnScroll(pointer));
        }


        private void UpdatePreview(PointerEventData pointer)
        {
            if (dragPreview.gameObject.activeInHierarchy && RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)bagPanel.transform, pointer.position, pointer.pressEventCamera, out var point))
                dragPreview.transform.position = point;
        }

        private static void AddDragEvent(EventTrigger trigger, EventTriggerType type, Action<PointerEventData> action)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(data => action((PointerEventData)data));
            trigger.triggers.Add(entry);
        }

        private static readonly string[] tutorialHints = { "Steal an egg", "Place the Egg", "Hatch your egg!", "Run on the treadmill", "Move to the upgrade board" };
        private void RefreshTutorialHand(int step, bool nearEgg, bool canPlace, bool canHatch, PenItemDisplay incubator, bool canUpgrade)
        {
            var world = session.world;
            if (MenuOpen || step >= tutorialHints.Length || session.player.StunRemaining > 0f || (step == 2 && (!incubator || !incubator.Ready)) || (step == 4 && !world.MapBindings.TutorialBoardReady) || (step == 3 && session.Training))
            {
                world.HideDirection();
                ShowTutorialHand(null);
                return;
            }
            GameObject hand = null;
            Vector3 destination = world.penPosition;
            ModelView targetEgg = null;
            float markerHeight = 2.5f;
            if (step == 4)
            {
                destination = world.MapBindings.BoardTopCenter;
                markerHeight = destination.y + 0.6f;
                if (canUpgrade) hand = tapHand;
            }
            else if (session.player.HeldEgg) destination = world.TutorialSafePoint;
            else if (step == 0)
            {
                if (!moved)
                {
                    hand = moveHand;
                }
                else
                {
                    var egg = world.NearestEgg(session.player.transform.position, float.MaxValue, 0);
                    if (!egg)
                    {
                        ShowTutorialHand(null);
                        world.HideDirection();
                        return;
                    }
                    destination = egg.transform.position;
                    targetEgg = egg.model;
                    if (nearEgg) hand = holdHand;
                }
            }
            else if (step == 1 && canPlace) hand = dropHand;
            else if (step == 2)
            {
                destination = incubator.transform.position;
                targetEgg = incubator.model;
                if (canHatch) hand = tapHand;
            }
            else if (step == 3) destination = session.treadmillTrigger.bounds.center;
            if (!hand || targetEgg || step == 4) world.GuideTo(destination, targetEgg, markerHeight);
            else world.HideDirection();
            ShowTutorialHand(hand);
        }

        private void ShowTutorialHand(GameObject hand)
        {
            if (activeTutorialHand == hand) return;
            stick.GuideMovement = hand == moveHand;
            if (activeTutorialHand) activeTutorialHand.SetActive(false);
            activeTutorialHand = hand;
            if (hand) hand.SetActive(true);
        }

        private void RefreshGameHud()
        {
            var progress = session.Progress;
            stats.text = Number(progress.coins);
            speed.text = Number(progress.speedPower);
            int seconds = Mathf.CeilToInt(session.PhaseRemaining);
            phase.text = seconds >= 60 ? $"In {seconds / 60}m {seconds % 60:00}s" : $"In {seconds}s";
            phase.color = !session.IsNight && seconds < 10 ? Color.Lerp(Color.white, Color.red, Mathf.PingPong(Time.time * 4,1)) : Color.white;
            phaseFrame.sprite = icons[session.IsNight ? "fr_night" : "fr_day"];
            dailyBadge.SetActive(session.CanClaimDaily);
            sun.sprite = icons[session.IsNight ? "icon_night" : "icon_day"];
            if (MoveInput.sqrMagnitude > .01f || Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0) moved = true;
            var position = session.player.transform.position;
            bool inSafeZone = session.player.IsSafe && !session.player.HeldEgg;
            bool canHatch = inSafeZone && session.world.ReadyEggNearby(position);
            bool canUpgrade = inSafeZone && session.player.StunRemaining <= 0f && session.world.MapBindings.CanInteractWithTutorialBoard(position);
            var incubator = progress.tutorial == 2 ? session.world.TutorialIncubator : null;
            bool tutorialActive = progress.tutorial < tutorialHints.Length;
            hudButtons[0].gameObject.SetActive(!tutorialActive);
            hudButtons[1].gameObject.SetActive(!tutorialActive);
            bool showHint = tutorialActive && !MenuOpen &&
                (progress.tutorial != 2 || (incubator && incubator.Ready)) &&
                (progress.tutorial != 4 || session.world.MapBindings.TutorialBoardReady);
            float runProgress = session.TutorialRunProgress;
            bool showRunBar = progress.tutorial == 3 && runProgress > 0f && !MenuOpen;
            tutorialRunBar.gameObject.SetActive(showRunBar);
            if (showRunBar) tutorialRunBar.normalizedValue = runProgress;
            notice.text = session.Notice;
            bool canPlace = session.player.EggToPlace != null;
            dropControl.SetActive(!MenuOpen && session.player.StunRemaining <= 0f && (session.player.HeldEgg || canPlace));
            var stealTarget = session.player.NearbyStealableEgg;
            bool nearEgg = stealTarget && stealTarget.zone == 0;
            string message = null;
            if (showHint)
            {
                message = tutorialHints[progress.tutorial];
                if (progress.tutorial == 0)
                    message = session.player.HeldEgg ? "Move to safe zone" : !moved ? "Swipe joystick to move" :
                        nearEgg ? "Hold the button to steal!" : message;
                else if (progress.tutorial == 1 && !canPlace) message = "Go to the Pen";
                else if (progress.tutorial == 3 && session.Training) message = "Keep running!";
                else if (canUpgrade) message = "Tap to upgrade";
            }
            if (message != lastGuide)
            {
                lastGuide = message;
                guideStart = Time.time;
                if (message != null) guide.text = message;
            }
            guideBanner.SetActive(message != null);
            if (message != null)
            {
                float t = Mathf.Clamp01((Time.time - guideStart) / 0.25f) - 1f;
                guideBanner.transform.localScale = Vector3.one * (1f + t * t * (2.70158f * t + 1.70158f));
            }
            float stealProgress = session.player.HoldProgress;
            bool safeTarget = inSafeZone && (canHatch ||
                (session.world.MapBindings && session.world.MapBindings.NearbyPage(position) != null));
            interact.gameObject.SetActive(!MenuOpen && session.player.StunRemaining <= 0f && (stealTarget || safeTarget));
            bool showHatch = interact.gameObject.activeSelf && canHatch && !canUpgrade;
            hatchIcon.SetActive(showHatch);
            interactIcon.SetActive(!showHatch);
            RefreshTutorialHand(progress.tutorial, nearEgg, canPlace, canHatch, incubator, canUpgrade);
            holdBar.enabled = stealProgress > 0f;
            if (holdBar.enabled) holdStroke.SetFloat("_Progress", stealProgress);
            bool showHotbar = !session.player.HeldEgg;
            for (int i = 5; i <= 10; i++) hudButtons[i].gameObject.SetActive(showHotbar);
            if (!showHotbar && bagPanel.activeSelf) ClosePanels();
            var selectedPocketItem = session.player.SelectedPocketItem;
            if (selectedPocketItem != null && (selectedPocketItem.pocket == 0 ||
                session.PocketItem(selectedPocketItem.pocket) != selectedPocketItem))
            {
                session.player.SelectPocketItem(null);
                selectedPocketItem = null;
            }
            for (int i = 0; i < slotButtons.Length; i++)
            {
                slotButtons[i].SetSelected(selectedPocketItem != null && selectedPocketItem.pocket == i + 1);
                if (pocketRevision == session.Revision) continue;
                Image icon = i == 0 ? firstPocketIcon : pocketIcons[i - 1];
                var item = session.PocketItem(i + 1);
                icon.sprite = item != null ? ItemSprite(item) : null;
                icon.enabled = icon.sprite != null;
            }
            pocketRevision = session.Revision;
        }
    }
}
