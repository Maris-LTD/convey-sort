using BallSort.Common.Pooling;
using BallSort.Gameplay.Events;
using BallSort.Global;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Tutorial
{
    public class TutorialManager : MonoBehaviour
    {
        [SerializeField] private TutorialDatabase tutorialDatabase;

        public static bool IsTutorialEnabled { get; set; } = AppBuildVariant.TutorialEnabledByDefault;

        private TutorialInstance _activeTutorial;
        private string _activeTutorialType;

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IEventBus _eventBus;

        public void Initialize()
        {
            _eventBus.Subscribe<PlayLevelEvent>(HandlePlayLevelEvent);
        }

        private void OnDestroy()
        {
            _eventBus.Unsubscribe<PlayLevelEvent>(HandlePlayLevelEvent);
        }

        public bool CheckLevelTutorial(int level)
        {
            if (!IsTutorialEnabled)
                return false;

            return tutorialDatabase.GetInstance(level) != null;
        }

        public void StartTutorial(int level)
        {
            TutorialInstance tutorial = tutorialDatabase.GetInstance(level);

            if (tutorial == null)
                return;

            // Lấy type từ tên prefab GỐC — instance rent ra bị gắn hậu tố "(Clone)".
            _activeTutorialType = Analytics.GameFunnelAnalytics.ResolveType(tutorial.gameObject.name);

            _activeTutorial = _spawner.Rent(tutorial.gameObject, this.transform).GetComponent<TutorialInstance>();
            _activeTutorial.RectTransform.localScale = Vector3.one;
            _activeTutorial.RectTransform.localRotation = Quaternion.identity;
            _activeTutorial.RectTransform.localPosition = Vector3.zero;
            _activeTutorial.RectTransform.offsetMin = Vector2.zero;
            _activeTutorial.RectTransform.offsetMax = Vector2.zero;
            
            _activeTutorial.Initialize();
            _activeTutorial.SetOnTutorialCompleteCallback(HandleTutorialCompleted);

            _activeTutorial.Show();

            _activeTutorial.SetOnStepCallback(step =>
                Analytics.GameFunnelAnalytics.TutorialStep(_activeTutorialType, step));

            Analytics.GameFunnelAnalytics.TutorialStart(_activeTutorialType);
            _activeTutorial.StartTutorial();

            _eventBus.Publish(new TutorialStartedEvent());
        }

        private void HandlePlayLevelEvent(PlayLevelEvent evt)
        {
        }

        private void HandleTutorialCompleted()
        {
            Analytics.GameFunnelAnalytics.TutorialComplete(_activeTutorialType);
            _eventBus.Publish(new TutorialCompletedEvent());
            _activeTutorial = null;
            _activeTutorialType = null;
        }
    }
}