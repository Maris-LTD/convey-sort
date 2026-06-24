using UnityEngine;

namespace MNV.Advertising
{
    [CreateAssetMenu(
    fileName = "AdConfig",
    menuName = "MNV/Advertising/Ad Config"
)]
    public class AdConfig : ScriptableObject
    {
        [Header("Banner")]
        [Tooltip("Banner Ad Unit Id")]
        public string banner;

        [Space(10)]
        [Header("Interstitial")]

        public string interHigh;
        public string interMedium;
        public string interLow;

        [Space(10)]
        [Header("Rewarded")]

        public string rewardHigh;
        public string rewardMedium;
        public string rewardLow;
    }
}