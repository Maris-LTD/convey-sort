using System;
using System.Collections.Generic;

namespace Games.Modules.Leaderboard
{
    [Serializable]
    public class BotData
    {
        public string userName;
        public int avatarId;
        public BotType botType;
        public BotActivity botActivity;

        // Chỉ số hành vi thực tế (sau khi cộng Modifier từ BotType)
        public int numDay;
        public int timeSlotPerDay;
        public int matchPerTimeSlot;
        public int winRate;
        public int firstTryWinRate;

        // Lịch trình hoạt động cố định trong mùa giải
        public List<int> activeDays = new();
        public List<int> activeHours = new();

        // Trạng thái tích lũy động
        public int score;
        public string lastSimulatedUtcString; // Lưu dưới dạng string ISO 8601 để dễ serialize qua JsonUtility

        public DateTime LastSimulatedUtc
        {
            get
            {
                if (string.IsNullOrEmpty(lastSimulatedUtcString))
                {
                    return DateTime.MinValue;
                }
                if (DateTime.TryParse(lastSimulatedUtcString, out DateTime result))
                {
                    return result;
                }
                return DateTime.MinValue;
            }
            set
            {
                lastSimulatedUtcString = value.ToString("o"); // ISO 8601 Round-trip Format
            }
        }
    }

    [Serializable]
    public class BotTypeActivityMapping
    {
        public BotType botType;
        public BotActivity botActivity;

        public BotTypeActivityMapping() { }

        public BotTypeActivityMapping(BotType type, BotActivity activity)
        {
            botType = type;
            botActivity = activity;
        }
    }

    [Serializable]
    public class BotStorageDataWrapper
    {
        public List<BotData> bots = new();
        public List<BotTypeActivityMapping> previousSeasonActivities = new();
    }
}
