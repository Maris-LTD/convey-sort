using System;
using Electron.Eject;
using Games.Core.Singletons;

namespace Games.Core.Events
{
    public class RequestBusAdapter : PersistentMonoBehaviourSingleton<RequestBusAdapter>, IRequestBus, IEjectable
    {
        protected override void Awake()
        {
            base.Awake();
            Clear();
        }

        public void RegisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            GameRequestBus.RegisterHandler(handler);
        }

        public void UnregisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            GameRequestBus.UnregisterHandler(handler);
        }

        public IDisposable RegisterHandlerAsDisposable<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            return GameRequestBus.RegisterHandlerAsDisposable(handler);
        }

        public TResponse Request<TRequest, TResponse>(TRequest request)
        {
            return GameRequestBus.Request<TRequest, TResponse>(request);
        }

        public bool TryRequest<TRequest, TResponse>(TRequest request, out TResponse response)
        {
            return GameRequestBus.TryRequest(request, out response);
        }

        public void Clear()
        {
            GameRequestBus.Clear();
        }

        public void Register(IScope scope)
        {
            scope.Register<IRequestBus>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IRequestBus>();
        }
    }
}
