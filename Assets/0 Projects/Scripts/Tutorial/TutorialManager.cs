using BallSort.Common.Pooling;
using BallSort.Gameplay.Events;
using UnityEngine;

namespace BallSort.Tutorial
{
    public class TutorialManager : MonoBehaviour
    {
        [SerializeField] private TutorialDatabase tutorialDatabase;

        private TutorialInstance _activeTutorial;
        
        private ISpawner _spawner;

        public void Initialize(ISpawner spawner)
        {
            _spawner = spawner;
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

            _activeTutorial = _spawner.Rent(tutorial.gameObject, this.transform).GetComponent<TutorialInstance>();
            _activeTutorial.RectTransform.localScale = Vector3.one;
            _activeTutorial.RectTransform.localRotation = Quaternion.identity;
            _activeTutorial.RectTransform.localPosition = Vector3.zero;
            _activeTutorial.RectTransform.offsetMin = Vector2.zero;
            _activeTutorial.RectTransform.offsetMax = Vector2.zero;
            
            _activeTutorial.Initialize();
            _activeTutorial.SetOnTutorialCompleteCallback(HandleTutorialCompleted);

            _activeTutorial.Show();

            _activeTutorial.StartTutorial();

            GameplayEventBus.Publish(new TutorialStartedEvent());
        }

        private void HandlePlayLevelEvent(PlayLevelEvent evt)
        {
        }

        private void HandleTutorialCompleted()
        {
            GameplayEventBus.Publish(new TutorialCompletedEvent());
            _activeTutorial = null;
        }
    }
}