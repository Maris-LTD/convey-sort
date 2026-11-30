using Games.Core.Services;
using Games.Modules.GameFlow;
using UnityEngine;

namespace BallSort
{
    public class GameplayLauncherAdapter : IGameplayLauncher
    {
        public void PlayCurrentLevel()
        {
            HomePage homePage = Object.FindFirstObjectByType<HomePage>();
            if (homePage != null)
                homePage.TriggerPlay();
        }
    }
}
