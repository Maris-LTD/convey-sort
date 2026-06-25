using System;

namespace BallSort.Gameplay.Events
{
    /// <summary>
    /// A static wrapper around a default RequestBus instance for convenient global access.
    /// </summary>
    public static class GameplayRequestBus
    {
        private static readonly RequestBus _default = new();

        /// <summary>
        /// Gets the default RequestBus instance.
        /// </summary>
        public static RequestBus Default => _default;

        /// <summary>
        /// Registers a handler for a request type TRequest that returns TResponse.
        /// </summary>
        public static void RegisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            _default.RegisterHandler(handler);
        }

        /// <summary>
        /// Unregisters a handler for a request type TRequest.
        /// </summary>
        public static void UnregisterHandler<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            _default.UnregisterHandler(handler);
        }

        /// <summary>
        /// Registers a handler and returns a disposable handle to easily control subscription lifetime.
        /// </summary>
        public static IDisposable RegisterHandlerAsDisposable<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        {
            return _default.RegisterHandlerAsDisposable(handler);
        }

        /// <summary>
        /// Sends a request and returns the response.
        /// </summary>
        public static TResponse Request<TRequest, TResponse>(TRequest request)
        {
            return _default.Request<TRequest, TResponse>(request);
        }

        /// <summary>
        /// Sends a request and returns the response if a handler is registered.
        /// Returns false if no handler is registered.
        /// </summary>
        public static bool TryRequest<TRequest, TResponse>(TRequest request, out TResponse response)
        {
            return _default.TryRequest(request, out response);
        }

        /// <summary>
        /// Clears all registered request handlers.
        /// </summary>
        public static void Clear()
        {
            _default.Clear();
        }

        #if UNITY_EDITOR
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlayMode()
        {
            Clear();
        }
        #endif
    }
}
