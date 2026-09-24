using System;
using Firebase.Extensions;
using Firebase.Installations;
using IngameDebugConsole;
using UnityEngine;

namespace MNV
{
    public static class FirebaseInstallationId
    {
        public static string Current { get; private set; }

        [ConsoleMethod("rc.fid", "Log Firebase installation ID (FID) and copy it to clipboard")]
        public static void Resolve()
        {
            if (!string.IsNullOrEmpty(Current))
            {
                Report(Current);
                return;
            }

            try
            {
                FirebaseInstallations.DefaultInstance
                    .GetIdAsync()
                    .ContinueWithOnMainThread(task =>
                    {
                        if (task.IsCanceled || task.IsFaulted)
                        {
                            Debug.LogWarning($"[Firebase] Get FID failed: {task.Exception?.GetBaseException().Message}");
                            return;
                        }

                        Current = task.Result;
                        Report(Current);
                    });
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Firebase] Get FID failed: {e.Message}");
            }
        }

        private static void Report(string id)
        {
            GUIUtility.systemCopyBuffer = id;

            bool logEnabled = Debug.unityLogger.logEnabled;
            Debug.unityLogger.logEnabled = true;

            Debug.Log($"[Firebase] FID: {id}");

            Debug.unityLogger.logEnabled = logEnabled;
        }
    }
}
