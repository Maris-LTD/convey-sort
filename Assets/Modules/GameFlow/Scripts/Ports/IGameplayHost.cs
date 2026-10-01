using System;
using System.Collections;
using System.Collections.Generic;

namespace Games.Modules.GameFlow
{
    public interface IGameplayHost
    {
        bool OutGameEnabled { get; }
        bool HasPendingTestLevel { get; }
        int QuickSpamLevel { get; }
        void NotifyPlayerAt(int level);
        IEnumerator EnsureLevelReady(int level, Action onReady);
        void OnPlayFromHome();
        void OnLevelStarted(int level, string entry);
        void OnLevelWon(int level);
        void OnLevelQuit(int level);
        IDisposable SubscribeLevelResults(Action onWon, Action<List<string>> onLost, Action onRetry);
    }
}
