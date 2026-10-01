using System;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class AddSlotBooster : ABaseBooster
    {
        [Inject] private readonly IEventBus _eventBus;
        public override BoosterType BoosterType => BoosterType.AddSlot;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.None;

        public override BoosterResult Apply(in BoosterTarget t, Action onComplete)
        {
            Debug.Log($"[Booster] Applied booster: {BoosterType} on Holder with linked track");
            _eventBus.Publish(new PlayAddSlotBoosterAnimationEvent()
            {
                FromRect = t.sourceRect,
                OnComplete = () =>
                {
                    _eventBus.Publish(new AddSlotRuntimeEvent() { number = 2 });
                    onComplete?.Invoke();
                }
            });
            return BoosterResult.Ok;
        }
    }
}