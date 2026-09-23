using BallSort;
using BallSort.GameData;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace MNV.WarningPopup
{
    [PopupPath("UI/Popups/WarningPopup")]
    public class WarningPopup : PopupBase
    {
        [SerializeField] private CanvasGroup contentCanvasGroup;
        [SerializeField] private GameObject hardPart;
        [SerializeField] private GameObject superHardPart;
        [SerializeField] private float startDelay = 0.5f;
        [SerializeField] private float fadeDuration = 0.2f;
        [SerializeField] private float displayDuration = 2f;

        [Tooltip("Phát tiếng sớm hơn hình bao nhiêu giây. Tăng lên nếu clip có đoạn lặng ở đầu " +
                 "khiến tiếng nghe trễ hơn lúc popup hiện ra. 0 = đúng frame bắt đầu fade.")]
        [SerializeField] private float sfxLeadTime = 0f;

        [Inject] private readonly IGameAudio _gameAudio;
        private Sequence _sequence;

        public void Setup(LevelType levelType)
        {
            hardPart.SetActive(levelType == LevelType.Hard);
            superHardPart.SetActive(levelType == LevelType.SuperHard);
        }

        // Hard và SuperHard đang dùng chung một tiếng. Muốn tách thì thêm SfxId.SuperHardLevel
        // (đặt Ở CUỐI enum để không xô lệch clip đã gán trong SfxDatabase) rồi chọn theo
        // superHardPart.activeSelf tại đây.
        private void PlayAppearSfx()
        {
            _gameAudio?.Play(SfxId.HardLevel);
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;
            gameObject.SetActive(true);
            Refresh();

            _sequence?.Kill();

            content.localScale = Vector3.one;
            bgCanvasGroup.alpha = 0f;
            if (contentCanvasGroup != null)
                contentCanvasGroup.alpha = 0f;

            _sequence = DOTween.Sequence();
            _sequence.AppendInterval(startDelay);
            _sequence.Append(bgCanvasGroup.DOFade(1f, fadeDuration));
            if (contentCanvasGroup != null)
                _sequence.Join(contentCanvasGroup.DOFade(1f, fadeDuration));

            _sequence.AppendInterval(displayDuration);

            // Tiếng nằm TRONG sequence nên bám đúng timeline của hình: mốc fade bắt đầu ở
            // t = startDelay. Gọi _gameAudio.Play() thẳng ở đầu Show() thì tiếng đi trước hình đúng
            // bằng startDelay (0.5s) và cứ chỉnh startDelay là lệch lại.
            _sequence.InsertCallback(Mathf.Max(0f, startDelay - sfxLeadTime), PlayAppearSfx);

            _sequence.OnComplete(Hide);
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;
            _sequence?.Kill();

            _sequence = DOTween.Sequence();
            _sequence.Join(bgCanvasGroup.DOFade(0f, fadeDuration));
            if (contentCanvasGroup != null)
                _sequence.Join(contentCanvasGroup.DOFade(0f, fadeDuration));

            _sequence.OnComplete(() =>
            {
                gameObject.SetActive(false);
                if (_invokeCallbackOnHide)
                {
                    _onHideComplete?.Invoke();
                    _invokeCallbackOnHide = false;
                }
                _onHideComplete = null;
            });
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
        }
    }
}
