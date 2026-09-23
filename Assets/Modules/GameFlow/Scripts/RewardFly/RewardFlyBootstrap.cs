using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class RewardFlyBootstrap : MonoBehaviour
    {
        [SerializeField] private RewardCatalog catalog;
        [SerializeField] private RewardFlyAnimator animator;
        [SerializeField] private RectTransform centerFallback;

        private void Awake()
        {
            GameServices.RewardFly = new RewardFlyService(
                catalog,
                animator,
                GameServices.RewardTargets,
                centerFallback);
        }
    }
}
