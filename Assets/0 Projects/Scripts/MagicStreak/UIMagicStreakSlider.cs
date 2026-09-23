using System;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallSort.MagicStreak
{
    public class UIMagicStreakSlider : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Slider _slider;
        [SerializeField] private TextMeshProUGUI _streakValueText;
        [SerializeField] private GameObject _multiplierObject;
        [SerializeField] private Transform[] _itemMultipliers;
        [SerializeField] private TextMeshProUGUI _progressText;
        [SerializeField] private GameObject _giftObject;
        [SerializeField] private TextMeshProUGUI _rewardText;

        [Header("Animation")]
        [SerializeField] private float _fillDuration = 1f;
        [SerializeField] private Ease _fillEase = Ease.OutCubic;
        [SerializeField] private float _itemScaleActive = 1.2f;
        [SerializeField] private float _itemScaleInactive = 1f;
        [SerializeField] private float _itemScaleDuration = 0.3f;
        [SerializeField] private float _delay = 2f;
        
        [Inject] private readonly IMagicStreakController _magicStreakController;
        [Inject] private readonly IGamePopup _gamePopup;
        private readonly MagicStreakSave _save = new();

        private int _lastStreak = -1;
        private int _lastProgress = -1;

        private readonly MagicStreakFillTween _fill = new();

        public bool IsFillAnimating => _fill.IsAnimating;

        private void OnEnable()
        {
            _magicStreakController.OnRewardClaim += RefreshAll;
        }

        private void OnDisable()
        {
            KillTweens();
            _magicStreakController.OnRewardClaim -= RefreshAll;
        }

        private void Awake()
        {
            RefreshAll();
        }

        private void RefreshAll()
        {
            RefreshAll(false, true);
        }

        /// <summary>
        /// Hiển thị trạng thái hiện tại NHƯNG giữ nguyên thanh fill cũ (không tween, không sync
        /// _lastProgress). Dùng lúc bật slider / đang transition để chờ PlayEnterAnimation.
        /// </summary>
        public void ShowKeepFill()
        {
            RefreshAll(animate: false, updateSliderFill: false);
        }

        /// <summary>
        /// Gọi SAU khi Home transition kết thúc → tween fill từ giá trị cũ → mới.
        /// </summary>
        public void PlayEnterAnimation()
        {
            RefreshAll(animate: true, updateSliderFill: true);
        }

        /// <summary>
        /// Ghim bar ở giá trị TRƯỚC khi ăn <paramref name="amount"/> progress. Gọi ngay lúc bật
        /// slider ở Home, trước khi crown bay tới.
        /// </summary>
        public void HoldProgress(int amount)
        {
            _fill.SetHold(amount);
            RefreshAll(animate: false, updateSliderFill: true, fillDelay: 0f);
        }

        /// <summary>Crown đã đáp: nhả phần bị ghim và tween ngay (không dính <see cref="_delay"/>).</summary>
        public void ReleaseProgress()
        {
            if (_fill.Hold == 0)
                return;

            _fill.SetHold(0);
            RefreshAll(animate: true, updateSliderFill: true, fillDelay: 0f);
        }


        /// <param name="animate">Tween slider/streak thay vì set tức thì.</param>
        /// <param name="updateSliderFill">
        /// Cho phép cập nhật thanh slider fill. Khi false (OnEnable lúc đang transition),
        /// chỉ cập nhật text/streak/gift, giữ nguyên fill cũ để PlayEnterAnimation tween old→new.
        /// </param>
        public void RefreshAll(bool animate, bool updateSliderFill)
        {
            RefreshAll(animate, updateSliderFill, _delay);
        }

        private void RefreshAll(bool animate, bool updateSliderFill, float fillDelay)
        {
            var ctrl = MagicStreakEventController.Instance;
            if (ctrl == null)
                return;

            var rewardCtrl = ctrl.RewardController;
            int currentProgress = Mathf.Max(0, _save.Progress - _fill.Hold);
            int currentStreak = ctrl.CurrentStreak;
            int nextIdx = rewardCtrl.GetNextClaimableMilestone();

            RefreshSliderAndProgress(rewardCtrl, currentProgress, nextIdx, animate, updateSliderFill, fillDelay);
            RefreshStreak(currentStreak, animate, updateSliderFill);

            // Gift chỉ được pop ra khi bar đã chạy tới nơi, không hiện ngay lúc tween mới bắt đầu.
            _fill.WhenFilled(() => RefreshGift(rewardCtrl, currentProgress));

            // Chỉ nhớ giá trị khi đã thực sự cập nhật fill/scale, để lần tween sau còn thấy delta.
            if (updateSliderFill)
            {
                _lastStreak = currentStreak;
                _lastProgress = currentProgress;
            }
        }

        private void RefreshSliderAndProgress(
            MagicStreakRewardController rewardCtrl, int currentProgress, int nextIdx, bool animate,
            bool updateSliderFill, float fillDelay)
        {
            // Hết mốc reward: streak/crown vẫn chạy nên bar giữ full và text tiếp tục đếm crown,
            // không khoá thành "Completed".
            if (nextIdx < 0)
            {
                if (updateSliderFill)
                    SetSliderValue(1f, animate, fillDelay);
                if (_progressText != null)
                    _progressText.text = currentProgress.ToString();
                return;
            }

            int required = rewardCtrl.GetProgressForMilestone(nextIdx);
            float fill = required > 0 ? Mathf.Clamp01((float)currentProgress / required) : 1f;

            if (updateSliderFill)
                SetSliderValue(fill, animate, fillDelay);

            if (_progressText != null)
                _progressText.text = $"{currentProgress}/{required}";
        }

        private void SetSliderValue(float value, bool animate, float delay) =>
            _fill.Apply(_slider, value, animate, _fillDuration, _fillEase, delay);

        private void RefreshStreak(int currentStreak, bool animate, bool updateItemScale)
        {
            if (_streakValueText != null)
            {
                int multiplier = MagicStreakEventController.GetMultiplier(currentStreak);
                _streakValueText.text = $"x{multiplier}";
            }

            // Giữ nguyên scale item cũ trong lúc transition; PlayEnterAnimation mới tween.
            if (!updateItemScale)
                return;

            if (_itemMultipliers == null || _itemMultipliers.Length == 0)
                return;

            bool streakChanged = _lastStreak >= 0 && _lastStreak != currentStreak;

            for (int i = 0; i < _itemMultipliers.Length; i++)
            {
                if (_itemMultipliers[i] == null)
                    continue;

                int streakValue = i + 1; // 1..5
                bool isActive = streakValue == currentStreak;
                float targetScale = isActive ? _itemScaleActive : _itemScaleInactive;

                _itemMultipliers[i].DOKill();

                if (animate && streakChanged)
                    _itemMultipliers[i].DOScale(targetScale, _itemScaleDuration).SetEase(Ease.OutBack).SetLink(_itemMultipliers[i].gameObject).SetTarget(_itemMultipliers[i]).SetDelay(2f);
                else
                    _itemMultipliers[i].localScale = Vector3.one * targetScale;
            }
        }

        private void RefreshGift(MagicStreakRewardController rewardCtrl, int currentProgress)
        {
            var claimable = rewardCtrl.GetClaimableMilestones(currentProgress);
            int count = claimable.Count;

            if (_giftObject != null)
                _giftObject.SetActive(count > 0);

            if (_rewardText != null)
                _rewardText.text = count.ToString();
        }

        private void KillTweens()
        {
            _fill.Kill();

            if (_slider != null)
                _slider.DOKill();

            if (_itemMultipliers != null)
            {
                foreach (var item in _itemMultipliers)
                    if (item != null)
                        item.DOKill();
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (MagicStreakEventController.Instance.IsEventActive)
            {
                _gamePopup?.Show<MagicStreakEventPopup>();
            }
            else
            {
                _gamePopup?.Show<MagicStreakPopUp>();
            }
        }
    }
}
