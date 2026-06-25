using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class HolderReleaseHandler
    {
        [Inject] private readonly IEventBus _eventBus;
        private readonly Holder _holder;
        private readonly MoverMovementData _movementData;
        private readonly HolderState _holderState;
        private readonly IGameStatusService _gameStatusService;
        private readonly Action<int, float> _onMoverReleasedCallback;

        public HolderReleaseHandler(Holder holder, MoverMovementData movementData, HolderState holderState, IGameStatusService gameStatusService, Action<int, float> onMoverReleasedCallback)
        {
            _holder = holder;
            _movementData = movementData;
            _holderState = holderState;
            _gameStatusService = gameStatusService;
            _onMoverReleasedCallback = onMoverReleasedCallback;
        }

        public void HandleRelease(Mover mover)
        {
            if (_holderState.IsReceiving || _holderState.IsReleasing)
            {
                return;
            }

            if (_gameStatusService != null && _gameStatusService.GetReleasingHoldersCount() > 1)
            {
                return;
            }

            var movers = _holder.Movers;
            int clickedIndex = movers.IndexOf(mover);
            if (clickedIndex < 0) return;

            int colorId = mover.ColorId;
            List<int> indicesToRelease = new List<int>();

            for (int i = 0; i < movers.Count; i++)
            {
                var m = movers[i];
                if (m == null) continue;

                if (m.ColorId == colorId)
                {
                    if (m.CanClick)
                    {
                        indicesToRelease.Add(i);
                    }
                }
                else
                {
                    break;
                }
            }

            int allowedToRelease = _holder.getAllowedReleaseCount?.Invoke() ?? int.MaxValue;
            if (allowedToRelease <= 0) return;

            if (indicesToRelease.Count > allowedToRelease)
            {
                indicesToRelease = indicesToRelease.GetRange(0, allowedToRelease);
            }

            // Release matching movers with staggered delays
            float delay = 0f;
            float staggerTime = _movementData != null ? _movementData.delay : 0.15f;

            foreach (var index in indicesToRelease)
            {
                var m = movers[index];
                if (m != null)
                {
                    m.OnClicked -= HandleRelease;
                    m.SetClickable(false);
                    movers[index] = null;

                    _onMoverReleasedCallback?.Invoke(index, delay);
                    _eventBus.Publish(new MoverReleasedFromHolderEvent
                        { Holder = _holder, SlotIndex = index, Mover = m, Delay = delay });
                    _holderState.RecordRelease();
                    delay += staggerTime;
                }
            }
        }
    }
}
