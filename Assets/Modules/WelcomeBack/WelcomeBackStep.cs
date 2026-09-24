using System.Collections;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;

namespace Games.Modules.WelcomeBack
{
    public class WelcomeBackStep : IHomeEntryStep
    {
        [Inject] private readonly IRewardPresenter _rewardPresenter;
        [Inject] private readonly IRewardDisplayState _rewardDisplay;

        private WelcomeBackService _service;
        private WelcomeBackConfigTable _table;

        private WelcomeBackConfigTable Table => _table != null ? _table : _table = WelcomeBackConfigTable.Load();

        private WelcomeBackService Service => _service ??= new WelcomeBackService(Table.Tiers);

        public IEnumerator Run()
        {
            WelcomeBackConfig currentConfig = Service.GetAvailableReward();
            if (currentConfig == null)
            {
                Service.MarkLoginNow();
                yield break;
            }

            RewardData[] rewards = currentConfig.ToRewards();
            Service.Claim(currentConfig);
            _rewardPresenter.ShowRewards(Table.RewardTitle, 100, rewards);

            yield return null;
            yield return PopupWaits.RewardPopupDone(_rewardDisplay);
        }

        public void Abort() { }
    }
}
