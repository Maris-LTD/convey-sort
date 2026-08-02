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
        [SerializeField] private float sequenceDelay = 1;

        private const float StepDelay = 0.15f;

        private int _currentStreak;

        [Inject] private readonly IMagicStreakController _magicStreakController;

        private void Awake()
        {
            _currentStreak = _magicStreakController.CurrentStreak;
            _currentItem.anchoredPosition = _streakItems[ItemIndex(_currentStreak)].anchoredPosition;
            _currentItem.sizeDelta = _streakItems[ItemIndex(_currentStreak)].rect.size +  new Vector2(30, 63);

            int textCount = Mathf.Min(_streakTexts.Length, MagicStreakEventController.StreakMultipliers.Length);
            for (var i = 0; i < textCount; i++)
            {
                _streakTexts[i].text = "x" + MagicStreakEventController.StreakMultipliers[i];
            }
            _streakText.text =  "x" + MagicStreakEventController.GetMultiplier(_currentStreak);
        }

        // CurrentStreak = 0 khi event vừa hết hạn (EndEvent reset về 0) → phải clamp.
        private int ItemIndex(int streak) => Mathf.Clamp(streak - 1, 0, _streakItems.Length - 1);

        private void OnEnable()
        {
            DoAnimation();
        }

        void DoAnimation()
        {
            var newStreak = _magicStreakController.CurrentStreak;

            if (_hasAnimation && newStreak >= 1 && newStreak < _streakItems.Length - 1)
            {
                ForceSetStreak(newStreak - 1);
            }

            if (_currentStreak == newStreak && _currentStreak == _streakItems.Length - 1) return;
            if (newStreak < _currentStreak)
            {
                ForceSetStreak(newStreak);
                return;
            }

            var targetPos = _streakItems[ItemIndex(newStreak)].anchoredPosition;
            var targetSize = _streakItems[ItemIndex(newStreak)].rect.size;
            Debug.Log(targetSize);

            if (_hasAnimation)
            {
                ForceSetStreak(newStreak - 1);
                var moveTime = Mathf.Abs(newStreak - _currentStreak) * StepDelay;
                _currentItem.DOAnchorPos(targetPos, moveTime).SetEase(Ease.InSine).SetLink(_currentItem.gameObject).SetTarget(_currentItem).SetDelay(sequenceDelay);
                _currentItem.DOSizeDelta(targetSize + new Vector2(30, 63),  moveTime).SetLink(_currentItem.gameObject).SetTarget(_currentItem).SetDelay(sequenceDelay)
                    .OnComplete(() =>
                    {
                        _streakText.text = "x" + MagicStreakEventController.GetMultiplier(newStreak);
                    });
            }
            else
            {
                _currentItem.anchoredPosition = targetPos;
                _currentItem.sizeDelta = targetSize +  new Vector2(30, 63);
                _streakText.text = "x" + MagicStreakEventController.GetMultiplier(newStreak);
            }
            _currentStreak = newStreak;
        }

        void ForceSetStreak(int newStreak)
        {
            var targetPos = _streakItems[ItemIndex(newStreak)].anchoredPosition;
            var targetSize = _streakItems[ItemIndex(newStreak)].rect.size;
                _currentItem.anchoredPosition = targetPos;
                _currentItem.sizeDelta = targetSize +  new Vector2(30, 63);
                _streakText.text = "x" + MagicStreakEventController.GetMultiplier(newStreak);
            _currentStreak = newStreak;
        }
    }
}