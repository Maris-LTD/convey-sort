using System;

namespace Games.Modules.GameFlow
{
    public interface ILevelFlowService
    {
        void CheckNextLevel();

        /// <summary>
        /// Đường vào màn ĐÚNG: qua cổng LevelLoader.EnsureReady (chờ content LiveOps, trần 3s) rồi
        /// mới dựng board. Mọi thứ mở một level phải đi đường này — kể cả tool debug/nhảy level.
        /// <paramref name="onEntered"/> bắn SAU khi board đã dựng, để UI che (loading) tắt đúng lúc.
        /// Trả false khi có một cú vào màn khác đang nằm trong cổng: board KHÔNG dựng và onEntered
        /// KHÔNG bao giờ bắn, nên phía gọi phải tự dọn UI che của chính nó.
        /// </summary>
        bool GotoInGame(int levelIndex, Action onEntered = null);

        /// <summary>
        /// Dựng board NGAY, không qua cổng. Chỉ dùng khi content đã cầm sẵn trong tay (TestSession
        /// của MapTool). Gọi thẳng từ chỗ khác = chơi bản bundled mỗi khi blob chưa nằm sẵn trên đĩa.
        /// </summary>
        void ToggleInGame(int levelIndex);
    }
}
