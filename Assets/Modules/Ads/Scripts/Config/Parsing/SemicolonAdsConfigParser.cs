using System;
using System.Collections.Generic;

namespace Games.Modules.Ads
{
    public class SemicolonAdsConfigParser : IAdsConfigParser
    {
        public Dictionary<string, List<AdsConfig>> Parse(string raw)
        {
            var result = new Dictionary<string, List<AdsConfig>>();
            if (string.IsNullOrEmpty(raw))
                return result;

            foreach (var segment in raw.Split(';'))
            {
                if (string.IsNullOrEmpty(segment))
                    continue;

                var kvp = ParseSegment(segment);
                result[kvp.Key] = kvp.Value;
            }

            return result;
        }

        private static KeyValuePair<string, List<AdsConfig>> ParseSegment(string segment)
        {
            var keyValue = segment.Split(new[] { ':' }, 2);
            if (keyValue.Length != 2)
                throw new FormatException($"Invalid ads segment: {segment}");

            var parts = keyValue[1].Split('_');
            if (parts.Length != 3)
                throw new FormatException($"Invalid ads segment value: {segment}");

            var levelData = parts[0].Split('|');
            var onOff = parts[1].Split('|');
            if (onOff.Length != 2)
                throw new FormatException($"Invalid ads on/off block: {segment}");

            var rewardOnOff = onOff[0].Split(',');
            var interOnOff = onOff[1].Split(',');
            var limitData = parts[2].Split('|');

            var configs = new List<AdsConfig>(levelData.Length);
            for (int i = 0; i < levelData.Length; i++)
            {
                configs.Add(BuildConfig(
                    levelData[i],
                    rewardOnOff[i],
                    interOnOff[i],
                    limitData[i].Split(',')));
            }

            return new KeyValuePair<string, List<AdsConfig>>(keyValue[0], configs);
        }

        private static AdsConfig BuildConfig(string levelUnlock, string rewardFlags, string interFlags, string[] limits)
        {
            return new AdsConfig
            {
                levelUnlock = int.Parse(levelUnlock),
                reward =
                {
                    levelUnlock = int.Parse(limits[0]),
                    limitInLevel = int.Parse(limits[1]),
                    flags = ToFlags(rewardFlags)
                },
                inter =
                {
                    intervalInSeconds = int.Parse(limits[2]),
                    intervalInLevel = int.Parse(limits[3]),
                    levelUnlock = int.Parse(limits[4]),
                    flags = ToFlags(interFlags)
                }
            };
        }

        private static bool[] ToFlags(string raw)
        {
            var flags = new bool[raw.Length];
            for (int i = 0; i < raw.Length; i++)
                flags[i] = raw[i] == '1';
            return flags;
        }
    }
}
