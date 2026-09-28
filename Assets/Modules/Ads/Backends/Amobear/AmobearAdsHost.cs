using System;
using System.Collections;
using System.Reflection;
using Amobear.Core;
using UnityEngine;

namespace Games.Modules.Ads.Amobear
{
    public class AmobearAdsHost : MonoBehaviour
    {
        private const string HandlerTypeName = "Amobear.Core.MaxAdsManager";
        private const string HandlerField = "_handler";
        private const int CloseCheckDelayFrames = 2;

        public AdsManager Manager { get; private set; }

        private AmobearAdsBackend _backend;

        public static AmobearAdsHost Create(AmobearAdsBackend backend, MaxSdkAdapter adapter)
        {
            var root = new GameObject(nameof(AmobearAdsBackend));
            root.SetActive(false);
            DontDestroyOnLoad(root);

            var host = root.AddComponent<AmobearAdsHost>();
            host._backend = backend;
            host.Manager = root.AddComponent<AdsManager>();

            var handlerType = typeof(AdsManager).Assembly.GetType(HandlerTypeName);
            var handlerRoot = new GameObject("MaxAdsManager");
            handlerRoot.transform.SetParent(root.transform);
            var handler = (AdsHandlerBase)handlerRoot.AddComponent(handlerType);
            handler.Configure(adapter);

            typeof(AdsManager)
                .GetField(HandlerField, BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(host.Manager, handler);

            root.SetActive(true);
            return host;
        }

        public void RunLater(Action action)
        {
            StartCoroutine(RunAfterFrames(action));
        }

        private static IEnumerator RunAfterFrames(Action action)
        {
            for (int i = 0; i < CloseCheckDelayFrames; i++)
                yield return null;

            action?.Invoke();
        }

        private void OnDestroy()
        {
            _backend?.Dispose();
        }
    }
}
