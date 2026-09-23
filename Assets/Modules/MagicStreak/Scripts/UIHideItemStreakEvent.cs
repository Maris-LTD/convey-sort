using System.Collections.Generic;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.MagicStreak
{
    public class UIHideItemStreakEvent : MonoBehaviour, IHoldOnSlotContent
    {
        private const string CompanionSlotId = "losepopup.streak";

        [SerializeField] private CanvasGroup[] _canvasGroup;

        private readonly List<SlotCompanionGroup> _companions = new();

        public void Apply(bool streakShown)
        {
            foreach (var canvasGroup in _canvasGroup)
                SetGroup(canvasGroup, streakShown);

            PopupBase popup = GetComponentInParent<PopupBase>(true);
            if (popup != null)
            {
                popup.GetComponentsInChildren(true, _companions);
                for (int i = 0; i < _companions.Count; i++)
                {
                    if (_companions[i].SlotId == CompanionSlotId)
                        SetGroup(_companions[i].Group, streakShown);
                }
            }

            gameObject.SetActive(streakShown);
        }

        public void SetHoldOnVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        private static void SetGroup(CanvasGroup canvasGroup, bool streakShown)
        {
            if (canvasGroup == null) return;

            canvasGroup.alpha = streakShown ? 0 : 1;
            canvasGroup.blocksRaycasts = !streakShown;
            canvasGroup.interactable = !streakShown;
        }
    }
}
