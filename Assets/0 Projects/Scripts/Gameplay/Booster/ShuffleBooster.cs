using UnityEngine;

namespace VcGame.Gameplay
{
    public class ShuffleBooster : ABaseBooster
    {
        public override BoosterType BoosterType => BoosterType.Shuffle;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.Holder;

        public override BoosterResult Apply(in BoosterTarget t, System.Action onComplete)
        {
            Debug.Log($"[Booster] Applied booster: {BoosterType}");
            onComplete?.Invoke();
            return BoosterResult.Ok;
        }
    }
}
