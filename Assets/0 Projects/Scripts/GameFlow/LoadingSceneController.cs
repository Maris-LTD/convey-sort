using System.Collections;
using Electron.Eject;
using UnityEngine;
using MNV;

namespace BallSort.GameFlow
{
    public class LoadingSceneController : MonoBehaviour
    {
        [SerializeField] private string targetSceneName = "Play";
        [SerializeField] private float privacyFlowTimeout = 35f;

        [Inject] readonly IGamePopup _gamePopup;
        [Inject] readonly IGameAdsService _gameAdsService;

        private void Awake()
        {
            Application.targetFrameRate = 60;

#if !UNITY_EDITOR
            if (!Global.AppBuildVariant.ConsoleLoggingEnabled)
            {
                Debug.unityLogger.logEnabled = false;
            }
#endif
        }

        private void Start()
        {
            LoadingPopup.SkipShowAnimation = true;

            var loadingPopup = _gamePopup.Show<LoadingPopup>();
            if (loadingPopup == null)
            {
                Debug.LogError("Failed to show LoadingPopup!");
                UnityEngine.SceneManagement.SceneManager.LoadScene(targetSceneName);

                return;
            }

            StartCoroutine(CoLoadAfterPrivacyFlow(loadingPopup));

            _gameAdsService.CanShowReward(RewardPlacement.Victory);
        }

        private IEnumerator CoLoadAfterPrivacyFlow(LoadingPopup loadingPopup)
        {
            if (FindAnyObjectByType<HomeInitializer>() != null)
            {
                float timer = 0f;

                while (!HomeInitializer.PrivacyFlowCompleted && timer < privacyFlowTimeout)
                {
                    timer += Time.unscaledDeltaTime;

                    yield return null;
                }

                if (!HomeInitializer.PrivacyFlowCompleted)
                {
                    Debug.LogWarning($"Privacy flow timeout after {privacyFlowTimeout}s. Loading {targetSceneName} anyway.");
                }
            }

            loadingPopup.LoadScene(targetSceneName);
        }
    }
}
