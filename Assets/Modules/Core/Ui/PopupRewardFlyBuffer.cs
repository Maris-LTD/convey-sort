using System.Collections.Generic;
using Games.Core.Economy;
using Games.Core.Services;
using UnityEngine;

namespace Games.Core.Ui
{
    public sealed class PopupRewardFlyBuffer
    {
        private readonly List<RewardData> _rewards = new();
        private readonly List<RectTransform> _sources = new();

        public void Add(ItemType itemType, int amount, RectTransform sourceRect)
        {
            if (amount <= 0)
                return;

            _rewards.Add(new RewardData(itemType, amount));
            _sources.Add(sourceRect);
        }

        public void ClosePopupAndReserve(PopupBase popup, IRewardClaimFlyPlayer flyPlayer)
        {
            if (_rewards.Count == 0 || flyPlayer == null || popup == null || !popup.IsShowing)
                return;

            flyPlayer.Reserve();
            popup.Hide();
        }

        public void PlayPending(IRewardClaimFlyPlayer flyPlayer, IRewardIconProvider icons)
        {
            if (_rewards.Count == 0)
                return;

            var rewards = new List<RewardData>(_rewards);
            var sources = new List<RectTransform>(_sources);
            _rewards.Clear();
            _sources.Clear();

            flyPlayer?.Play(rewards, sources, icons);
        }
    }
}
