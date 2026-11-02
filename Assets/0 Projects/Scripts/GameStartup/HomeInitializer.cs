using System.Collections;
using Electron.Eject;
using Games.Modules.Ads;
using UnityEngine;

namespace MNV
{
    public class HomeInitializer : MonoBehaviour
    {
        [Inject] private readonly IAdsInitializer _adsInitializer;

        public static bool FirebaseReady { get; private set; }
        public static bool AdjustReady { get; private set; }
        public static bool CMPReady { get; private set; } = true;
        public static bool ATTReady { get; private set; } = true;
        public static bool MAXReady { get; private set; }
        public static bool RemoteConfigReady { get; private set; } = true;
        public static bool LiveOpsReady { get; private set; }
        public static bool AnalyticsReady { get; private set; }

        public static bool PrivacyFlowCompleted { get; private set; } = true;

        private void Start()
        {
            DontDestroyOnLoad(gameObject);
            PrivacyFlowCompleted = true;
            StartCoroutine(InitializeServices());
        }

        private IEnumerator InitializeServices()
        {
            if (_adsInitializer != null)
            {
                _adsInitializer.Initialize(_ => { });
            }
            PrivacyFlowCompleted = true;
            yield return null;
        }
    }
}
