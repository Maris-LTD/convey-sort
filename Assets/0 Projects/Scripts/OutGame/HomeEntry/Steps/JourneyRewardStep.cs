using System.Collections;
using BallSort.Journey;
using Electron.Eject;
using MNV;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class JourneyRewardStep : HomeEntryStepComponent
    {
        [Inject] private readonly IJourneyController _journeyController;

        public override IEnumerator Run()
        {
            if (_journeyController == null)
                yield break;

            _journeyController.RefreshPendingRewards();

            if (_journeyController.PendingChapterReward || _journeyController.PendingLevelReward)
                PageManager.Instance.Open(PageType.Journey, force: true);

            yield break;
        }
    }
}
