using UnityEngine;
using UnityEngine.EventSystems;

namespace BallSort.MagicStreak
{
    /// <summary>
    /// Bắt click trên dải streak để show tooltip của mốc x1/x5/x10/x25/x100 (xem <see cref="UIStreak"/>).
    ///
    /// Tách riêng khỏi UIStreak vì Streak.prefab còn được nhúng trong MagicStreakSlider ở Home,
    /// nơi click phải rơi xuống UIMagicStreakSlider để mở popup. EventSystem chỉ gửi click cho
    /// handler GẦN NHẤT nên nếu UIStreak tự implement IPointerClickHandler thì nó sẽ ăn luôn
    /// click của slider. Component đang disable thì không nhận và cũng không chặn click, nên có
    /// thể để sẵn (disabled) trong Streak.prefab rồi bật ở đúng chỗ cần tooltip.
    /// </summary>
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