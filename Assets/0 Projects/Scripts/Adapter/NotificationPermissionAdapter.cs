using System;
using Games.Core.Services;

namespace BallSort
{
    public class NotificationPermissionAdapter : INotificationPermission
    {
        public bool IsEnabled => false;

        public void SetEnabled(bool enabled)
        {
        }

        public void RequestPermission(Action<bool> onFinished)
        {
            onFinished?.Invoke(false);
        }
    }
}
