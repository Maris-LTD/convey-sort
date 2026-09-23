using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class RatePopupStep : HomeEntryStepComponent
    {
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IGamePopup _gamePopup;

        public override IEnumerator Run()
        {
            if (_gameUserData == null || !RatePopupGate.ShouldShow(_gameUserData.Level))
                yield break;

            RatePopupGate.MarkShown();
            PopupManager.Instance.Show<RatePopup>();

            yield return PopupWaits.Closed<RatePopup>(_gamePopup);
            yield return PopupWaits.Closed<RateThanksPopup>(_gamePopup);
        }
    }
}
