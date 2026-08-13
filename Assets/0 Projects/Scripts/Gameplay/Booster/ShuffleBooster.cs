using UnityEngine;

namespace BallSort.Gameplay
{
    public class ShuffleBooster : ABaseBooster
    {
        public override BoosterType BoosterType => BoosterType.Shuffle;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.Holder;

        public override bool IsValidTarget(in BoosterTarget t)
        {
            if (t.target is Holder holder)
            {
                if (holder.IsCompleted || holder.IsEmpty)
                    return false;


                if (!holder.CanShuffleRows)
                    return false;

                bool canShuffle = true;
                foreach (var mod in holder.Modifiers)
                {
                    canShuffle = mod.ModifyCanShuffle(canShuffle);
                }

                return canShuffle;
            }

            return false;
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