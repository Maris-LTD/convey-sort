using System;
using System.Collections.Generic;
using UnityEngine;

namespace MNV
{
    [PopupPath("UI/Popups/ChestRewardPopup")]
    public class ChestRewardPopup : PopupBase
    {
        [SerializeField] private Transform rewardItemContainer;
        [SerializeField] private RewardItemUI rewardItemPrefab;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Animation")]
        [SerializeField] private float itemFlyDuration = 0.8f;
        [SerializeField] private AnimationCurve itemFlyCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        [Header("Config")]
        [SerializeField] private RewardSpriteConfig spriteConfig;

        private readonly List<RewardItemUI> itemPool = new();
        private IRewardItemFlyPattern flyPattern;
        private ChestUI sourceChest;

        private void Start()
        {
            flyPattern ??= new CircleFanPattern();
        }

        public void SetupRewards(ChestUI chest, RewardData[] rewards)
        {
            sourceChest = chest;
            HideAllItems();

            if (sourceChest != null)
            {
                sourceChest.OnChestOpened += PlayRewardFlyAnimation;
            }
        }

        public void SetFlyPattern(IRewardItemFlyPattern pattern)
        {
            flyPattern = pattern;
        }

        private void PlayRewardFlyAnimation()
        {
            if (sourceChest == null)
                return;

            Vector3 originPosition = ((RectTransform)sourceChest.transform).position;
            RewardData[] rewards = sourceChest.ListReward?.ToArray() ?? Array.Empty<RewardData>();

            if (rewards.Length == 0)
                return;

            Vector3[] targetPositions = flyPattern.CalculatePositions(rewards.Length, originPosition);

            for (int i = 0; i < rewards.Length; i++)
            {
                RewardItemUI item = GetItem(i);
                item.gameObject.SetActive(true);
                item.Setup(ItemSize.medium, GetSprite(rewards[i].itemType), rewards[i].amount.ToString());

                RectTransform itemRect = (RectTransform)item.transform;
                itemRect.position = originPosition;

                StartCoroutine(FlyItemRoutine(itemRect, targetPositions[i], itemFlyDuration));
            }
        }

        private System.Collections.IEnumerator FlyItemRoutine(RectTransform itemRect, Vector3 targetPosition, float duration)
        {
            Vector3 startPosition = itemRect.position;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = itemFlyCurve.Evaluate(elapsed / duration);
                itemRect.position = Vector3.Lerp(startPosition, targetPosition, t);
                yield return null;
            }

            itemRect.position = targetPosition;
        }

        private RewardItemUI GetItem(int index)
        {
            if (index < itemPool.Count)
                return itemPool[index];

            RewardItemUI item = Instantiate(rewardItemPrefab, rewardItemContainer);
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

        private void OnDestroy()
        {
            if (sourceChest != null)
            {
                sourceChest.OnChestOpened -= PlayRewardFlyAnimation;
            }
        }
    }
}
