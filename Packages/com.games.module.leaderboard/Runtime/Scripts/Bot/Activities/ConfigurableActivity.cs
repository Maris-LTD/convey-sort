using System;
using System.Collections.Generic;

namespace Games.Modules.Leaderboard
{
    public class ConfigurableActivity : ABaseBotActivity
    {
        public override void Initialize(
            BotData bot, 
            DifficultyConfigData difficulty, 
            BotTimeConfig botTimeConfig, 
            Random rng)
        {
            if (difficulty == null || botTimeConfig == null) return;

            var botActivity = bot.botActivity;
            var botType = bot.botType;

            if (difficulty.botConfigsData.botConfigData.TryGetValue(botActivity, out var baseConfig) &&
                difficulty.botCompositionsData.botCompositionData.TryGetValue(botType, out var compData))
            {
                int matchAddition = compData.matchAddition;
                int winRateAddition = compData.winRateAddition;
                int firstTryWinAddition = compData.firstTryWinAddition;

                bot.numDay = rng.Next(baseConfig.minNumDay, baseConfig.maxNumDay + 1);
                bot.timeSlotPerDay = rng.Next(baseConfig.minTimeSlot, baseConfig.maxTimeSlot + 1);
                bot.matchPerTimeSlot = rng.Next(baseConfig.minMatchPerSlot, baseConfig.maxMatchPerSlot + 1);
                bot.winRate = baseConfig.defaultWinRate;
                bot.firstTryWinRate = baseConfig.defaultFirstTryWinRate;

                bot.matchPerTimeSlot += UnityEngine.Mathf.RoundToInt(bot.matchPerTimeSlot * matchAddition / 100f);
                bot.winRate = UnityEngine.Mathf.Clamp(bot.winRate + winRateAddition, 0, 100);
                bot.firstTryWinRate = UnityEngine.Mathf.Clamp(bot.firstTryWinRate + firstTryWinAddition, 0, 100);

                if (botTimeConfig.botTimeConfig.TryGetValue(botActivity, out var timeConfig))
                {
                    var availableDays = (timeConfig.dayActive != null && timeConfig.dayActive.Count > 0)
                        ? timeConfig.dayActive
                        : new List<int> { 2, 3, 4, 5, 6, 7, 8 };

                    int activeDaysCount = UnityEngine.Mathf.Clamp(bot.numDay, 0, availableDays.Count);
                    var shuffledDays = new List<int>(availableDays);
                    Shuffle(shuffledDays, rng);
                    bot.activeDays = shuffledDays.GetRange(0, activeDaysCount);

                    bot.activeHours = SelectActiveHours(timeConfig, bot.timeSlotPerDay, rng);
                }
            }
        }

        public override void Simulate(
            BotData bot, 
            DateTime start, 
            DateTime now, 
            int botIndex, 
            long seasonId)
        {
            if (start >= now) return;

            DateTime currentHour = new DateTime(start.Year, start.Month, start.Day, start.Hour, 0, 0, DateTimeKind.Utc);
            DateTime targetHour = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0, DateTimeKind.Utc);

            while (currentHour <= targetHour)
            {
                int vnDay = GetVnDayOfWeek(currentHour);
                if (bot.activeDays.Contains(vnDay))
                {
                    int hour = currentHour.Hour;
                    if (bot.activeHours.Contains(hour))
                    {
                        int hourSeed = unchecked((int)seasonId) + botIndex + currentHour.DayOfYear + hour;
                        var hourRng = new System.Random(hourSeed);

                        int numMatches = bot.matchPerTimeSlot;
                        var matchMinutes = new List<int>();
                        for (int m = 0; m < numMatches; m++)
                        {
                            matchMinutes.Add(hourRng.Next(60));
                        }
                        matchMinutes.Sort();

                        for (int m = 0; m < numMatches; m++)
                        {
                            int matchMinute = matchMinutes[m];
                            bool hasOccurred = false;

                            if (currentHour < targetHour)
                            {
                                if (currentHour.Year == start.Year && currentHour.Month == start.Month &&
                                    currentHour.Day == start.Day && currentHour.Hour == start.Hour)
                                {
                                    hasOccurred = matchMinute > start.Minute;
                                }
                                else
                                {
                                    hasOccurred = true;
                                }
                            }
                            else
                            {
                                if (currentHour.Year == start.Year && currentHour.Month == start.Month &&
                                    currentHour.Day == start.Day && currentHour.Hour == start.Hour)
                                {
                                    hasOccurred = matchMinute > start.Minute && matchMinute <= now.Minute;
                                }
                                else
                                {
                                    hasOccurred = matchMinute <= now.Minute;
                                }
                            }

                            if (hasOccurred)
                            {
                                bool isWin = hourRng.Next(100) < bot.winRate;
                                if (isWin)
                                {
                                    bool isFirstTry = hourRng.Next(100) < bot.firstTryWinRate;
                                    DateTime matchTime = new DateTime(
                                        currentHour.Year, currentHour.Month, currentHour.Day, 
                                        currentHour.Hour, matchMinute, 0, DateTimeKind.Utc);
                                    int points = LeaderboardScoring.GetPoints(isFirstTry, matchTime);
                                    bot.score += points;
                                }
                            }
                        }
                    }
                }

                currentHour = currentHour.AddHours(1);
            }

            bot.LastSimulatedUtc = now;
        }

        public override void SimulateSpecial(
            BotData bot, 
            int playerScore, 
            int playerRank, 
            List<int> otherScores, 
            Random rng)
        {
        }

        private static void Shuffle<T>(List<T> list, Random rng)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (list[k], list[n]) = (list[n], list[k]);
            }
        }

        private static List<int> SelectActiveHours(BotTimeConfigData timeConfig, int numTimeSlots, Random rng)
        {
            var activeHours = new List<int>();
            if (timeConfig == null || timeConfig.timeSlotPercent == null || timeConfig.timeSlotPercent.Count == 0)
            {
                var temp = new HashSet<int>();
                while (temp.Count < numTimeSlots && temp.Count < 24)
                {
                    temp.Add(rng.Next(24));
                }
                activeHours.AddRange(temp);
                return activeHours;
            }

            int slotsToSelect = UnityEngine.Mathf.Min(numTimeSlots, 24);
            var selectedSet = new HashSet<int>();

            for (int h = 0; h < 24; h++)
            {
                if (selectedSet.Count >= slotsToSelect) break;

                int pct = h < timeConfig.timeSlotPercent.Count ? timeConfig.timeSlotPercent[h] : 0;
                if (rng.Next(100) < pct)
                {
                    selectedSet.Add(h);
                }
            }

            if (selectedSet.Count < slotsToSelect)
            {
                var remainingHours = new List<(int hour, int percent)>();
                for (int h = 0; h < 24; h++)
                {
                    if (!selectedSet.Contains(h))
                    {
                        int pct = h < timeConfig.timeSlotPercent.Count ? timeConfig.timeSlotPercent[h] : 0;
                        remainingHours.Add((h, pct));
                    }
                }

                remainingHours.Sort((a, b) => b.percent.CompareTo(a.percent));

                for (int i = 0; i < remainingHours.Count; i++)
                {
                    if (selectedSet.Count >= slotsToSelect) break;
                    selectedSet.Add(remainingHours[i].hour);
                }
            }

            activeHours.AddRange(selectedSet);
            return activeHours;
        }

        private static int GetVnDayOfWeek(DateTime dt)
        {
            if (dt.DayOfWeek == DayOfWeek.Sunday) return 8;
            return (int)dt.DayOfWeek + 1;
        }
    }
}