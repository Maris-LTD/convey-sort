using UnityEngine;

namespace VcGame.Gameplay
{
    public class RemoveColorBooster : ABaseBooster
    {
        public override BoosterType BoosterType => BoosterType.RemoveColor;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.Holder;

        public override BoosterResult Apply(in BoosterTarget t)
        {
            if (t.target is Holder holder)
            {
                Debug.Log($"[Booster] Applied booster: {BoosterType} on Holder with linked track {holder.Data.linkedTrack}");
                return BoosterResult.Ok;
            }
            return BoosterResult.Fail("Invalid target. Target must be a Holder.");
        }
    }
}
