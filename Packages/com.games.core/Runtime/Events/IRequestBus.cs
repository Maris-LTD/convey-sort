using System;

namespace Games.Core.Events
{
    public interface IRequestBus
    {
        void RegisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler);
        void UnregisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler);
        IDisposable RegisterHandlerAsDisposable<TRequest, TResponse>(Func<TRequest, TResponse> handler);
        TResponse Request<TRequest, TResponse>(TRequest request);
        bool TryRequest<TRequest, TResponse>(TRequest request, out TResponse response);
        void Clear();
    }
}
