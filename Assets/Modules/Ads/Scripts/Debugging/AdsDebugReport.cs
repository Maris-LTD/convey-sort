using System.Collections.Generic;
using System.Text;

namespace Games.Modules.Ads
{
    public class AdsDebugReport
    {
        private const string Ok = "<color=#7CFC00>";
        private const string Bad = "<color=#FF6B6B>";
        private const string Warn = "<color=#FFD166>";
        private const string End = "</color>";

        private readonly IAdsConfigService _config;
        private readonly IAdsConfigInspector _configInspector;
        private readonly IInterCadenceInspector _cadence;
        private readonly IRewardLimitInspector _rewardLimit;
        private readonly IAdsUserContext _user;
        private readonly IAdsBackend _backend;
        private readonly IAdsSwitch _switch;
        private readonly IAdsEntitlement _entitlement;
        private readonly IReadOnlyList<string> _interPlacements;
        private readonly IReadOnlyList<string> _rewardPlacements;
        private readonly StringBuilder _sb = new(1024);

        public AdsDebugReport(IAdsConfigService config, IAdsConfigInspector configInspector,
            IInterCadenceInspector cadence, IRewardLimitInspector rewardLimit, IAdsUserContext user,
            IAdsBackend backend, IAdsSwitch adsSwitch, IAdsEntitlement entitlement,
            IReadOnlyList<string> interPlacements, IReadOnlyList<string> rewardPlacements)
        {
            _config = config;
            _configInspector = configInspector;
            _cadence = cadence;
            _rewardLimit = rewardLimit;
            _user = user;
            _backend = backend;
            _switch = adsSwitch;
            _entitlement = entitlement;
            _interPlacements = interPlacements;
            _rewardPlacements = rewardPlacements;
        }

        public string Build()
        {
            _sb.Clear();
            AppendGate();
            AppendUser();

            var config = _configInspector.CurrentConfig;
            if (config == null)
            {
                _sb.Append(Bad).Append("Không resolve được config (remote chưa về / segment không khớp)").Append(End);
                return _sb.ToString();
            }

            AppendInter(config.inter, config.levelUnlock);
            AppendReward(config.reward);
            return _sb.ToString();
        }

        private void AppendGate()
        {
            _sb.Append("Ads bật: ");
            AppendFlag(_switch.IsAdsEnabled, true);
            _sb.Append("   Remove ads: ");
            AppendFlag(_entitlement.IsAdsRemoved, false);
            _sb.AppendLine();

            _sb.Append("SDK sẵn sàng: inter ");
            AppendFlag(_backend.IsInterstitialReady, true);
            _sb.Append(" / reward ");
            AppendFlag(_backend.IsRewardedReady, true);
            _sb.AppendLine();
        }

        private void AppendUser()
        {
            _sb.Append("Segment: ").Append(string.IsNullOrEmpty(_user.Segment) ? "(rỗng)" : _user.Segment).AppendLine();
            _sb.Append("IAP: ").Append(_user.IsIapUser ? "Có" : "Không")
                .Append("   Level: ").Append(_user.Level)
                .AppendLine();
            _sb.Append("Session #").Append(_user.SessionId)
                .Append(" (thứ ").Append(_user.SessionOfDay).Append(" trong ngày), đã chơi ")
                .Append(_user.SessionSeconds.ToString("0")).Append("s")
                .AppendLine().AppendLine();
        }

        private void AppendInter(InterAdsConfig inter, int configUnlock)
        {
            _sb.Append("<b>INTER</b>  mốc config ").Append(configUnlock)
                .Append(", unlock level ").Append(inter.levelUnlock)
                .Append(", mỗi ").Append(inter.intervalInSeconds.ToString("0.#")).Append("s / ")
                .Append(inter.intervalInLevel).Append(" level")
                .AppendLine();

            AppendSpecialWaits(inter.specialFirstWaitBySessions);
            AppendCadence(inter);
            AppendPlacements(_interPlacements, true);
            _sb.AppendLine();
        }

        private void AppendSpecialWaits(Dictionary<int, float> special)
        {
            _sb.Append("Chờ đầu session: ");
            if (special == null || special.Count == 0)
            {
                _sb.Append("(không có, dùng interval)").AppendLine();
                return;
            }

            bool first = true;
            foreach (var pair in special)
            {
                if (!first)
                    _sb.Append(", ");
                _sb.Append('#').Append(pair.Key).Append('=').Append(pair.Value.ToString("0.#")).Append('s');
                first = false;
            }

            _sb.AppendLine();
        }

        private void AppendCadence(InterAdsConfig inter)
        {
            bool shownInSession = _cadence.HasShownInSession(_user);
            _sb.Append("Đang chờ: ").Append(shownInSession ? "interval (đã hiện trong session)" : "đầu session")
                .Append(", cần ").Append(_cadence.RequiredSeconds(inter, _user).ToString("0.#")).Append('s')
                .AppendLine();

            if (_cadence.HasEverShown)
                _sb.Append("Lần hiện cuối: level ").Append(_cadence.LastShownLevel)
                    .Append(", ").Append(_cadence.SecondsSinceShown.ToString("0")).Append("s trước")
                    .AppendLine();
            else
                _sb.Append("Lần hiện cuối: chưa hiện lần nào").AppendLine();

            float seconds = _cadence.RemainingSeconds(inter, _user);
            int levels = _cadence.RemainingLevels(inter, _user);
            _sb.Append("Còn: ")
                .Append(seconds > 0f ? Warn : Ok).Append(seconds > 0f ? seconds.ToString("0.0") : "0").Append("s").Append(End)
                .Append(" / ")
                .Append(levels > 0 ? Warn : Ok).Append(levels > 0 ? levels : 0).Append(" level").Append(End)
                .AppendLine();
        }

        private void AppendReward(RewardAdsConfig reward)
        {
            _sb.Append("<b>REWARD</b>  unlock level ").Append(reward.levelUnlock)
                .Append(", đã xem ").Append(_rewardLimit.ShownInLevel(_user.Level))
                .Append('/').Append(reward.limitInLevel > 0 ? reward.limitInLevel.ToString() : "∞")
                .Append(" trong level")
                .AppendLine();

            AppendPlacements(_rewardPlacements, false);
        }

        private void AppendPlacements(IReadOnlyList<string> placements, bool isInter)
        {
            for (int i = 0; i < placements.Count; i++)
            {
                var placement = placements[i];
                bool allowed = isInter
                    ? _config.CanShowInter(placement, out var reason)
                    : _config.CanShowReward(placement, out reason);

                _sb.Append("  • ").Append(placement).Append(": ")
                    .Append(allowed ? Ok : reason.IsCap() ? Warn : Bad)
                    .Append(allowed ? "OK" : reason.ToString())
                    .Append(End)
                    .AppendLine();
            }
        }

        private StringBuilder AppendFlag(bool value, bool goodWhen)
        {
            return _sb.Append(value == goodWhen ? Ok : Bad).Append(value ? "Có" : "Không").Append(End);
        }
    }
}
