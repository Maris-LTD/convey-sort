using BallSort.Common.Command;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class UndoBooster : ABaseBooster
    {
        [Inject] private readonly ICommandManager _commandManager;

        public override BoosterType BoosterType => BoosterType.Undo;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.None;

        public override BoosterResult Apply(in BoosterTarget t, System.Action onComplete)
        {
            if (_commandManager != null && _commandManager.CanUndo)
            {
                var undo = _commandManager.GetFirstUndo();
                if (undo is ReleaseMoverCommand releaseMoverCommand)
                {
                    releaseMoverCommand.OnUndoComplete += () => onComplete?.Invoke();
                }

                if (_commandManager.Undo())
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
