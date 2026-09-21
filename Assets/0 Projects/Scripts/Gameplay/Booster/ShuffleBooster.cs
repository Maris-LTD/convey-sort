using UnityEngine;

namespace BallSort.Gameplay
{
    public class ShuffleBooster : ABaseBooster
    {
        private readonly BoosterHolderSpotlight _spotlight = new();

        public override BoosterType BoosterType => BoosterType.Shuffle;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.Holder;

        public override void OnEnterPreUse()
        {
            _spotlight.Apply(Ctx?.HolderService, CanShuffle);
        }

        public override void OnExitPreUse()
        {
            _spotlight.Clear();
        }

        public override bool IsValidTarget(in BoosterTarget t)
        {
            return t.target is Holder holder && CanShuffle(holder);
        }

        private static bool CanShuffle(Holder holder)
        {
            if (holder == null || holder.IsCompleted || holder.IsEmpty)
                return false;

            if (!holder.CanShuffleRows)
                return false;

            bool canShuffle = true;
            foreach (var modifier in holder.Modifiers)
            {
                canShuffle = modifier.ModifyCanShuffle(canShuffle);
            }

            return canShuffle;
        }

        public override BoosterResult Apply(in BoosterTarget t, System.Action onComplete)
        {
            if (t.target is Holder holder)
            {
                Debug.Log($"[Booster] Applied booster: {BoosterType} on Holder");
                if (!holder.ShuffleMoversByRow(onComplete))
                {
                    onComplete?.Invoke();
                    return BoosterResult.Fail("Cannot shuffle this holder.");
                }

                return BoosterResult.Ok;
            }

            onComplete?.Invoke();
            return BoosterResult.Fail("Invalid target. Target must be a Holder.");
        }
    }
}
