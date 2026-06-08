using UnityEngine;

namespace VcGame.Gameplay
{
    public class UndoBooster : ABaseBooster
    {
        public override BoosterType BoosterType => BoosterType.Undo;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.None;

        public override BoosterResult Apply(in BoosterTarget t)
        {
            Debug.Log($"[Booster] Applied booster: {BoosterType}");
            return BoosterResult.Ok;
        }
    }
}
