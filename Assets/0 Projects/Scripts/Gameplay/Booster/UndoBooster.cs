using BallSort.Common.Command;
using Electron.Eject;
using Games.Core.Services;
using MNV;

namespace BallSort.Gameplay
{
    public class UndoBooster : ABaseBooster
    {
        [Inject] private readonly ICommandManager _commandManager;
        [Inject] private readonly IGameAudio _audio;
        [Inject] private readonly IGameHaptic _gameHaptic;
        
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

            _audio.Play(SfxId.Undo);
            _gameHaptic.Play(HapticType.Success);
            onComplete?.Invoke();
            return BoosterResult.Fail("No moves to undo!");
        }
    }
}
