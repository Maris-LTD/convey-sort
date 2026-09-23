using System.Collections;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;

namespace Games.Modules.GameFlow
{
    public class DefaultCoinRewardStep : HomeEntryStepComponent
    {
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IRewardDisplayState _rewardDisplay;

        public override IEnumerator Run()
        {
            if (_gameCoinData.IsCollectDefaultCoin)
                yield break;

            if (_gameUserData.Level != GameFlowConfig.LevelForcePlay + 1)
                yield break;

            _gameCoinData.IsCollectDefaultCoin = true;

            var rewardPopup = PopupManager.Instance.Get<RewardPopup>();

            _gameCoinData.AddCoin(GameFlowConfig.DefaultCoin, addToCache: true,
                source: GameFlowAnalytics.SourceDailyBonus);
            rewardPopup.Setup("Collect Reward!", 100, new RewardData(ItemType.Coin, GameFlowConfig.DefaultCoin));
            PopupManager.Instance.Show<RewardPopup>();

            yield return null;
            yield return PopupWaits.RewardPopupDone(_rewardDisplay);
        }
    }
}
