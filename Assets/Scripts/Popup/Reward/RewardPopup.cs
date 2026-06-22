using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VcGame.AnimationSequencer;

namespace MNV
{
    [PopupPath("UI/Popups/RewardPopup")]
    public class RewardPopup : PopupBase
    {
        private const int maxItemPerRow = 3;

        [Header("Parents")]
        [SerializeField] private HorizontalLayoutGroup row1;
        [SerializeField] private HorizontalLayoutGroup row2;

        [Header("Prefab")]
        [SerializeField] private RewardItemUI rewardItemPrefab;

        [Header("Sprites")]
        [SerializeField] private Sprite[] sprs;

        private readonly List<RewardItemUI> itemPool = new();

        [SerializeField] private Button btnClaim;
        
        [SerializeField] private AnimationHelper animationHelper;

        private void Start()
        {
            btnClaim.onClick.AddListener(UserData.CallALlEvent);
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;

            gameObject.SetActive(true);

            Refresh();
            
            content.transform.localScale = Vector3.one;
            bgCanvasGroup.alpha = 1;
            
            animationHelper.StartAnimation();
        }

        public void Setup(params RewardData[] rewards)
        {
            HideAllItems();
            SetSpacing(GetItemSize(rewards.Length));
            for (int i = 0; i < rewards.Length; i++)
            {
                RewardItemUI item = GetItem(i);

                item.transform.SetParent( i < maxItemPerRow ? row1.transform : row2.transform,  false);

                if (rewards[i].itemType == ItemType.Live)
                {
                    int min = rewards[i].amount;
                    string timer = min < 60? min + "h" : min/60 + "h";
                    item.Setup(GetItemSize(rewards.Length), GetSprite(rewards[i].itemType), timer);
                }
                else
                {
                    item.Setup(GetItemSize(rewards.Length), GetSprite(rewards[i].itemType), rewards[i].amount.ToString());
                }

                item.gameObject.SetActive(true);
            }

            row2.gameObject.SetActive(rewards.Length > maxItemPerRow);
        }

        private RewardItemUI GetItem(int index)
        {
            if (index < itemPool.Count)
                return itemPool[index];

            RewardItemUI item = Instantiate(rewardItemPrefab);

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
            return sprs[(int)itemType];
        }

        private ItemSize GetItemSize(int num)
        {
            if (num < 3) return ItemSize.large;
            if(num < 6) return ItemSize.medium;
            if(num < 10) return ItemSize.small;

            return ItemSize.medium;
        }

        private void SetSpacing(ItemSize itemSize)
        {
            if(itemSize == ItemSize.large) row1.spacing = row2.spacing = 200;
            else if(itemSize == ItemSize.medium) row1.spacing = row2.spacing = 100;
            else if (itemSize == ItemSize.small) row1.spacing = row2.spacing = 50;
        }
    }

    public struct RewardData
    {
        public ItemType itemType;
        public int amount;

        public RewardData(ItemType itemType, int amount)
        {
            this.itemType = itemType;
            this.amount = amount;
        }

        public static RewardData Coin(int amount) => new(ItemType.Coin, amount);

        public static RewardData Live(int amount) => new(ItemType.Live, amount);

        public static RewardData Booster1(int amount) => new(ItemType.Booster1, amount);

        public static RewardData Booster2(int amount) => new(ItemType.Booster1, amount);

        public static RewardData Booster3(int amount) => new(ItemType.Booster1, amount);

        public static RewardData Booster4(int amount) => new(ItemType.Booster1, amount);

        public static RewardData[] AllBooster(int amount)
        {
            return new[]
            {
                new RewardData(ItemType.Booster1, amount),
                new RewardData(ItemType.Booster2, amount),
                new RewardData(ItemType.Booster3, amount),
                new RewardData(ItemType.Booster4, amount),
            };
        }

        public static RewardData RemoveAds(int amount) => new(ItemType.Booster1, 1);
    }

    public enum ItemType
    {
        RemoveAds,
        Coin,
        Live,
        Booster1,
        Booster2,
        Booster3,
        Booster4
    }
}