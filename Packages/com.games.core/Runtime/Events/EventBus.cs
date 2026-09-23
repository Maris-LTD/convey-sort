using System;
using System.Collections.Generic;

namespace BallSort.Gameplay.Events
{
    /// <summary>
    /// A lightweight, type-safe, generic event bus for internal gameplay use.
    /// Supports both value type (struct) and reference type (class) messages.
    /// </summary>
    public class EventBus
    {
        private readonly Dictionary<Type, Delegate> _handlers = new();
        private readonly object _lock = new();

        /// <summary>
        /// Subscribes a listener to events of type T.
        /// </summary>
        /// <typeparam name="T">The event/message type (struct or class).</typeparam>
        /// <param name="listener">The callback to invoke when the event is published.</param>
        public void Subscribe<T>(Action<T> listener)
        {
            if (listener == null) return;

            var type = typeof(T);
            lock (_lock)
            {
                if (_handlers.TryGetValue(type, out var existingDel))
                {
                    _handlers[type] = Delegate.Combine(existingDel, listener);
                }
                else
                {
                    _handlers[type] = listener;
                }
            }
        }

        /// <summary>
        /// Unsubscribes a listener from events of type T.
        /// </summary>
        /// <typeparam name="T">The event/message type.</typeparam>
        /// <param name="listener">The callback to remove.</param>
        public void Unsubscribe<T>(Action<T> listener)
        {
            if (listener == null) return;

            var type = typeof(T);
            lock (_lock)
            {
                if (_handlers.TryGetValue(type, out var existingDel))
                {
                    var result = Delegate.Remove(existingDel, listener);
                    if (result == null)
                    {
                        _handlers.Remove(type);
                    }
                    else
                    {
                        _handlers[type] = result;
                    }
                }
            }
        }

        /// <summary>
        /// Publishes an event of type T to all subscribed listeners.
        /// This method is garbage-free (zero allocation) when invoking delegates.
        /// </summary>
        /// <typeparam name="T">The event/message type.</typeparam>
        /// <param name="eventData">The content of the message.</param>
        public void Publish<T>(T eventData)
        {
            Action<T> action = null;
            
            lock (_lock)
            {
                var type = typeof(T);
                if (_handlers.TryGetValue(type, out var existingDel))
                {
                    action = existingDel as Action<T>;
                }
            }

            // Invoke the multicast delegate outside the lock
            action?.Invoke(eventData);
        }

        /// <summary>
        /// Subscribes a listener to events of type T and returns a disposable handle.
        /// Disposing this handle will automatically unsubscribe the listener.
        /// </summary>
        public IDisposable SubscribeAsDisposable<T>(Action<T> listener)
        {
            Subscribe(listener);
            return new EventSubscription(() => Unsubscribe(listener));
        }

        /// <summary>
        /// Clears all event subscriptions from the event bus.
        /// </summary>
        public void Clear()
        {
            lock (_lock)
            {
                _handlers.Clear();
            }
        }
    }
}
