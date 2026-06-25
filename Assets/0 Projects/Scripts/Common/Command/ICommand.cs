namespace BallSort.Common.Command
{
    public interface ICommand
    {
        void Execute();
        bool Undo();
    }
}