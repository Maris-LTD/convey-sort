using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class ChestUI : MonoBehaviour
    {
        [SerializeField] private Button chestButton;
        [SerializeField] private SkeletonGraphic chestSpine;

        // [Header("Spine Skins")] [SerializeField]
        // private List<string> rankSkins = new();

        [Header("Spine Animations")] [SerializeField]
        private string idleAnimation;

        [SerializeField] private string openAnimation;
        [SerializeField] private string openIdleAnimation;
        [SerializeField, Min(0f)] private float mixDuration = 0.15f;
        private List<RewardData> listReward;

        public List<RewardData> ListReward => listReward;

        public event Action OnChestOpened;
        public event Action OnChestClosed;

        private IChestRewardBubble bubbleService;

        private void Awake()
        {
            bubbleService = ChestRewardBubbleManager.Instance;

            if (chestSpine != null)
                chestSpine.Initialize(false);

            if (chestButton != null)
                chestButton.onClick.AddListener(OnChestClicked);
        }

        public void SetupRewards(List<RewardData> rewards)
        {
            listReward = rewards;
        }

        public void SetupRewards(int rank, params RewardData[] rewards)
        {
            listReward = new List<RewardData>(rewards);
        }

        private void OnChestClicked()
        {
            PlayIdle(false);
            ShowRewardBubble();
        }

        private void ShowRewardBubble()
        {
            bubbleService.Show(listReward, (RectTransform)transform);
        }

        public void PlayIdle(bool isLoop)
        {
            PlayAnimation(idleAnimation, isLoop);
        }

        public void PlayOpen()
        {
            TrackEntry entry = PlayAnimation(openAnimation, false);

            if (entry != null)
            {
                entry.Complete += HandleOpenCompleted;
            }
        }

        public void PlayOpenIdle()
        {
            TrackEntry entry = PlayAnimation(openIdleAnimation, false);

            if (entry != null)
            {
                entry.Complete += HandleOpenIdle;
            }
        }

        private TrackEntry PlayAnimation(string animationName, bool loop)
        {
            if (chestSpine == null ||
                chestSpine.AnimationState == null ||
                string.IsNullOrWhiteSpace(animationName))
            {
                return null;
            }

            TrackEntry entry = chestSpine.AnimationState.SetAnimation(
                0,
                animationName,
                loop
            );

            entry.MixDuration = mixDuration;

            return entry;
        }

        private void HandleOpenCompleted(TrackEntry entry)
        {
            entry.Complete -= HandleOpenCompleted;
            OnChestOpened?.Invoke();
        }

        private void HandleOpenIdle(TrackEntry entry)
        {
            entry.Complete -= HandleOpenIdle;
            OnChestClosed?.Invoke();

            PlayIdle(true);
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