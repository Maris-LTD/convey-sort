using UnityEngine;
using VcGame.GameData;
using VcGame.Gameplay;
using VcGame.Gameplay.Board;

namespace VCGame.Gameplay.Testing
{
    public class TestGameplay  : MonoBehaviour
    {
        [SerializeField] private LevelData levelData;
        [SerializeField] private HolderManager holderManager;
        [SerializeField] private BoardController boardController;

        private void Start()
        {
            if (levelData == null)
            {
                Debug.LogError("levelData is null! Please assign LevelData to TestGameplay.", this);
                return;
            }

            if (holderManager != null && levelData.holders != null)
            {
                holderManager.SetUp(levelData.holders);
            }
            else
            {
                Debug.LogWarning("holderManager or levelData.holders is null.", this);
            }

            if (boardController != null && levelData.pathData != null)
            {
                boardController.SetupPath(levelData.pathData, levelData.lightData.number);
            }
            else
            {
                Debug.LogWarning("boardController or levelData.pathData is null.", this);
            }
        }
        
    }
}