using System;
using DG.Tweening;
using Electron.Eject;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class NewFeatureBar : MonoBehaviour
    {
        [SerializeField] private Image mainIcon;
        [SerializeField] private Slider featureSlider;

        [SerializeField] private FeatureDatabase featureDatabase;

        [SerializeField] private TMP_Text text;

        [Inject] private readonly ILevelSession _levelSession;
            
        [Header("Animation")]
        [SerializeField] private float fillDuration = 0.5f;
        [SerializeField] private Ease fillEase = Ease.OutCubic;
        [SerializeField] private float iconBounceScale = 1.3f;
        [SerializeField] private float iconBounceDuration = 0.25f;
        [SerializeField] private float resetDuration = 0.4f;

        private Sequence _sequence;
        private Tween _resetTween;
        private float _nextProgress;
        private bool _willUnlock;
        private int _range;
        private int _next;
        private FeatureEntry _unlockingFeature;

        /// <summary>
        /// Call this every time WinPopup is about to show.
        /// levelCompleted is the level the player just finished (before increment).
        /// </summary>
        public void Initialize(int levelCompleted)
        {
            FeatureEntry nextFeature = GetNextFeature(levelCompleted);

            // Hide bar if all features unlocked
            if (nextFeature == null)
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);
            transform.localScale = Vector3.one;
            _unlockingFeature = nextFeature;

            if (mainIcon != null)
            {
                mainIcon.DOKill();
                mainIcon.transform.DOKill();
                if (nextFeature.icon != null)
                    mainIcon.sprite = nextFeature.icon;
                mainIcon.color = new Color(0f, 0f, 0f, 0.35f);
                mainIcon.transform.localScale = Vector3.one;
            }

            int lastMilestone = GetLastMilestone(levelCompleted);
            int nextMilestone = nextFeature.unlockAtLevel;
            int range = nextMilestone - lastMilestone;
            _range = range;

            // Progress before this win (one level back)
            float prevProgress = range > 0
                ? Mathf.Clamp01((float)(levelCompleted - 1 - lastMilestone) / range)
                : 0f;

            // Progress after this win
            _nextProgress = range > 0
                ? Mathf.Clamp01((float)(levelCompleted - lastMilestone) / range)
                : 1f;

            _next = Mathf.Clamp(levelCompleted - lastMilestone, 0, range);

            _willUnlock = levelCompleted >= nextMilestone;

            // Snap to pre-win progress, animation plays in StartManually
            if (featureSlider != null)
                featureSlider.value = prevProgress;

            if (text != null)
                text.text = $"{Mathf.Max(0, levelCompleted - 1 - lastMilestone)}/{range}";
        }

        /// <summary>
        /// Call this to play the fill animation.
        /// onComplete fires when the animation finishes (use to chain other effects).
        /// </summary>
        public void StartManually(Action onComplete = null)
        {
            if (featureSlider == null) return;

            _sequence?.Kill();
            _sequence = DOTween.Sequence();

            _sequence.Append(
                featureSlider.DOValue(_nextProgress, fillDuration).SetEase(fillEase)
            );
            _sequence.AppendCallback(() =>
            {
                if (text != null)
                    text.text = $"{_next}/{_range}";
            });

            if (_willUnlock)
            {
                if (mainIcon != null)
                {
                    _sequence.Append(mainIcon.DOColor(Color.white, 0.45f).SetEase(Ease.OutCubic));
                    _sequence.Join(
                        mainIcon.transform
                            .DOScale(iconBounceScale, iconBounceDuration)
                            .SetEase(Ease.OutBack)
                    );
                    _sequence.Append(
                        mainIcon.transform
                            .DOScale(1f, iconBounceDuration)
                            .SetEase(Ease.InBack)
                    );
                }
                _sequence.AppendInterval(0.75f);
            }

            _sequence.OnComplete(() =>
            {
                onComplete?.Invoke();

                if (_willUnlock)
                    ShowNewFeaturePopup();
            });
        }

        private void ShowNewFeaturePopup()
        {
            if (_unlockingFeature == null) return;

            if (_levelSession == null || !_levelSession.IsTutorialEnabled)
            {
                OnFeatureUnlockedContinue();
                return;
            }

            var popup = PopupManager.Instance.Get<NewFeaturePopup>();
            if (popup == null) return;

            popup.Setup(
                _unlockingFeature.icon,
                _unlockingFeature.featureName,
                _unlockingFeature.description,
                OnFeatureUnlockedContinue);

            PopupManager.Instance.Show<NewFeaturePopup>();
        }

        private void OnFeatureUnlockedContinue()
        {
            FeatureEntry next = _unlockingFeature != null
                ? GetNextFeature(_unlockingFeature.unlockAtLevel + 1)
                : null;

            // No more mechanics: keep the bar full as-is
            if (next == null)
                return;

            int newRange = next.unlockAtLevel - _unlockingFeature.unlockAtLevel;
            _unlockingFeature = next;

            if (mainIcon != null)
            {
                if (next.icon != null)
                    mainIcon.sprite = next.icon;
                mainIcon.color = new Color(0f, 0f, 0f, 0.35f);
            }

            if (text != null)
                text.text = $"0/{newRange}";

            if (featureSlider != null)
            {
                _resetTween?.Kill();
                _resetTween = featureSlider.DOValue(0f, resetDuration).SetEase(fillEase);
            }
        }

        // ─── Helpers ───────────────────────────────────────────────────────────

        /// <summary>
        /// Returns the feature that unlocks at or after completing currentLevel,
        /// null if all unlocked. Completing a level == the unlock moment for that level.
        /// </summary>
        private FeatureEntry GetNextFeature(int currentLevel)
        {
            if (featureDatabase == null) return null;
            FeatureEntry best = null;
            foreach (var f in featureDatabase.Features)
            {
                if (f == null) continue;
                if (currentLevel <= f.unlockAtLevel)
                {
                    if (best == null || f.unlockAtLevel < best.unlockAtLevel)
                        best = f;
                }
            }
            return best;
        }

        /// <summary>
        /// The unlock level of the previously completed feature bracket
        /// (acts as the start of the current progress range; 0 for the first bracket).
        /// </summary>
        private int GetLastMilestone(int currentLevel)
        {
            if (featureDatabase == null) return 0;
            int result = 0;
            foreach (var f in featureDatabase.Features)
            {
                if (f == null) continue;
                if (f.unlockAtLevel < currentLevel && f.unlockAtLevel > result)
                    result = f.unlockAtLevel;
            }
            return result;
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
            _resetTween?.Kill();
        }
    }
}