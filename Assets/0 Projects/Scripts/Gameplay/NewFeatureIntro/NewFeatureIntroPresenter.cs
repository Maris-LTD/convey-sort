using System;
using System.Collections;
using BallSort.Gameplay.Services;
using BallSort.Tutorial;
using MNV;
using UnityEngine;
using Games.Modules.GameFlow;
using NewFeaturePopupView = Games.Modules.GameFlow.NewFeaturePopup;

namespace BallSort.Gameplay
{
    public class NewFeatureIntroPresenter : MonoBehaviour
    {
        [SerializeField] private FeatureDatabase featureDatabase;
        [SerializeField] private float extraDelay = 0.2f;

        public bool TryShow(int levelIndex, IGamePause gamePause, Action onClosed)
        {
            if (!TutorialManager.IsTutorialEnabled)
                return false;

            FeatureEntry feature = GetFeatureForLevel(levelIndex);
            if (feature == null)
                return false;

            var popup = PopupManager.Instance.Get<NewFeaturePopupView>();
            if (popup == null)
                return false;

            gamePause?.Pause();
            StartCoroutine(ShowRoutine(popup, feature, gamePause, onClosed));
            return true;
        }

        private IEnumerator ShowRoutine(NewFeaturePopupView popup, FeatureEntry feature, IGamePause gamePause, Action onClosed)
        {
            yield return new WaitWhile(() => PopupManager.Instance.IsShowing<LoadingPopup>());

            if (extraDelay > 0f)
                yield return new WaitForSecondsRealtime(extraDelay);

            popup.Setup(feature.icon, feature.featureName, feature.description, () =>
            {
                gamePause?.Resume();
                onClosed?.Invoke();
            });
            PopupManager.Instance.Show<NewFeaturePopupView>();
        }

        private FeatureEntry GetFeatureForLevel(int levelIndex)
        {
            if (featureDatabase == null)
                return null;

            foreach (var feature in featureDatabase.Features)
            {
                if (feature != null && feature.unlockAtLevel + 1 == levelIndex && IsFeatureSupported(feature))
                    return feature;
            }

            return null;
        }

        private static bool IsFeatureSupported(FeatureEntry feature)
        {
            if (string.IsNullOrEmpty(feature.featureName))
                return true;

            if (feature.featureName.IndexOf("Undo", StringComparison.OrdinalIgnoreCase) >= 0)
                return BoosterAvailability.IsEnabled(BoosterType.Undo);

            if (feature.featureName.IndexOf("Shuffle", StringComparison.OrdinalIgnoreCase) >= 0)
                return BoosterAvailability.IsEnabled(BoosterType.Shuffle);

            return true;
        }
    }
}
