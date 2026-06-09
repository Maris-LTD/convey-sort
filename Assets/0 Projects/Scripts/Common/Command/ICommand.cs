namespace VcGame.Common.Command
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}