using System;
using BallSort.Gameplay.Events;
using DG.Tweening;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    [PopupPath("UI/Popups/AddSlotPreUse")]
    public class AddSlotBoosterPreUI : BoosterPreUseUI
    {
        [SerializeField] private Image mainIcon;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text desText;
        [SerializeField] private CanvasGroup background;
        [SerializeField] private RectTransform maskRect;
        
        [Header("Animation Configs - Show")] [SerializeField]
        private AnimationCurve showMainIconCurve;

        [SerializeField] private AnimationCurve showTitleTextCurve;
        [SerializeField] private AnimationCurve showDesTextCurve;
        [SerializeField] private AnimationCurve showUseButtonCurve;
        [SerializeField] private AnimationCurve showCancelButtonCurve;

        [SerializeField] private float showMainIconDuration;
        [SerializeField] private float showTitleTextDuration;
        [SerializeField] private float showDesTextDuration;
        [SerializeField] private float showUseButtonDuration;
        [SerializeField] private float showCancelButtonDuration;

        [Header("Animation Configs - Hide")] [SerializeField]
        private AnimationCurve hideMainIconCurve;

        [SerializeField] private AnimationCurve hideTitleTextCurve;
        [SerializeField] private AnimationCurve hideDesTextCurve;
        [SerializeField] private AnimationCurve hideUseButtonCurve;
        [SerializeField] private AnimationCurve hideCancelButtonCurve;

        [SerializeField] private float hideMainIconDuration;
        [SerializeField] private float hideTitleTextDuration;
        [SerializeField] private float hideDesTextDuration;
        [SerializeField] private float hideUseButtonDuration;
        [SerializeField] private float hideCancelButtonDuration;


        private Sequence _showSeq;
        private Sequence _hideSeq;

        private Vector3 _titleTargetPos;
        private Vector3 _desTargetPos;
        private bool _hasInitPositions;

        private Canvas _canvas;
        
        [Inject] private readonly IRequestBus _requestBus;
        [Inject] private readonly IEventBus _eventBus;

        protected override void Awake()
        {
            base.Awake();
            _canvas = GetComponentInParent<Canvas>();
        }

        private void InitPositions()
        {
            if (_hasInitPositions) return;
            _titleTargetPos = titleText.transform.localPosition;
            _desTargetPos = desText.transform.localPosition;
            _hasInitPositions = true;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _showSeq?.Kill();
            _hideSeq?.Kill();
        }

        public override void Show(bool isFreeUse, Action onCancel, Action onUse = null)
        {
            cancelButton.gameObject.SetActive(!isFreeUse);
            _eventBus.Publish<FocusObjectEvent>( new (){objType = "LightView"});

            AnimationShow(isFreeUse, onUse != null).OnComplete(() =>
            {
                base.Show(isFreeUse, onCancel, onUse);
                useButton.interactable = true;
                cancelButton.interactable = true;
            });
        }

        public override void Hide(Action onHideComplete = null)
        {
            _eventBus.Publish<FocusObjectEvent>( new (){objType = "UnFocus"});

            AnimationHide()?.OnComplete(() => base.Hide(onHideComplete));
        }

        private Tween AnimationShow(bool isFreeUse, bool shouldShowUseButton)
        {
            InitPositions();
            RepositionMask();

            mainIcon.transform.localScale = Vector3.zero;
            titleText.transform.localPosition = _titleTargetPos - Vector3.right * 200;
            titleText.alpha = 0;

            desText.transform.localPosition = _desTargetPos - Vector3.right * 200;
            desText.alpha = 0;

            background.alpha = 0;

            if (shouldShowUseButton)
            {
                useButton.transform.localScale = Vector3.zero;
            }

            if (!isFreeUse)
            {
                cancelButton.transform.localScale = Vector3.zero;
            }

            cancelButton.interactable = false;
            useButton.interactable = false;

            gameObject.SetActive(true);

            _showSeq?.Kill();
            _showSeq = DOTween.Sequence();

            _showSeq.Insert(0, background.DOFade(1, 0.2f));
            _showSeq.Insert(0.2f,
                mainIcon.transform.DOScale(Vector3.one, showMainIconDuration).SetEase(showMainIconCurve));
            _showSeq.Insert(0.4f,
                titleText.transform.DOLocalMove(_titleTargetPos, showTitleTextDuration).SetEase(showTitleTextCurve));
            _showSeq.Insert(0.4f, titleText.DOFade(1, showTitleTextDuration).SetEase(showTitleTextCurve));
            _showSeq.Insert(0.4f,
                desText.transform.DOLocalMove(_desTargetPos, showDesTextDuration).SetEase(showDesTextCurve));
            _showSeq.Insert(0.4f, desText.DOFade(1, showDesTextDuration).SetEase(showDesTextCurve));

            if (shouldShowUseButton)
            {
                _showSeq.Insert(0.4f,
                    useButton.transform.DOScale(Vector3.one, showUseButtonDuration).SetEase(showUseButtonCurve));
                if (!isFreeUse)
                {
                    _showSeq.Insert(0.5f,
                        cancelButton.transform.DOScale(Vector3.one, showCancelButtonDuration)
                            .SetEase(showCancelButtonCurve));
                }
            }
            else
            {
                if (!isFreeUse)
                {
                    _showSeq.Insert(0.4f,
                        cancelButton.transform.DOScale(Vector3.one, showUseButtonDuration).SetEase(showUseButtonCurve));
                }
            }

            return _showSeq;
        }

        private Tween AnimationHide()
        {
            InitPositions();

            _hideSeq?.Kill();
            _hideSeq = DOTween.Sequence();

            useButton.interactable = false;
            cancelButton.interactable = false;

            float mainIconEnd = showMainIconDuration;
            float titleTextEnd = 0.2f + showTitleTextDuration;
            float desTextEnd = 0.2f + showDesTextDuration;
            float useButtonEnd = useButton.gameObject.activeSelf ? 0.2f + showUseButtonDuration : 0f;
            float cancelButtonEnd = useButton.gameObject.activeSelf
                ? 0.3f + showCancelButtonDuration
                : 0.2f + showUseButtonDuration;

            float tMax = Mathf.Max(mainIconEnd, titleTextEnd, desTextEnd, useButtonEnd, cancelButtonEnd);

            // Hide Main Icon
            _hideSeq.Insert(tMax - mainIconEnd,
                mainIcon.transform.DOScale(Vector3.zero, hideMainIconDuration).SetEase(hideMainIconCurve));

            // Hide Title Text
            _hideSeq.Insert(tMax - titleTextEnd,
                titleText.transform.DOLocalMove(_titleTargetPos - Vector3.right * 200, hideTitleTextDuration)
                    .SetEase(hideTitleTextCurve));
            _hideSeq.Insert(tMax - titleTextEnd,
                titleText.DOFade(0, hideTitleTextDuration).SetEase(hideTitleTextCurve));

            // Hide Description Text
            _hideSeq.Insert(tMax - desTextEnd,
                desText.transform.DOLocalMove(_desTargetPos - Vector3.right * 200, hideDesTextDuration)
                    .SetEase(hideDesTextCurve));
            _hideSeq.Insert(tMax - desTextEnd, desText.DOFade(0, hideDesTextDuration).SetEase(hideDesTextCurve));

            // Hide Use and Cancel Buttons
            if (useButton.gameObject.activeSelf)
            {
                _hideSeq.Insert(tMax - useButtonEnd,
                    useButton.transform.DOScale(Vector3.zero, hideUseButtonDuration).SetEase(hideUseButtonCurve));
                _hideSeq.Insert(tMax - cancelButtonEnd,
                    cancelButton.transform.DOScale(Vector3.zero, hideCancelButtonDuration)
                        .SetEase(hideCancelButtonCurve));
            }
            else
            {
                _hideSeq.Insert(tMax - cancelButtonEnd,
                    cancelButton.transform.DOScale(Vector3.zero, hideUseButtonDuration).SetEase(hideUseButtonCurve));
            }
            
            _hideSeq.Insert(tMax, background.DOFade(0, 0.2f));

            return _hideSeq;
        }

        private void RepositionMask()
        {
            if (_canvas == null)
            {
                _canvas = GetComponentInParent<Canvas>();
            }
            if (maskRect == null || _canvas == null) return;

            if (_requestBus.TryRequest<GetLightViewPositionRequest, Vector3>(new GetLightViewPositionRequest(), out var lightPos))
            {
                Camera worldCam = Camera.main;
                if (worldCam == null) worldCam = _canvas.worldCamera;
                if (worldCam == null) return;

                Vector2 screenPos = worldCam.WorldToScreenPoint(lightPos);
                RectTransform parentRect = maskRect.parent as RectTransform;

                if (parentRect != null)
                {
                    Camera uiCam = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;
                    if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPos, uiCam, out Vector2 localPoint))
                    {
                        maskRect.anchoredPosition = localPoint;
                    }
                }
                else
                {
                    Debug.Log("Cannot Get parent rect");
                }
            }
            else
            {
                Debug.Log("Cannot Get position");
            }
            
        }
    }
}