using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV.Weekly
{
    [PopupPath("UI/Popups/WeeklyRewardPopup")]
    public class WeeklyRewardPopup : PopupBase
    {
        [Header("UI")]
        [SerializeField] private TMP_Text title;
        [SerializeField] private RectTransform chest;
        [SerializeField] private RectTransform chestTargetPoint;
        [SerializeField] private RectTransform rewardContainer;
        [SerializeField] private Button btnClaim;
        [SerializeField] private Canvas popupCanvas;

        [Header("Chest Open")]
        [SerializeField] private ChestAnimationBase chestAnimation;
        [SerializeField] private float chestOpenDuration = 0.35f;
        [SerializeField] private GameObject chestOpenVfx;

        [Header("Prefab & Config")]
        [SerializeField] private RewardItemUI rewardItemPrefab;
        [SerializeField] private RewardSpriteConfig spriteConfig;

        [Header("Animation - Chest Fly")]
        [SerializeField] private float chestFlyDuration = 1.1f;
        [SerializeField] private Ease chestFlyEase = Ease.InOutSine;
        [SerializeField] private float chestScaleFrom = 0.5f;
        [SerializeField] private float chestJumpPower = 320f;
        [SerializeField] private int chestJumpCount = 1;
        [SerializeField] private float closedHoldDuration = 0.45f;

        [Header("Animation - Chest Shake")]
        [SerializeField] private float shakeDuration = 0.4f;
        [SerializeField] private float shakeStrength = 12f;
        [SerializeField] private int shakeVibrato = 20;

        [Header("Animation - Reward Fly")]
        [SerializeField] private float itemFlyDuration = 0.5f;
        [SerializeField] private Ease itemFlyEase = Ease.OutCubic;
        [SerializeField] private float itemStagger = 0.07f;
        [Tooltip("Số quà tối đa trên 1 hàng.")]
        [SerializeField] private int itemsPerRow = 3;
        [Tooltip("Hệ số giãn cách NGANG giữa 2 item (1 = chạm nhau).")]
        [SerializeField] private float itemSpacing = 1.15f;
        [Tooltip("Hệ số giãn cách DỌC giữa 2 hàng.")]
        [SerializeField] private float rowSpacing = 1.2f;
        [Tooltip("Khoảng (px) chừa ra ở mỗi mép container.")]
        [SerializeField] private float edgePadding = 40f;
        [Tooltip("Hàng quà đông nhất chiếm bao nhiêu phần bề rộng khả dụng.")]
        [SerializeField, Range(0.3f, 1f)] private float rowFillRatio = 0.85f;
        [Tooltip("Giới hạn scale để item không bị phóng quá to khi ít quà.")]
        [SerializeField] private float maxItemScale = 1.6f;

        [Header("Animation - Claim Button")]
        [SerializeField] private float claimShowDuration = 0.3f;

        private const string NoAdsString = "No Ads";

        private readonly List<RewardItemUI> itemPool = new();

        private Vector2 sourceScreenPos;
        private RewardData[] rewards = Array.Empty<RewardData>();
        private int chestRank = 1;
        private Action onClaim;

        private Sequence seq;
        private bool sequenceFinished;

        public override void Init()
        {
            if (closeButtons != null)
            {
                foreach (var button in closeButtons)
                {
                    if (button != null)
                        button.onClick.RemoveListener(Hide);
                }
            }

            btnClaim.onClick.AddListener(OnClickClaim);
        }

        public void Setup(Vector2 leaderboardChestScreenPos, RewardData[] weeklyRewards, int rank = 1, Action onClaimCallback = null)
        {
            sourceScreenPos = leaderboardChestScreenPos;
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

            RectTransform contentRect = content;
            
            Canvas canvas = popupCanvas != null ? popupCanvas : content.GetComponentInParent<Canvas>();
            if (canvas != null && canvas.rootCanvas != null)
                canvas = canvas.rootCanvas;

            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                contentRect, sourceScreenPos, cam, out Vector2 startLocal);

            chest.localPosition = startLocal;
            chest.localRotation = Quaternion.identity;
            chest.localScale = Vector3.one * chestScaleFrom;

            if (chestAnimation != null)
            {
                chestAnimation.SetTier(chestRank);
                chestAnimation.ResetToClosed();
            }


            SetChestVfxActive(false);

            Vector3 chestTargetLocal = contentRect.InverseTransformPoint(chestTargetPoint.position);


            Vector3 originInContainer = rewardContainer.InverseTransformPoint(chestTargetPoint.position);

            PrepareItems(originInContainer);
            Vector3[] targets = CalculateRewardPositions(
                rewards.Length, GetPreparedItemDiameter(), out float itemScale);

            seq = DOTween.Sequence();

            Tween chestFly = chestJumpPower > 0f
                ? chest.DOLocalJump(chestTargetLocal, chestJumpPower, Mathf.Max(1, chestJumpCount), chestFlyDuration)
                       .SetEase(chestFlyEase)
                : chest.DOLocalMove(chestTargetLocal, chestFlyDuration).SetEase(chestFlyEase);
            seq.Append(chestFly);
            seq.Join(chest.DOScale(1f, chestFlyDuration).SetEase(chestFlyEase));

            if (closedHoldDuration > 0f)
                seq.AppendInterval(closedHoldDuration);

            float openDuration = chestAnimation != null && chestAnimation.Duration > 0f
                ? chestAnimation.Duration
                : chestOpenDuration;

            seq.Append(chest.DOShakeRotation(shakeDuration, new Vector3(0f, 0f, shakeStrength), shakeVibrato));
            seq.AppendCallback(PlayChestOpen);
            seq.AppendInterval(openDuration);

            float rewardsStart = chestFlyDuration + closedHoldDuration + shakeDuration + openDuration;
            for (int i = 0; i < rewards.Length; i++)
            {
                RectTransform itemRect = (RectTransform)itemPool[i].transform;
                float startAt = rewardsStart + i * itemStagger;

                seq.Insert(startAt, itemRect.DOLocalMove(targets[i], itemFlyDuration).SetEase(itemFlyEase));
                seq.Insert(startAt, itemRect.DOScale(itemScale, itemFlyDuration).SetEase(Ease.OutBack));
            }

            float claimStart = rewardsStart + itemFlyDuration + Mathf.Max(0, rewards.Length - 1) * itemStagger;
            seq.Insert(claimStart, btnClaim.transform.DOScale(1f, claimShowDuration).SetEase(Ease.OutBack));

            seq.OnComplete(OnSequenceComplete);
            seq.SetLink(gameObject);
        }

        private void PlayChestOpen()
        {
            SetChestVfxActive(true);

            if (chestAnimation != null)
            {
                chestAnimation.Play();
            }
            else
            {
                chest.DOPunchScale(Vector3.one * 0.18f, chestOpenDuration, 8, 0.8f).SetLink(gameObject);
            }
        }
        
        private void SetChestVfxActive(bool active)
        {
            if (chestOpenVfx == null)
                return;

            chestOpenVfx.SetActive(active);

            if (!active)
                return;

            var systems = chestOpenVfx.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var ps in systems)
            {
                ps.Clear(true);
                ps.Play(true);
            }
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

            Hide();
        }

        private void KillSequence()
        {
            seq?.Kill();
            seq = null;
            chest.DOKill();
        }

        private void PrepareItems(Vector3 originLocal)
        {
            ItemSize size = GetItemSize(rewards.Length);

            for (int i = 0; i < rewards.Length; i++)
            {
                RewardItemUI item = GetItem(i);
                SetupItem(item, rewards[i], size);

                RectTransform rect = (RectTransform)item.transform;
                rect.localPosition = originLocal;
                rect.localScale = Vector3.zero;

                item.gameObject.SetActive(true);
            }
        }


        private Vector3[] CalculateRewardPositions(int count, float nativeDiameter, out float itemScale)
        {
            itemScale = 1f;
            var positions = new Vector3[count];
            if (count == 0 || nativeDiameter <= 0f)
                return positions;

            Rect area = rewardContainer.rect;
            float availableWidth = Mathf.Max(0f, area.width - edgePadding * 2f);
            float availableHeight = Mathf.Max(0f, area.height - edgePadding * 2f);

            int perRow = Mathf.Clamp(itemsPerRow, 1, count);
            int rows = Mathf.CeilToInt(count / (float)perRow);
            int widestRowCount = Mathf.CeilToInt(count / (float)rows);

            float spacing = Mathf.Max(1f, itemSpacing);
            float rowSp = Mathf.Max(1f, rowSpacing);

            float dByWidth = availableWidth * rowFillRatio / (1f + (widestRowCount - 1) * spacing);
            float dByHeight = availableHeight / (1f + (rows - 1) * rowSp);
            float targetDiameter = Mathf.Min(dByWidth, dByHeight);
            itemScale = Mathf.Clamp(targetDiameter / nativeDiameter, 0.1f, maxItemScale);

            float diameter = nativeDiameter * itemScale;
            float hStep = diameter * spacing;
            float vStep = diameter * rowSp;

            float blockHeight = (rows - 1) * vStep;
            float bottomY = area.center.y - blockHeight * 0.5f;

            int idx = 0;
            int remaining = count;
            for (int r = 0; r < rows; r++)
            {
                int n = Mathf.FloorToInt(remaining / (float)(rows - r));
                float y = bottomY + (rows - 1 - r) * vStep;

                float rowWidth = (n - 1) * hStep + diameter;
                float halfRow = rowWidth * 0.5f;
                float cx = Mathf.Clamp(area.center.x,
                    area.xMin + edgePadding + halfRow,
                    area.xMax - edgePadding - halfRow);

                PlaceRow(positions, ref idx, n, cx, y, hStep);
                remaining -= n;
            }

            return positions;
        }

        private static void PlaceRow(Vector3[] positions, ref int idx, int n, float centerX, float y, float hStep)
        {
            if (n <= 0)
                return;

            float rowWidth = (n - 1) * hStep;
            float startX = centerX - rowWidth * 0.5f;

            for (int j = 0; j < n; j++)
            {
                positions[idx] = new Vector3(startX + j * hStep, y, 0f);
                idx++;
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