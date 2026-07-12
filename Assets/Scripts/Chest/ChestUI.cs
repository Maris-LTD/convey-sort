using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class ChestUI : MonoBehaviour
    {
        [SerializeField] private Button chestButton;
        [SerializeField] private Animator animator;
        [SerializeField] private Image chestImage;

        [SerializeField] private List<Sprite> rankChest;

        private List<RewardData> listReward;

        public List<RewardData> ListReward => listReward;

        public event Action OnChestOpened;
        public event Action OnChestClosed;

        private IChestRewardBubble bubbleService;

        private void Awake()
        {
            bubbleService = ChestRewardBubbleManager.Instance;

            if (chestButton != null)
                chestButton.onClick.AddListener(OnChestClicked);
        }

        public void SetupRewards(List<RewardData> rewards)
        {
            listReward = rewards;
        }

        public void SetupRewards(int rank, params RewardData[] rewards)
        {
            var sprite = rank - 1 < rankChest.Count ? rankChest[rank - 1] : rankChest[^1];
            chestImage.sprite = sprite;
            chestImage.SetNativeSize();
            listReward = new List<RewardData>(rewards);
        }

        private void OnChestClicked()
        {
            ShowRewardBubble();
        }

        private void ShowRewardBubble()
        {
            if (listReward == null || listReward.Count == 0)
                return;

            bubbleService.Show(listReward, (RectTransform)transform);
        }

        public void OnChestOpenAnimationEvent()
        {
            OnChestOpened?.Invoke();
        }

        public void OnChestCloseAnimationEvent()
        {
            OnChestClosed?.Invoke();
        }

        [Button]
        private void TestShowBubble()
        {
            if (listReward == null || listReward.Count == 0)
            {
                SetupRewards(
                    0, RewardData.Coin(100),
                    RewardData.Live(24),
                    RewardData.Booster1(5)
                );
            }

            ShowRewardBubble();
        }

        private void OnDestroy()
        {
            if (chestButton != null)
                chestButton.onClick.RemoveListener(OnChestClicked);
        }
    }
}
