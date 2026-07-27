using System;
using BallSort.OutGame;
using BallSort.UserSegment;
using MNV;
using UnityEngine;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    public class DailyBonusService
    {
        private const string SaveKey = "DailyBonus";

        private readonly DailyBonusConfig _dailyBonusConfig;
        private readonly ISegmentTrackingStore _segmentStore;

        private readonly DailyBonusEligibility _eligibility;
        private readonly DailyBonusRewardResolver _resolver;
        private DailyBonusFiller _filler;

        private DailyBonusSaveData _saveData;

        private DateTime NowUtc => DateTime.UtcNow;

        public DailyBonusService(DailyBonusConfig dailyBonusConfig, ISegmentTrackingStore segmentStore)
        {
            _dailyBonusConfig = dailyBonusConfig;
            _segmentStore = segmentStore;

            _eligibility = new DailyBonusEligibility(segmentStore);
            _resolver = new DailyBonusRewardResolver();
            _filler = new DailyBonusFiller();

            Load();
        }

        public bool CanShowToday()
        {
            if (_dailyBonusConfig.DebugAlwaysShow)
                
                
                
                
                return true;

            if (UserData.Level <= _dailyBonusConfig.StartAtLevel)
                return false;
            return !_saveData.HasClaimedToday(GetTodayRrDay());
        }

        public DailyBonusResult TryBuild()
        {
            if (!CanShowToday())
                return null;
            var eligibility = _eligibility.Check(_dailyBonusConfig);

            if (!eligibility.Eligible && !_dailyBonusConfig.DebugAlwaysShow)
                return null;

            var main = _resolver.Resolve(eligibility.IsException);
            var filler = _filler.Build(_dailyBonusConfig);

            return new DailyBonusResult(main, filler);
        }

        public void Claim(DailyBonusResult result)
        {
            if (result?.mainGifts == null)
                return;

            RewardGranter.GrantAll(result.mainGifts);
            UserData.CallALlEvent();

            _saveData.MarkClaimed(GetTodayRrDay(), NowUtc.Ticks);
            Save();
        }


        private int GetTodayRrDay()
        {
            var now = NowUtc;
            long instalTicks = _segmentStore.Data.installDayTicks > 0
                ? _segmentStore.Data.installDayTicks
                : now.Date.Ticks;

            return (now.Date - new DateTime(instalTicks)).Days;
        }

        private void Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            _saveData = string.IsNullOrEmpty(json)
                ? new DailyBonusSaveData()
                : JsonUtility.FromJson<DailyBonusSaveData>(json);

            _saveData ??= new DailyBonusSaveData();
        }

        private void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(_saveData));
            PlayerPrefs.Save();
        }
    }
}