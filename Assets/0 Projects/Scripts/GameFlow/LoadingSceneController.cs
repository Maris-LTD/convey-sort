using System.Collections;
using Electron.Eject;
using UnityEngine;
using MNV;

namespace BallSort.GameFlow
{
    public class LoadingSceneController : MonoBehaviour
    {
        [SerializeField] private string targetSceneName = "Play";
        [SerializeField] private ShaderVariantCollection shaderVariantCollection;
        [SerializeField] private float privacyFlowTimeout = 35f;

        [Inject] readonly IGamePopup _gamePopup;
        [Inject] readonly IGameAdsService _gameAdsService;

        private void Awake()
        {
            Application.targetFrameRate = 60;

            if (shaderVariantCollection != null && !shaderVariantCollection.isWarmedUp)
            {
                shaderVariantCollection.WarmUp();
            }

#if !UNITY_EDITOR
          // Debug.unityLogger.logEnabled = false;
#endif
        }

        private void Start()
        {
            // Bypasses the show animation since we are in the loading scene
            LoadingPopup.SkipShowAnimation = true;

            // Show the loading popup and load the target scene
            var loadingPopup = _gamePopup.Show<LoadingPopup>();
            if (loadingPopup == null)
            {
                Debug.LogError("Failed to show LoadingPopup!");
                // Fallback to loading directly if popup is missing
                UnityEngine.SceneManagement.SceneManager.LoadScene(targetSceneName);

                return;
            }

            StartCoroutine(CoLoadAfterPrivacyFlow(loadingPopup));

            _gameAdsService.CanShowReward(RewardPlacement.Victory);
        }

        // Không chuyển scene khi ATT/CMP của MAX còn trên màn: dialog là native, nó đè lên mọi thứ và
        // transition sẽ chạy đúng lúc user đang đọc consent.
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
