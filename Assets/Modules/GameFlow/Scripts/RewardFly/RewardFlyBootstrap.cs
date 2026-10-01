using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class RewardFlyBootstrap : MonoBehaviour
    {
        [SerializeField] private RewardCatalog catalog;
        [SerializeField] private RewardFlyAnimator animator;
        [SerializeField] private RectTransform centerFallback;

        [Header("Test")]
        [SerializeField] private string testRewardId = RewardIds.Coin;
        [SerializeField] private RewardTargetId testTarget = RewardTargetId.CoinBar;
        [SerializeField] private int testAmount = 10;
        [SerializeField] private string testTargetKey;
        [SerializeField] private RectTransform testFrom;

        [Inject] private readonly IRewardFly _rewardFly;

        private void Awake()
        {
            GameServices.RewardFly = new RewardFlyService(
                catalog,
                animator,
                GameServices.RewardTargets,
                centerFallback);
        }

        [ContextMenu("Test Fly")]
        private void TestFly()
        {
            if (!Application.isPlaying || GameServices.RewardFly == null)
                return;

            if (!string.IsNullOrEmpty(testTargetKey) && _rewardFly != null)
            {
                _rewardFly.Fly(new RewardFlyOrder
                {
                    RewardId = testRewardId,
                    TargetId = testTargetKey,
                    From = testFrom,
                    Amount = testAmount
                });
                return;
            }

            GameServices.RewardFly.Fly(new RewardFlyRequest
            {
                RewardId = testRewardId,
                TargetId = testTarget,
                From = testFrom,
                Amount = testAmount
            });
        }
    }
}
