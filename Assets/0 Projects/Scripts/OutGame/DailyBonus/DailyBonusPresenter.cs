using System.Collections;
using BallSort.OutGame;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    public class DailyBonusPresenter
    {
        /// <summary>
        /// Quá thời gian này mà layer popup vẫn chưa sạch (user đang mở shop/setting...)
        /// thì bỏ qua lượt show, để không khoá luôn HomePage entry sequence.
        /// Daily bonus chưa bị mark claim nên lần vào Home sau sẽ show lại.
        /// </summary>
        private const float PopupLayerTimeout = 30f;

        private readonly DailyBonusService _service;

        [Inject] private readonly IGamePopup _gamePopup;

        private bool _isShowing;

        public DailyBonusPresenter(DailyBonusService service)
        {
            _service = service;
        }

        public IEnumerator CheckAndShow()
        {
            // 2 EntrySequence chạy song song (HomePage.ShowSceneEntry gọi lại lúc page chưa tắt)
            // thì lần Setup() sau ghi đè _result -> user mở ra quà A nhưng nhận quà B.
            if (_isShowing)
                yield break;

            _isShowing = true;
            try
            {
                DailyBonusResult result = _service.TryBuild();
                if (result == null)
                    yield break;

                // Popup khác có thể vẫn đang mở (user tự bấm shop/setting) hoặc mới gọi Hide()
                // và còn đang chạy tween đóng. Show ngay lúc đó là đè lên nó (PopupManager.Show
                // luôn SetAsLastSibling). Đợi layer popup sạch rồi mới show.
                float deadline = Time.unscaledTime + PopupLayerTimeout;
                while (_gamePopup != null && _gamePopup.IsAnyVisible())
                {
                    if (Time.unscaledTime >= deadline)
                    {
                        Debug.LogWarning("[DailyBonus] Popup khác chiếm layer quá lâu → bỏ qua lượt show này.");
                        yield break;
                    }

                    yield return null;
                }

                var popup = _gamePopup?.Get<DailyBonusPopup>();
                if (popup == null)
                    yield break;

                popup.Setup(result, () => _service.Claim((result)));

                _gamePopup.Show<DailyBonusPopup>();

                yield return null;

                // Chờ cả tween đóng, tránh step tiếp theo của entry sequence show đè lên.
                yield return new WaitUntil(() => _gamePopup == null || !_gamePopup.IsVisible<DailyBonusPopup>());
            }
            finally
            {
                _isShowing = false;
            }
        }
    }
}