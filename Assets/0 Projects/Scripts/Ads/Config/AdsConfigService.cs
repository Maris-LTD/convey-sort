using System.Collections.Generic;

namespace BallSort
{
    public class AdsConfigService : IAdsConfigService
    {
        private readonly IAdsConfigSource _source;
        private readonly IAdsConfigParser _parser;
        private readonly ISegmentMatcher _segmentMatcher;
        private readonly IAdsConfigSelector _selector;
        private readonly IPlacementMap _placementMap;
        private readonly IAdsUserContext _userContext;
        private readonly IInterCadenceTracker _interCadence;
        private readonly IRewardLimitTracker _rewardLimit;

        private Dictionary<string, List<AdsConfig>> _configs;

        public AdsConfigService(
            IAdsConfigSource source,
            IAdsConfigParser parser,
            ISegmentMatcher segmentMatcher,
            IAdsConfigSelector selector,
            IPlacementMap placementMap,
            IAdsUserContext userContext,
            IInterCadenceTracker interCadence,
            IRewardLimitTracker rewardLimit)
        {
            _source = source;
            _parser = parser;
            _segmentMatcher = segmentMatcher;
            _selector = selector;
            _placementMap = placementMap;
            _userContext = userContext;
            _interCadence = interCadence;
            _rewardLimit = rewardLimit;
        }

        public bool CanShowInter(InterPlacement placement)
        {
            var config = Resolve();
            if (config == null)
                return Reject($"Inter[{placement}] không tìm được config phù hợp");

            int level = _userContext.Level;
            if (level < config.levelUnlock || level < config.inter.levelUnlock)
                return Reject($"Inter[{placement}] chưa mở khoá (level {level} < unlock {config.levelUnlock}/{config.inter.levelUnlock})");

            if (!IsFlagOn(config.inter.flags, _placementMap.InterIndex(placement)))
                return Reject($"Inter[{placement}] cờ đang TẮT");

            if (!_interCadence.IsReady(config.inter, level))
                return Reject($"Inter[{placement}] chưa tới hạn (mỗi {config.inter.intervalInSeconds}s / {config.inter.intervalInLevel} level)");

            AdsConfigLog.Log($"Inter[{placement}] ĐƯỢC PHÉP (level {level})");
            return true;
        }

        public bool CanShowReward(RewardPlacement placement)
        {
            var config = Resolve();
            if (config == null)
                return Reject($"Reward[{placement}] không tìm được config phù hợp");

            int level = _userContext.Level;
            if (level < config.levelUnlock || level < config.reward.levelUnlock)
                return Reject($"Reward[{placement}] chưa mở khoá (level {level} < unlock {config.levelUnlock}/{config.reward.levelUnlock})");

            if (!IsFlagOn(config.reward.flags, _placementMap.RewardIndex(placement)))
                return Reject($"Reward[{placement}] cờ đang TẮT");

            if (!_rewardLimit.IsWithinLimit(config.reward, level))
                return Reject($"Reward[{placement}] vượt giới hạn ({config.reward.limitInLevel}/level)");

            AdsConfigLog.Log($"Reward[{placement}] ĐƯỢC PHÉP (level {level})");
            return true;
        }

        public void NotifyInterShown()
        {
            _interCadence.NotifyShown(_userContext.Level);
            AdsConfigLog.Log($"Đã hiển thị Inter -> reset cadence tại level {_userContext.Level}");
        }

        public void NotifyRewardShown()
        {
            _rewardLimit.NotifyShown(_userContext.Level);
            AdsConfigLog.Log($"Đã hiển thị Reward -> tăng counter giới hạn tại level {_userContext.Level}");
        }

        private static bool Reject(string reason)
        {
            AdsConfigLog.Log(reason);
            return false;
        }

        private AdsConfig Resolve()
        {
            EnsureLoaded();
            if (_configs.Count == 0)
                return null;

            var key = _segmentMatcher.Match(_userContext.Segment, _configs.Keys);
            if (key == null || !_configs.TryGetValue(key, out var segmentConfigs))
            {
                AdsConfigLog.Log($"Segment '{_userContext.Segment}' -> không có config key nào khớp");
                return null;
            }

            bool isIap = _userContext.IsIapUser;
            var selected = _selector.Select(segmentConfigs, isIap, _userContext.Level);
            AdsConfigLog.Log($"Segment '{_userContext.Segment}' -> key '{key}', {(isIap ? "IAP" : "IAA")}, mốc unlock {selected?.levelUnlock}");
            return selected;
        }

        private void EnsureLoaded()
        {
            if (_configs != null)
                return;

            _configs = _parser.Parse(_source.GetRawConfig());
            AdsConfigLog.Log($"Đã load {_configs.Count} segment: {string.Join(", ", _configs.Keys)}");
        }

        private static bool IsFlagOn(bool[] flags, int index)
        {
            return index >= 0 && index < flags.Length && flags[index];
        }
    }
}
