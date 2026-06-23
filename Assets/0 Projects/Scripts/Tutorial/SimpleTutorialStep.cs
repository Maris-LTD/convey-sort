using UnityEngine;
using UnityEngine.UI;

namespace VcGame.Tutorial
{
    public class SimpleTutorialStep : ABaseTutorialStep
    {
        [SerializeField] private GameObject stepUI;
        [SerializeField] private Button nextButton;

        public override void Initialize()
        {
            if (nextButton != null)
            {
                nextButton.onClick.AddListener(HandleNextButtonClick);
            }
        }

        public override void Dispose()
        {
            if (nextButton != null)
            {
                nextButton.onClick.RemoveAllListeners();
            }
        }

        public override void Run()
        {
            if (stepUI != null)
            {
                stepUI.SetActive(true);
            }
        }

        public override void End()
        {
            if (stepUI != null)
            {
                stepUI.SetActive(false);
            }
        }

        private void HandleNextButtonClick()
        {
            var tutorialInstance = GetComponentInParent<TutorialInstance>();
            if (tutorialInstance != null)
            {
                tutorialInstance.NextStep();
            }
        }
    }
}
