using System;
using UnityEngine;

namespace MNV.RewardFly
{
    public class RewardFlyRequest
    {
        public string RewardId;
        public RewardTargetId TargetId;
        public RectTransform From;
        public int Amount = 1;

        public bool PresentFirst;
        public float PresentHold = 0.3f;

        public Sprite IconOverride;

        public Action<int> OnItemArrived;
        public Action OnComplete;
    }
}
