using System.Collections.Generic;
using BallSort.Global;
using UnityEditor;
using UnityEditor.Build;

namespace BallSort.EditorTools.BuildVariants
{
    public static class BuildVariantDefines
    {
        public const string ProductDefine = "BUILD_PRODUCT";
        public const string QaDefine = "BUILD_QA";
        public const string MarketingDefine = "BUILD_MARKETING";

        public static readonly string[] AllVariantDefines = { ProductDefine, QaDefine, MarketingDefine };

        public static readonly NamedBuildTarget[] TargetsToSync =
        {
            NamedBuildTarget.Android,
            NamedBuildTarget.iOS,
            NamedBuildTarget.Standalone,
        };

        public static string DefineOf(BuildVariant variant)
        {
            switch (variant)
            {
                case BuildVariant.Marketing: return MarketingDefine;
                case BuildVariant.QA: return QaDefine;
                default: return ProductDefine;
            }
        }

        public static bool TryParseVariant(string assetName, out BuildVariant variant)
        {
            string lower = assetName.ToLowerInvariant();

            if (lower.Contains("marketing"))
            {
                variant = BuildVariant.Marketing;
                return true;
            }

            if (lower.Contains("qa"))
            {
                variant = BuildVariant.QA;
                return true;
            }

            if (lower.Contains("product"))
            {
                variant = BuildVariant.Product;
                return true;
            }

            variant = BuildVariant.Product;
            return false;
        }

        public static string[] WithVariant(IEnumerable<string> defines, BuildVariant variant)
        {
            var result = new List<string>();

            foreach (string define in defines)
            {
                string trimmed = define.Trim();

                if (trimmed.Length == 0)
                    continue;

                if (IsVariantDefine(trimmed))
                    continue;

                if (result.Contains(trimmed))
                    continue;

                result.Add(trimmed);
            }

            result.Add(DefineOf(variant));

            return result.ToArray();
        }

        public static bool IsVariantDefine(string define)
        {
            for (int i = 0; i < AllVariantDefines.Length; i++)
            {
                if (AllVariantDefines[i] == define)
                    return true;
            }

            return false;
        }

        public static void ApplyToPlayerSettings(BuildVariant variant)
        {
            for (int i = 0; i < TargetsToSync.Length; i++)
            {
                NamedBuildTarget target = TargetsToSync[i];

                PlayerSettings.GetScriptingDefineSymbols(target, out string[] current);
                PlayerSettings.SetScriptingDefineSymbols(target, WithVariant(current, variant));
            }
        }

        public static BuildVariant ReadPlayerSettingsVariant(NamedBuildTarget target)
        {
            PlayerSettings.GetScriptingDefineSymbols(target, out string[] current);

            for (int i = 0; i < current.Length; i++)
            {
                string define = current[i].Trim();

                if (define == MarketingDefine) return BuildVariant.Marketing;
                if (define == QaDefine) return BuildVariant.QA;
                if (define == ProductDefine) return BuildVariant.Product;
            }

            return BuildVariant.Product;
        }
    }
}
