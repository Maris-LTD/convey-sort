using BallSort.Adapter;
using BallSort.Global;
using BallSort.OutGame;
using Electron.Eject;
using UnityEngine;

namespace BallSort.GameFlow
{
    public class PlaySceneController : MonoBehaviour, ILevelFlowService, IGameContextService, IEjectable
    {
        [SerializeField] private OutGameManager outGameManager;
        [SerializeField] private InGameManager inGameManager;
        [SerializeField] private int forcePlayLevel = 10;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IGameAudio _gameAudio;
        
        public bool IsInGame { get; private set; }
        
        private void Awake()
        {
            forcePlayLevel = GameConfigAdapter.LevelForcePlay;
            if (outGameManager != null)
            {
                outGameManager.OnPlayClicked += HandlePlayClicked;
            }
        }

        private void Start()
        {
            CheckNextLevel();
        }

        private void OnDestroy()
        {
            if (outGameManager != null)
            {
                outGameManager.OnPlayClicked -= HandlePlayClicked;
            }
        }

        public void Register(IScope scope)
        {
            scope.Register<ILevelFlowService>(this);
            scope.Register<IGameContextService>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<ILevelFlowService>();
            scope.Unregister<IGameContextService>();
        }

        private void HandlePlayClicked()
        {
            int currentLevel = _gameUserData.Level;
            GotoInGame(currentLevel);
        }

        public void CheckNextLevel()
        {
            int currentLevel = _gameUserData.Level;
            if (currentLevel < forcePlayLevel || TestSession.HasPendingLevel)
            {
                GotoInGame(currentLevel);
            }
            else
            {
                GotoOutGame();
            }
        }

        public void GotoInGame(int levelIndex)
        {
            ToggleInGame(levelIndex);
        }

        private void GotoOutGame()
        {
            ToggleOutGame();
            _gameAudio.PlayHomeMusic();
        }

        public void GotoHome()
        {
            GotoOutGame();
        }

        public void ToggleInGame(int levelIndex)
        {
            IsInGame = true;

            if (outGameManager != null)
            {
                outGameManager.gameObject.SetActive(false);
            }

            if (inGameManager != null)
            {
                inGameManager.gameObject.SetActive(true);
                inGameManager.StartLevel(levelIndex);
            }
        }

        private void ToggleOutGame()
        {
            IsInGame = false;

            if (inGameManager != null)
            {
                inGameManager.gameObject.SetActive(false);
            }

            if (outGameManager != null)
            {
                outGameManager.gameObject.SetActive(true);
                outGameManager.PrepareSceneEntry();
            }
        }
    }
}