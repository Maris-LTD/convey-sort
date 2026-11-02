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
        // Đổi mỗi khi lượt đang chơi có kết quả (thắng/thua), người chơi thoát level, hay một lượt mới bắt đầu. Lần chơi
        // lại chờ cổng xong mà số này đã đổi thì không còn là lần người chơi đã bấm — xem RetryLevel.
        private int _attempt;
        // _attempt của lượt đang có một lần chơi lại nằm trong cổng _host.EnsureLevelReady; -1 = không có. Không cần xoá
        // khi coroutine cổng chết theo object (về Home): lượt kế tiếp nào cũng đi qua StartLevel, tức _attempt đã khác.
        private int _retryingAttempt = -1;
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
            _attempt++;
            // KHÔNG phải chỗ neo prefetch chính: Home, slide, nhảy level và chơi lại đều đi qua cổng
            // EnsureLevelReady, mà cổng đã gọi SetPlayerPosition trước rồi — đừng đọc dòng này thành "bỏ
            // cổng đi vẫn còn prefetch". Nó chỉ giữ cho StartLevel tự đủ ở chỗ không có cổng:
            // ToggleInGame (public — đường vào màn mới có thể quên gate) và level test của MapTool.
            // Gọi lặp cùng position là vô hại: SetPlayerPosition chỉ set ambient + kick prefetch,
            // không bắn analytics event, và BlobStore single-flight theo hash nên không tải đôi.
            _host.NotifyPlayerAt(levelIndex);
            _host.OnLevelStarted(levelIndex, entry);
        }

        public void QuitToHome()
        {
            _attempt++;
            _host.OnLevelQuit(_currentLevelIndex);
            _playSceneController?.GotoHome();
        }

        public void RetryLevel()
        {
            // Level test từ MapTool/preview đã cầm sẵn LevelData — không qua cổng, vào thẳng như GotoInGame.
            if (_host.HasPendingTestLevel)
            {
                StartLevel(_currentLevelIndex, GameFlowAnalytics.EntryReplay);
                return;
            }

            // Chơi lại là một lượt MỚI nên qua cổng như mọi đường vào màn: cổng phân giải lại nội dung từ đầu, nên lượt
            // này nhận bản level publish giữa phiên và nội dung Console chọn lại cho chính level này — không qua cổng là
            // chơi lại đúng bản đã chốt của lượt trước. Cache hit thì cổng xong trong cùng frame, y luồng cũ.
            // Cổng chờ được nên Retry có thể tới lần hai (bấm đúp) trước khi lượt kia bắt đầu: chặn cổng thứ hai cho CÙNG
            // một lượt — cổng gọi sau mới được chốt nội dung, nên callback của cổng trước mà dựng board là dựng từ bản
            // chưa chốt. Lần chờ của một lượt đã qua thì không chặn: lần bấm mới là của lượt mới.
            if (_retryingAttempt == _attempt) return;

            int attempt = _retryingAttempt = _attempt;
            int levelIndex = _currentLevelIndex;
            StartCoroutine(_host.EnsureLevelReady(levelIndex, () =>
            {
                if (_retryingAttempt == attempt) _retryingAttempt = -1;

                // Cổng chờ mạng thì giữa chừng lượt cũ có thể đã có kết quả (board cũ vẫn chơi được tới lúc cổng xong)
                // hay người chơi đã rời level — lần chơi lại đó không còn ai đợi.
                if (attempt != _attempt) return;

                StartLevel(levelIndex, GameFlowAnalytics.EntryReplay);
            }));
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
            _attempt++;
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
            _attempt++;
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