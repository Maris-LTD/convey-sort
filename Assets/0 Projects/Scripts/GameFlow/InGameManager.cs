using System.Collections;
using BallSort.Adapter;
using BallSort.GameData;
using BallSort.GameFlow.LevelTransition;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;

namespace BallSort.GameFlow
{
    public class InGameManager : MonoBehaviour, IGameNavigationService, IEjectable
    {
        [Inject] readonly IGamePopup _gamePopup;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameAudio _gameAudio;
        
        private int _currentLevelIndex;
        private MNV.LosePopup _losePopupInstance;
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

        public void StartLevel(int levelIndex)
        {
            _currentLevelIndex = levelIndex;
            _eventBus.Publish(new PlayLevelEvent { LevelIndex = levelIndex });
            _levelTrackerManager.OnLevelStart(levelIndex, LevelLoader.LoadLevelType(_currentLevelIndex));
            _gameAudio.PlayLvMusic(LevelLoader.LoadLevelType(_currentLevelIndex));
        }

        public void QuitToHome()
        {
            _playSceneController?.GotoHome();
        }

        public void RetryLevel()
        {
            StartLevel(_currentLevelIndex);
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
                // Cổng phải chạy TRƯỚC Play(): slide tính framing camera từ kích thước board của level
                // kế ngay lúc bắt đầu, nên level đó phải sẵn sàng từ trước — nếu để nó tải giữa chừng
                // thì slide tính trên bundled còn board dựng bằng platform, hai kích thước khác nhau.
                // Nhờ prefetch thì đây gần như luôn là cache hit → chạy hết trong cùng frame.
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

            _gamePopup.Get<MNV.WinPopup.NewWinPopup>()?.Setup(_currentLevelIndex, LevelLoader.LoadLevelType(_currentLevelIndex));
            _gamePopup.Show<MNV.WinPopup.NewWinPopup>();
        }
        
        private void HandleGameLostEvent(GameLostEvent evt)
        {
            StartCoroutine(CoShowLoseGamePopup(evt));
        }

        private IEnumerator CoShowLoseGamePopup(GameLostEvent evt)
        {
            yield return new WaitForSeconds(0.5f);
            _gamePopup.Get<MNV.NoMovesPopup>()?.Init(evt.ReasonIds);

            _gamePopup.Show<MNV.NoMovesPopup>();
        }
    }
}