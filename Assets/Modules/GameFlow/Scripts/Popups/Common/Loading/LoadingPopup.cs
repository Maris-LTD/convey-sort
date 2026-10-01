using System;
using System.Collections;
using DG.Tweening;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Sequence = DG.Tweening.Sequence;

namespace Games.Modules.GameFlow
{
    [PopupPath("GameFlow/Popups/LoadingPopup")]
    public class LoadingPopup : PopupBase
    {
        [SerializeField] private Image maskImage;
        [SerializeField] private CanvasGroup loadingCanvasGroup;
        [SerializeField] private GameObject logo;
        [SerializeField] private Slider progressBar;
        [SerializeField] private TextMeshProUGUI loadingText;

        [Header("Soft circle cutout")]
        [Tooltip("Graphics that get the feathered circular hole punched out of them. " +
                 "They must share the UI/SoftCircleCutout material.")]
        [SerializeField] private Image[] cutoutTargets;
        [Tooltip("Width of the fade at the circle edge, in canvas units.")]
        [SerializeField] private float cutoutFeather = 180f;

        private static readonly int CutoutCenterId = Shader.PropertyToID("_CutoutCenter");
        private static readonly int CutoutRadiusId = Shader.PropertyToID("_CutoutRadius");
        private static readonly int CutoutFeatherId = Shader.PropertyToID("_CutoutFeather");

        private Material _cutoutMaterial;
        private Canvas _rootCanvas;
        private readonly Vector3[] _maskCorners = new Vector3[4];

        private Sequence _showSequence;
        private Sequence _hideSequence;
        private Tween _progressTween;
        private bool _isManualLoading;

        private bool _isForceShow;
        private bool _isAnimationSkipped;
        private Action _onShowComplete;

        public static bool SkipShowAnimation { get; set; }

        protected override void Awake()
        {
            foreach (var button in closeButtons)
            {
                button.onClick.AddListener(Hide);
            }
            SetupCutout();
            Init();
        }

        private void OnDestroy()
        {
            if (_cutoutMaterial != null)
            {
                Destroy(_cutoutMaterial);
                _cutoutMaterial = null;
            }
        }

        // The cutout radius is animated per frame, so the prefab's shared material is
        // instanced once and reused by every target (one SetFloat drives them all).
        private void SetupCutout()
        {
            if (cutoutTargets == null || cutoutTargets.Length == 0) return;

            Material source = null;
            foreach (var target in cutoutTargets)
            {
                if (target == null) continue;
                source = target.material;
                if (source != null) break;
            }
            if (source == null) return;

            _cutoutMaterial = new Material(source);
            foreach (var target in cutoutTargets)
            {
                if (target != null) target.material = _cutoutMaterial;
            }
        }

        private void LateUpdate()
        {
            UpdateCutout();
        }

        private void UpdateCutout()
        {
            if (_cutoutMaterial == null || maskImage == null) return;

            if (_rootCanvas == null)
            {
                var canvas = GetComponentInParent<Canvas>(true);
                if (canvas == null) return;
                _rootCanvas = canvas.rootCanvas;
            }

            var uiCamera = _rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : _rootCanvas.worldCamera;

            // Screen space keeps the hole circular no matter what the graphics' own
            // rects look like, and matches what the shader compares against.
            maskImage.rectTransform.GetWorldCorners(_maskCorners);
            Vector2 bottomLeft = RectTransformUtility.WorldToScreenPoint(uiCamera, _maskCorners[0]);
            Vector2 topRight = RectTransformUtility.WorldToScreenPoint(uiCamera, _maskCorners[2]);

            float radius = Mathf.Abs(topRight.x - bottomLeft.x) * 0.5f;
            // Never let the fade reach past the centre, otherwise the hole stays
            // slightly transparent even when it should be fully closed.
            float feather = Mathf.Clamp(cutoutFeather * _rootCanvas.scaleFactor, 1f, Mathf.Max(1f, radius));

            _cutoutMaterial.SetVector(CutoutCenterId, (bottomLeft + topRight) * 0.5f);
            _cutoutMaterial.SetFloat(CutoutRadiusId, radius);
            _cutoutMaterial.SetFloat(CutoutFeatherId, feather);
        }

        public override void Show()
        {
            if (IsShowing) return;
            if (_isForceShow || SkipShowAnimation)
            {
                SkipShowAnimation = false;
                ForceShow();
                return;
            }
            ShowAnimation();
        }

        public override void Hide()
        {
            HideAnimation();
        }

