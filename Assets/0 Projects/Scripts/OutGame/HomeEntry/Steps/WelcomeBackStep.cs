using System.Collections;
using Games.Core.Economy;
using MNV;
using MNV.WelcomeBack;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class WelcomeBackStep : HomeEntryStepComponent
    {
        private WelcomeBackService _service;

        private WelcomeBackService Service =>
            _service ??= new WelcomeBackService(new WelcomeBackConfigFactory().Create());

        public override IEnumerator Run()
        {
            WelcomeBackConfig currentConfig = Service.GetAvailableReward();
            if (currentConfig == null)
            {
                Service.MarkLoginNow();
                yield break;
            }

            RewardData[] rewards = currentConfig.ToRewards();
            Service.Claim(currentConfig);
            PopupManager.Instance.Show<RewardPopup>().Setup("Welcome back!", 100, rewards);

            yield return null;
            yield return PopupWaits.RewardPopupDone();
        }
    }
}
