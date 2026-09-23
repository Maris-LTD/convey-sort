namespace Games.Core.Services
{
    public interface IGameToast
    {
        void Show(string message, float duration = 2f);
    }
}
