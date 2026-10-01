using System;
using Games.Core.Services;
using MNV.Notification;

namespace BallSort
{
    public class NotificationPermissionAdapter : INotificationPermission
    {
        public bool IsEnabled => NotificationService.IsEnabled;

        public void SetEnabled(bool enabled)
        {
            NotificationService.SetEnabled(enabled);
        }

        public void RequestPermission(Action<bool> onFinished)
        {
            NotificationService.RequestPermission(onFinished);
        }
    }
}