        private void ShowAnimation()
        {
            _showSequence?.Kill();
            _showSequence = DOTween.Sequence();

            bgCanvasGroup.alpha = 0;
            maskImage.rectTransform.sizeDelta = new Vector2(3000, 3000);
            loadingCanvasGroup.alpha = 0;
            loadingCanvasGroup.transform.localScale = Vector3.zero;
            logo.transform.localScale = Vector3.zero;
            
            UpdateProgress(0f);
            
            this.gameObject.SetActive(true);
            IsShowing = true;
            _isAnimationSkipped = false;
            UpdateCutout();
            
            _showSequence.Append(bgCanvasGroup.DOFade(1, 0.2f));
            _showSequence.Insert(0, maskImage.rectTransform.DOSizeDelta(Vector2.zero, 0.7f).SetEase(Ease.Linear));
            _showSequence.Insert(0.5f, logo.transform.DOScale(1, 0.3f).SetEase(Ease.OutBack));
            _showSequence.Insert(0.7f, loadingCanvasGroup.DOFade(1, 0.5f));
            _showSequence.Insert(0.7f, loadingCanvasGroup.transform.DOScale(1, 0.5f).SetEase(Ease.OutBack));

            _showSequence.OnComplete(() =>
            {
                _onShowComplete?.Invoke();
                _onShowComplete = null;
                if (!_isManualLoading)
                {
                    DOVirtual.DelayedCall(0.5f, HideAnimation).SetTarget(this);
                }
            });
        }

        private void ForceShow()
        {
            _hideSequence?.Kill();
            _showSequence?.Kill();

            maskImage.rectTransform.sizeDelta = Vector2.zero;
            loadingCanvasGroup.alpha = 1;
            bgCanvasGroup.alpha = 1;
            loadingCanvasGroup.transform.localScale = Vector3.one;
            logo.transform.localScale = Vector3.one;
            
            gameObject.SetActive(true);
            IsShowing = true;
            _isAnimationSkipped = true;
            UpdateCutout();
        }

        private void HideAnimation()
        {
            IsShowing = false;
            
            _progressTween?.Kill();
            _showSequence?.Kill();
            _hideSequence?.Kill();
            _hideSequence = DOTween.Sequence();
            
            _hideSequence.Append(loadingCanvasGroup.DOFade(0, 0.3f));
            _hideSequence.Insert(0, loadingCanvasGroup.transform.DOScale(0, 0.3f).SetEase(Ease.InBack));
            _hideSequence.Insert(0.3f, maskImage.rectTransform.DOSizeDelta(new Vector2(3000, 3000), 0.7f).SetEase(Ease.Linear));
            _hideSequence.Insert(0.9f,bgCanvasGroup.DOFade(0, 0.1f));

            _hideSequence.OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }

        private void UpdateProgress(float progress)
        {
            if (progressBar != null)
            {
                progressBar.value = progress;
            }
            if (loadingText != null)
            {
                loadingText.text = $"Loading... {Mathf.RoundToInt(progress * 100)}%";
            }
        }

        public void TweenProgress(float targetProgress, float duration, Action onComplete = null)
        {
            _progressTween?.Kill();
            float currentProgress = progressBar != null ? progressBar.value : 0f;
            _progressTween = DOTween.To(() => currentProgress, UpdateProgress, targetProgress, duration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => onComplete?.Invoke());
        }

        public void SetOnShowComplete(Action onComplete)
        {
            _onShowComplete = onComplete;
        }

        public void StartManualLoading(bool forceShow = false)
        {
            _isManualLoading = true;
            _isForceShow = forceShow;
            if (!IsShowing)
            {
                if (forceShow)
                {
                    ForceShow();
                    return;
                }
                Show();
            }
            else
            {
                UpdateProgress(0f);
            }
        }

        public void FinishManualLoading(Action onComplete = null)
        {
            StartCoroutine(CoFinishManualLoading(onComplete));
        }

        private IEnumerator CoFinishManualLoading(Action onComplete)
        {
            UpdateProgress(1f);
            yield return new WaitForSeconds(0.3f);
            onComplete?.Invoke();
            _isManualLoading = false;
            Hide();
        }

        public void LoadScene(string sceneName, Action onComplete = null, bool isForceShow = false)
        {
            StartManualLoading(isForceShow);
            StartCoroutine(CoLoadScene(sceneName, onComplete));
        }


        private IEnumerator CoLoadScene(string sceneName, Action onComplete)
        {
            // Wait for show animation sequence to play first
            if (!_isAnimationSkipped)
            {
                yield return new WaitForSeconds(1.2f);
            }

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            if (op != null)
            {
                op.allowSceneActivation = false;

                while (op.progress < 0.9f)
                {
                    float progress = Mathf.Clamp01(op.progress / 0.9f);
                    UpdateProgress(progress);
                    yield return null;
                }

                // Smoothly complete the last 10%
                float currentProgress = progressBar != null ? progressBar.value : 0.9f;
                while (currentProgress < 1f)
                {
                    currentProgress += Time.deltaTime * 2f;
                    UpdateProgress(Mathf.Min(currentProgress, 1f));
                    yield return null;
                }

                op.allowSceneActivation = true;
                while (!op.isDone)
                {
                    yield return null;
                }
            }

            yield return new WaitForSeconds(0.2f);
            FinishManualLoading(onComplete);
        }
    }
}
