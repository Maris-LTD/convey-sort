using System;
using Electron.Eject;
using Games.Core.Singletons;

namespace Games.Core.Events
{
    public class EventBusAdapter : PersistentMonoBehaviourSingleton<EventBusAdapter>, IEventBus, IEjectable
    {
        protected override void Awake()
        {
            base.Awake();
            Clear();
        }

        public void Publish<T>(T evt) where T : struct
        {
            GameEventBus.Publish(evt);
        }

        public void Subscribe<T>(Action<T> handler) where T : struct
        {
            GameEventBus.Subscribe(handler);
        }

        public void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            GameEventBus.Unsubscribe(handler);
        }

        public IDisposable SubscribeAsDisposable<T>(Action<T> listener) where T : struct
        {
            return GameEventBus.SubscribeAsDisposable(listener);
        }

        public void Clear()
        {
            GameEventBus.Clear();
        }

        public void Register(IScope scope)
        {
            scope.Register<IEventBus>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IEventBus>();
        }
    }
}
