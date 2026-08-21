using System.Collections.Generic;
using System.IO;
using BallSort.Global;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace BallSort.EditorTools.BuildVariants
{
    public static class BuildVariantProfiles
    {
        public const string ProfileFolder = "Assets/Settings/Build Profiles";

        public static readonly string[] ExpectedProfileNames =
        {
            "Product-Android",
            "Product-iOS",
            "QA-Android",
            "QA-iOS",
            "Marketing-Windows",
        };

        public static int SyncAllProfileDefines()
        {
            string[] guids = AssetDatabase.FindAssets("t:BuildProfile");
            int synced = 0;

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                string assetName = Path.GetFileNameWithoutExtension(path);

                if (!BuildVariantDefines.TryParseVariant(assetName, out BuildVariant variant))
                {
                    Debug.LogWarning($"[BuildVariant] Bo qua '{assetName}': ten khong chua Product/QA/Marketing.");
                    continue;
                }

                var profile = AssetDatabase.LoadAssetAtPath<Object>(path);

                if (profile == null)
                    continue;

                if (WriteDefines(profile, DefinesFor(assetName, variant)))
                    synced++;
            }

            if (synced > 0)
            {
                AssetDatabase.SaveAssets();
            }

            return synced;
        }

        public static List<string> MissingProfileNames()
        {
            var missing = new List<string>();
            var existing = new HashSet<string>();
            string[] guids = AssetDatabase.FindAssets("t:BuildProfile");

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                existing.Add(Path.GetFileNameWithoutExtension(path));
            }

            for (int i = 0; i < ExpectedProfileNames.Length; i++)
            {
                if (!existing.Contains(ExpectedProfileNames[i]))
                    missing.Add(ExpectedProfileNames[i]);
            }

            return missing;
        }

        private static string[] DefinesFor(string assetName, BuildVariant variant)
        {
            PlayerSettings.GetScriptingDefineSymbols(SourceTargetOf(assetName), out string[] baseDefines);

            return BuildVariantDefines.WithVariant(baseDefines, variant);
        }

        private static NamedBuildTarget SourceTargetOf(string assetName)
        {
            string lower = assetName.ToLowerInvariant();

            if (lower.Contains("ios") || lower.Contains("iphone"))
                return NamedBuildTarget.iOS;

            if (lower.Contains("android"))
                return NamedBuildTarget.Android;

            return NamedBuildTarget.Standalone;
        }

        private static bool WriteDefines(Object profile, string[] defines)
        {
            var serialized = new SerializedObject(profile);
            SerializedProperty property = serialized.FindProperty("m_ScriptingDefines");

            if (property == null)
            {
                Debug.LogError($"[BuildVariant] '{profile.name}': khong tim thay m_ScriptingDefines, set define tay trong Build Profiles window.");
                return false;
            }

            property.arraySize = defines.Length;

            for (int i = 0; i < defines.Length; i++)
            {
                property.GetArrayElementAtIndex(i).stringValue = defines[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(profile);

            Debug.Log($"[BuildVariant] '{profile.name}' defines = {string.Join(";", defines)}");

            return true;
        }
    }
}
