using System;
using Electron.Eject;
using TMPro;
using UnityEngine;

namespace Games.Modules.MagicStreak
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class UITimerMagicStreak : MonoBehaviour
    {
        [SerializeField,HideInInspector] private TextMeshProUGUI _timerText;
        
        [Inject] private readonly IMagicStreakController _magicStreakController;

        private void OnValidate()
        {
            _timerText = GetComponent<TextMeshProUGUI>();
        }

        private void Start()
        {
            InvokeRepeating(nameof(TickTimer),0f,1f);
        }

        private void TickTimer()
        {
            TimeSpan remain = _magicStreakController.RemainingTime;
            _timerText.text = remain > TimeSpan.Zero ? FormatRemain(remain) : "Completed";
        }

        // Giữ đồng nhất định dạng với UILife.FormatRemain
        private static string FormatRemain(TimeSpan t)
        {
            if (t < TimeSpan.Zero)
                t = TimeSpan.Zero;

            if (t.Days > 0)
                return $"{t.Days}d{t.Hours:00}h";

            if (t.Hours > 0)
                return $"{t.Hours}h{t.Minutes:00}m";

            return $"{t.Minutes:D2}:{t.Seconds:D2}";
        }
    }
}