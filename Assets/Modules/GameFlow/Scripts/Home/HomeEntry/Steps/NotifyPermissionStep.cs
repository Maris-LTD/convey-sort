using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using Games.Core.Ui;

namespace Games.Modules.GameFlow
{
    public class NotifyPermissionStep : HomeEntryStepComponent
    {
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly INotificationPermission _notifications;

        public override IEnumerator Run()
        {
            if (_notifications == null || _gameUserData.Level != GameFlowConfig.LevelForcePlay + 1)
                yield break;

            // Để tạm đây, sau này có thể check điều kiện để request permission
            bool isDone = false;
            _notifications.RequestPermission(granted => { isDone = true; });

            yield return new WaitUntil(() => isDone);
        }
    }
}
