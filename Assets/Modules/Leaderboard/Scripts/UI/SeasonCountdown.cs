using System;
using Electron.Eject;
using TMPro;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    public class SeasonCountdown : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        [Inject] private readonly ISeasonProvider provider;

        private SeasonInfo season;
        private int lastShownSecond = -1;

        private void OnEnable()
        {
            season = provider.GetCurrentSeason();
            lastShownSecond = -1;
        }

        private void Update()
        {
            TimeSpan left = season.EndUtc - DateTime.UtcNow;

            if (left.TotalSeconds <= 0)
            {
                season = provider.GetCurrentSeason();
                left = season.EndUtc - DateTime.UtcNow;
            }

            int totalSecond = (int)left.TotalSeconds;
            if (totalSecond == lastShownSecond)
                return;

            lastShownSecond = totalSecond;
            label.text = Format(left);
        }

        private static string Format(TimeSpan t)
        {
            if (t.Days > 0)
                return $"{t.Days}d{t.Hours:00}h";

            if (t.Hours > 0)
                return $"{t.Hours}h{t.Minutes:00}m";

            return $"{t.Minutes}:{t.Seconds:00}";
        }
    }
}
