namespace Playable.PetRescue
{
    public sealed class LunaController
    {
        private bool _ended;
        public void NotifyWin() { EndOnce(); }
        public void NotifyLose() { EndOnce(); }
        public void NotifyEndGame() { EndOnce(); }
        private void EndOnce()
        {
            if (_ended) return;
            _ended = true;
            Luna.Unity.LifeCycle.GameEnded();
        }
        public void OpenStoreFromGesture()
        {
            if (!_ended) return;
            Luna.Unity.Playable.InstallFullGame();
        }
    }
}
