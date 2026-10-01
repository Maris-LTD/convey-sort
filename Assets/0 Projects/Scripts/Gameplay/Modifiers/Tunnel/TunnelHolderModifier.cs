using Electron.Eject;
using Games.Core.Events;

namespace BallSort.Gameplay
{
    public class TunnelHolderModifier : IHolderModifier
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IHolderService _holderService;
        
        private Holder _holder;
        private readonly System.Collections.Generic.Queue<Mover> _backlog = new();

        public event System.Action<int, Mover> OnMoverPushedOut;
        public int BacklogCount => _backlog.Count;

        public void Initialize(Holder holder)
        {
            _holder = holder;
        }

        public bool ModifyCanReceiveMover(Mover mover, bool currentCanReceive)
        {
            return false;
        }

        public bool ModifyIsCompleted(bool currentIsCompleted)
        {
            return false;
        }

        public bool ModifyCanShuffle(bool currentCanShuffle)
        {
            return false;
        }

        public string GetHolderLayer(string currentLayer)
        {
            return "InHolderLock";
        }

        public void OnMoverReleased(int index)
        {
            if (_backlog.Count > 0)
            {
                var nextMover = _backlog.Dequeue();
                _holder.Movers[index] = nextMover;
                _holder.RegisterMover(nextMover);
                _holder.UpdateClickableMovers();
                _eventBus.Publish(new Events.MoverEnteredPlayEvent { Mover = nextMover });
                OnMoverPushedOut?.Invoke(index, nextMover);
            }
        }

        public void OnMoverReceived(int index, Mover mover) { }

        public void Dispose()
        {
            _holder = null;

            while (_backlog.Count > 0)
            {
                _backlog.Dequeue()?.Dispose();
            }
        }

        public bool OverrideInitialMovers(System.Collections.Generic.List<GameData.MoverData> rawMovers, System.Collections.Generic.List<Mover> targetMovers, System.Func<GameData.MoverData, Mover> instantiator)
        {
            for (int i = 0; i < rawMovers.Count; i++)
            {
                var mover = instantiator(rawMovers[i]);
                if (mover != null)
                {
                    mover.LinkedTrack = _holder.Data.linkedTrack;
                }

                if (i < 2)
                {
                    targetMovers.Add(mover);
                }
                else
                {
                    if (mover != null)
                    {
                        _backlog.Enqueue(mover);
                    }
                }
            }

            while (targetMovers.Count < 2)
            {
                targetMovers.Add(null);
            }

            return true;
        }

        public bool ModifyCanClickMover(Mover mover, bool currentCanClick)
        {
            if (_holderService.MaxMoversOnSplines - _holderService.GetActiveMoversOnSplinesCount() < 2)
            {
                return false;
            }
            
            return currentCanClick;
        }
    }
}