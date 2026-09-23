namespace Games.Modules.GameFlow
{
    public interface ILevelSession
    {
        bool IsTutorialEnabled { get; }
        LevelDifficulty GetDifficulty(int level);
        void NextLevel();
        void QuitToHome();
        void RetryLevel();
        void ContinueLevel(bool byReward);
        void ReportLevelFailed(int level);
    }
}
