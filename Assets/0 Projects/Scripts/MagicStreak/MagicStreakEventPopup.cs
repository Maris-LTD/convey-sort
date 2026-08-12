using System.Collections.Generic;
using BallSort.Gameplay;
using DG.Tweening;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.MagicStreak
{
    [PopupPath("UI/Popups/MagicStreakEventPopup")]
    public class MagicStreakEventPopup : PopupBase
    {
        [Header("Header UI")] 
        [SerializeField] private Button _infoButton;
        [SerializeField] private UIMagicStreakSlider _slider;

        [Header("Reward Grid")]
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private Transform _rewardGridContainer;
        [SerializeField] private UIRewardMagicStreak _rewardCellPrefab;

        [Header("Intro Scroll")]
        [SerializeField] private float _introScrollDelay = 0.35f;
        [SerializeField] private float _introScrollDuration = 1.2f;
        [SerializeField] private Ease _introScrollEase = Ease.InOutCubic;

        [Inject] private readonly IGamePopup _gamePopup;

        private readonly float _itemHeight = 350f;

        private List<UIRewardMagicStreak> _rewardCells = new();

        private Tween _introScrollTween;

        [Inject] private readonly IMagicStreakController _magicStreakController;
        
        public override void Init()
        {
            base.Init();
            _infoButton.onClick.AddListener(ShowInfoPopUp);

            InitRewardCells();
        }
        
        private void InitRewardCells()
        {
            if (_magicStreakController == null) return;

            if (_scrollRect == null && _rewardGridContainer != null)
                _scrollRect = _rewardGridContainer.GetComponentInParent<ScrollRect>();

            var rewardCtrl = _magicStreakController.RewardController;
            int totalMilestones = rewardCtrl.GetTotalMilestones();
            var containerRect = _rewardGridContainer.GetComponent<RectTransform>();
            containerRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _itemHeight * totalMilestones);

            for (int i = 0; i < totalMilestones; i++)
            {
                UIRewardMagicStreak cell;
                if (i < _rewardCells.Count)
                {
                    cell = _rewardCells[i];
                }
                else
                {
                    cell = Instantiate(_rewardCellPrefab, _rewardGridContainer);
                    _rewardCells.Add(cell);
                }
                cell.gameObject.SetActive(true);
                cell.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, i * _itemHeight, 0);
                cell.Setup(i, OnCellClaim);
            }

            // Ẩn các cell thừa
            for (int i = totalMilestones; i < _rewardCells.Count; i++)
                _rewardCells[i].gameObject.SetActive(false);
        }

        public override void Refresh()
        {
            RefreshRewardCells();
            _slider.PlayEnterAnimation();

            KillIntroScroll();

            if (UserData.Data.magicStreakIntroScrolled)
                ScrollToCurrentProgress();
            else
                PlayIntroScroll();
        }

        public override void Hide()
        {
            KillIntroScroll();
            base.Hide();
        }

        // Lần đầu mở popup của mỗi event: quét từ mốc cao nhất xuống mốc đang tới để
        // user thấy toàn bộ dải reward trước khi bắt đầu nhận.
        private void PlayIntroScroll()
        {
            UserData.Data.magicStreakIntroScrolled = true;
            UserData.Save();

            if (!TryGetNormalizedPosition(GetFocusMilestoneIndex(), out float target))
                return;

            _scrollRect.StopMovement();
            _scrollRect.verticalNormalizedPosition = 1f;

            if (Mathf.Approximately(target, 1f))
                return;

            _introScrollTween = DOTween
                .To(() => _scrollRect.verticalNormalizedPosition,
                    v => _scrollRect.verticalNormalizedPosition = v,
                    target, _introScrollDuration)
                .SetDelay(_introScrollDelay)
                .SetEase(_introScrollEase)
                .SetLink(gameObject);
        }

        private void KillIntroScroll()
        {
            _introScrollTween?.Kill();
            _introScrollTween = null;
        }

        private void ScrollToCurrentProgress()
        {
            if (!TryGetNormalizedPosition(GetFocusMilestoneIndex(), out float position)) return;

            _scrollRect.StopMovement();
            _scrollRect.verticalNormalizedPosition = position;
        }

        private bool TryGetNormalizedPosition(int index, out float position)
        {
            position = 0f;

            if (_magicStreakController == null || _scrollRect == null || _rewardCells.Count == 0) return false;
            if (index < 0 || index >= _rewardCells.Count) return false;

            var contentRect = _scrollRect.content;
            if (contentRect == null) return false;

            var viewportRect = _scrollRect.viewport != null
                ? _scrollRect.viewport
                : (RectTransform)_scrollRect.transform;

            float scrollable = contentRect.rect.height - viewportRect.rect.height;
            if (scrollable <= 0f) return true;

            // Content pivot ở đáy nên anchoredPosition.y của cell = toạ độ tính từ đáy content.
            var cellRect = _rewardCells[index].GetComponent<RectTransform>();
            float cellCenterY = cellRect.anchoredPosition.y + (0.5f - cellRect.pivot.y) * cellRect.rect.height;
            float viewportBottomY = cellCenterY - viewportRect.rect.height * 0.5f;

            position = Mathf.Clamp01(viewportBottomY / scrollable);
            return true;
        }

        private int GetFocusMilestoneIndex()
        {
            var rewardCtrl = _magicStreakController.RewardController;
            var claimable = rewardCtrl.GetClaimableMilestones(UserData.Data.magicStreakProgress);

            int index = claimable.Count > 0 ? claimable[^1] : UserData.Data.magicStreakClaimedMilestones;
            return Mathf.Clamp(index, 0, rewardCtrl.GetTotalMilestones() - 1);
        }
        
        private void RefreshRewardCells(bool animate = false)
        {
            foreach (var cell in _rewardCells)
            {
                if (cell.gameObject.activeSelf)
                    cell.Refresh(animate);
            }
        }

        private void OnCellClaim(UIRewardMagicStreak cell, int milestoneIndex)
        {
            if (_magicStreakController == null) return;

            var rewards = _magicStreakController.RewardController.ClaimUpTo(milestoneIndex, UserData.Data.magicStreakProgress);
            if (rewards.Count == 0)
            {
                Debug.LogWarning($"Cannot claim milestone {milestoneIndex}");
                return;
            }

            // Thưởng được cấp DUY NHẤT ở ShowRewardPopup -> MagicStreakRewardGranter (lúc popup ẩn).
            // Trước đây còn gọi RewardGranter.GrantAll ở đây => cộng thưởng 2 LẦN cho cùng `rewards`
            // (và analytics resource_earn cũng đếm đôi). MagicStreakRewardGranter mới là granter đúng
            // của module này: ItemType.Live tính theo PHÚT, còn RewardGranter tính theo GIỜ.
            // Claim xong: progress/claimed đã đổi → tween lại toàn bộ dải bar.
            RefreshRewardCells(animate: true);
            ShowRewardPopup(rewards);
            _magicStreakController.RefreshSlider();
        }

        private void ShowRewardPopup(List<RewardData> rewards)
        {
            var rewardPopup = _gamePopup.Show<RewardPopup>();
            rewardPopup.Setup("Magic Streak!", 125, rewards.ToArray());

            rewardPopup.SetOnHideComplete(() =>
            {
                MagicStreakRewardGranter.GrantAll(rewards);
                RefreshRewardCells(animate: true);
            });
        }

        private void ShowInfoPopUp()
        {
            _gamePopup.Show<MagicStreakInfoPopup>();
        }
    }
}