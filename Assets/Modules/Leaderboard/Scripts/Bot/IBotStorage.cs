using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Games.Modules.Leaderboard
{
    public interface IBotStorage
    {
        // Lưu thông tin danh sách bot hiện tại và lịch sử hoạt động của mùa giải
        UniTask SaveBotDataAsync(long seasonId, List<BotData> bots, Dictionary<BotType, BotActivity> previousSeasonActivities);
        
        // Tải thông tin danh sách bot hiện tại
        UniTask<List<BotData>> LoadBotDataAsync(long seasonId);
        
        // Tải lịch sử activity đã chọn của các BotType ở mùa giải trước
        UniTask<Dictionary<BotType, BotActivity>> LoadPreviousSeasonActivitiesAsync(long seasonId);
    }
}
