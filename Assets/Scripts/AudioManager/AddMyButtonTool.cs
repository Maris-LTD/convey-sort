
#if UNITY_EDITOR
using Games.Core.Ui;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MNV
{
    public static class AddMyButtonTool
    {
        [MenuItem("Tools/UI/Add MyButton Everywhere")]
        public static void Execute()
        {
            int prefabModified = AddToPrefabs();
            int sceneModified = AddToScenes();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                $"Done!\n" +
                $"Modified Prefabs: {prefabModified}\n" +
                $"Modified Scenes: {sceneModified}");
        }

        private static int AddToPrefabs()
        {
            int modifiedCount = 0;

            string[] guids = AssetDatabase.FindAssets("t:Prefab");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                if (!path.StartsWith("Assets/"))
                    continue;

                GameObject root = null;

                try
                {
                    root = PrefabUtility.LoadPrefabContents(path);

                    bool modified = false;

                    Button[] buttons =
                        root.GetComponentsInChildren<Button>(true);

                    foreach (Button button in buttons)
                    {
                        if (button.GetComponent<MyButton>() != null)
                            continue;

                        button.gameObject.AddComponent<MyButton>();
                        modified = true;
                    }

                    if (modified)
                    {
                        PrefabUtility.SaveAsPrefabAsset(root, path);
                        modifiedCount++;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Prefab Error:\n{path}\n{e}");
                }
                finally
                {
                    if (root != null)
                        PrefabUtility.UnloadPrefabContents(root);
                }
            }

            return modifiedCount;
        }

        private static int AddToScenes()
        {
            int modifiedCount = 0;

            string currentScene =
                SceneManager.GetActiveScene().path;

            string[] sceneGuids =
                AssetDatabase.FindAssets("t:Scene");

            foreach (string guid in sceneGuids)
            {
                string scenePath =
                    AssetDatabase.GUIDToAssetPath(guid);

                try
                {
                    Scene scene =
                        EditorSceneManager.OpenScene(scenePath);

                    bool modified = false;

                    Button[] buttons =
                        Object.FindObjectsByType<Button>(
                            FindObjectsInactive.Include,
                            FindObjectsSortMode.None);

                    foreach (Button button in buttons)
                    {
                        if (button.GetComponent<MyButton>() != null)
                            continue;

                        button.gameObject.AddComponent<MyButton>();
                        modified = true;
                    }

                    if (modified)
                    {
                        EditorSceneManager.SaveScene(scene);
                        modifiedCount++;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Scene Error:\n{scenePath}\n{e}");
                }
            }

            if (!string.IsNullOrEmpty(currentScene))
            {
                EditorSceneManager.OpenScene(currentScene);
            }

            return modifiedCount;
        }
    }
}
#endif