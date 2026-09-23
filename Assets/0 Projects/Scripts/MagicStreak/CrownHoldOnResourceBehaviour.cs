using System;
using Games.Core.Ui;
using BallSort.MagicStreak;
using Electron.Eject;
using UnityEngine;

namespace MNV
{
    [Serializable]
    public class CrownHoldOnResourceBehaviour : IHoldOnResourceBehaviour
    {
        [SerializeField] private UIStreak _uiStreak;
        [SerializeField] private UIHideItemStreakEvent _hideItemStreakEvent;

        [Inject] private readonly IMagicStreakController _magicStreakController;

        public void OnShow()
        {
            _uiStreak?.PlayLoseLoop(0, 0.3f);
        }

        public void OnSetup(bool willShow)
        {
            if (_hideItemStreakEvent != null)
                _hideItemStreakEvent.Apply(willShow);
        }

        public bool ShouldShow()
        {
            return _magicStreakController.IsEventActive && _magicStreakController.CurrentStreak > 1; 
        }

        public string GetQuantityText()
        {
            var currentStreak = _magicStreakController.CurrentStreak;
            return $"x{MagicStreakEventController.GetMultiplier(currentStreak)}";
        }
    }
}