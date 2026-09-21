namespace BallSort.Gameplay.Services
{
    public class LoseConditionEvaluator
    {
        public bool CanAnyMoverEnter(IHolderService holderService)
        {
            if (holderService == null) return true;

            var holders = holderService.Holders;
            var moversOnSplines = holderService.GetMoversOnSplines();
            if (holders == null || moversOnSplines == null) return true;

            foreach (var mover in moversOnSplines)
            {
                foreach (var holder in holders)
                {
                    if (holder == null) continue;
                    if (holder.IsReleasing) return true;
                    if (holder.CanReceiveMoverByLogic(mover, out _)) return true;
                }
            }

            return false;
        }
    }
}
