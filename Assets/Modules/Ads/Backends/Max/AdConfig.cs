using UnityEngine;

namespace Games.Modules.Ads.Max
{
    [CreateAssetMenu(
    fileName = "AdConfig",
    menuName = "MNV/Advertising/Ad Config"
)]
    public class AdConfig : ScriptableObject
    {
        [Header("Android")]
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
        
        [Space(10)]
        [Header("IOS")]
        [Header("Banner")]
        public string bannerIos;
        [Space(10)]
        [Header("Interstitial")]
        public string interHighIos;
        public string interMediumIos;
        public string interLowIos;
        
        [Space(10)]
        [Header("Rewarded")]
        public string rewardHighIos;
        public string rewardMediumIos;
        public string rewardLowIos;
    }
}