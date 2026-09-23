using System;
using System.Collections.Generic;

namespace BallSort.Gameplay.Events
{
    /// <summary>
    /// A lightweight, type-safe Request-Response (Query-Response) bus.
    /// Allows systems to request information or services from other systems in a decoupled manner.
    /// Supports zero-allocation for value type requests/responses.
    /// </summary>
    public class RequestBus
    {
        private readonly Dictionary<Type, Delegate> _handlers = new();
        private readonly object _lock = new();

        /// <summary>
        /// Registers a handler for a request type TRequest that returns TResponse.
        /// Throws an exception if a handler for TRequest is already registered.
        /// </summary>
        public void RegisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));

            var type = typeof(TRequest);
            lock (_lock)
            {
                if (_handlers.ContainsKey(type))
                {
                    throw new InvalidOperationException($"Handler for request type '{type.Name}' is already registered.");
                }
                _handlers[type] = handler;
            }
        }

        /// <summary>
        /// Unregisters a handler for a request type TRequest.
        /// </summary>
        public void UnregisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            if (handler == null) return;

            var type = typeof(TRequest);
            lock (_lock)
            {
                if (_handlers.TryGetValue(type, out var existingDel) && existingDel == (Delegate)handler)
                {
                    _handlers.Remove(type);
                }
            }
        }

        /// <summary>
        /// Sends a request and returns the response.
        /// Throws an exception if no handler is registered.
        /// </summary>
        public TResponse Request<TRequest, TResponse>(TRequest request)
        {
            Func<TRequest, TResponse> handler = null;

            lock (_lock)
            {
                var type = typeof(TRequest);
                if (_handlers.TryGetValue(type, out var existingDel))
                {
                    handler = existingDel as Func<TRequest, TResponse>;
                }
            }

            if (handler == null)
            {
                throw new InvalidOperationException($"No handler registered for request type '{typeof(TRequest).Name}' returning '{typeof(TResponse).Name}'.");
            }

            return handler.Invoke(request);
        }

        /// <summary>
        /// Sends a request and returns the response if a handler is registered.
        /// Returns false if no handler is registered.
        /// </summary>
        public bool TryRequest<TRequest, TResponse>(TRequest request, out TResponse response)
        {
            Func<TRequest, TResponse> handler = null;

            lock (_lock)
            {
                var type = typeof(TRequest);
                if (_handlers.TryGetValue(type, out var existingDel))
                {
                    handler = existingDel as Func<TRequest, TResponse>;
                }
            }

            if (handler != null)
            {
                response = handler.Invoke(request);
                return true;
            }

            response = default;
            return false;
        }

        /// <summary>
        /// Registers a handler and returns a disposable handle to easily control subscription lifetime.
        /// </summary>
        public IDisposable RegisterHandlerAsDisposable<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            RegisterHandler(handler);
            return new EventSubscription(() => UnregisterHandler(handler));
        }

        /// <summary>
        /// Clears all registered request handlers.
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
