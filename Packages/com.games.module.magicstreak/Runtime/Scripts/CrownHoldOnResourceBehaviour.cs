using System;
using Games.Core.Ui;
using Electron.Eject;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace Games.Modules.MagicStreak
{
    [Serializable]
    [MovedFrom(true, sourceNamespace: "MNV", sourceAssembly: "Assembly-CSharp")]
    public class CrownHoldOnResourceBehaviour : IHoldOnResourceBehaviour
    {
        [SerializeField] private Transform _owner;

        [Inject] private readonly IMagicStreakController _magicStreakController;

        [NonSerialized] private UIStreak _uiStreak;
        [NonSerialized] private UIHideItemStreakEvent _hideItemStreakEvent;

        public void OnShow()
        {
            FindInPopup(ref _uiStreak)?.PlayLoseLoop(0, 0.3f);
        }

        public void OnSetup(bool willShow)
        {
            UIHideItemStreakEvent hideItemStreakEvent = FindInPopup(ref _hideItemStreakEvent);
            if (hideItemStreakEvent != null)
                hideItemStreakEvent.Apply(willShow);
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

        private T FindInPopup<T>(ref T cached) where T : Component
        {
            if (cached != null || _owner == null)
                return cached;

            PopupBase popup = _owner.GetComponentInParent<PopupBase>(true);
            cached = popup != null ? popup.GetComponentInChildren<T>(true) : null;
            return cached;
        }
    }
}
