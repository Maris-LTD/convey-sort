using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;

namespace Games.Modules.Journey
{
    public class JourneyRewardStep : IHomeEntryStep
    {
        [Inject] private readonly IJourneyController _journeyController;
        [Inject] private readonly IPageNavigator _pageNavigator;

        public IEnumerator Run()
        {
            if (_journeyController == null)
                yield break;

            _journeyController.RefreshPendingRewards();

            if (_journeyController.PendingChapterReward || _journeyController.PendingLevelReward)
                _pageNavigator?.Open(JourneyIds.Page, force: true);

            yield break;
        }

        public void Abort() { }
    }
}
