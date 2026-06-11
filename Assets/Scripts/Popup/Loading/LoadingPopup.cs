using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Sequence = DG.Tweening.Sequence;

namespace MNV
{
    [PopupPath("UI/Popups/LoadingPopup")]
    public class LoadingPopup : PopupBase
    {
        [SerializeField] private Image maskImage;
        [SerializeField] private CanvasGroup loadingCanvasGroup;
        [SerializeField] private Slider progressBar;
        [SerializeField] private TextMeshProUGUI loadingText;
        
        private Sequence _showSequence;
        private Sequence _hideSequence;
        private Tween _progressTween;
        private bool _isManualLoading;
        
        private bool _isForceShow;
        private bool _isAnimationSkipped;

        public static bool SkipShowAnimation { get; set; } = false;

        protected override void Awake()
        {
            foreach (var button in closeButtons)
            {
                button.onClick.AddListener(Hide);
            }
            Init();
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
            
            UpdateProgress(0f);
            
            this.gameObject.SetActive(true);
            IsShowing = true;
            _isAnimationSkipped = false;
            
            _showSequence.Append(bgCanvasGroup.DOFade(1, 0.2f));
            _showSequence.Insert(0, maskImage.rectTransform.DOSizeDelta(Vector2.zero, 0.7f).SetEase(Ease.Linear));
            _showSequence.Insert(0.7f, loadingCanvasGroup.DOFade(1, 0.5f));
            _showSequence.Insert(0.7f, loadingCanvasGroup.transform.DOScale(1, 0.5f).SetEase(Ease.OutBack));

            _showSequence.OnComplete(() =>
            {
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
            
            gameObject.SetActive(true);
            IsShowing = true;
            _isAnimationSkipped = true;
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

        public void UpdateProgress(float progress)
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
            _progressTween = DOTween.To(() => currentProgress, x => UpdateProgress(x), targetProgress, duration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => onComplete?.Invoke());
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

        public void LoadScene(int sceneBuildIndex, Action onComplete = null, bool isForceShow = false)
        {
            StartManualLoading(isForceShow);
            StartCoroutine(CoLoadScene(sceneBuildIndex, onComplete));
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

        private IEnumerator CoLoadScene(int sceneBuildIndex, Action onComplete)
        {
            // Wait for show animation sequence to play first
            if (!_isAnimationSkipped)
            {
                yield return new WaitForSeconds(1.2f);
            }

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneBuildIndex);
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
