using System;

namespace BallSort.Gameplay.Events
{
    /// <summary>
    /// A disposable subscription handle that automatically unsubscribes a listener when disposed.
    /// Useful for tying event subscriptions to MonoBehaviour lifecycles (OnEnable/OnDisable).
    /// </summary>
    public class EventSubscription : IDisposable
    {
        private Action _unsubscribeAction;

        public EventSubscription(Action unsubscribeAction)
        {
            _unsubscribeAction = unsubscribeAction ?? throw new ArgumentNullException(nameof(unsubscribeAction));
        }

        /// <summary>
        /// Unsubscribes the associated listener. Can be called multiple times safely.
        /// </summary>
        public void Dispose()
        {
            var action = _unsubscribeAction;
            if (action != null)
            {
                _unsubscribeAction = null;
                action.Invoke();
            }
        }
    }
}
