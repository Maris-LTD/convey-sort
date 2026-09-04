using BallSort.Adapter;
using BallSort.Global;
using UnityEngine;

namespace MNV
{
    public static class QaVariantGate
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            Apply();

            RemoteConfigManager.OnFetchSuccess -= Apply;
            RemoteConfigManager.OnFetchSuccess += Apply;
        }

        private static void Apply()
        {
            if (AppBuildVariant.Compiled != BuildVariant.Product)
                return;

            bool forced = GameConfigAdapter.ForceQaVariant;

            if (forced == AppBuildVariant.IsQaForcedByRemote)
                return;

            AppBuildVariant.ForceQa(forced);

            GlobalService.IsTestingMode = AppBuildVariant.TestToolsEnabled;
            GlobalService.LoggingEnabled = AppBuildVariant.ConsoleLoggingEnabled;

            Debug.unityLogger.logEnabled = AppBuildVariant.ConsoleLoggingEnabled;

            Debug.Log($"[BuildVariant] Remote force QA: {forced} -> {AppBuildVariant.Current}");
        }
    }
}
