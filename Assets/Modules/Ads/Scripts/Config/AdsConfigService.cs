using System.Collections.Generic;

namespace Games.Modules.Ads
{
    public class AdsConfigService : IAdsConfigService, IAdsConfigInspector
    {
        private readonly IAdsConfigSource _source;
        private readonly IAdsConfigParser _parser;
        private readonly ISegmentMatcher _segmentMatcher;
        private readonly IAdsConfigSelector _selector;
        private readonly IAdsPlacementCatalog _placementCatalog;
        private readonly IAdsUserContext _userContext;
        private readonly IInterCadenceTracker _interCadence;
        private readonly IRewardLimitTracker _rewardLimit;

        private Dictionary<string, List<AdsConfig>> _configs;
        private int _configsVersion = -1;

        public AdsConfigService(
            IAdsConfigSource source,
            IAdsConfigParser parser,
            ISegmentMatcher segmentMatcher,
            IAdsConfigSelector selector,
            IAdsPlacementCatalog placementCatalog,
            IAdsUserContext userContext,
            IInterCadenceTracker interCadence,
            IRewardLimitTracker rewardLimit)
        {
            _source = source;
            _parser = parser;
            _segmentMatcher = segmentMatcher;
            _selector = selector;
            _placementCatalog = placementCatalog;
            _userContext = userContext;
            _interCadence = interCadence;
            _rewardLimit = rewardLimit;
        }

        public AdsConfig CurrentConfig => Resolve();

        public bool CanShowInter(string placement) => CanShowInter(placement, out _);

        public bool CanShowInter(string placement, out AdsBlockReason reason)
        {
            var config = Resolve();
            if (config == null)
                return Reject(AdsBlockReason.NoConfig, out reason,
                    AdsConfigLog.Enabled ? $"Inter[{placement}] không tìm được config phù hợp" : null);

            int level = _userContext.Level;
            if (level < config.levelUnlock || level < config.inter.levelUnlock)
                return Reject(AdsBlockReason.LevelLocked, out reason,
                    AdsConfigLog.Enabled ? $"Inter[{placement}] chưa mở khoá (level {level} < unlock {config.levelUnlock}/{config.inter.levelUnlock})" : null);

            if (!IsFlagOn(config.inter.flags, InterColumn(placement)))
                return Reject(AdsBlockReason.FlagOff, out reason,
                    AdsConfigLog.Enabled ? $"Inter[{placement}] cờ đang TẮT" : null);

            if (!_interCadence.IsReady(config.inter, _userContext))
                return Reject(AdsBlockReason.Cadence, out reason,
                    AdsConfigLog.Enabled ? $"Inter[{placement}] chưa tới hạn (mỗi {config.inter.intervalInSeconds}s / {config.inter.intervalInLevel} level, session {_userContext.SessionOfDay} trong ngày, đã chơi {_userContext.SessionSeconds:0}s)" : null);

            if (AdsConfigLog.Enabled)
                AdsConfigLog.Log($"Inter[{placement}] ĐƯỢC PHÉP (level {level})");
            reason = AdsBlockReason.None;
            return true;
        }

        public bool CanShowReward(string placement) => CanShowReward(placement, out _);

        public bool CanShowReward(string placement, out AdsBlockReason reason)
        {
            var config = Resolve();
            if (config == null)
                return Reject(AdsBlockReason.NoConfig, out reason,
                    AdsConfigLog.Enabled ? $"Reward[{placement}] không tìm được config phù hợp" : null);

            int level = _userContext.Level;
            if (level < config.levelUnlock || level < config.reward.levelUnlock)
                return Reject(AdsBlockReason.LevelLocked, out reason,
                    AdsConfigLog.Enabled ? $"Reward[{placement}] chưa mở khoá (level {level} < unlock {config.levelUnlock}/{config.reward.levelUnlock})" : null);

            if (!IsFlagOn(config.reward.flags, RewardColumn(placement)))
                return Reject(AdsBlockReason.FlagOff, out reason,
                    AdsConfigLog.Enabled ? $"Reward[{placement}] cờ đang TẮT" : null);

            if (!_rewardLimit.IsWithinLimit(config.reward, level))
                return Reject(AdsBlockReason.LimitReached, out reason,
                    AdsConfigLog.Enabled ? $"Reward[{placement}] vượt giới hạn ({config.reward.limitInLevel}/level)" : null);

            if (AdsConfigLog.Enabled)
                AdsConfigLog.Log($"Reward[{placement}] ĐƯỢC PHÉP (level {level})");
            reason = AdsBlockReason.None;
            
            return true;
        }

        private static bool Reject(AdsBlockReason blocked, out AdsBlockReason reason, string log)
        {
            reason = blocked;
            return Reject(log);
        }

        public void NotifyInterShown()
        {
            _interCadence.NotifyShown(_userContext);
            if (AdsConfigLog.Enabled)
                AdsConfigLog.Log($"Đã hiển thị Inter -> reset cadence tại level {_userContext.Level}");
        }

        public void NotifyRewardShown()
        {
            _rewardLimit.NotifyShown(_userContext.Level);
            if (AdsConfigLog.Enabled)
                AdsConfigLog.Log($"Đã hiển thị Reward -> tăng counter giới hạn tại level {_userContext.Level}");
        }

        private static bool Reject(string reason)
        {
            if (reason != null)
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
                if (AdsConfigLog.Enabled)
                    AdsConfigLog.Log($"Segment '{_userContext.Segment}' -> không có config key nào khớp");
                return null;
            }

            bool isIap = _userContext.IsIapUser;
            var selected = _selector.Select(segmentConfigs, isIap, _userContext.Level);
            if (AdsConfigLog.Enabled)
                AdsConfigLog.Log($"Segment '{_userContext.Segment}' -> key '{key}', {(isIap ? "IAP" : "IAA")}, mốc unlock {selected?.levelUnlock}");
            return selected;
        }

        private void EnsureLoaded()
        {
            int version = _source.Version;

            if (_configs != null && _configsVersion == version)
                return;

            _configsVersion = version;
            _configs = _parser.Parse(_source.GetRawConfig());
            if (AdsConfigLog.Enabled)
                AdsConfigLog.Log($"Đã load {_configs.Count} segment: {string.Join(", ", _configs.Keys)}");
        }

        private int InterColumn(string placement) =>
            _placementCatalog.TryGetInterColumn(placement, out var column) ? column : -1;

        private int RewardColumn(string placement) =>
            _placementCatalog.TryGetRewardColumn(placement, out var column) ? column : -1;

        private static bool IsFlagOn(bool[] flags, int index)
        {
            return index >= 0 && index < flags.Length && flags[index];
        }
    }
}
