using System;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class RewardFlyRequest
    {
        public string RewardId;
        public RewardTargetId TargetId;
        public RectTransform TargetRect;
        public Action TargetArrived;
        public RectTransform From;

        /// <summary>Ưu tiên hơn <see cref="From"/> khi HasValue.</summary>
        public RewardFlySource FromSnapshot;

        public int Amount = 1;

        public bool PresentFirst;
        public float PresentHold = 0.3f;

        /// <summary>Hoãn trước khi item bắt đầu diễn (dùng để rải nhiều request bay lệch nhau).</summary>
        public float StartDelay;

        /// <summary>Spawn với đúng size của điểm xuất phát (icon trong popup) rồi mới co về size đích.</summary>
        public bool StartAtSourceSize;

        public Sprite IconOverride;

        /// <summary>Text thay cho "xN" (vd: life hiện dạng thời gian).</summary>
        public string AmountText;

        public Action<int> OnItemArrived;
        public Action OnComplete;
    }
}
