using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    // Loads the saved editor window layout so every Map Tool window opens arranged: automatically whenever
    // the authoring scene is opened, or on demand via the menu.
    // Unity exposes no public layout-load API, so UnityEditor.WindowLayout.LoadWindowLayout is called via reflection.
    [InitializeOnLoad]
    public static class MapToolWorkspace
    {
        private const string LayoutPath = "Assets/0 Projects/Layout/mapmaking.wlt";
        private const string AuthoringScenePath = "Assets/0 Projects/Scenes/MakeLevel.unity";

        static MapToolWorkspace()
        {
            EditorSceneManager.sceneOpened += OnSceneOpened;
        }

        // Loading a layout destroys/recreates editor windows, so defer past the scene-open callback.
        private static void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode)
        {
            if (mode != OpenSceneMode.Single || scene.path != AuthoringScenePath) return;
            EditorApplication.delayCall += () => LoadLayout(LayoutPath);
        }

        [MenuItem("VcGame/Map Tool/Open Workspace", priority = -100)]
        private static void OpenWorkspace()
        {
            if (!LoadLayout(LayoutPath))
            {
                Debug.LogError($"[MapToolWorkspace] Could not load window layout at {LayoutPath}.");
            }
        }

        private static bool LoadLayout(string path)
        {
            if (!File.Exists(path))
            {
                Debug.LogError($"[MapToolWorkspace] Layout file not found: {path}");
                return false;
            }

            var type = typeof(EditorApplication).Assembly.GetType("UnityEditor.WindowLayout");
            var method = type?.GetMethod(
                "LoadWindowLayout",
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static,
                null,
                new[] { typeof(string), typeof(bool) },
                null);

            if (method != null)
            {
                method.Invoke(null, new object[] { path, false });
                return true;
            }

            return LoadViaAnyOverload(type, path);
        }

        // Fallback for Unity versions whose LoadWindowLayout drops the legacy (string, bool) signature:
        // pick the first string-first overload and fill the rest with their declared defaults.
        private static bool LoadViaAnyOverload(Type type, string path)
        {
            if (type == null) return false;

            foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
            {
                if (m.Name != "LoadWindowLayout") continue;
                var ps = m.GetParameters();
                if (ps.Length == 0 || ps[0].ParameterType != typeof(string)) continue;

                var args = new object[ps.Length];
                args[0] = path;
                for (int i = 1; i < ps.Length; i++)
                {
                    args[i] = ps[i].HasDefaultValue
                        ? ps[i].DefaultValue
                        : ps[i].ParameterType.IsValueType ? Activator.CreateInstance(ps[i].ParameterType) : null;
                }

                try
                {
                    m.Invoke(null, args);
                    return true;
                }
                catch
                {
                    // try the next overload
                }
            }
            return false;
        }
    }
}
