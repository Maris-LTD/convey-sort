using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Core.Ui
{
    public abstract class PopupBase : MonoBehaviour
    {
        [SerializeField] protected CanvasGroup bgCanvasGroup;
        [SerializeField] protected RectTransform content;
        [SerializeField] protected Button[] closeButtons;
        [SerializeField] protected int alphaPanel = 250;

        public bool IsShowing { get; protected set; }
        
        public bool IsVisible => IsShowing || gameObject.activeSelf;

        protected System.Action _onHideComplete;
        protected bool _invokeCallbackOnHide;

        [Inject] private readonly IUiAnalytics _uiAnalytics;

        protected virtual void Awake()
        {
            foreach (var button in closeButtons)
            {
                // Một hook ở đây phủ nút close của MỌI popup — screen_name đi kèm ui_click đã cho
                // biết đóng popup nào, nên không cần hook riêng từng chỗ.
                button.onClick.AddListener(OnCloseButtonClicked);
            }

            var bg = bgCanvasGroup.GetComponent<Image>();
            bg.color = new Color(bg.color.r, bg.color.g, bg.color.b, alphaPanel / 255f);
            Init();
        }

        private void OnCloseButtonClicked()
        {
            _uiAnalytics?.Click(UiElement.Close);
            Hide();
        }

        public virtual void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;

            gameObject.SetActive(true);

            // Refresh (pager/layout đo vị trí world) phải chạy ở scale cuối, nếu không
            // scale=0 còn sót từ lần Hide trước làm phép đo collapse -> pager hỏng.
            content.localScale = Vector3.one;
            Refresh();

            content.localScale = Vector3.zero;

            Sequence seq = DOTween.Sequence();

            seq.Join(bgCanvasGroup.DOFade(1f, 0.15f));

            seq.Join(
                content.DOScale(1f, 0.28f)
                    .SetEase(Ease.OutBack, 1.8f)
            );
        }

        public virtual void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;

            bgCanvasGroup.DOKill();
            content.DOKill();

            Sequence seq = DOTween.Sequence();

            seq.Join(
                bgCanvasGroup.DOFade(0f, 0.15f)
            );

            seq.Join(
                content.DOScale(0f, 0.18f)
                    .SetEase(Ease.InBack)
            );

            seq.OnComplete(() =>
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

        public virtual void SetOnHideComplete(System.Action callback)
        {
            _onHideComplete = callback;
        }

        protected virtual void HideAndInvokeCallback()
        {
            _invokeCallbackOnHide = true;
            Hide();
        }

        public virtual void Init()
        {
            // Override in derived classes to initialize content when created
        }

        public virtual void Refresh()
        {
            // Override in derived classes to refresh content when shown
        }
    }
}