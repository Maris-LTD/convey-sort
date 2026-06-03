using UnityEngine;
using VcGame.Gameplay.Services;

namespace VcGame.GameFlow
{
    public class InGameManager : MonoBehaviour
    {
        [SerializeField] private GameStatusService gameStatusService;

        public event System.Action OnGameWon;
        public event System.Action OnGameLost;

        public void Initialize(GameStatusService gameStatusService)
        {
            this.gameStatusService = gameStatusService;
        }

        private void Awake()
        {
            if (gameStatusService == null)
            {
                Debug.LogWarning("[InGameManager] gameStatusService is not assigned in the Inspector. It must be assigned or initialized.", this);
            }
        }

        private void Start()
        {
            if (gameStatusService != null)
            {
                gameStatusService.OnGameWon += HandleGameWon;
                gameStatusService.OnGameLost += HandleGameLost;
            }
        }

        private void OnDestroy()
        {
            if (gameStatusService != null)
            {
                gameStatusService.OnGameWon -= HandleGameWon;
                gameStatusService.OnGameLost -= HandleGameLost;
            }
        }

        private void Update()
        {
            if (gameStatusService != null && gameStatusService.CurrentStatus == GameStatus.GameLose)
            {
#if ENABLE_INPUT_SYSTEM
                if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.cKey.wasPressedThisFrame)
#else
                if (Input.GetKeyDown(KeyCode.C))
#endif
                {
                    Debug.Log("[InGameManager] Continue key pressed.");
                    gameStatusService.ContinueGame();
                }
            }
        }

        private void HandleGameWon()
        {
            Debug.Log("[InGameManager] Level Won Flow started.");
            OnGameWon?.Invoke();
        }

        private void HandleGameLost()
        {
            Debug.Log("[InGameManager] Level Lost Flow started.");
            OnGameLost?.Invoke();
        }
    }
}