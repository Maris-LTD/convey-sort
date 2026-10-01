using System.Collections.Generic;
using Games.Core.Services;

namespace BallSort
{
    public class IapProductHandlerRegistry : IIapProductHandlerRegistry
    {
        private readonly List<IIapProductHandler> _handlers = new();

        public void Register(IIapProductHandler handler)
        {
            if (handler != null && !_handlers.Contains(handler))
                _handlers.Add(handler);
        }

        public void Unregister(IIapProductHandler handler) => _handlers.Remove(handler);

        public bool TryHandle(string productId)
        {
            bool handled = false;
            for (int i = 0; i < _handlers.Count; i++)
            {
                if (!_handlers[i].Handles(productId))
                    continue;

                _handlers[i].OnPurchased(productId);
                handled = true;
            }

            return handled;
        }
    }
}
