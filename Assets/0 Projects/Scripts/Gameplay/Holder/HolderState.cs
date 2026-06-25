using System;

namespace BallSort.Gameplay
{
    public class HolderState
    {
        private int _releaseCount;
        private int _receiveCount;

        public event Action OnReleaseStarted;
        public event Action OnReleaseCompleted;
        public event Action OnReceiveStarted;
        public event Action OnReceiveCompleted;

        public int ReleaseCount
        {
            get => _releaseCount;
            set => _releaseCount = value;
        }

        public int ReceiveCount
        {
            get => _receiveCount;
            set => _receiveCount = value;
        }
        
        public bool IsReleasing => _releaseCount > 0;
        public bool IsReceiving => _receiveCount > 0;

        public void RecordRelease()
        {
            if (_releaseCount == 0)
            {
                OnReleaseStarted?.Invoke();
            }
            _releaseCount++;
        }

        public void CompleteRelease()
        {
            _releaseCount--;
            if (_releaseCount == 0)
            {
                OnReleaseCompleted?.Invoke();
            }
        }
        
        public void RecordReceive()
        {
            if (_receiveCount == 0)
            {
                OnReceiveStarted?.Invoke();
            }
            _receiveCount++;
        }

        public void CompleteReceive()
        {
            _receiveCount--;
            if (_receiveCount == 0)
            {
                OnReceiveCompleted?.Invoke();
            }
        }

        public void Reset()
        {
            _releaseCount = 0;
            _receiveCount = 0;
        }
    }
}