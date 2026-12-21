using UnityEngine;
using UnityEngine.EventSystems;

namespace PotionPlayable
{
    /// <summary>
    /// Same controls as the reference playable: touch anywhere.
    /// Tutorial: the potion is pulled to the finger (and the player shows its arrow).
    /// Destroy phase: the player's head is pulled to the finger.
    /// A translucent circle marks the touch point.
    /// </summary>
    public class DragInput : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private RectTransform _touchCircle;

        private bool _draggingPotion;
        private bool _draggingPlayer;

        private void Start()
        {
            if (_touchCircle != null) _touchCircle.gameObject.SetActive(false);
        }

        private void Update()
        {
            PotionGame game = PotionGame.Instance;
            if (game == null || _camera == null) return;

            if (game.CurrentPhase == PotionGame.Phase.End)
            {
                ReleaseAll(game);
                return;
            }

            if (_draggingPotion && game.CurrentPhase != PotionGame.Phase.Tutorial) ReleasePotion(game);

            if (Input.GetMouseButtonDown(0) && !IsOverUI())
            {
                Vector2 world = ToWorld(Input.mousePosition);
                game.OnTouch();

                if (game.CurrentPhase == PotionGame.Phase.Tutorial)
                {
                    if (game.Potion != null && game.Potion.Grab(world))
                    {
                        _draggingPotion = true;
                        if (game.Player != null) game.Player.ShowHint(true);
                    }
                }
                else if (game.Player != null)
                {
                    _draggingPlayer = true;
                    game.Player.BeginDrag(world);
                }

                if (_touchCircle != null && (_draggingPotion || _draggingPlayer)) _touchCircle.gameObject.SetActive(true);
            }

            if (Input.GetMouseButton(0) && (_draggingPotion || _draggingPlayer))
            {
                Vector2 world = ToWorld(Input.mousePosition);
                if (_draggingPotion && game.Potion != null) game.Potion.DragTo(world);
                if (_draggingPlayer && game.Player != null) game.Player.DragTo(world);
                if (_touchCircle != null) _touchCircle.position = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0)) ReleaseAll(game);
        }

        private void ReleasePotion(PotionGame game)
        {
            if (game.Potion != null) game.Potion.Release();
            if (game.Player != null && game.CurrentPhase == PotionGame.Phase.Tutorial) game.Player.ShowHint(false);
            _draggingPotion = false;
        }

        private void ReleaseAll(PotionGame game)
        {
            if (_draggingPotion) ReleasePotion(game);
            if (_draggingPlayer && game.Player != null) game.Player.EndDrag();
            _draggingPlayer = false;
            if (_touchCircle != null) _touchCircle.gameObject.SetActive(false);
        }

        private Vector2 ToWorld(Vector3 screen)
        {
            Vector3 w = _camera.ScreenToWorldPoint(screen);
            return new Vector2(w.x, w.y);
        }

        private static bool IsOverUI()
        {
            EventSystem es = EventSystem.current;
            return es != null && es.IsPointerOverGameObject();
        }
    }
}
