using UnityEngine;

namespace VcGame.Gameplay
{
    public class ShuffleBooster : ABaseBooster
    {
        public override BoosterType BoosterType => BoosterType.Shuffle;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.Holder;

        public override bool IsValidTarget(in BoosterTarget t)
        {
            if (t.target is Holder holder)
            {
                return !holder.IsCompleted() && !holder.IsEmpty();
            }
            return false;
        }

        public override BoosterResult Apply(in BoosterTarget t, System.Action onComplete)
        {
            if (t.target is Holder holder)
            {
                Debug.Log($"[Booster] Applied booster: {BoosterType} on Holder");
                holder.ShuffleMoversByRow(onComplete);
                return BoosterResult.Ok;
            }
            onComplete?.Invoke();
            return BoosterResult.Fail("Invalid target. Target must be a Holder.");
        }
    }
}
