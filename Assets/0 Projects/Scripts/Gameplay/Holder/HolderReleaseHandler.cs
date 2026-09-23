using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using MNV;

namespace BallSort.Gameplay
{
    public class HolderReleaseHandler
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameAudio _audio;
        [Inject] private readonly IGameHaptic _haptic;
        [Inject] private readonly IHolderService _holderService;
        private readonly Holder _holder;
        private readonly MoverMovementData _movementData;
        private readonly HolderState _holderState;
        private readonly IGameStatusService _gameStatusService;
        private readonly Action<int, float> _onMoverReleasedCallback;
        private readonly List<Mover> _chainBuffer = new();

        public HolderReleaseHandler(Holder holder, MoverMovementData movementData, HolderState holderState,
            IGameStatusService gameStatusService, Action<int, float> onMoverReleasedCallback)
        {
            _holder = holder;
            _movementData = movementData;
            _holderState = holderState;
            _gameStatusService = gameStatusService;
            _onMoverReleasedCallback = onMoverReleasedCallback;
        }

        public void HandleRelease(Mover mover)
        {
            if (_holderState.IsReceiving)
            {
                _audio.Play(SfxId.TapOutFail);
                // _haptic.Play(HapticType.Failure);
                return;
            }

            if (_gameStatusService != null && _gameStatusService.GetReleasingHoldersCount() > 1)
            {
                _audio.Play(SfxId.TapOutFail);
                // _haptic.Play(HapticType.Failure);
                return;
            }

            var movers = _holder.Movers;
            int clickedIndex = movers.IndexOf(mover);
            if (clickedIndex < 0) return;

            List<int> indicesToRelease = new List<int>();

            // Cụm Chained ra Road nguyên cụm và KHÔNG theo rào màu (một cụm có thể gồm nhiều màu). Chỗ cắt
            // theo sức chứa Road bên dưới chính là "ngắt xích": phần đầu cụm ra, phần còn lại đứt dây ở lại.
            if (!ChainedRelease.TryBuildReleaseSet(movers, mover, _chainBuffer, indicesToRelease))
            {
                int colorId = mover.ColorMatchId;

                for (int i = 0; i < movers.Count; i++)
                {
                    var m = movers[i];
                    if (m == null) continue;

                    if (m.ColorMatchId == colorId)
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
            }

            int allowedToRelease = _holder.GetAllowedReleaseCount();
            if (allowedToRelease <= 0)
            {
                _audio.Play(SfxId.TapOutFail);
                // _haptic.Play(HapticType.Failure);
                return;
            }

            // Cắt theo sức chứa Road, tính theo đơn vị: cặp Long chiếm 2 chỗ và luôn ra nguyên cặp.
            LongMoverReleaseGuard.TrimToCapacity(movers, indicesToRelease, allowedToRelease);

            if (indicesToRelease.Count == 0)
            {
                _audio.Play(SfxId.TapOutFail);
                return;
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

            _audio.Play(SfxId.TapOutSuccess, 0.5f);
            _haptic.Play(HapticType.LightImpact);

            _holder.UpdateClickableMovers();
        }
    }
}