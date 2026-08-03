using UnityEngine;
using UnityEngine.EventSystems;

namespace BallSort.MagicStreak
{

    [RequireComponent(typeof(UIStreak))]
    public class UIStreakTooltipTrigger : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private UIStreak _streak;

        private void Awake()
        {
            if (_streak == null)
                _streak = GetComponent<UIStreak>();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_streak == null)
                return;

            _streak.TryShowTooltip(eventData);
        }
    }
}