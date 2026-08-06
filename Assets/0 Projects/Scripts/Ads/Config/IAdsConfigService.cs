namespace BallSort
{
    public interface IAdsConfigService
    {
        bool CanShowInter(InterPlacement placement);
        bool CanShowReward(RewardPlacement placement);

        /// <param name="reason">Lý do bị chặn — analytics cần để tách 'capped' thật với "chưa đủ
        /// điều kiện" (xem <see cref="AdsBlockReason"/>).</param>
        bool CanShowInter(InterPlacement placement, out AdsBlockReason reason);

        bool CanShowReward(RewardPlacement placement, out AdsBlockReason reason);
        void NotifyInterShown();
        void NotifyRewardShown();
    }
}
