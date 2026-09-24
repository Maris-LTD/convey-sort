using UnityEngine;

namespace Games.Modules.GameFlow
{
    public static class GameFlowSfx
    {
        private const string ConfigPath = "GameFlow/GameFlowSfxConfig";

        private static GameFlowSfxConfig _config;

        public static int Win => Config.Win;
        public static int Lose => Config.Lose;
        public static int FailLevel => Config.FailLevel;
        public static int RewardAppear => Config.RewardAppear;
        public static int FeatureScreen => Config.FeatureScreen;
        public static int HardLevel => Config.HardLevel;

        private static GameFlowSfxConfig Config
        {
            get
            {
                if (_config == null)
                    _config = LoadConfig();

                return _config;
            }
        }

        private static GameFlowSfxConfig LoadConfig()
        {
            GameFlowSfxConfig config = Resources.Load<GameFlowSfxConfig>(ConfigPath);
            return config != null ? config : ScriptableObject.CreateInstance<GameFlowSfxConfig>();
        }
    }
}
