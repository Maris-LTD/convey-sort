using System.Collections.Generic;
using System.Text;
using BallSort.Global;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace BallSort.EditorTools.BuildVariants
{
    public static class BuildVariantMenu
    {
        private const string MenuRoot = "Tools/Build Variant/";
        private const string ProductItem = MenuRoot + "Product";
        private const string QaItem = MenuRoot + "QA";
        private const string MarketingItem = MenuRoot + "Marketing";
        private const string SyncItem = MenuRoot + "Sync Profile Defines";
        private const string StatusItem = MenuRoot + "Log Current Variant";

        [MenuItem(ProductItem, priority = 0)]
        private static void SwitchToProduct() => Switch(BuildVariant.Product);

        [MenuItem(QaItem, priority = 1)]
        private static void SwitchToQa() => Switch(BuildVariant.QA);

        [MenuItem(MarketingItem, priority = 2)]
        private static void SwitchToMarketing() => Switch(BuildVariant.Marketing);

        [MenuItem(ProductItem, true)]
        private static bool ValidateProduct() => Check(ProductItem, BuildVariant.Product);

        [MenuItem(QaItem, true)]
        private static bool ValidateQa() => Check(QaItem, BuildVariant.QA);

        [MenuItem(MarketingItem, true)]
        private static bool ValidateMarketing() => Check(MarketingItem, BuildVariant.Marketing);

        [MenuItem(SyncItem, priority = 20)]
        private static void SyncProfiles()
        {
            int synced = BuildVariantProfiles.SyncAllProfileDefines();
            List<string> missing = BuildVariantProfiles.MissingProfileNames();

            Debug.Log($"[BuildVariant] Da sync define cho {synced} build profile.");

            if (missing.Count > 0)
            {
                Debug.LogWarning($"[BuildVariant] Thieu profile: {string.Join(", ", missing)}. Tao bang Window > Build Profiles (Add Build Profile), dat dung ten roi chay lai \"{SyncItem}\".");
            }
        }

        [MenuItem(StatusItem, priority = 21)]
        private static void LogStatus()
        {
            var builder = new StringBuilder();
            builder.AppendLine($"[BuildVariant] Variant dang compile: {AppBuildVariant.Compiled}");

            for (int i = 0; i < BuildVariantDefines.TargetsToSync.Length; i++)
            {
                NamedBuildTarget target = BuildVariantDefines.TargetsToSync[i];
                builder.AppendLine($"  {target.TargetName}: {BuildVariantDefines.ReadPlayerSettingsVariant(target)}");
            }

            List<string> missing = BuildVariantProfiles.MissingProfileNames();
            builder.AppendLine(missing.Count == 0
                ? "  Build profiles: du 5 profile."
                : $"  Build profiles thieu: {string.Join(", ", missing)}");

            Debug.Log(builder.ToString());
        }

        private static void Switch(BuildVariant variant)
        {
            BuildVariantDefines.ApplyToPlayerSettings(variant);
            BuildVariantProfiles.SyncAllProfileDefines();

            Debug.Log($"[BuildVariant] Da chuyen sang {variant}, doi Unity recompile scripts.");
        }

        private static bool Check(string item, BuildVariant variant)
        {
            Menu.SetChecked(item, AppBuildVariant.Compiled == variant);
            return true;
        }
    }
}
