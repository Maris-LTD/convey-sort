using System;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class WinShowPopupStep : ABaseWinSequenceStep
    {
        [SerializeField] private InGameManager inGameManager;

        private void Awake()
        {
            if (inGameManager == null)
            {
                inGameManager = GetComponentInParent<InGameManager>() ?? FindFirstObjectByType<InGameManager>();
            }
        }

        public override void Run(Action onComplete)
        {
            if (inGameManager != null)
            {
                inGameManager.ShowWinPopup();
            }
            else
            {
                Debug.LogWarning("[WinShowPopupStep] InGameManager reference is missing. Cannot show Win Popup.");
            }
            onComplete?.Invoke();
        }

        public override void ResetStep()
        {
            
        }
    }
}
