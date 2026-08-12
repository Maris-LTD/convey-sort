#if UNITY_IOS && !UNITY_EDITOR
using System;
using System.Collections;
using Unity.Notifications.iOS;
using UnityEngine;

namespace MNV.Notification
{
    public class IOSNotificationPermissionRequester : MonoBehaviour
    {
        public static void Request(AuthorizationOption options, Action<bool> callback)
        {
            GameObject runner = new GameObject(nameof(IOSNotificationPermissionRequester));
            DontDestroyOnLoad(runner);

            runner.AddComponent<IOSNotificationPermissionRequester>()
                .StartCoroutine(RequestRoutine(runner, options, callback));
        }

        private static IEnumerator RequestRoutine(
            GameObject runner,
            AuthorizationOption options,
            Action<bool> callback)
        {
            bool granted = false;

            using (AuthorizationRequest request = new AuthorizationRequest(options, true))
            {
                while (!request.IsFinished)
                {
                    yield return null;
                }

                granted = request.Granted;
            }

            callback?.Invoke(granted);

            Destroy(runner);
        }
    }
}
#endif
