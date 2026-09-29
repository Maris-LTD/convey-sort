using System;
using System.Text;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassDebugActions
    {
        private const int MaxStageSteps = 1000;

        private readonly BattlePassSession _session;
        private readonly BattlePassLifecycle _lifecycle;
        private readonly BattlePassService _service;
        private readonly BattlePassNavigator _navigator;
        private readonly StringBuilder _builder = new();

        public BattlePassDebugActions(BattlePassSession session, BattlePassLifecycle lifecycle,
            BattlePassService service, BattlePassNavigator navigator)
        {
            _session = session;
            _lifecycle = lifecycle;
            _service = service;
            _navigator = navigator;
        }

        private BattlePassSaveData Save => _session.Save;
        private BattlePassConfig Config => _session.Config;

        public string BuildReport()
        {
            BattlePassSnapshot s = _service.Snapshot;
            _builder.Clear();
            _builder.Append("<b>State:</b> ").Append(s.State).AppendLine();
            _builder.Append("<b>Season:</b> ").Append(Save.seasonId).Append(" / hiện tại ")
                .Append(_lifecycle.Calendar.CurrentId).Append(" (còn ").Append(BattlePassFormat.Remaining(s.Remaining))
                .Append(')').AppendLine();
            _builder.Append("<b>Joined:</b> ").Append(Save.joined).Append("   <b>Settled:</b> ")
                .Append(Save.settledSeasonId).AppendLine();
            _builder.Append("<b>Stage:</b> ").Append(Math.Min(s.CurrentStage, s.StageCount - 1)).Append('/')
                .Append(s.StageCount - 1).Append("   <b>Key:</b> ").Append(s.KeysInStage).Append('/').Append(s.KeysNeeded)
                .AppendLine();
            _builder.Append("<b>Premium:</b> ").Append(Save.premium).Append("   <b>Bank:</b> ").Append(Save.bankKeys)
                .Append(" key = ").Append(s.BankCoins).Append(" coin").AppendLine();
            _builder.Append("<b>Claimable:</b> ").Append(s.ClaimableCount).Append("   <b>Pending fly:</b> ")
                .Append(_service.PendingKeys).AppendLine();
            _builder.Append("<b>Level cần:</b> ").Append(Config.UnlockLevel);
            return _builder.ToString();
        }

        public void JoinIgnoringLevel()
        {
            Save.StartSeason(_lifecycle.Calendar.CurrentId);
            Save.settledSeasonId = BattlePassSeason.None;
            _service.Refresh(refreshPerks: true);
            _session.Commit();
        }

        public void AddKeys(int keys)
        {
            KeyProgression.AddKeys(Save, Config, keys);
            _session.Commit();
        }

        public void SimulateWin(int difficulty) => _service.HandleWin(difficulty);

        public void CompleteAllStages()
        {
            for (int i = 0; i < MaxStageSteps && !KeyProgression.IsCompleted(Save, Config); i++)
                KeyProgression.AddKeys(Save, Config, System.Math.Max(1, KeyProgression.KeysToNextStage(Save, Config)));
            _session.Commit();
        }

        public void TogglePremium()
        {
            Save.premium = !Save.premium;
            _service.Refresh(refreshPerks: true);
            _session.Commit();
        }

        public void EndSeason()
        {
            if (!_lifecycle.Calendar.Current.TryGetPrevious(out BattlePassSeason previous))
                return;

            Save.joined = true;
            Save.seasonId = previous.Id;
            Save.settledSeasonId = BattlePassSeason.None;
            _session.Commit();
        }

        public void ResetAll()
        {
            Save.StartSeason(BattlePassSeason.None);
            Save.joined = false;
            Save.settledSeasonId = BattlePassSeason.None;
            _service.ConsumePendingKeys();
            _service.Refresh(refreshPerks: true);
            _session.Commit();
        }

        public void OpenPopup() => _navigator.OpenFromHome();

        public void ShowFinished() => _navigator.ShowPopup(BattlePassPopupMode.Finished);
    }
}
