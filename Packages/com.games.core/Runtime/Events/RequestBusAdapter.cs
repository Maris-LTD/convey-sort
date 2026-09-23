using System;
using BallSort.Common.Singleton;
using BallSort.Gameplay.Events;
using Electron.Eject;

namespace BallSort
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
            GameplayRequestBus.RegisterHandler(handler);
        }

        public void UnregisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            GameplayRequestBus.UnregisterHandler(handler);
        }

        public IDisposable RegisterHandlerAsDisposable<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            return GameplayRequestBus.RegisterHandlerAsDisposable(handler);
        }

        public TResponse Request<TRequest, TResponse>(TRequest request)
        {
            return GameplayRequestBus.Request<TRequest, TResponse>(request);
        }

        public bool TryRequest<TRequest, TResponse>(TRequest request, out TResponse response)
        {
            return GameplayRequestBus.TryRequest(request, out response);
        }

        public void Clear()
        {
            GameplayRequestBus.Clear();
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
