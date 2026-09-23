using System.Collections;
using BallSort.Adapter;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using MNV;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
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

            if (_gameUserData.Level != GameConfigAdapter.LevelForcePlay + 1)
                yield break;

            _gameCoinData.IsCollectDefaultCoin = true;

            var rewardPopup = PopupManager.Instance.Get<RewardPopup>();

            _gameCoinData.AddCoin(GameConfigAdapter.DefaultCoin, addToCache: true,
                source: VCGames.LiveOps.Analytics.Game.Source.DailyBonus);
            rewardPopup.Setup("Collect Reward!", 100, new RewardData(ItemType.Coin, GameConfigAdapter.DefaultCoin));
            PopupManager.Instance.Show<RewardPopup>();

            yield return null;
            yield return PopupWaits.RewardPopupDone(_rewardDisplay);
        }
    }
}
