using System;
using BallSort.GameData;
using Newtonsoft.Json;
using UnityEngine;

namespace BallSort.LevelBalance
{
    public class PlayerPrefsLevelBalanceStore : ILevelBalanceStore
    {
        private const string SaveKey = "LEVEL_BALANCE_SNAPSHOT";

        public bool TryLoad(int level, out LevelBalanceSnapshot snapshot)
        {
            snapshot = null;

            var json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json)) return false;

            try
            {
                snapshot = JsonConvert.DeserializeObject<LevelBalanceSnapshot>(json);
            }
            catch (Exception)
            {
                snapshot = null;
                LevelBalanceLog.Warn("Snapshot hỏng, bỏ qua bản đã lưu");
            }

            if (snapshot == null || snapshot.level != level || snapshot.levelData == null)
            {
                snapshot = null;
                return false;
            }

            return true;
        }

        public void Save(int level, int attemptIndex, LevelData levelData)
        {
            if (levelData == null) return;

            var snapshot = new LevelBalanceSnapshot
            {
                level = level,
                attemptIndex = attemptIndex,
                levelData = levelData
            };

            try
            {
                PlayerPrefs.SetString(SaveKey, JsonConvert.SerializeObject(snapshot));
                PlayerPrefs.Save();
            }
            catch (Exception ex)
            {
                if (LevelBalanceLog.Enabled)
                    LevelBalanceLog.Warn($"Lưu snapshot thất bại: {ex.Message}");
            }
        }

        public void Clear()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return;

            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }
    }
}
