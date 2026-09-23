using System;
using System.Collections.Generic;
using DG.Tweening;
using Games.Core.Economy;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.GameFlow
{
    [PopupPath("UI/Popups/WeeklyRewardPopup")]
    public class WeeklyRewardPopup : PopupBase
    {
        [Header("UI")]
        [SerializeField] private TMP_Text title;
        [SerializeField] private AnimatorChest animatorChest;
        [SerializeField] private RectTransform rewardContainer;
        [SerializeField] private Button btnClaim;

        [Header("Prefab & Config")]
        [SerializeField] private RewardItemUI rewardItemPrefab;
        [SerializeField] private RewardSpriteConfig spriteConfig;

        [Header("Animation - Reward Fly")]
        [SerializeField] private float itemFlyDuration = 0.5f;
        [SerializeField] private Ease itemFlyEase = Ease.OutCubic;
        [SerializeField] private float itemStagger = 0.07f;
        [SerializeField] private RewardGridLayout gridLayout = new();

        [Header("Animation - Title")]
        [Tooltip("Thời điểm title bung ra, tính từ lúc popup mở.")]
        [SerializeField] private float titleShowDelay;
        [SerializeField] private float titleShowDuration = 0.3f;

        [Header("Animation - Claim Button")]
        [SerializeField] private float claimShowDuration = 0.3f;

        private const string NoAdsString = "No Ads";

        private readonly List<RewardItemUI> itemPool = new();

        private RectTransform sourceChest;
        private RewardData[] rewards = Array.Empty<RewardData>();
        private int chestRank = 1;
        private Action onClaim;

        private Sequence seq;
        private bool sequenceFinished;

        private readonly List<RectTransform> itemRects = new();
        private readonly List<RewardFlySource> flySources = new();
        private bool userDismissed;

        public override void Init()
        {
            if (closeButtons != null)
            {
                foreach (var button in closeButtons)
                {
                    if (button != null)
                    {
                        button.onClick.RemoveListener(Hide);
                        button.onClick.AddListener(MarkUserDismissed);
                    }
                }
            }

            btnClaim.onClick.AddListener(OnClickClaim);
        }

        public void Setup(RectTransform leaderboardChest, RewardData[] weeklyRewards, int rank = 1, Action onClaimCallback = null)
        {
            sourceChest = leaderboardChest;
            rewards = weeklyRewards ?? Array.Empty<RewardData>();
            chestRank = rank;
            onClaim = onClaimCallback;
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;
            gameObject.SetActive(true);
            Refresh();

            content.localScale = Vector3.one;

            bgCanvasGroup.DOKill();
            bgCanvasGroup.alpha = 0f;
            bgCanvasGroup.DOFade(1f, 0.2f);

            PlaySequence();
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            KillSequence();
            base.Hide();
        }

        private void PlaySequence()
        {
            KillSequence();
            sequenceFinished = false;

            HideAllItems();
            btnClaim.transform.localScale = Vector3.zero;
            btnClaim.interactable = false;

            if (title != null)
                title.transform.localScale = Vector3.zero;

            Sequence chestIntro = animatorChest != null
                ? animatorChest.BuildIntroSequence(sourceChest, chestRank)
                : null;

            float chestDuration = chestIntro?.Duration() ?? 0f;
            Vector3 chestWorldPos = animatorChest != null
                ? animatorChest.TargetWorldPosition
                : rewardContainer.position;

            PrepareItems(rewardContainer.InverseTransformPoint(chestWorldPos));
            Vector3[] targets = gridLayout.Calculate(
                rewardContainer.rect, rewards.Length, GetPreparedItemDiameter(), out float itemScale);

            seq = DOTween.Sequence();

            if (chestIntro != null)
                seq.Append(chestIntro);

            if (title != null)
                seq.Insert(titleShowDelay, title.transform.DOScale(1f, titleShowDuration).SetEase(Ease.OutBack));

            for (int i = 0; i < rewards.Length; i++)
            {
                RectTransform itemRect = (RectTransform)itemPool[i].transform;
                float startAt = chestDuration + i * itemStagger;

                seq.Insert(startAt, itemRect.DOLocalMove(targets[i], itemFlyDuration).SetEase(itemFlyEase));
                seq.Insert(startAt, itemRect.DOScale(itemScale, itemFlyDuration).SetEase(Ease.OutBack));
            }

            float claimStart = chestDuration + itemFlyDuration + Mathf.Max(0, rewards.Length - 1) * itemStagger;
            seq.Insert(claimStart, btnClaim.transform.DOScale(1f, claimShowDuration).SetEase(Ease.OutBack));

            seq.OnComplete(OnSequenceComplete);
            seq.SetLink(gameObject);
        }

        private void OnSequenceComplete()
        {
            sequenceFinished = true;
            btnClaim.interactable = true;
        }

        private void OnClickClaim()
        {
            if (!sequenceFinished)
                return;

            onClaim?.Invoke();
            onClaim = null;

            MarkUserDismissed();

            Hide();
        }

        private void MarkUserDismissed()
        {
            Eject.GetService<IGameCoinData>()?.NotifyResourcesChanged();
            userDismissed = true;

            flySources.Clear();
            foreach (var rect in itemRects)
            {
                flySources.Add(RewardFlySource.Capture(rect));
            }

            RewardClaimFlyRunner.Reserve();
        }

        private void OnDisable()
        {
            PlayClaimFly();
        }

        private void PlayClaimFly()
        {
            if (!userDismissed)
                return;

            userDismissed = false;
            RewardClaimFlyRunner.Play(rewards, flySources, spriteConfig);
        }

        private void KillSequence()
        {
            seq?.Kill();
            seq = null;

            if (animatorChest != null)
                animatorChest.Kill();
        }

        private void PrepareItems(Vector3 originLocal)
        {
            ItemSize size = GetItemSize(rewards.Length);
            itemRects.Clear();

            for (int i = 0; i < rewards.Length; i++)
            {
                RewardItemUI item = GetItem(i);
                SetupItem(item, rewards[i], size);

                RectTransform rect = (RectTransform)item.transform;
                rect.localPosition = originLocal;
                rect.localScale = Vector3.zero;

                item.gameObject.SetActive(true);
                itemRects.Add(item.IconRect);
            }
        }

        private float GetPreparedItemDiameter()
        {
            if (rewards.Length == 0 || itemPool.Count == 0)
                return 0f;

            RectTransform rect = (RectTransform)itemPool[0].transform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rect);

            Rect r = rect.rect;
            float d = Mathf.Max(r.width, r.height);
            return d > 0f ? d : 100f;
        }

        private void SetupItem(RewardItemUI item, RewardData reward, ItemSize size)
        {
            if (reward.itemType == ItemType.Live)
            {
                int min = reward.amount;
                string timer = min < 60 ? min + "h" : min / 60 + "h";
                item.Setup(size, GetSprite(reward.itemType), timer);
            }
            else if (reward.itemType == ItemType.RemoveAds)
            {
                item.Setup(size, GetSprite(reward.itemType), NoAdsString);
            }
            else
            {
                item.Setup(size, GetSprite(reward.itemType), reward.amount.ToString());
            }
        }

        private RewardItemUI GetItem(int index)
        {
            if (index < itemPool.Count)
                return itemPool[index];

            RewardItemUI item = Instantiate(rewardItemPrefab, rewardContainer);
            item.gameObject.SetActive(false);
            itemPool.Add(item);

            return item;
        }

        private void HideAllItems()
        {
            foreach (var item in itemPool)
            {
                item.gameObject.SetActive(false);
            }
        }

        private Sprite GetSprite(ItemType itemType)
        {
            if (spriteConfig != null)
                return spriteConfig.GetSprite(itemType);
            return null;
        }

        private ItemSize GetItemSize(int num)
        {
            if (num < 2) return ItemSize.large;
            if (num < 3) return ItemSize.medium;
            return ItemSize.small;
        }
    }
}
