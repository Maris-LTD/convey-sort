using System;
using BallSort.Adapter;

namespace BallSort.LevelBalance
{
    public class RemoteLevelBalanceConfigSource : ILevelBalanceConfigSource
    {
        // Remote đẩy lên chuỗi gzip+base64, nhưng nếu ai đó dán thẳng chuỗi thô thì vẫn dùng luôn chuỗi đó
        // thay vì ném lỗi ngay lúc load level.
        public string GetRawConfig()
        {
            var raw = GameConfigAdapter.LevelBalanceConfig;
            if (string.IsNullOrEmpty(raw)) return string.Empty;

            try
            {
                return GzipStringHelper.Decompress(raw);
            }
            catch (Exception)
            {
                return raw;
            }
        }
    }
}
