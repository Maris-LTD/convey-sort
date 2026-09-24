using System.Collections.Generic;
using System.Reflection;
using Amobear.Core;
using UnityEngine;

namespace Games.Modules.Iap.Amobear
{
    internal static class AmobearIapHost
    {
        private const string HandlerTypeName = "Amobear.Core.UnityIAPManger";
        private const string ProviderListField = "listIAPProvider";

        public static IAPManager Create()
        {
            var existing = Object.FindObjectOfType<IAPManager>(true);
            if (existing != null)
                return existing;

            var host = new GameObject(nameof(AmobearIapBackend));
            host.SetActive(false);
            Object.DontDestroyOnLoad(host);

            var manager = host.AddComponent<IAPManager>();
            var handlerHost = new GameObject("UnityIAP");
            handlerHost.transform.SetParent(host.transform);
            var handler = (IAPHandlerBase)handlerHost.AddComponent(
                typeof(IAPManager).Assembly.GetType(HandlerTypeName));

            typeof(IAPManager)
                .GetField(ProviderListField, BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(manager, new List<IAPProviderEntry>
                {
                    new IAPProviderEntry { provider = IAPProvider.UNITY_IAP, handler = handler },
                });

            return manager;
        }

        public static void Activate(IAPManager manager)
        {
            if (!manager.gameObject.activeSelf)
                manager.gameObject.SetActive(true);
        }
    }
}
