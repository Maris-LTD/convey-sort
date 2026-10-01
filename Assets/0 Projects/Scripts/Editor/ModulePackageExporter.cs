using System.IO;
using UnityEditor;

public static class ModulePackageExporter
{
    private const string ModulesRoot = "Assets/Modules";
    private const string OutputFolder = "Builds/ModulePackages";

    [MenuItem("MNV/Modules/Export All Unity Packages")]
    private static void ExportAll()
    {
        foreach (string folder in AssetDatabase.GetSubFolders(ModulesRoot))
            Export(folder);
    }

    [MenuItem("Assets/Export Module Unity Package")]
    private static void ExportSelected()
    {
        foreach (string guid in Selection.assetGUIDs)
            Export(AssetDatabase.GUIDToAssetPath(guid));
    }

    [MenuItem("Assets/Export Module Unity Package", true)]
    private static bool CanExportSelected()
    {
        foreach (string guid in Selection.assetGUIDs)
            if (!IsModuleFolder(AssetDatabase.GUIDToAssetPath(guid)))
                return false;
        return Selection.assetGUIDs.Length > 0;
    }

    private static bool IsModuleFolder(string path)
    {
        return AssetDatabase.IsValidFolder(path) && Path.GetDirectoryName(path)?.Replace('\\', '/') == ModulesRoot;
    }

    private static void Export(string folder)
    {
        Directory.CreateDirectory(OutputFolder);
        string file = Path.Combine(OutputFolder, "Module." + Path.GetFileName(folder) + ".unitypackage");
        AssetDatabase.ExportPackage(folder, file, ExportPackageOptions.Recurse);
    }
}
