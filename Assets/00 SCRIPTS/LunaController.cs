using System.Collections;
using Saeeh;
using UnityEngine;
using UnityEngine.UI;

public class LunaController : MonoBehaviour
{
    [LunaPlaygroundAsset("App Logo")] public Texture2D AppLogo;
    [LunaPlaygroundField("App Name")] public string AppName = "Steal An Egg: Egg Heist";
    [LunaPlaygroundField("Limit Time Play?")] public bool LimitTimePlay;
    [LunaPlaygroundField("Time Play")] public float TimePlay = 60f;
    [LunaPlaygroundField("CTA on Tutorial Completion")] public bool CTAOnTutorialCompletion;
    [LunaPlaygroundField("CTA on Steal Tap")] public bool CTAOnStealTap;
    [LunaPlaygroundField("CTA on Incubate Tap")] public bool CTAOnIncubateTap;
    [LunaPlaygroundField("CTA on Hatch Tap")] public bool CTAOnHatchTap;
    [LunaPlaygroundField("CTA on Egg Hatch")] public bool CTAOnEggHatch;
    [LunaPlaygroundField("CTA on Tutorial Treadmill Run")] public bool CTAOnTutorialTreadmillRun = true;
    [LunaPlaygroundField("CTA on Movement")] public bool CTAOnMovement;
    [LunaPlaygroundField("Seconds moving before Download")] [Range(3f, 4f)] public float MovementSeconds = 3.5f;
    [SerializeField] private Button[] CTA;
    [SerializeField] private HoldButton interactionButton;
    [SerializeField] private GameObject endCard;
    private GameController game;
    private float movedSeconds;
    private bool movementPopupShown;
    internal bool EndCardVisible => endCard && endCard.activeSelf;

    internal void Initialize(GameController session)
    {
        game = session;
    }

    private IEnumerator Start()
    {
        foreach (Button button in CTA) button.onClick.AddListener(OpenStore);
        interactionButton.Pressed += OnInteractionPressed;
        yield return new WaitForSeconds(TimePlay);
        Luna.Unity.LifeCycle.GameEnded();
        if (LimitTimePlay) ShowEndCard();
    }

    private void OnDestroy()
    {
        if (interactionButton) interactionButton.Pressed -= OnInteractionPressed;
        foreach (Button button in CTA)
            if (button) button.onClick.RemoveListener(OpenStore);
    }

    private void OnInteractionPressed()
    {
        if (!game || game.hud.MenuOpen || game.player.HeldEgg || game.player.StunRemaining > 0f) return;
        var player = game.player;
        bool open;
        if (!player.IsSafe) open = CTAOnStealTap && player.NearbyStealableEgg;
        else open = CTAOnHatchTap && game.world.ReadyEggNearby(player.transform.position);
        if (!open) return;
        game.hud.ReleaseInteract();
        OpenStore();
    }

    internal bool TryIncubateCTA()
    {
        if (!CTAOnIncubateTap) return false;
        game.PlayPlacementSound();
        OpenStore();
        return true;
    }

    internal void RecordMovement(float seconds)
    {
        if (!CTAOnMovement || movementPopupShown || game.hud.MenuOpen) return;
        movedSeconds += seconds;
        if (movedSeconds < Mathf.Clamp(MovementSeconds, 3f, 4f)) return;
        movementPopupShown = true;
        game.hud.OpenEndWallPopup();
        ShowEndCard();
    }

    internal void TutorialCompleted() { if (CTAOnTutorialCompletion) ShowEndCard(); }
    internal void TreadmillBoardRevealed() { if (CTAOnTutorialTreadmillRun) ShowEndCard(); }
    internal void EggHatched() { if (CTAOnEggHatch) ShowEndCard(); }

    private void ShowEndCard()
    {
        if (EndCardVisible) return;
        interactionButton.Held = false;
        endCard.SetActive(true);
    }

    private void OpenStore()
    {
        Luna.Unity.Playable.InstallFullGame();
    }
}
