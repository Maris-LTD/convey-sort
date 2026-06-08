using UnityEngine;

namespace VcGame.Gameplay
{
    public class RemoveColorBooster : ABaseBooster
    {
        public override BoosterType BoosterType => BoosterType.RemoveColor;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.Holder;

        public override BoosterResult Apply(in BoosterTarget t, System.Action onComplete)
        {
            if (t.target is Holder holder)
            {
                Debug.Log($"[Booster] Applied booster: {BoosterType} on Holder with linked track {holder.Data.linkedTrack}");
                onComplete?.Invoke();
                return BoosterResult.Ok;
            }
            onComplete?.Invoke();
            return BoosterResult.Fail("Invalid target. Target must be a Holder.");
        }
    }
}
