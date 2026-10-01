namespace Games.Core.Services
{
    public interface IIapProductHandlerRegistry
    {
        void Register(IIapProductHandler handler);
        void Unregister(IIapProductHandler handler);
    }
}
