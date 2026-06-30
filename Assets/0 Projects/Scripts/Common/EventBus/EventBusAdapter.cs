using System;
using BallSort.Common.Singleton;
using BallSort.Gameplay.Events;
using Electron.Eject;

namespace BallSort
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
            GameplayEventBus.Publish(evt);
        }

        public void Subscribe<T>(Action<T> handler) where T : struct
        {
            GameplayEventBus.Subscribe(handler);
        }

        public void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            GameplayEventBus.Unsubscribe(handler);
        }

        public IDisposable SubscribeAsDisposable<T>(Action<T> listener) where T : struct
        {
            return GameplayEventBus.SubscribeAsDisposable(listener);
        }

        public void Clear()
        {
            GameplayEventBus.Clear();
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
