using System;
using Games.Core.Events;

namespace MNV
{
    public class LeaderboardComposition
    {
        private IDisposable _levelCompletedSub;

        public void Install()
        {
            _levelCompletedSub ??= GameEventBus.SubscribeAsDisposable<LevelCompletedEvent>(OnLevelCompleted);
        }

        public void Uninstall()
        {
            _levelCompletedSub?.Dispose();
            _levelCompletedSub = null;
        }

        private static void OnLevelCompleted(LevelCompletedEvent evt)
        {
            LeaderboardScore.AddWin(evt.FirstTry);
        }
    }
}
