using System;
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
        private const string ShownStreakKey = "MagicStreak_ShownStreak";

        [Inject] private readonly IMagicStreakController _magicStreakController;

        private Tween _moveTween;
        private Tween _sizeTween;

        private void Awake()
        {
            InitTexts();
            SetStreak(_magicStreakController.CurrentStreak);
        }

        private void OnEnable()
        {
            var newStreak = _magicStreakController.CurrentStreak;
            if (_hasAnimation && newStreak > 0 && !IsMaxStreakAlreadyShown(newStreak))
            {
                SetStreak(newStreak - 1);
                TweenToStreak(newStreak, sequenceDelay);
            }
            else
            {
                SetStreak(newStreak);
            }

            MarkShown(newStreak);
        }

        // Ở max streak, count không tăng nữa nên mỗi lần mở UI sẽ diễn lại anim 4->5 vô nghĩa.
        private bool IsMaxStreakAlreadyShown(int streak)
        {
            return streak >= _streakItems.Length && PlayerPrefs.GetInt(ShownStreakKey, 0) >= streak;
        }

        private void MarkShown(int streak)
        {
            if (PlayerPrefs.GetInt(ShownStreakKey, 0) == streak) return;
            PlayerPrefs.SetInt(ShownStreakKey, streak);
        }

        public void SetStreak(int streak)
        {
            KillTweens();

            int index = ItemIndex(streak);
            if (index < 0 || index >= _streakItems.Length) return;

            var targetItem = _streakItems[index];
            _currentItem.anchoredPosition = targetItem.anchoredPosition;
            _currentItem.sizeDelta = targetItem.rect.size + new Vector2(30, 63);
            _streakText.text = "x" + MagicStreakEventController.GetMultiplier(streak);
        }

        public void TweenToStreak(int targetStreak, float delay = 0, Action onComplete = null)
        {
            KillTweens();

            int index = ItemIndex(targetStreak);
            if (index < 0 || index >= _streakItems.Length)
            {
                onComplete?.Invoke();
                return;
            }

            var targetItem = _streakItems[index];
            var targetPos = targetItem.anchoredPosition;
            var targetSize = targetItem.rect.size + new Vector2(30, 63);

            _moveTween = _currentItem.DOAnchorPos(targetPos, StepDelay)
                .SetEase(Ease.InOutSine)
                .SetDelay(delay)
                .SetLink(_currentItem.gameObject);

            _sizeTween = _currentItem.DOSizeDelta(targetSize, StepDelay)
                .SetEase(Ease.InOutSine)
                .SetDelay(delay)
                .SetLink(_currentItem.gameObject)
                .OnComplete(() =>
                {
                    _streakText.text = "x" + MagicStreakEventController.GetMultiplier(targetStreak);
                    onComplete?.Invoke();
                });
        }

        private void InitTexts()
        {
            int textCount = Mathf.Min(_streakTexts.Length, MagicStreakEventController.StreakMultipliers.Length);
            for (var i = 0; i < textCount; i++)
            {
                _streakTexts[i].text = "x" + MagicStreakEventController.StreakMultipliers[i];
            }
        }

        private int ItemIndex(int streak)
        {
            return Mathf.Clamp(streak - 1, 0, _streakItems.Length - 1);
        }

        private void KillTweens()
        {
            _moveTween?.Kill();
            _sizeTween?.Kill();
        }

        private void OnDestroy()
        {
            KillTweens();
        }
    }
}