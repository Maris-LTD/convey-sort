using BallSort.Common.Command;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class UndoBooster : ABaseBooster
    {
        public override BoosterType BoosterType => BoosterType.Undo;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.None;

        public override BoosterResult Apply(in BoosterTarget t, System.Action onComplete)
        {
            Debug.Log($"[Booster] Applied booster: {BoosterType}");
            
            if (CommandManager.Instance != null && CommandManager.Instance.CanUndo)
            {
                var undo = CommandManager.Instance.GetFirstUndo();
                if (undo is ReleaseMoverCommand releaseMoverCommand)
                {
                    releaseMoverCommand.OnUndoComplete += () => onComplete?.Invoke();
                }

                if (CommandManager.Instance.Undo())
                {
                    return BoosterResult.Ok;
                }
                return BoosterResult.Fail("No moves to undo!");
            }
            
            onComplete?.Invoke();
            return BoosterResult.Fail("No moves to undo!");
        }
    }
}
