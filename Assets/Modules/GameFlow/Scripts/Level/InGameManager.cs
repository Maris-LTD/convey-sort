using System;
using System.Collections;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.Serialization;

namespace Games.Modules.GameFlow
{
    public class InGameManager : MonoBehaviour, IGameNavigationService, IEjectable
    {
        [Inject] readonly IGamePopup _gamePopup;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameplayHost _host;
        [Inject] private readonly ILevelSession _levelSession;

        private int _currentLevelIndex;
        private PlaySceneController _playSceneController;
        private IDisposable _resultSubscription;
        [SerializeField] private WinSequenceController winSequenceController;
        [SerializeField] private WinSequenceController quickSpamWinSequenceController;
        [FormerlySerializedAs("slideController")]
        [SerializeField] private MonoBehaviour nextLevelTransition;

        private ILevelTransition NextLevelTransition => nextLevelTransition as ILevelTransition;

        public void Register(IScope scope)
        {
            scope.Register<IGameNavigationService>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGameNavigationService>();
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
            _host.NotifyPlayerAt(levelIndex);
            _host.OnLevelStarted(levelIndex, entry);
        }

        public void QuitToHome()
        {
            _host.OnLevelQuit(_currentLevelIndex);
            _playSceneController?.GotoHome();
        }

        public void RetryLevel()
        {
            StartLevel(_currentLevelIndex, GameFlowAnalytics.EntryReplay);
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
            _resultSubscription = _host.SubscribeLevelResults(HandleGameWon, HandleGameLost, HandleGameRetry);
        }

        private void OnDestroy()
        {
            _resultSubscription?.Dispose();
            _resultSubscription = null;
        }

        private void HandleGameRetry()
        {
            RetryLevel();
        }

        private void HandleGameWon()
        {
            _host.OnLevelWon(_currentLevelIndex);
            _gameAudio.StopMusic();

            if (_currentLevelIndex < _host.QuickSpamLevel)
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
            if (_currentLevelIndex < _host.QuickSpamLevel)
            {
                int nextLevel = _currentLevelIndex + 1;
                // Cổng phải xong trước Play(): slide tính framing camera từ kích thước board của
                // level kế, phải cùng nguồn dữ liệu với board dựng sau đó.
                StartCoroutine(_host.EnsureLevelReady(nextLevel, () =>
                {
                    ILevelTransition transition = NextLevelTransition;
                    if (transition != null)
                    {
                        transition.Play(nextLevel, LoadNextLevel);
                    }
                    else
                    {
                        LoadNextLevel();
                    }
                }));
                return;
            }
            _gameAudio.PlaySfx(GameFlowSfx.Win);
            _gamePopup.Get<NewWinPopup>()?.Setup(_currentLevelIndex, _levelSession.GetDifficulty(_currentLevelIndex));
            _gamePopup.Show<NewWinPopup>();
        }

        private void HandleGameLost(List<string> reasonIds)
        {
            StartCoroutine(CoShowLoseGamePopup(reasonIds));
        }

        private IEnumerator CoShowLoseGamePopup(List<string> reasonIds)
        {
            yield return new WaitForSeconds(1f);
            _gamePopup.Get<NoMovesPopup>()?.Init(reasonIds);

            _gamePopup.Show<NoMovesPopup>();
        }
    }
}