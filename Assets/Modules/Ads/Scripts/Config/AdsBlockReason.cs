namespace Games.Modules.Ads
{
    /// <summary>
    /// Vì sao một placement không được phép show. Phân biệt "chưa bao giờ đủ điều kiện" (cấu hình /
    /// level / cờ) với "đủ điều kiện nhưng đang bị siết nhịp" (cadence, limit).
    ///
    /// Hai nhóm này phải đi hai đường khác nhau trong analytics: nhóm structural KHÔNG được bắn
    /// ad_offered/ad_requested/ad_failed vì đã bắn thì Fill rate và Reward CTR đều tính thêm những
    /// lượt mà game vốn không định mời ai cả. Nhóm cadence mới là 'capped' thật.
    /// </summary>
    public enum AdsBlockReason
    {
        None = 0,

        /// <summary>Không resolve được config (remote chưa về / segment không khớp).</summary>
        NoConfig,

        /// <summary>Level chưa đạt mốc mở khoá.</summary>
        LevelLocked,

        /// <summary>Cờ của placement đang tắt.</summary>
        FlagOff,

        /// <summary>Interstitial chưa tới hạn theo interval giây/level.</summary>
        Cadence,

        /// <summary>Rewarded đã đạt giới hạn lượt trong level.</summary>
        LimitReached,
    }

    public static class AdsBlockReasonExtensions
    {
        /// <summary>True = placement này VỐN đủ điều kiện, chỉ đang bị siết nhịp -> 'capped'.</summary>
        public static bool IsCap(this AdsBlockReason reason) =>
            reason == AdsBlockReason.Cadence || reason == AdsBlockReason.LimitReached;
    }
}
