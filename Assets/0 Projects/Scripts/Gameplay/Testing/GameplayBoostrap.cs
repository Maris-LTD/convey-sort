using UnityEngine;
using VcGame.GameData;
using VcGame.Gameplay;
using VcGame.Gameplay.Board;
using VcGame.Gameplay.Services;
using VcGame.GameFlow;
using VCGame.Common.Pooling;
using VcGame.Gameplay.GameCamera;
using VcGame.Gameplay.Events;

namespace VCGame.Gameplay.Testing
{
    public class GameplayBoostrap : MonoBehaviour
    {
        [SerializeField] private LevelData levelData;
        [SerializeField] private HolderManager holderManager;
        [SerializeField] private BoardController boardController;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private GameStatusService gameStatusService;
        [SerializeField] private InGameManager inGameManager;
        [SerializeField] private ObjectPooler pooler;

        private void Awake()
        {
            GameplayEventBus.Clear();
            var registry = new GameplayRegistry();

            if (pooler != null)
            {
                if (boardController != null)
                {
                    boardController.Initialize(pooler);
                }

                if (holderManager != null)
                {
                    holderManager.Initialize(boardController, registry, pooler);
                }
            }
            else
            {
                Debug.LogError("[TestGameplay] ObjectPooler is not assigned in the Inspector.", this);
            }

            if (gameStatusService != null && holderManager != null)
            {
                gameStatusService.Initialize(holderManager);
            }

            if (inGameManager != null && gameStatusService != null)
            {
                inGameManager.Initialize(gameStatusService);
            }
        }

        private void Start()
        {
            if (levelData == null)
            {
                Debug.LogError("levelData is null! Please assign LevelData to TestGameplay.", this);
                return;
            }

            if (cameraController != null)
            {
                cameraController.SetCameraSize(new Vector2(levelData.width, levelData.height));
            }
            else
            {
                Debug.LogWarning("cameraController is null.", this);
            }

            if (boardController != null && levelData.pathData != null)
            {
                boardController.IsForward = levelData.moveDir != -1;
                boardController.SetupPath(levelData.pathData, levelData.lightData.number);
            }
            else
            {
                Debug.LogWarning("boardController or levelData.pathData is null.", this);
            }
            
            if (holderManager != null)
            {
                holderManager.SetUp(levelData);
            }
            else
            {
                Debug.LogWarning("holderManager is null.", this);
            }
        }

        public LevelData LevelData
        {
            get => levelData;
            set => levelData = value;
        }
    }
}