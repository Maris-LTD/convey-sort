using System;
using DG.Tweening;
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
        [SerializeField] private Transform[] _itemMultipliers;
        [SerializeField] private TextMeshProUGUI _progressText;
        [SerializeField] private GameObject _giftObject;
        [SerializeField] private TextMeshProUGUI _rewardText;

        [Header("Animation")]
        [SerializeField] private float _fillDuration = 0.5f;
        [SerializeField] private Ease _fillEase = Ease.OutCubic;
        [SerializeField] private float _itemScaleActive = 1.2f;
        [SerializeField] private float _itemScaleInactive = 1f;
        [SerializeField] private float _itemScaleDuration = 0.3f;

        private int _lastStreak = -1;
        private int _lastProgress = -1;

        private void OnEnable()
        {
            MagicStreakEventController.OnRewardClaim += RefreshAll;
        }

        private void OnDisable()
        {
            KillTweens();
            MagicStreakEventController.OnRewardClaim -= RefreshAll;
        }

        private void RefreshAll()
        {
            RefreshAll(true, true);
        }
        
        /// <param name="animate">Tween slider/streak thay vì set tức thì.</param>
        /// <param name="updateSliderFill">
        /// Cho phép cập nhật thanh slider fill. Khi false (OnEnable lúc đang transition),
        /// chỉ cập nhật text/streak/gift, giữ nguyên fill cũ để PlayEnterAnimation tween old→new.
        /// </param>
        public void RefreshAll(bool animate, bool updateSliderFill)
        {
            var ctrl = MagicStreakEventController.Instance;
            if (ctrl == null)
                return;

            var rewardCtrl = ctrl.RewardController;
            int currentProgress = UserData.Data.magicStreakProgress;
            int currentStreak = ctrl.CurrentStreak;
            int nextIdx = rewardCtrl.GetNextClaimableMilestone();

            RefreshSliderAndProgress(rewardCtrl, currentProgress, nextIdx, animate, updateSliderFill);
            RefreshStreak(currentStreak, animate, updateSliderFill);
            RefreshGift(rewardCtrl, currentProgress);

            // Chỉ nhớ giá trị khi đã thực sự cập nhật fill/scale, để lần tween sau còn thấy delta.
            if (updateSliderFill)
            {
                _lastStreak = currentStreak;
                _lastProgress = currentProgress;
            }
        }

        private void RefreshSliderAndProgress(
            MagicStreakRewardController rewardCtrl, int currentProgress, int nextIdx, bool animate, bool updateSliderFill)
        {
            if (nextIdx < 0)
            {
                if (updateSliderFill)
                    SetSliderValue(1f, animate);
                if (_progressText != null)
                    _progressText.text = "Completed";
                return;
            }

            int required = rewardCtrl.GetProgressForMilestone(nextIdx);
            float fill = required > 0 ? Mathf.Clamp01((float)currentProgress / required) : 1f;

            if (updateSliderFill)
                SetSliderValue(fill, animate);

            if (_progressText != null)
                _progressText.text = $"{currentProgress}/{required}";
        }

        private void SetSliderValue(float value, bool animate)
        {
            if (_slider == null)
                return;

            _slider.DOKill();

            bool progressChanged = _lastProgress >= 0 && _lastProgress != UserData.Data.magicStreakProgress;

            if (animate && progressChanged)
                _slider.DOValue(value, _fillDuration).SetEase(_fillEase);
            else
                _slider.value = value;
        }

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
                    _itemMultipliers[i].DOScale(targetScale, _itemScaleDuration).SetEase(Ease.OutBack);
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
                PopupManager.Instance.Show<MagicStreakEventPopup>();
            }
            else
            {
                PopupManager.Instance.Show<MagicStreakPopUp>();
            }
        }
    }
}
