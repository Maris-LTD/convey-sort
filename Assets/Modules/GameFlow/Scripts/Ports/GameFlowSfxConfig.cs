using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    [CreateAssetMenu(fileName = nameof(GameFlowSfxConfig), menuName = "Games/GameFlow/" + nameof(GameFlowSfxConfig))]
    public class GameFlowSfxConfig : ScriptableObject
    {
        [SerializeField, SfxId] private int win = 20;
        [SerializeField, SfxId] private int lose = 21;
        [SerializeField, SfxId] private int failLevel = 22;
        [SerializeField, SfxId] private int rewardAppear = 42;
        [SerializeField, SfxId] private int featureScreen = 80;
        [SerializeField, SfxId] private int hardLevel = 119;

        public int Win => win;
        public int Lose => lose;
        public int FailLevel => failLevel;
        public int RewardAppear => rewardAppear;
        public int FeatureScreen => featureScreen;
        public int HardLevel => hardLevel;
    }
}
