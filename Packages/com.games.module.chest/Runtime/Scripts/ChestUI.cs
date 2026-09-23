using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Games.Core.Economy;
using Games.Core.Ui;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Chest
{
    public class ChestUI : MonoBehaviour, IChestVisual
    {
        [SerializeField] private Button chestButton;
        [SerializeField] private SkeletonGraphic chestSpine;

        [Header("Spine Skins")]
        [Tooltip("Index 0 = rank 1. Rank vượt quá danh sách sẽ dùng default chest.")]
        [SerializeField] private List<string> rankSkinNames = new();

        [Header("Default Chest")]
        [Tooltip("Icon tĩnh dùng cho rank ngoài phạm vi spine.")]
        [SerializeField] private GameObject defaultChest;
        [SerializeField] private string defaultRewardTitle = "Season Reward!";

        private List<RewardData> listReward;

        public List<RewardData> ListReward => listReward;

        public int ChestRank { get; private set; } = 1;

        public bool UseSpineChest => chestSpine != null && chestSpine.gameObject.activeSelf;

        /// <summary>Rect của phần đang hiển thị (spine hoặc default icon) — điểm xuất phát cho popup.</summary>
        public RectTransform VisualRect
        {
            get
            {
                if (UseSpineChest)
                    return (RectTransform)chestSpine.transform;

                if (defaultChest != null && defaultChest.activeSelf)
                    return (RectTransform)defaultChest.transform;

                return (RectTransform)transform;
            }
        }

        private IChestRewardBubble bubbleService;
        private ChestClaimPresenter claimPresenter;

        private void Awake()
        {
            bubbleService = ChestRewardBubbleManager.Instance;

            if (chestSpine != null)
                chestSpine.Initialize(false);

            if (chestButton != null)
                chestButton.onClick.AddListener(OnChestClicked);
        }

        private void OnDestroy()
        {
            if (chestButton != null)
                chestButton.onClick.RemoveListener(OnChestClicked);
        }

        public void SetupRewards(List<RewardData> rewards)
        {
            listReward = rewards;
        }

        public void SetupRewards(int rank, params RewardData[] rewards)
        {
            ChestRank = rank;
            listReward = new List<RewardData>(rewards);
            ApplyRankVisual();
        }

        public UniTask ClaimAsync(Action onGranted = null)
        {
            return ClaimAsync(listReward?.ToArray(), ChestRank, onGranted);
        }

        public UniTask ClaimAsync(RewardData[] rewards, int rank, Action onGranted = null)
        {
            if (rewards != null && rewards.Length > 0)
                listReward = new List<RewardData>(rewards);

            ChestRank = rank;
            ApplyRankVisual();

            claimPresenter ??= new ChestClaimPresenter();

            return claimPresenter.ClaimAsync(
                UseSpineChest,
                VisualRect,
                listReward?.ToArray() ?? Array.Empty<RewardData>(),
                ChestRank,
                defaultRewardTitle,
                onGranted);
        }

        private void ApplyRankVisual()
        {
            int skinIndex = ChestRank - 1;
            bool hasSkin = skinIndex >= 0 && skinIndex < rankSkinNames.Count;

            // Không có default chest thì spine phải luôn bật, nếu không rương sẽ vô hình.
            bool useSpine = hasSkin || defaultChest == null;

            if (chestSpine != null)
            {
                chestSpine.gameObject.SetActive(useSpine);

                if (hasSkin)
                    ApplySkin(rankSkinNames[skinIndex]);
            }

            if (defaultChest != null)
                defaultChest.SetActive(!useSpine);
        }

        private void ApplySkin(string skinName)
        {
            if (string.IsNullOrWhiteSpace(skinName) || chestSpine.Skeleton == null)
                return;

            Skin skin = chestSpine.Skeleton.Data.FindSkin(skinName);
            if (skin == null)
                return;

            chestSpine.Skeleton.SetSkin(skin);
            chestSpine.Skeleton.SetSlotsToSetupPose();
            chestSpine.LateUpdate();
        }

        private void OnChestClicked()
        {
            ShowRewardBubble();
        }

        private void ShowRewardBubble()
        {
            bubbleService ??= ChestRewardBubbleManager.Instance;
            bubbleService?.Show(listReward, (RectTransform)transform);
        }

#if UNITY_EDITOR
        [ContextMenu("Test Show Bubble")]
        private void TestShowBubble()
        {
            EnsureTestRewards();
            ShowRewardBubble();
        }

        [ContextMenu("Test Show Reward")]
        private void TestShowReward()
        {
            EnsureTestRewards();
            ClaimAsync(listReward.ToArray(), 1).Forget();
        }

        private void EnsureTestRewards()
        {
            if (listReward != null && listReward.Count > 0)
                return;

            SetupRewards(
                ChestRank, RewardData.Coin(100),
                RewardData.Live(24),
                RewardData.Booster1(5)
            );
        }
#endif
    }
}
