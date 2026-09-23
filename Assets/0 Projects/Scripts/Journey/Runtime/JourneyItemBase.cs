using System;
using System.Collections;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallSort.Journey
{
    /// Base class cho Level & Chapter journey items. Handle chung:
    /// - Label level animation (lerp theo slider value)
    /// - Preview tooltip click
    public abstract class JourneyItemBase : MonoBehaviour, IJourneyItemAnimation, IPointerClickHandler
    {
        [SerializeField] protected TextMeshProUGUI _levelText;
        [SerializeField] protected GameObject _lockObject;
        [SerializeField] protected GameObject _tickObject;
        [SerializeField] protected Transform _previewLabel;
        [SerializeField] protected TextMeshProUGUI _previewText;
        [SerializeField] protected TextMeshProUGUI _levelValueText;

        protected int _index;
        protected int _prevDisplayLevel;
        protected bool _canShowPreview;
        protected int _cachedLevel;

        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameUserData _userData;

        // Method group → Action tạo delegate mới mỗi lần convert, mà SetupBase chạy mỗi lần
        // spawn item. Cache lại để -=/+= không alloc. Delegate so sánh theo target+method nên
        // vẫn unsubscribe đúng kể cả instance cũ do lần convert trước tạo ra.
        private Action _refreshItemHandler;
        protected Action RefreshItemHandler => _refreshItemHandler ??= OnRefreshItem;

        protected abstract Slider GetProgressSlider();
        protected abstract int GetDisplayLevelEnd();
        protected abstract void OnSetUp();
        protected abstract void OnRefreshItem();

        protected virtual void OnDisable()
        {
            OnDisableEvents();
        }

        protected virtual void OnDisableEvents()
        {
            JourneyController.OnRewardClaimed -= RefreshItemHandler;
        }

        protected void SetupBase(int prevDisplayLevel, float progress, bool isUnlocked, bool isClaim, int index, int startLevel)
        {
            var slider = GetProgressSlider();
            DOTween.Kill(slider);
            DOTween.Kill(_previewLabel);

            _index = index;
            _prevDisplayLevel = prevDisplayLevel;
            _cachedLevel = startLevel >= 0 ? startLevel : _userData.Level;
            _lockObject.SetActive(!isUnlocked);
            _tickObject.SetActive(isClaim);
            slider.value = progress;

            _previewLabel.localScale = Vector3.zero;
            _canShowPreview = true;

            // Ẩn label khi CÓ animation sẽ chạy (startLevel >= 0 VÀ nhỏ hơn userLevel).
            // Nếu startLevel == userLevel (recycle, không tăng) → hiện label ngay.
            bool willAnimate = startLevel >= 0 && startLevel < _userData.Level;
            if (willAnimate)
                _levelValueText.transform.parent.gameObject.SetActive(false);
            else
                UpdateLevelValueTextVisibility();

            OnSetUp();

            JourneyController.OnRewardClaimed -= RefreshItemHandler;
            JourneyController.OnRewardClaimed += RefreshItemHandler;
        }

        protected void UpdateLevelValueTextVisibility()
        {
            int currentLevel = _userData.Level;
            int endLevel = GetDisplayLevelEnd();
            bool shouldShowText = currentLevel > _prevDisplayLevel && currentLevel <= endLevel;

            _levelValueText.transform.parent.gameObject.SetActive(shouldShowText);

            if (shouldShowText)
                _levelValueText.text = JourneyTextCache.Number(currentLevel);
        }

        public IEnumerator DoSliderAnimation(float value)
        {
            StopAllCoroutines();
            var slider = GetProgressSlider();
            if (slider.value >= value)
            {
                UpdateLevelValueTextVisibility();
                yield break;
            }

            int endLevel = _userData.Level;
            _cachedLevel = endLevel;

            int displayLevelEnd = GetDisplayLevelEnd();
            bool shouldShowText = endLevel > _prevDisplayLevel && endLevel <= displayLevelEnd;

            // Luôn show label trong lúc animation
            var labelParent = _levelValueText.transform.parent.gameObject;
            if (!labelParent.activeInHierarchy)
            {
                labelParent.SetActive(true);
                labelParent.transform.DOScale(1f, 0.3f).From(0f).SetEase(Ease.OutBack)
                    .SetTarget(labelParent).SetLink(labelParent);
            }

            // Text = level tương ứng với slider value (lerp)
            int levelRange = displayLevelEnd - _prevDisplayLevel;
            slider.DOValue(value, 0.3f).SetEase(Ease.Linear)
                .OnUpdate(() =>
                {
                    if (levelRange > 0)
                        _levelValueText.text = JourneyTextCache.Number(Mathf.RoundToInt(
                            Mathf.Lerp(_prevDisplayLevel, displayLevelEnd, slider.value)));
                })
                .SetLink(slider.gameObject).SetTarget(slider);

            yield return new WaitForSeconds(0.3f);

            // Sau animation xong: ẩn nếu level thực tế nằm ngoài range
            if (!shouldShowText)
                labelParent.SetActive(false);
            else
                _levelValueText.text = JourneyTextCache.Number(endLevel);

            yield return OnAnimationComplete(value);
        }

        protected virtual IEnumerator OnAnimationComplete(float value)
        {
            yield break;
        }

        public virtual void OnPointerClick(PointerEventData eventData)
        {
            if (string.IsNullOrEmpty(_previewText.text)) return;
            _gameAudio?.PlaySfx((int)SfxId.ButtonClick);
            if (!_canShowPreview) return;
            _canShowPreview = false;
            DOTween.Sequence().Append(_previewLabel.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(_previewLabel.gameObject).SetTarget(_previewLabel)).AppendInterval(1f).Append(_previewLabel.DOScale(0f, 0.3f).SetEase(Ease.InBack).SetLink(_previewLabel.gameObject).SetTarget(_previewLabel)).AppendCallback(() => _canShowPreview = true);
        }
    }
}