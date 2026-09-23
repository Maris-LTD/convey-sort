using System;
using System.Collections.Generic;
using Electron.Eject;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace MNV
{
    public class RandomBotProvider : IBotProvider
    {
        public const string PlayerScoreKeyPrefix = "score_";
        private const int AvatarCount = 6;

        [Inject] private readonly IBotConfig botConfigField;
        [Inject] private readonly IBotStorage botStorageField;

        public static bool SessionOpened;

        public async UniTask<List<LeaderboardEntry>> GenerateOpponentsAsync(SeasonInfo season, int count)
        {
            IBotConfig botConfig = Eject.GetService<IBotConfig>() ?? botConfigField ?? new BotConfig();
            IBotStorage botStorage = Eject.GetService<IBotStorage>() ?? botStorageField ?? new LocalBotStorage();

            BotTimeConfig botTimeConfig = botConfig.GetBotTimeConfig();
            List<DifficultyConfigData> difficultyConfigs = botConfig.GetDifficultyConfig();

            int seasonIndex = await DetermineSeasonIndexAsync(season);

            int playerScore = UserData.Data != null ? UserData.Data.leaderboardScore : 0;
            PlayerPrefs.SetInt("LeaderboardPlayerScore_" + season.Id, playerScore);
            PlayerPrefs.Save();

            int difficultyIndex = await EvaluateDifficultyIndexAsync(season, seasonIndex, difficultyConfigs, botStorage);
            DifficultyConfigData difficulty = difficultyConfigs is { Count: > 0 }
                ? difficultyConfigs[difficultyIndex]
                : null;

            List<BotData> bots = await botStorage.LoadBotDataAsync(season.Id);
            bool isNewSeasonInit = false;

            if (bots == null || bots.Count != count)
            {
                isNewSeasonInit = true;
                bots = await InitializeNewSeasonBotsAsync(season, count, difficulty, botTimeConfig, botStorage);
            }

            DateTime nowTime = DateTime.UtcNow < season.EndUtc ? DateTime.UtcNow : season.EndUtc;

            for (int i = 0; i < bots.Count; i++)
            {
                var bot = bots[i];
                var activityHandler = BotActivityFactory.GetActivity(bot.botActivity);
                activityHandler.Simulate(bot, bot.LastSimulatedUtc, nowTime, i, season.Id);
            }

            if (!SessionOpened || isNewSeasonInit)
            {
                int playerRank = 1;
                var otherScores = new List<int>();
                foreach (var b in bots)
                {
                    if (b.botActivity != BotActivity.Shadow && b.botActivity != BotActivity.Nemesis)
                    {
                        if (b.score > playerScore) playerRank++;
                        otherScores.Add(b.score);
                    }
                }
                otherScores.Sort((a, b) => b.CompareTo(a));

                for (int i = 0; i < bots.Count; i++)
                {
                    var bot = bots[i];
                    int botSeed = unchecked((int)(season.Id ^ (season.Id >> 32))) + i + playerScore;
                    var botRng = new System.Random(botSeed);

                    var activityHandler = BotActivityFactory.GetActivity(bot.botActivity);
                    activityHandler.SimulateSpecial(bot, playerScore, playerRank, otherScores, botRng);
                }

                if (!isNewSeasonInit)
                {
                    SessionOpened = true;
                }
            }

            await botStorage.SaveBotDataAsync(season.Id, bots, null);

            var entries = new List<LeaderboardEntry>(bots.Count);
            foreach (var bot in bots)
            {
                entries.Add(new LeaderboardEntry
                {
                    UserName = bot.userName,
                    Score = bot.score,
                    AvatarId = bot.avatarId,
                    IsMe = false
                });
            }

            return entries;
        }

        private async UniTask<int> DetermineSeasonIndexAsync(SeasonInfo season)
        {
            long lastCheckedSeasonId = PlayerPrefs.GetString("LastCheckedSeasonId", "0") != "0"
                ? long.Parse(PlayerPrefs.GetString("LastCheckedSeasonId", "0"))
                : 0;

            int seasonIndex = PlayerPrefs.GetInt("LeaderboardSeasonIndex", 1);

            if (lastCheckedSeasonId == 0)
            {
                PlayerPrefs.SetString("LastCheckedSeasonId", season.Id.ToString());
                PlayerPrefs.SetInt("LeaderboardSeasonIndex", 1);
                PlayerPrefs.Save();
                return 1;
            }

            if (lastCheckedSeasonId != season.Id)
            {
                var lastDate = new DateTime(lastCheckedSeasonId, DateTimeKind.Utc);
                var currentDate = new DateTime(season.Id, DateTimeKind.Utc);
                int weeksPassed = (int)Math.Round((currentDate - lastDate).TotalDays / 7.0);
                if (weeksPassed < 1) weeksPassed = 1;

                seasonIndex += weeksPassed;
                PlayerPrefs.SetString("LastCheckedSeasonId", season.Id.ToString());
                PlayerPrefs.SetInt("LeaderboardSeasonIndex", seasonIndex);
                PlayerPrefs.Save();
            }

            return seasonIndex;
        }

        private async UniTask<int> EvaluateDifficultyIndexAsync(
            SeasonInfo season, 
            int seasonIndex, 
            List<DifficultyConfigData> difficultyConfigs, 
            IBotStorage botStorage)
        {
            if (difficultyConfigs == null || difficultyConfigs.Count == 0) return 0;
            if (seasonIndex == 1) return 0;
            if (seasonIndex <= 3) return 1;

            bool top3InPrev1 = false;
            bool top3InPrev2 = false;

            long prevSeasonId1 = GetPreviousSeasonId(season.Id, 1);
            int prevScore1 = PlayerPrefs.GetInt("LeaderboardPlayerScore_" + prevSeasonId1, -1);
            if (prevScore1 != -1)
            {
                var prevBots1 = await botStorage.LoadBotDataAsync(prevSeasonId1);
                int rank1 = 1;
                if (prevBots1 != null)
                {
                    foreach (var b in prevBots1)
                    {
                        if (b.score > prevScore1) rank1++;
                    }
                    if (rank1 <= 3) top3InPrev1 = true;
                }
            }

            long prevSeasonId2 = GetPreviousSeasonId(season.Id, 2);
            int prevScore2 = PlayerPrefs.GetInt("LeaderboardPlayerScore_" + prevSeasonId2, -1);
            if (prevScore2 != -1)
            {
                var prevBots2 = await botStorage.LoadBotDataAsync(prevSeasonId2);
                int rank2 = 1;
                if (prevBots2 != null)
                {
                    foreach (var b in prevBots2)
                    {
                        if (b.score > prevScore2) rank2++;
                    }
                    if (rank2 <= 3) top3InPrev2 = true;
                }
            }

            int difficultyIndex = (!top3InPrev1 && !top3InPrev2) ? 0 : 2;
            return Math.Min(difficultyIndex, difficultyConfigs.Count - 1);
        }

        private async UniTask<List<BotData>> InitializeNewSeasonBotsAsync(
            SeasonInfo season, 
            int count, 
            DifficultyConfigData difficulty, 
            BotTimeConfig botTimeConfig, 
            IBotStorage botStorage)
        {
            var seasonRng = new System.Random(unchecked((int)(season.Id ^ (season.Id >> 32))));
            List<BotType> assignedBotTypes = difficulty != null
                ? AllocateBotTypes(difficulty, count, seasonRng)
                : new List<BotType>();

            long prevSeasonId = GetPreviousSeasonId(season.Id, 1);
            var prevSeasonActivities = await botStorage.LoadPreviousSeasonActivitiesAsync(prevSeasonId);
            var currentSeasonActivities = new Dictionary<BotType, BotActivity>();

            var bots = new List<BotData>(count);

            for (int i = 0; i < count; i++)
            {
                int botSeed = unchecked((int)(season.Id ^ (season.Id >> 32))) + i;
                var botRng = new System.Random(botSeed);

                string name = BotHelper.GenerateName(botRng);
                int avatarId = botRng.Next(1, AvatarCount + 1);

                BotType botType = i < assignedBotTypes.Count ? assignedBotTypes[i] : BotType.Dead;
                BotActivity botActivity = GetActivityForBotTypeWithDampening(botType, prevSeasonActivities, botRng);
                currentSeasonActivities[botType] = botActivity;

                var bot = new BotData
                {
                    userName = name,
                    avatarId = avatarId,
                    botType = botType,
                    botActivity = botActivity,
                    score = 0,
                    LastSimulatedUtc = season.StartUtc
                };

                var activityHandler = BotActivityFactory.GetActivity(botActivity);
                activityHandler.Initialize(bot, difficulty, botTimeConfig, botRng);

                bots.Add(bot);
            }

            await botStorage.SaveBotDataAsync(season.Id, bots, currentSeasonActivities);
            return bots;
        }

        private static long GetPreviousSeasonId(long currentSeasonId, int seasonsBack)
        {
            var config = SeasonConfig.Load();
            var dt = new DateTime(currentSeasonId, DateTimeKind.Utc);
            return dt.AddDays(-seasonsBack * config.DurationDays).Ticks;
        }

        private static List<BotType> AllocateBotTypes(DifficultyConfigData difficulty, int count, System.Random rng)
        {
            var compositionMap = difficulty.botCompositionsData.botCompositionData;
            var assignedCounts = new Dictionary<BotType, int>();
            int totalAssigned = 0;

            foreach (BotType type in Enum.GetValues(typeof(BotType)))
            {
                int min = 0;
                if (compositionMap.TryGetValue(type, out var comp))
                {
                    min = comp.minBot;
                }
                assignedCounts[type] = min;
                totalAssigned += min;
            }

            if (totalAssigned < count)
            {
                bool addedAny = true;
                while (totalAssigned < count && addedAny)
                {
                    addedAny = false;
                    foreach (BotType type in Enum.GetValues(typeof(BotType)))
                    {
                        if (totalAssigned >= count) break;
                        int max = 0;
                        if (compositionMap.TryGetValue(type, out var comp))
                        {
                            max = comp.maxBot;
                        }
                        if (assignedCounts[type] < max)
                        {
                            assignedCounts[type]++;
                            totalAssigned++;
                            addedAny = true;
                        }
                    }
                }

                while (totalAssigned < count)
                {
                    assignedCounts[BotType.Dead]++;
                    totalAssigned++;
                }
            }
            else if (totalAssigned > count)
            {
                var typesList = new List<BotType>(assignedCounts.Keys);
                while (totalAssigned > count)
                {
                    bool reducedAny = false;
                    foreach (var type in typesList)
                    {
                        if (assignedCounts[type] > 0)
                        {
                            assignedCounts[type]--;
                            totalAssigned--;
                            reducedAny = true;
                            if (totalAssigned <= count) break;
                        }
                    }
                    if (!reducedAny) break;
                }
            }

            var list = new List<BotType>();
            foreach (var kvp in assignedCounts)
            {
                for (int i = 0; i < kvp.Value; i++)
                {
                    list.Add(kvp.Key);
                }
            }

            BotHelper.Shuffle(list, rng);
            return list;
        }

        private static BotActivity GetActivityForBotTypeWithDampening(
            BotType botType,
            Dictionary<BotType, BotActivity> prevSeasonActivities,
            System.Random rng)
        {
            var activities = GetAllowedActivities(botType);
            int N = activities.Count;

            if (N == 1)
            {
                return activities[0];
            }

            var probs = new Dictionary<BotActivity, float>();
            foreach (var act in activities)
            {
                probs[act] = 100.0f / N;
            }

            if (prevSeasonActivities != null && prevSeasonActivities.TryGetValue(botType, out BotActivity prevAct))
            {
                if (probs.ContainsKey(prevAct))
                {
                    float reducedAmount = 20.0f;
                    probs[prevAct] -= reducedAmount;

                    float addAmount = reducedAmount / (N - 1);
                    foreach (var act in activities)
                    {
                        if (act != prevAct)
                        {
                            probs[act] += addAmount;
                        }
                    }

                    if (probs[prevAct] < 20.0f)
                    {
                        float remainingProb = probs[prevAct];
                        probs[prevAct] = 0.0f;

                        int activeCount = N - 1;
                        float redistributeAmount = remainingProb / activeCount;
                        foreach (var act in activities)
                        {
                            if (act != prevAct)
                            {
                                probs[act] += redistributeAmount;
                            }
                        }
                    }
                }
            }

            float totalProb = 0f;
            foreach (var kvp in probs)
            {
                totalProb += kvp.Value;
            }

            double randVal = rng.NextDouble() * totalProb;
            double currentSum = 0.0;
            foreach (var act in activities)
            {
                currentSum += probs[act];
                if (randVal < currentSum)
                {
                    return act;
                }
            }

            return activities[0];
        }

        private static List<BotActivity> GetAllowedActivities(BotType botType)
        {
            return botType switch
            {
                BotType.HardCore => new List<BotActivity>
                {
                    BotActivity.DailyGrinder,
                    BotActivity.NightOwl,
                    BotActivity.MorningPlayer,
                    BotActivity.WeekendWarrior,
                    BotActivity.BingePlayer
                },
                BotType.Dead => new List<BotActivity>
                {
                    BotActivity.Dead
                },
                BotType.Special => new List<BotActivity>
                {
                    BotActivity.Shadow,
                    BotActivity.Nemesis,
                    BotActivity.Dead
                },
                BotType.Average => new List<BotActivity>
                {
                    BotActivity.DailyGrinder,
                    BotActivity.NightOwl,
                    BotActivity.MorningPlayer,
                    BotActivity.WeekendWarrior,
                    BotActivity.BingePlayer
                },
                BotType.Casual => new List<BotActivity>
                {
                    BotActivity.Casual,
                    BotActivity.FallenKing
                },
                BotType.Skilled => new List<BotActivity>
                {
                    BotActivity.DailyGrinder,
                    BotActivity.NightOwl,
                    BotActivity.MorningPlayer
                },
                _ => new List<BotActivity> { BotActivity.Casual }
            };
        }
    }
}
