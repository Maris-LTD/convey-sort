using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;

public static class AddressablesLocalSetup
{
    private const string DefaultGroupName = "Default Local Group";

    [InitializeOnLoadMethod]
    private static void EnsureOnLoad()
    {
        if (AddressableAssetSettingsDefaultObject.Settings != null) return;
        EditorApplication.delayCall += Apply;
    }

    [MenuItem("MNV/Addressables/Apply Local Setup")]
    private static void Apply()
    {
        var settings = GetOrCreateSettings();
        if (settings == null) return;

        DisableRemoteContent(settings);
        ConfigureLocalGroup(settings, GetOrCreateDefaultGroup(settings));

        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
    }

    private static AddressableAssetSettings GetOrCreateSettings()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings != null) return settings;

        settings = AddressableAssetSettings.Create(
            AddressableAssetSettingsDefaultObject.kDefaultConfigFolder,
            AddressableAssetSettingsDefaultObject.kDefaultConfigAssetName,
            true,
            true);
        AddressableAssetSettingsDefaultObject.Settings = settings;
        return settings;
    }

    private static void DisableRemoteContent(AddressableAssetSettings settings)
    {
        settings.BuildRemoteCatalog = false;
        settings.OverridePlayerVersion = string.Empty;
    }

    private static AddressableAssetGroup GetOrCreateDefaultGroup(AddressableAssetSettings settings)
    {
        var group = settings.DefaultGroup ?? settings.FindGroup(DefaultGroupName);
        if (group != null) return group;

        return settings.CreateGroup(
            DefaultGroupName,
            true,
            false,
            false,
            null,
            typeof(BundledAssetGroupSchema),
            typeof(ContentUpdateGroupSchema));
    }

    private static void ConfigureLocalGroup(AddressableAssetSettings settings, AddressableAssetGroup group)
    {
        if (group == null) return;

        var schema = group.GetSchema<BundledAssetGroupSchema>() ?? group.AddSchema<BundledAssetGroupSchema>();
        schema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
        schema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
        schema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;
        schema.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
        schema.IncludeInBuild = true;
        schema.UseAssetBundleCache = false;
        schema.UseAssetBundleCrc = false;

        EditorUtility.SetDirty(group);
    }
}
