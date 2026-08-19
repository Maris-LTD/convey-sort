using System.Collections.Generic;
using BallSort.GameData;

namespace BallSort.Gameplay
{
    /// <summary>
    /// Bảng lộ diện cấp level, tra cứu theo màu ngụy trang. Mỗi lần một holder toàn camo ball được hoàn
    /// thành, các ball trong đó lần lượt nhận entry kế tiếp trong danh sách cố định của màu đó.
    /// </summary>
    public interface ICamouflageRevealService
    {
        /// <summary>Dựng lại con trỏ từ dữ liệu level. Không bao giờ ghi vào <paramref name="data"/>.</summary>
        void LoadLevel(List<CamouflageData> data);

        bool TryDequeue(int camoColorId, out BallRevealData reveal);

        bool CountsAsCompletion(int camoColorId);
    }
}
