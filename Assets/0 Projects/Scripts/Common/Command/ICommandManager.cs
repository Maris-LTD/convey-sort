namespace BallSort.Common.Command
{
    public interface ICommandManager
    {
        bool CanUndo { get; }
        bool CanRedo { get; }
        void ExecuteCommand(ICommand command);
        bool Undo();
        void Redo();
        void Clear();
        ICommand GetFirstUndo();
    }
}
