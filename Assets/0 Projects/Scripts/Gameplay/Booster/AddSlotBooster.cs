using System;
using BallSort.Gameplay.Events;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class AddSlotBooster : ABaseBooster
    {
        public override BoosterType BoosterType => BoosterType.AddSlot;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.None;

        public override BoosterResult Apply(in BoosterTarget t, Action onComplete)
        {
            Debug.Log($"[Booster] Applied booster: {BoosterType} on Holder with linked track");
            GameplayEventBus.Publish(new AddSlotRuntimeEvent(){number =  2});
            onComplete?.Invoke();
            return BoosterResult.Ok;
        }
    }
}