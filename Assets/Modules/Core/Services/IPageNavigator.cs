namespace Games.Core.Services
{
    public interface IPageNavigator
    {
        bool Open(string pageId, bool force = false);
    }
}
