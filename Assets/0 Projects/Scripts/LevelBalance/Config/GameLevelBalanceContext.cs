namespace BallSort.LevelBalance
{
    // Đếm ngay tại đây thay vì mượn LevelManager: LevelManager.OnLevelStarted chạy SAU khi PlayLevelEvent
    // dựng board, lúc đó strategy đã chọn xong rồi.
    public class GameLevelBalanceContext : ILevelBalanceContext
    {
        private readonly ILevelBalanceStore _store;

        private int _trackedLevel = -1;

        public GameLevelBalanceContext(ILevelBalanceStore store)
        {
            _store = store;
        }

        public int Level { get; private set; }
        public int AttemptIndex { get; private set; }
        public bool IsSessionStart { get; private set; }

        public void NotifyLevelStarted(int level)
        {
            IsSessionStart = _trackedLevel < 0;
            Level = level;

            if (IsSessionStart)
            {
                // Mở lại app giữa chừng: lượt chơi phải nối tiếp bản đã lưu, không tính lại từ lượt đầu.
                AttemptIndex = _store != null && _store.TryLoad(level, out var snapshot) ? snapshot.attemptIndex : 0;
            }
            else
            {
                AttemptIndex = level == _trackedLevel ? AttemptIndex + 1 : 0;
            }

            _trackedLevel = level;
        }
    }
}
