using System.Collections.Generic;

namespace MNV.Monetization
{
    public interface IPopupQueue
    {
        bool IsRunning { get; }
        void Enqueue(IPopupRequest request);
        void EnqueueRange(IEnumerable<IPopupRequest> requests);
        void Clear();
    }
}
