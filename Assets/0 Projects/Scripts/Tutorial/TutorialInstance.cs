using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Tutorial
{
    public class TutorialInstance : MonoBehaviour
    {
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private List<ABaseTutorialStep> tutorialSteps = new();

        private int _currentStep;
        private Action _onTutorialCompleted;
        private Action<int> _onStep;
        private CanvasGroup _canvasGroup;
        private Coroutine _delayCoroutine;
        
        public RectTransform RectTransform => rectTransform;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        public void SetOnTutorialCompleteCallback(Action onTutorialCompleted)
        {
            _onTutorialCompleted = onTutorialCompleted;
        }

        /// <summary>Báo bước hiện tại (0-based) cho analytics — nơi churn onboarding lộ ra.</summary>
        public void SetOnStepCallback(Action<int> onStep)
        {
            _onStep = onStep;
        }

        public void Initialize()
        {
            tutorialSteps.ForEach(x =>
            {
                x.Initialize();
                x.onNextStep += NextStep;
                x.gameObject.SetActive(false);
            });
        }

        public void Show()
        {
            gameObject.SetActive(true);
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 1f;
            }
        }

        public void Hide()
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
            }
            gameObject.SetActive(false);
        }

        public void StartTutorial()
        {
            _currentStep = 0;
            _onStep?.Invoke(_currentStep);
            tutorialSteps[_currentStep].Run();
        }

        public void NextStep()
        {
            if (_delayCoroutine != null)
                StopCoroutine(_delayCoroutine);

            float delay = tutorialSteps[_currentStep].DelayAfterStep;
            if (delay > 0)
            {
                _delayCoroutine = StartCoroutine(DelayedNextStep(delay));
            }
            else
            {
                ExecuteNextStep();
            }
        }

        private IEnumerator DelayedNextStep(float delay)
        {
            yield return new WaitForSeconds(delay);
            ExecuteNextStep();
        }

        private void ExecuteNextStep()
        {
            if (_currentStep + 1 >= tutorialSteps.Count)
            {
                EndTutorial();
                return;
            }
            tutorialSteps[_currentStep].End();
            _currentStep++;
            _onStep?.Invoke(_currentStep);
            tutorialSteps[_currentStep].Run();
        }

        public void EndTutorial()
        {
            if (_delayCoroutine != null)
                StopCoroutine(_delayCoroutine);

            tutorialSteps[_currentStep].End();

            tutorialSteps.ForEach(x => x.Dispose());

            Hide();
            _onTutorialCompleted?.Invoke();
        }
    }
}