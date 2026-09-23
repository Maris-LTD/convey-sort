using System.Collections;
using BallSort.Adapter;
using BallSort.GameData;
using BallSort.GameFlow.LevelTransition;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using MNV;
using UnityEngine;
using Games.Modules.GameFlow;

namespace BallSort.GameFlow
{
    public class InGameManager : MonoBehaviour, IGameNavigationService, IEjectable
    {
        [Inject] readonly IGamePopup _gamePopup;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly ILevelMusic _levelMusic;
        
        private int _currentLevelIndex;
        private LosePopup _losePopupInstance;
        private PlaySceneController _playSceneController;
        private readonly ILevelTrackerManager _levelTrackerManager = new LevelManagerAdapter();
        [SerializeField] private WinSequenceController winSequenceController;
        [SerializeField] private WinSequenceController quickSpamWinSequenceController;
        [SerializeField] private LevelSlideController slideController;
        
        public void Register(IScope scope)
        {
            scope.Register<IGameNavigationService>(this);
            scope.Register<ILevelTrackerManager>(_levelTrackerManager);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGameNavigationService>();
            scope.Unregister<ILevelTrackerManager>();
        }

        public void StartLevel(int levelIndex, string entry = null)
        {
            _currentLevelIndex = levelIndex;
            // KHÔNG phải chỗ neo prefetch chính: Home, slide và nhảy level đều vào qua GotoInGame,
            // mà cổng EnsureReady đã gọi SetPlayerPosition trước rồi — đừng đọc dòng này thành "bỏ
            // cổng đi vẫn còn prefetch". Nó chỉ giữ cho StartLevel tự đủ ở hai chỗ không có cổng:
            // retry, và ToggleInGame (public — đường vào màn mới có thể quên gate).
            // Gọi lặp cùng position là vô hại: SetPlayerPosition chỉ set ambient + kick prefetch,
            // không bắn analytics event, và BlobStore single-flight theo hash nên không tải đôi.
            LevelLoader.NotifyPlayerAt(levelIndex);
            _eventBus.Publish(new PlayLevelEvent { LevelIndex = levelIndex });
            _levelTrackerManager.OnLevelStart(levelIndex, LevelLoader.LoadLevelType(_currentLevelIndex), entry);
            _levelMusic.PlayLvMusic(LevelLoader.LoadLevelType(_currentLevelIndex));
        }

        public void QuitToHome()
        {
            _eventBus.Publish(new TrackLevelQuitEvent
            {
                Level = _currentLevelIndex,
                Type = LevelLoader.LoadLevelType(_currentLevelIndex)
            });
            _playSceneController?.GotoHome();
        }

        public void RetryLevel()
        {
            StartLevel(_currentLevelIndex, VCGames.LiveOps.Analytics.Game.EntryPoint.Replay);
        }

        public void LoadNextLevel()
        {
            var nextLevel = _currentLevelIndex + 1;
            _playSceneController?.GotoInGame(nextLevel);
        }

        private void Awake()
        {
            _playSceneController = GetComponent<PlaySceneController>() ?? FindFirstObjectByType<PlaySceneController>();
        }

        private void Start()
        {
            _eventBus.Subscribe<GameWonEvent>(HandleGameWonEvent);
            _eventBus.Subscribe<GameLostEvent>(HandleGameLostEvent);
            _eventBus.Subscribe<GameRetryEvent>(HandleGameRetryEvent);
        }
        
        private void OnDestroy()
        {
            _eventBus.Unsubscribe<GameWonEvent>(HandleGameWonEvent);
            _eventBus.Unsubscribe<GameLostEvent>(HandleGameLostEvent);
            _eventBus.Unsubscribe<GameRetryEvent>(HandleGameRetryEvent);
        }

        private void HandleGameRetryEvent(GameRetryEvent evt)
        {
            RetryLevel();
        }
        
        private void HandleGameWonEvent(GameWonEvent evt)
        {
            _levelTrackerManager?.OnLevelComplete(_currentLevelIndex, LevelLoader.LoadLevelType(_currentLevelIndex));
            _gameAudio.StopMusic();
            
            if (_currentLevelIndex < GameConfigAdapter.QuickSpamLevel)
            {
                quickSpamWinSequenceController.StartSequence();
                return;
            }
            
            if (winSequenceController != null)
            {
                winSequenceController.StartSequence();
            }
            else
            {
                ShowWinPopup();
            }
        }

        public void ShowWinPopup()
        {
            if (_currentLevelIndex < GameConfigAdapter.QuickSpamLevel)
            {
                int nextLevel = _currentLevelIndex + 1;
                // Cổng phải xong trước Play(): slide tính framing camera từ kích thước board của
                // level kế, phải cùng nguồn dữ liệu với board dựng sau đó.
                StartCoroutine(LevelLoader.EnsureReady(nextLevel, () =>
                {
                    if (slideController != null)
                    {
                        slideController.Play(nextLevel, LoadNextLevel);
                    }
                    else
                    {
                        LoadNextLevel();
                    }
                }));
                return;
            }
            _gameAudio.Play(SfxId.Win);
            _gamePopup.Get<NewWinPopup>()?.Setup(_currentLevelIndex, LevelLoader.LoadLevelType(_currentLevelIndex).ToDifficulty());
            _gamePopup.Show<NewWinPopup>();
        }
        
        private void HandleGameLostEvent(GameLostEvent evt)
        {
            StartCoroutine(CoShowLoseGamePopup(evt));
        }

        private IEnumerator CoShowLoseGamePopup(GameLostEvent evt)
        {
            yield return new WaitForSeconds(1f);
            _gamePopup.Get<NoMovesPopup>()?.Init(evt.ReasonIds);

            _gamePopup.Show<NoMovesPopup>();
        }
    }
}