using System.Collections.Generic;
using Games.Core.Economy;
using MNV;

namespace BallSort.OutGame
{
    public class DailyBonusResult
    {
        public List<RewardData> mainGifts;
        public List<RewardData> fillerGifts;

        public DailyBonusResult(List<RewardData> mainGifts, List<RewardData> fillerGifts)
        {
            this.mainGifts = mainGifts;
            this.fillerGifts = fillerGifts;
        }
    }
}