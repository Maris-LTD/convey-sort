using System;

namespace BallSort.Gameplay.Events
{
    /// <summary>
    /// A static wrapper around a default EventBus instance for convenient global access in gameplay systems.
    /// </summary>
    public static class GameplayEventBus
    {
        private static readonly EventBus _default = new();

        /// <summary>
        /// Gets the default EventBus instance.
        /// </summary>
        public static EventBus Default => _default;

        /// <summary>
        /// Subscribes a listener to events of type T on the default event bus.
        /// </summary>
        /// <typeparam name="T">The event/message type.</typeparam>
        /// <param name="listener">The callback to invoke when the event is published.</param>
        public static void Subscribe<T>(Action<T> listener)
        {
            _default.Subscribe(listener);
        }

        /// <summary>
        /// Unsubscribes a listener from events of type T on the default event bus.
        /// </summary>
        /// <typeparam name="T">The event/message type.</typeparam>
        /// <param name="listener">The callback to remove.</param>
        public static void Unsubscribe<T>(Action<T> listener)
        {
            _default.Unsubscribe(listener);
        }

        /// <summary>
        /// Subscribes a listener to events of type T and returns a disposable handle.
        /// Disposing this handle will automatically unsubscribe the listener.
        /// </summary>
        /// <typeparam name="T">The event/message type.</typeparam>
        /// <param name="listener">The callback to invoke.</param>
        /// <returns>A disposable handle to control the subscription lifetime.</returns>
        public static IDisposable SubscribeAsDisposable<T>(Action<T> listener)
        {
            return _default.SubscribeAsDisposable(listener);
        }

        /// <summary>
        /// Publishes an event of type T to all subscribed listeners on the default event bus.
        /// </summary>
        /// <typeparam name="T">The event/message type.</typeparam>
        /// <param name="eventData">The content of the message.</param>
        public static void Publish<T>(T eventData)
        {
            _default.Publish(eventData);
        }

        /// <summary>
        /// Clears all event subscriptions on the default event bus.
        /// Call this when resetting gameplay or reloading levels to prevent memory leaks.
        /// </summary>
        public static void Clear()
        {
            _default.Clear();
        }
    }
}
