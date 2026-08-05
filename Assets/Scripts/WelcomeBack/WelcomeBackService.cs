using System;
using System.Collections.Generic;
using BallSort.Gameplay;
using UnityEngine;

namespace MNV
{
    public enum WelcomeBackLimitType
    {
        Lifetime,
        Monthly
    }

    [Serializable]
    public class WelcomeBackConfig
    {
        public string id;

        public int minOfflineHours;
        public int maxOfflineHours; // -1 = không giới hạn

        public WelcomeBackLimitType limitType;
        public int maxClaimCount;

        public int coin;
        public int liveMinutes;

        public int booster1;
        public int booster2;
        public int booster3;
        public int booster4;

        public RewardData[] ToRewards()
        {
            List<RewardData> rewards = new();

            if (coin > 0)
                rewards.Add(RewardData.Coin(coin));

            if (liveMinutes > 0)
                rewards.Add(RewardData.Live(liveMinutes));

            if (booster1 > 0)
                rewards.Add(RewardData.Booster1(booster1));

            if (booster2 > 0)
                rewards.Add(RewardData.Booster2(booster2));

            if (booster3 > 0)
                rewards.Add(RewardData.Booster3(booster3));

            if (booster4 > 0)
                rewards.Add(RewardData.Booster4(booster4));

            return rewards.ToArray();
        }
    }

    [Serializable]
    public class WelcomeBackSaveData
    {
        public long lastLoginUtcTicks;
        public List<WelcomeBackClaimData> claims = new();
    }

    [Serializable]
    public class WelcomeBackClaimData
    {
        public string id;
        public int totalClaim;
        public int monthClaim;
        public int month;
        public int year;
    }

    public class WelcomeBackService
    {
        private const string SaveKey = "welcome_back_save";

        private readonly List<WelcomeBackConfig> configs;
        private WelcomeBackSaveData save;

        private DateTime NowUtc
        {
            get
            {
                // Sau này đổi sang server time ở đây
                // return ServerTimeService.NowUtc;
                return DateTime.UtcNow;
            }
        }

        public WelcomeBackService(List<WelcomeBackConfig> configs)
        {
            this.configs = configs;
            Load();
        }

        public WelcomeBackConfig GetAvailableReward()
        {
            DateTime now = NowUtc;

            if (save.lastLoginUtcTicks <= 0)
            {
                MarkLoginNow();
                return null;
            }

            double offlineHours = GetOfflineHours(now);

            foreach (var config in configs)
            {
                if (!IsInRange(config, offlineHours))
                    continue;

                if (!CanClaim(config, now))
                    continue;

                return config;
            }

            return null;
        }

        public void Claim(WelcomeBackConfig config)
        {
            if (config == null)
                return;

            GiveReward(config.ToRewards());
            MarkClaimed(config, NowUtc);
            MarkLoginNow();
        }

        public void MarkLoginNow()
        {
            save.lastLoginUtcTicks = NowUtc.Ticks;
            Save();
        }

        private double GetOfflineHours(DateTime now)
        {
            DateTime lastLogin = new DateTime(save.lastLoginUtcTicks, DateTimeKind.Utc);
            return (now - lastLogin).TotalHours;
        }

        private bool IsInRange(WelcomeBackConfig config, double offlineHours)
        {
            bool passMin = offlineHours >= config.minOfflineHours;
            bool passMax = config.maxOfflineHours < 0 || offlineHours < config.maxOfflineHours;

            return passMin && passMax;
        }

        private bool CanClaim(WelcomeBackConfig config, DateTime now)
        {
            WelcomeBackClaimData claim = GetClaim(config.id);

            if (config.limitType == WelcomeBackLimitType.Lifetime)
                return claim.totalClaim < config.maxClaimCount;

            ResetMonthIfNeeded(claim, now);
            return claim.monthClaim < config.maxClaimCount;
        }

        private void MarkClaimed(WelcomeBackConfig config, DateTime now)
        {
            WelcomeBackClaimData claim = GetClaim(config.id);

            ResetMonthIfNeeded(claim, now);

            claim.totalClaim++;
            claim.monthClaim++;

            Save();
        }

        private void ResetMonthIfNeeded(WelcomeBackClaimData claim, DateTime now)
        {
            if (claim.month == now.Month && claim.year == now.Year)
                return;

            claim.month = now.Month;
            claim.year = now.Year;
            claim.monthClaim = 0;
        }

        private WelcomeBackClaimData GetClaim(string id)
        {
            foreach (var claim in save.claims)
            {
                if (claim.id == id)
                    return claim;
            }

            var newClaim = new WelcomeBackClaimData
            {
                id = id,
                month = NowUtc.Month,
                year = NowUtc.Year
            };

            save.claims.Add(newClaim);
            return newClaim;
        }

        private void GiveReward(RewardData[] rewards)
        {
            // TODO(analytics): chưa có Source riêng cho welcome-back trong registry -> tạm liveops_event.
            const string source = VCGames.LiveOps.Analytics.Game.Source.LiveopsEvent;
            foreach (var reward in rewards)
            {
                switch (reward.itemType)
                {
                    case ItemType.Coin:
                        UserData.AddCoin(reward.amount, isEventCallLater : true);
                        BallSort.Analytics.GameEconomyAnalytics.Earn(VCGames.LiveOps.Analytics.Game.ResourceType.Coin, reward.amount, source);
                        break;

                    case ItemType.Live:
                        UserData.SetUnlimitedLife(reward.amount);
                        break;

                    case ItemType.Booster1:
                        UserData.AddQuantity(BoosterType.Undo,reward.amount);
                        BallSort.Analytics.GameEconomyAnalytics.Earn(BallSort.Analytics.GameEconomyAnalytics.BoosterResource(BoosterType.Undo), reward.amount, source);
                        break;

                    case ItemType.Booster2:
                        UserData.AddQuantity(BoosterType.Shuffle,reward.amount);
                        BallSort.Analytics.GameEconomyAnalytics.Earn(BallSort.Analytics.GameEconomyAnalytics.BoosterResource(BoosterType.Shuffle), reward.amount, source);
                        break;

                    case ItemType.Booster3:
                        UserData.AddQuantity(BoosterType.AddSlot,reward.amount);
                        BallSort.Analytics.GameEconomyAnalytics.Earn(BallSort.Analytics.GameEconomyAnalytics.BoosterResource(BoosterType.AddSlot), reward.amount, source);
                        break;

                    case ItemType.Booster4:
                        UserData.AddQuantity(BoosterType.RemoveColor,reward.amount);
                        BallSort.Analytics.GameEconomyAnalytics.Earn(BallSort.Analytics.GameEconomyAnalytics.BoosterResource(BoosterType.RemoveColor), reward.amount, source);
                        break;
                }
            }

            UserData.CallALlEvent();
        }

        private void Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);

            save = string.IsNullOrEmpty(json)
                ? new WelcomeBackSaveData()
                : JsonUtility.FromJson<WelcomeBackSaveData>(json);

            if (save == null)
                save = new WelcomeBackSaveData();

            if (save.claims == null)
                save.claims = new List<WelcomeBackClaimData>();
        }

        private void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(save));
            PlayerPrefs.Save();
        }
    }
}