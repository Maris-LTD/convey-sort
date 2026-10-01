using System;

namespace Games.Core.Events
{
    public interface IEventBus
    {
        void Publish<T>(T evt) where T : struct;
        void Subscribe<T>(Action<T> handler) where T : struct;
        void Unsubscribe<T>(Action<T> handler) where T : struct;
        IDisposable SubscribeAsDisposable<T>(Action<T> listener) where T : struct;
        void Clear();
    }
}
