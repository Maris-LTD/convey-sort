using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;

namespace Games.Modules.DailyReward
{
    public class DailyRewardStep : HomeEntryStepComponent
    {
        [Inject] private readonly IDailyRewardController _injectedController;
        [Inject] private readonly IGameUserData _injectedUserData;
        [Inject] private readonly IGamePopup _injectedPopup;

        private IDailyRewardController _overrideController;
        private IGameUserData _overrideUserData;
        private IGamePopup _overridePopup;

        public void Configure(
            IDailyRewardController controller = null,
            IGameUserData userData = null,
            IGamePopup gamePopup = null)
        {
            _overrideController = controller;
            _overrideUserData = userData;
            _overridePopup = gamePopup;
        }

        public override IEnumerator Run()
        {
            TryAutoShow();
            yield break;
        }

        public bool TryAutoShow()
        {
            IDailyRewardController controller = _overrideController ?? _injectedController ?? EjectService<IDailyRewardController>.Value;
            IGameUserData userData = _overrideUserData ?? _injectedUserData ?? EjectService<IGameUserData>.Value;
            IGamePopup gamePopup = _overridePopup ?? _injectedPopup ?? EjectService<IGamePopup>.Value;

            if (controller == null || userData == null || gamePopup == null)
                return false;

            if (userData.Level < controller.GetStartAtLevel())
                return false;

            if (!controller.CanClaimToday() || controller.HasAutoShownToday())
                return false;

            if (gamePopup.IsAnyVisible() || gamePopup.IsVisible<DailyRewardPopup>() || gamePopup.IsShowing<DailyRewardPopup>())
                return false;

            controller.MarkAutoShownToday();
            gamePopup.Show<DailyRewardPopup>();
            return true;
        }
    }
}
