using System;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class PlaySceneController : MonoBehaviour, ILevelFlowService, IGameContextService, IEjectable
    {
        [SerializeField] private OutGameManager outGameManager;
        [SerializeField] private InGameManager inGameManager;
        [SerializeField] private int forcePlayLevel = 10;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameplayHost _host;
        [Inject] private readonly IUiAnalytics _uiAnalytics;
        
        public bool IsInGame { get; private set; }

        private bool _isEnteringGame;

        private void Awake()
        {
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
            _host.OnPlayFromHome();
            GotoInGame(currentLevel, outGameManager.FinishPlayLoading);
        }

        public void CheckNextLevel()
        {
            forcePlayLevel = GameFlowConfig.LevelForcePlay;

            int currentLevel = _gameUserData.Level;
            // Kick prefetch cả khi rẽ ra Home, để thời gian ngồi Home cũng tải trước.
            _host.NotifyPlayerAt(currentLevel);

            if (!_host.OutGameEnabled || currentLevel < forcePlayLevel || _host.HasPendingTestLevel)
            {
                GotoInGame(currentLevel);
            }
            else
            {
                GotoOutGame();
            }
        }

        public bool GotoInGame(int levelIndex, Action onEntered = null)
        {
            // Level test từ MapTool/preview đã cầm sẵn LevelData — không qua cổng, vào thẳng.
            if (_host.HasPendingTestLevel)
            {
                ToggleInGame(levelIndex);
                onEntered?.Invoke();
                return true;
            }

            // Cổng chờ được nên Play có thể bị bấm lần hai trước khi vào màn; chặn để không dựng
            // board hai lần. Cache hit thì cổng xong trong cùng frame và cờ này vô hình.
            // Lần bị chặn KHÔNG bắn onEntered, kể cả onEntered của chính nó: cú đang bay mang callback
            // của RIÊNG nó (LoadNextLevel truyền null) nên bắn hộ ở đây là tắt UI che trước khi board
            // dựng xong, hoặc tắt nhầm UI của người khác. Trả false để phía gọi tự dọn phần của mình.
            if (_isEnteringGame) return false;
            _isEnteringGame = true;

            StartCoroutine(_host.EnsureLevelReady(levelIndex, () =>
            {
                _isEnteringGame = false;
                ToggleInGame(levelIndex);
                onEntered?.Invoke();
            }));
            return true;
        }

        private void GotoOutGame()
        {
            _uiAnalytics?.ScreenBase(GameFlowAnalytics.ScreenHome);
            ToggleOutGame();
            _gameAudio.PlayHomeMusic();
        }

        public void GotoHome()
        {
            if (!_host.OutGameEnabled)
            {
                GotoInGame(_gameUserData.Level);
                return;
            }

            // Như CheckNextLevel: về Home cũng báo level sắp chơi — game tải trước, và kiểm bản level mới trong lúc người
            // chơi ngồi Home để lần bấm Play nhận được nó.
            _host.NotifyPlayerAt(_gameUserData.Level);
            GotoOutGame();
        }

        public void ToggleInGame(int levelIndex)
        {
            IsInGame = true;
            _uiAnalytics?.ScreenBase(GameFlowAnalytics.ScreenInGame);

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