using UnityEngine;

namespace VcGame.Gameplay
{
    public class UndoBooster : ABaseBooster
    {
        public override BoosterType BoosterType => BoosterType.Undo;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.None;

        public override BoosterResult Apply(in BoosterTarget t, System.Action onComplete)
        {
            Debug.Log($"[Booster] Applied booster: {BoosterType}");
            onComplete?.Invoke();
            return BoosterResult.Ok;
        }
    }
}
