using System;
using BallSort.MagicStreak;
using Electron.Eject;
using UnityEngine;

namespace MNV
{
    [Serializable]
    public class LifeHoldOnResourceBehaviour : IHoldOnResourceBehaviour
    {
        public void OnShow() { }

        public bool ShouldShow()
        {
            // By default, life is always shown when we are in hold on (i.e. retry popup is shown).
            return true;
        }

        public int GetQuantity() { return 1; }
    }

    [Serializable]
    public class CrownHoldOnResourceBehaviour : IHoldOnResourceBehaviour
    {
        [SerializeField] private UIStreak _uiStreak;

        [Inject] private readonly IMagicStreakController _magicStreakController;

        public void OnShow()
        {
            _uiStreak?.TweenToStreak(0, 0.3f);
        }

        public bool ShouldShow() { return _magicStreakController.IsEventActive; }

        public int GetQuantity()
        {
            var currentStreak = _magicStreakController.CurrentStreak;
            return MagicStreakEventController.GetMultiplier(currentStreak);
        }
    }
}