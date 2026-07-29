using DG.Tweening;
using Electron.Eject;
using TMPro;
using UnityEngine;

namespace BallSort.MagicStreak
{
    public class UIStreak : MonoBehaviour
    {
        [SerializeField] private RectTransform[] _streakItems;
        [SerializeField] private TextMeshProUGUI[] _streakTexts;
        [SerializeField] private RectTransform _currentItem;
        [SerializeField] private TextMeshProUGUI _streakText;
        [SerializeField] private bool _hasAnimation;

        private const float StepDelay = 0.15f;

        private int _currentStreak;

        [Inject] private readonly IMagicStreakController _magicStreakController;

        private void Awake()
        {
            _currentStreak = _magicStreakController.CurrentStreak;
            _currentItem.anchoredPosition = _streakItems[_currentStreak - 1].anchoredPosition;
            for (var i = 0; i < _streakTexts.Length; i++)
            {
                _streakTexts[i].text = "x" + MagicStreakEventController.StreakMultipliers[i];
            }
            _streakText.text =  "x" + MagicStreakEventController.GetMultiplier(_currentStreak);
        }

        private void OnEnable()
        {
            DoAnimation();
        }

        void DoAnimation()
        {
            var newStreak = _magicStreakController.CurrentStreak;
            if (_currentStreak == newStreak) return;

            if (_hasAnimation)
            {
                var moveTime = Mathf.Abs(newStreak - _currentStreak) * StepDelay;
                _currentItem.DOAnchorPos(_streakItems[newStreak - 1].anchoredPosition, moveTime).SetEase(Ease.InSine).SetLink(_currentItem.gameObject).SetTarget(_currentItem);
            }
            else
            {
                _currentItem.anchoredPosition = _streakItems[newStreak - 1].anchoredPosition;
            }
            _streakText.text = "x" + MagicStreakEventController.GetMultiplier(newStreak);
        }
    }
}