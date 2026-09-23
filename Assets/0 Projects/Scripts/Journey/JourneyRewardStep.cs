using System.Collections;
using BallSort.Journey;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class JourneyRewardStep : HomeEntryStepComponent
    {
        [Inject] private readonly IJourneyController _journeyController;
        [Inject] private readonly IPageNavigator _pageNavigator;

        public override IEnumerator Run()
        {
            if (_journeyController == null)
                yield break;

            _journeyController.RefreshPendingRewards();

            if (_journeyController.PendingChapterReward || _journeyController.PendingLevelReward)
                _pageNavigator?.Open(JourneyIds.Page, force: true);

            yield break;
        }
    }
}
