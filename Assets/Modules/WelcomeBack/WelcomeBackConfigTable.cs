using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.WelcomeBack
{
    [CreateAssetMenu(fileName = "WelcomeBackConfig", menuName = "Games/WelcomeBack/" + nameof(WelcomeBackConfigTable))]
    public class WelcomeBackConfigTable : ScriptableObject
    {
        private const string ConfigPath = "WelcomeBack/WelcomeBackConfig";

        [SerializeField] private string rewardTitle = "Welcome back!";
        [SerializeField] private List<WelcomeBackConfig> tiers = new();

        public string RewardTitle => rewardTitle;
        public List<WelcomeBackConfig> Tiers => tiers;

        public static WelcomeBackConfigTable Load()
        {
            WelcomeBackConfigTable table = Resources.Load<WelcomeBackConfigTable>(ConfigPath);
            return table != null ? table : CreateInstance<WelcomeBackConfigTable>();
        }
    }
}
