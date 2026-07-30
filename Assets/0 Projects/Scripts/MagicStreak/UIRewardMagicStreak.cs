using System;
using DG.Tweening;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BallSort.MagicStreak
{
    public class UIRewardMagicStreak : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Button claimButton;
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private Image progressImage;
        [SerializeField] private GameObject progressBackground;
        [SerializeField] private GameObject lockObject;
        [SerializeField] private GameObject doneObject;
        [SerializeField] private GameObject rewardBlock;

        [Header("SpriteSwap")] 
        [SerializeField] private Image _bgItem;
        [SerializeField] private Sprite _imageNormal;
        [SerializeField] private Sprite _imageActive;
        [SerializeField] private Image _indicatorImage;
        [SerializeField] private Sprite _indicatorNormal;
        [SerializeField] private Sprite _indicatorActive;
        [SerializeField] private Image _shineImage;

        [Header("Animation")]
        [SerializeField] private float fillDuration = 0.5f;
        [SerializeField] private Ease fillEase = Ease.OutCubic;

        [Header("Rewards")] 
        [SerializeField] private GameObject[] _rewardItems;
        [SerializeField] private TextMeshProUGUI[] _rewardText;
        [SerializeField] private Transform _previewPanel;
        [SerializeField] private GameObject[] _previewRewardItems;
        [SerializeField] private TextMeshProUGUI[] _previewRewardText;
        [SerializeField] private GameObject _previewReward;
        [SerializeField] private TextMeshProUGUI _previewText;
        
        [Inject] private readonly IMagicStreakController _magicStreakController;

        private int _milestoneIndex;
        private bool _isFake;
        private Action<UIRewardMagicStreak, int> _onClaim;
        private bool _canShowPreview = false;
        private bool _canClick = true;

        public void Setup(int milestoneIndex, Action<UIRewardMagicStreak, int> onClaim)
        {
            _milestoneIndex = milestoneIndex;
            _isFake = milestoneIndex == -1;

            if (progressText != null)
                progressText.text = $"{milestoneIndex + 1}";

            // Fake cell: chỉ vẽ đoạn tiến trình [0 → mốc 0], không có reward/claim/state.
            if (_isFake)
            {
                rewardBlock.SetActive(false);
                Refresh(animate: false);
                progressText.text = "";
                return;
            }

            _onClaim = onClaim;

            claimButton.onClick.RemoveAllListeners();
            claimButton.onClick.AddListener(OnClaimClicked);

            SetUpReward(milestoneIndex);

            Refresh(animate: false);
        }

        private void SetUpReward(int milestoneIndex)
        {
            foreach (var item in _rewardItems) item.SetActive(false);
            _previewPanel.gameObject.SetActive(false);
            var rewards = _magicStreakController.RewardController.GetRewardsForMilestone(milestoneIndex);
            if (rewards.Count < 3)
            {
                foreach (var reward in rewards)
                {
                    switch (reward.itemType)
                    {
                        case ItemType.Coin:
                            _rewardItems[0].SetActive(true);
                            _rewardText[0].text = $"x{reward.amount}";
                            break;
                        case ItemType.Live:
                            _rewardItems[1].SetActive(true);
                            _rewardText[1].text = reward.amount < 60 ? reward.amount + "m" : reward.amount / 60 + "h";
                            break;
                        case ItemType.Booster1:
                            _rewardItems[2].SetActive(true);
                            _rewardText[2].text = $"x{reward.amount}";
                            break;
                        case ItemType.Booster2:
                            _rewardItems[3].SetActive(true);
                            _rewardText[3].text = $"x{reward.amount}";
                            break;
                        case ItemType.Booster3:
                            _rewardItems[4].SetActive(true);
                            _rewardText[4].text = $"x{reward.amount}";
                            break;
                        case ItemType.Booster4:
                            _rewardItems[5].SetActive(true);
                            _rewardText[5].text = $"x{reward.amount}";
                            break;
                        default:
                            break;
                    }
                }
            }
            else
            {
                switch (rewards.Count)
                {
                    case 3:
                        _rewardItems[5].SetActive(true);
                        break;
                    case 4:
                        _rewardItems[6].SetActive(true);
                        break;
                    default:
                        _rewardItems[7].SetActive(true);
                        break;
                }
            }
        }

        private void OnPreviewClick()
        {
            if (!_canShowPreview) return;
            if (!_canClick) return;
            DOTween.Kill(_previewPanel.gameObject);
            var seq = DOTween.Sequence();
            seq.AppendCallback(() =>
            {
                _previewPanel.gameObject.SetActive(true);
                _canClick = false;
            });
            seq.Append(_previewPanel.transform.DOScale(1f, 0.3f).From(0f).SetEase(Ease.OutBack).SetLink(_previewPanel.gameObject).SetTarget(_previewPanel.transform));
            seq.AppendInterval(1f);
            seq.Append(_previewPanel.transform.DOScale(0f, 0.3f).From(1f).SetEase(Ease.InBack).SetLink(_previewPanel.gameObject).SetTarget(_previewPanel.transform));
            seq.AppendCallback(() =>
            {
                _previewPanel.gameObject.SetActive(false);
                _canClick = true;
            });
            seq.Play();
        }

        public void Refresh(bool animate = false)
        {
            if (_magicStreakController == null) return;

            var rewardCtrl = _magicStreakController.RewardController;
            int currentProgress = UserData.Data.magicStreakProgress;

            // Fake cell: chỉ vẽ đoạn tiến trình [0 → mốc 0], không có state/preview.
            if (_isFake)
            {
                ApplyFill(0, rewardCtrl.GetSegmentFill(0, currentProgress), animate);
                return;
            }

            int claimedCount = UserData.Data.magicStreakClaimedMilestones;

            bool isClaimed = rewardCtrl.IsClaimed(_milestoneIndex);
            bool isClaimable = !isClaimed && rewardCtrl.IsClaimable(_milestoneIndex, currentProgress);
            bool isCurrent = !isClaimed && !isClaimable && _milestoneIndex == claimedCount;

            doneObject.SetActive(isClaimed);
            lockObject.SetActive(!isClaimed && !isClaimable && !isCurrent);
            claimButton.gameObject.SetActive(isClaimable);

            _previewText.gameObject.SetActive(false);
            _previewReward.gameObject.SetActive(false);

            if (isClaimed)
            {
                _previewText.gameObject.SetActive(true);
                _previewText.text = "This reward has already been collected!";
                _canShowPreview = true;
            }
            else if (isClaimable || isCurrent)
            {
                _canShowPreview = false;
            }
            else
            {
                _previewText.gameObject.SetActive(true);
                _previewText.text = "Collect more crown to unlock this stage to get this reward!";
                _canShowPreview = true;
            }

            // Thanh bar của cell này biểu diễn đoạn tiến trình dẫn TỚI mốc kế tiếp
            // (mốc _milestoneIndex + 1), nối liền thành 1 dải liên tục qua các cell.
            ApplyFill(_milestoneIndex + 1, rewardCtrl.GetSegmentFill(_milestoneIndex + 1, currentProgress), animate);

            // Update sprite states
            UpdateVisualState(isClaimed, isClaimable, claimedCount);
        }

        private void UpdateVisualState(bool isClaimed, bool isClaimable, int claimedCount)
        {
            var rewardCtrl = _magicStreakController.RewardController;
            int currentProgress = UserData.Data.magicStreakProgress;

            // _bgItem: normal nếu đã nhận, active nếu chưa
            if (_bgItem != null)
                _bgItem.sprite = isClaimed ? _imageNormal : _imageActive;

            // Tìm item cao nhất claimable
            var claimableMilestones = rewardCtrl.GetClaimableMilestones(currentProgress);
            int highestClaimable = claimableMilestones.Count > 0 ? claimableMilestones[^1] : int.MinValue;
            bool isHighestClaimable = _milestoneIndex == highestClaimable;

            // _indicatorImage: active nếu là item cao nhất claimable
            // hoặc nếu không có claimable thì active ở item cao nhất đã claim (claimedCount - 1)
            bool isHighestClaimed = highestClaimable < 0 && _milestoneIndex == claimedCount - 1;
            if (_indicatorImage != null)
                _indicatorImage.sprite = (isHighestClaimable || isHighestClaimed) ? _indicatorActive : _indicatorNormal;

            // _shineImage: true nếu item nằm trên item cao nhất có thể nhận
            // Nếu không có item claimable thì shine ở item tiếp theo (claimedCount)
            bool isAboveHighestClaimable = highestClaimable >= 0 && _milestoneIndex == highestClaimable + 1;
            bool isNextAfterClaimed = highestClaimable < 0 && _milestoneIndex == claimedCount;
            if (_shineImage != null)
                _shineImage.gameObject.SetActive(isAboveHighestClaimable || isNextAfterClaimed);
        }

        private void ApplyFill(int towardIndex, float targetFill, bool animate)
        {
            if (progressBackground != null)
                progressBackground.SetActive(towardIndex < _magicStreakController.RewardController.GetTotalMilestones());

            if (progressImage == null) return;

            if (animate)
            {
                progressImage.DOKill();
                progressImage.DOFillAmount(targetFill, fillDuration).SetEase(fillEase);
            }
            else
            {
                progressImage.fillAmount = targetFill;
            }
        }

        private void SetUpPreviewReward(int milestoneIndex)
        {
            var rewards = _magicStreakController.RewardController.GetRewardsForMilestone(milestoneIndex);
            if (rewards.Count < 3) return;
            _canShowPreview = true;
            foreach (var reward in rewards)
            {
                switch (reward.itemType)
                {
                    case ItemType.Coin:
                        _previewRewardItems[0].SetActive(true);
                        _previewRewardText[0].text = $"x{reward.amount}";
                        break;
                    case ItemType.Live:
                        _previewRewardItems[1].SetActive(true);
                        _previewRewardText[1].text = $"{reward.amount}";
                        break;
                    case ItemType.Booster1:
                        _previewRewardItems[2].SetActive(true);
                        _previewRewardText[2].text = $"x{reward.amount}";
                        break;
                    case ItemType.Booster2:
                        _previewRewardItems[3].SetActive(true);
                        _previewRewardText[3].text = $"x{reward.amount}";
                        break;
                    case ItemType.Booster3:
                        _previewRewardItems[4].SetActive(true);
                        _previewRewardText[4].text = $"x{reward.amount}";
                        break;
                    case ItemType.Booster4:
                        _previewRewardItems[5].SetActive(true);
                        _previewRewardText[5].text = $"x{reward.amount}";
                        break;
                    default:
                        break;
                }
            }
        }
        
        private void OnClaimClicked()
        {
            _onClaim?.Invoke(this, _milestoneIndex);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            OnPreviewClick();
        }
    }
}
