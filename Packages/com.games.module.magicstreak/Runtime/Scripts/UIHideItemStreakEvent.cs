using UnityEngine;

namespace Games.Modules.MagicStreak
{
    public class UIHideItemStreakEvent : MonoBehaviour
    {
        [SerializeField] private CanvasGroup[] _canvasGroup;

        public void Apply(bool streakShown)
        {
            foreach (var canvasGroup in _canvasGroup)
            {
                if (canvasGroup == null) continue;

                canvasGroup.alpha = streakShown ? 0 : 1;
                canvasGroup.blocksRaycasts = !streakShown;
                canvasGroup.interactable = !streakShown;
            }

            gameObject.SetActive(streakShown);
        }
    }
}