using System;
using Electron.Eject;
using UnityEngine;

namespace BallSort.MagicStreak
{
    public class UIHideItemStreakEvent : MonoBehaviour
    {
        [SerializeField] private CanvasGroup[] _canvasGroup;

        [Inject] private readonly IMagicStreakController _magicStreakController;

        private void OnEnable()
        {
            var eventActivate = _magicStreakController.IsEventActive;
            foreach (var canvasGroup in _canvasGroup)
            {
                if (!eventActivate)
                {
                    canvasGroup.alpha = 1;
                    canvasGroup.blocksRaycasts = true;
                    canvasGroup.interactable = true;
                    continue;
                }

                canvasGroup.alpha = 0;
                canvasGroup.blocksRaycasts = false;
                canvasGroup.interactable = false;
            }
        }
    }
}