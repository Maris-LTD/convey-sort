using UnityEngine;
using VcGame.Gameplay.Events;

namespace VcGame.Tutorial
{
    public class TutorialManager : MonoBehaviour
    {
        [SerializeField] private TutorialDatabase tutorialDatabase;

        private int _currentLevelIndex = -1;
        private TutorialInstance _activeTutorial;

        public void Initialize()
        {
            GameplayEventBus.Subscribe<PlayLevelEvent>(HandlePlayLevelEvent);
        }

        private void OnDestroy()
        {
            GameplayEventBus.Unsubscribe<PlayLevelEvent>(HandlePlayLevelEvent);
        }

        public bool CheckLevelTutorial(int level)
        {
            return tutorialDatabase.GetInstance(level) != null;
        }

        public void StartTutorial(int level)
        {
            TutorialInstance tutorial = tutorialDatabase.GetInstance(level);

            if (tutorial == null)
                return;

            _activeTutorial = tutorial;

            _activeTutorial.Initialize();
            _activeTutorial.SetOnTutorialCompleteCallback(HandleTutorialCompleted);

            _activeTutorial.Show();

            _activeTutorial.StartTutorial();

            GameplayEventBus.Publish(new TutorialStartedEvent());
        }

        private void HandlePlayLevelEvent(PlayLevelEvent evt)
        {
            _currentLevelIndex = evt.LevelIndex;
        }

        private void HandleTutorialCompleted()
        {
            GameplayEventBus.Publish(new TutorialCompletedEvent());
            _activeTutorial = null;
        }
    }
}