using BallSort.GameData;
using Newtonsoft.Json;
using UnityEngine;

namespace BallSort.LevelBalance
{
    public static class LevelDataCloner
    {
        // LevelLoader trả về instance nằm trong cache của LiveOps, nên mọi strategy phải làm việc
        // trên bản sao, tránh biến đổi tích luỹ qua các lần replay cùng một level.
        public static LevelData Clone(LevelData source)
        {
            if (source == null) return null;

            try
            {
                var json = JsonConvert.SerializeObject(source);
                return JsonConvert.DeserializeObject<LevelData>(json);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[LevelDataCloner] Clone failed: {ex.Message}");
                return null;
            }
        }
    }
}
