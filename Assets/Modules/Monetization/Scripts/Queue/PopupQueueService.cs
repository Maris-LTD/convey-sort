using System.Collections.Generic;

namespace Games.Modules.Monetization
{
    public class PopupQueueService : IPopupQueue
    {
        private readonly List<IPopupRequest> _pending = new();
        private IPopupRequest _current;

        public bool IsRunning => _current != null;

        public void Enqueue(IPopupRequest request)
        {
            if (request == null)
                return;

            _pending.Add(request);
            TryStart();
        }

        public void EnqueueRange(IEnumerable<IPopupRequest> requests)
        {
            if (requests == null)
                return;

            foreach (var request in requests)
            {
                if (request != null)
                    _pending.Add(request);
            }

            TryStart();
        }

        public void Clear()
        {
            _pending.Clear();
        }

        private void TryStart()
        {
            if (!IsRunning)
                ShowNext();
        }

        private void ShowNext()
        {
            if (_pending.Count == 0)
            {
                _current = null;
                return;
            }

            _current = _pending[0];
            _pending.RemoveAt(0);
            _current.Show(OnCurrentClosed);
        }

        private void OnCurrentClosed()
        {
            _current = null;
            ShowNext();
        }
    }
}
