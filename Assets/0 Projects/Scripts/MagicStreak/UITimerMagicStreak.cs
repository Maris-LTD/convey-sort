using System;
using Electron.Eject;
using TMPro;
using UnityEngine;

namespace BallSort.MagicStreak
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
            _timerText.text = _magicStreakController.RemainingTimeString;
        }
    }
}