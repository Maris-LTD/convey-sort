using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassHomeStep : IHomeEntryStep
    {
        [Inject] private readonly BattlePassService _service;
        [Inject] private readonly BattlePassNavigator _navigator;
        [Inject] private readonly IGamePopup _popup;
        [Inject] private readonly IRewardDisplayState _rewardDisplay;

        public IEnumerator Run()
        {
            if (_service == null || _navigator == null)
                yield break;

            _service.Refresh();
            BattlePassState state = _service.State;
            if (state == BattlePassState.Ended)
                yield return RunFinished();
            else if (state == BattlePassState.Eligible)
                yield return RunJoin();
        }

        public void Abort()
        {
        }

        private IEnumerator RunFinished()
        {
            _navigator.ShowPopup(BattlePassPopupMode.Finished);
            yield return null;
            yield return PopupWaits.Closed<BattlePassPopup>(_popup);
            yield return null;
            yield return PopupWaits.RewardPopupDone(_rewardDisplay);
        }

        private IEnumerator RunJoin()
        {
            _navigator.ShowPopup(BattlePassPopupMode.Join);
            yield return null;
            yield return PopupWaits.Closed<BattlePassPopup>(_popup);
            yield return PopupWaits.Closed<BattlePassInfoPopup>(_popup);
            yield return new WaitUntil(() => !_popup.IsVisible<BattlePassInfoPopup>());
            yield return null;
            yield return PopupWaits.Closed<BattlePassEventPopup>(_popup);
            yield return PopupWaits.RewardPopupDone(_rewardDisplay);
        }
    }
}
