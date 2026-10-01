namespace Games.Modules.Ads
{
    public interface IAdsConfigService
    {
        bool CanShowInter(string placement);
        bool CanShowReward(string placement);

        /// <param name="reason">Lý do bị chặn — analytics cần để tách 'capped' thật với "chưa đủ
        /// điều kiện" (xem <see cref="AdsBlockReason"/>).</param>
        bool CanShowInter(string placement, out AdsBlockReason reason);

        bool CanShowReward(string placement, out AdsBlockReason reason);
        void NotifyInterShown();
        void NotifyRewardShown();
    }
}
