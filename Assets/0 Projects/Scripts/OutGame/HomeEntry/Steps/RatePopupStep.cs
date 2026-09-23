using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using MNV;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class RatePopupStep : HomeEntryStepComponent
    {
        [Inject] private readonly IGameUserData _gameUserData;

        public override IEnumerator Run()
        {
            if (_gameUserData == null || !RatePopupGate.ShouldShow(_gameUserData.Level))
                yield break;

            RatePopupGate.MarkShown();
            PopupManager.Instance.Show<RatePopup>();

            yield return PopupWaits.Closed<RatePopup>();
            yield return PopupWaits.Closed<RateThanksPopup>();
        }
    }
}
