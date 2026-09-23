using System.Collections;
using BallSort.Adapter;
using Electron.Eject;
using Games.Core.Services;
using MNV.Notification;
using UnityEngine;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class NotifyPermissionStep : HomeEntryStepComponent
    {
        [Inject] private readonly IGameUserData _gameUserData;

        public override IEnumerator Run()
        {
            if (_gameUserData.Level != GameConfigAdapter.LevelForcePlay + 1)
                yield break;

            // Để tạm đây, sau này có thể check điều kiện để request permission
            bool isDone = false;
            NotificationService.RequestPermission(granted => { isDone = true; });

            yield return new WaitUntil(() => isDone);
        }
    }
}
