using System;
using UnityEngine;

namespace Games.Core.Services
{
    public class RewardFlyOrder
    {
        public string RewardId;
        public string TargetId;
        public RectTransform From;
        public int Amount = 1;
        public bool PresentFirst;
        public float PresentHold = 0.3f;
        public Action OnComplete;
    }
}
