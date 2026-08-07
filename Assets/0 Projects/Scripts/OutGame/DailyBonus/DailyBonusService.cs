using System;
using System.Collections.Generic;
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

        /// <summary>Đã nhận đủ số ngày cho phép -> Daily Bonus hết hạn vĩnh viễn.</summary>
        public bool HasClaimedAllDays => _saveData.HasClaimedAllDays(_dailyBonusConfig.MaxClaimDays);

        public bool CanShowToday()
        {
            // Cap tổng số ngày đứng trước cả DebugAlwaysShow: hết 15 ngày là hết thật.
            if (HasClaimedAllDays)
                return false;

            if (_dailyBonusConfig.DebugAlwaysShow)
                return true;

            if (UserData.Level <= _dailyBonusConfig.StartAtLevel)
                return false;
            return !HasClaimedToday();
        }

        private bool HasClaimedToday() => _saveData.HasClaimedToday(GetTodayRrDay(), NowUtc);

        public DailyBonusResult TryBuild()
        {
            if (!CanShowToday())
                return null;
            var eligibility = _eligibility.Check(_dailyBonusConfig);

            if (!eligibility.Eligible && !_dailyBonusConfig.DebugAlwaysShow)
                return null;

            var main = _resolver.Resolve(eligibility.IsException, _dailyBonusConfig.DebugForceExceptionCase);
            var filler = _filler.Build(_dailyBonusConfig);

            return new DailyBonusResult(main, filler);
        }

        public void Claim(DailyBonusResult result)
        {
            if (result?.mainGifts == null)
                return;

            // Chốt lại ngay trước khi grant, và đọc lại từ PlayerPrefs (nguồn chân lý) thay vì
            // tin _saveData trong RAM: chặn double-grant khi Claim bị gọi 2 lần (callback cũ của
            // popup được cache, hoặc một DailyBonusService instance khác đã claim ngày hôm nay).
            Load();
            if (!_dailyBonusConfig.DebugAlwaysShow && (HasClaimedToday() || HasClaimedAllDays))
            {
                Debug.LogWarning("[DailyBonus] Hôm nay đã nhận rồi (hoặc đã hết lượt lifetime) → bỏ qua lượt claim này.");
                return;
            }

            // Mark + persist TRƯỚC khi grant: grant bắn event UI (OnCoinChange/OnLifeChange),
            // một listener bẩn throw giữa chừng là quà đã cộng mà ngày chưa bị tiêu → user
            // claim lại được lần 2 cùng ngày. Thà mất quà khi lỗi còn hơn double-grant.
            _saveData.MarkClaimed(GetTodayRrDay(), NowUtc.Ticks);
            Save();

            try
            {
                GrantGifts(result.mainGifts);
                UserData.CallALlEvent();
            }
            catch (Exception e)
            {
                // Không để exception văng ngược lên onClick của popup: Hide() sẽ bị skip
                // trong khi mọi button đã disable → popup kẹt, user phải kill app.
                Debug.LogError($"[DailyBonus] Grant quà lỗi (ngày đã được mark claim): {e}");
            }
        }

        /// <summary>
        /// Unlimited life được xử lý RIÊNG ở đây vì Daily Bonus tính theo PHÚT
        /// (spec: 15 hoặc 30 phút), còn <see cref="RewardGranter"/> coi amount là GIỜ
        /// (nó nhân 60). WelcomeBack đang phụ thuộc convention đó nên không sửa hàm chung.
        /// Các loại quà còn lại vẫn đi qua RewardGranter như cũ.
        /// </summary>
        private static void GrantGifts(List<RewardData> gifts)
        {
            List<RewardData> others = null;

            foreach (RewardData gift in gifts)
            {
                if (gift.itemType == ItemType.Live)
                {
                    UserData.SetUnlimitedLife(gift.amount);
                    continue;
                }

                others ??= new List<RewardData>(gifts.Count);
                others.Add(gift);
            }

            if (others != null)
                RewardGranter.GrantAll(others, VCGames.LiveOps.Analytics.Game.Source.DailyBonus);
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