using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Games.Modules.GameFlow
{
    public class WinSequenceController : MonoBehaviour
    {
        [SerializeField] private List<ABaseWinSequenceStep> steps = new();
        [SerializeField] private UnityEvent onSequenceStart;
        [SerializeField] private UnityEvent onSequenceComplete;

        private int _currentStepIndex;
        private Action _onSequenceCompletedCallback;
        

        private void Start()
        {
            steps.ForEach( x => x.ResetStep());
        }
        
        public void StartSequence(Action onComplete = null)
        {
            steps.ForEach( x => x.ResetStep());
            _onSequenceCompletedCallback = onComplete;
            onSequenceStart?.Invoke();

            if (steps == null || steps.Count == 0)
            {
                CompleteSequence();
                return;
            }

            _currentStepIndex = 0;
            ExecuteCurrentStep();
        }

        private void ExecuteCurrentStep()
        {
            if (_currentStepIndex >= steps.Count)
            {
                CompleteSequence();
                return;
            }

            var step = steps[_currentStepIndex];
            if (step == null)
            {
                _currentStepIndex++;
                ExecuteCurrentStep();
                return;
            }
            
            Debug.Log("Executing " + step.GetType().Name +  " " + step.name);

            step.Run(OnStepComplete);
        }

        private void OnStepComplete()
        {
            _currentStepIndex++;
            ExecuteCurrentStep();
        }

        private void CompleteSequence()
        {
            onSequenceComplete?.Invoke();
            _onSequenceCompletedCallback?.Invoke();
            steps.ForEach( x => x.ResetStep());
        }
    }
}
