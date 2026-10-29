using System;

namespace Games.Modules.GameFlow
{
    public interface ILevelSession
    {
        bool IsTutorialEnabled { get; }
        int NextContinueBonus { get; }

        /// <summary>Độ khó của level ĐANG chơi (popup thắng/thua) — đúng nội dung màn chơi đã chốt ở cổng.</summary>
        LevelDifficulty GetDifficulty(int level);

        /// <summary>
        /// Độ khó XEM TRƯỚC cho UI ngoài màn chơi (nút Play ở Home): nội dung mà lần vào level kế tiếp sẽ chơi. Không
        /// được tính là đã vào level — Home gọi GetDifficulty là đọc nội dung trước cổng (LiveOps: đóng van config/A-B
        /// giữa phiên, bắn exposure cho một level chưa ai chơi).
        /// </summary>
        LevelDifficulty PeekDifficulty(int level);

        /// <summary>
        /// Nội dung level có thể vừa đổi (bản level mới áp giữa phiên) — UI đang hiện kết quả PeekDifficulty đọc lại.
        /// Bắn trên main thread.
        /// </summary>
        event Action LevelsChanged;

        /// <summary>
        /// Nội dung level đã sẵn sàng để xem trước: false = PeekDifficulty mới là đoán (vd SDK LiveOps chưa Init xong) —
        /// UI đã vẽ lúc đó tự vẽ lại một lần khi thành true. Cần riêng vì LevelsChanged KHÔNG bắn cho lần kích hoạt nằm
        /// trong Init. Game không có nguồn level từ xa thì luôn true.
        /// </summary>
        bool LevelsReady { get; }

        void NextLevel();
        void QuitToHome();
        void RetryLevel();
        void ContinueLevel(bool byReward);
        void ReportLevelFailed(int level);
    }
}
