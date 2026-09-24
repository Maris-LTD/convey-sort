using UnityEngine;

namespace Games.Modules.Ads.Max
{
    public class MaxAdsHost : MonoBehaviour
    {
        public MaxAdsBackend Backend { get; private set; }

        public static MaxAdsHost Create(MaxAdsBackend backend)
        {
            var go = new GameObject("MaxAds");
            DontDestroyOnLoad(go);
            var host = go.AddComponent<MaxAdsHost>();
            host.Backend = backend;
            return host;
        }

        private void OnDestroy()
        {
            Backend?.Dispose();
        }
    }
}
