using System;

namespace Games.Core.Services
{
    public interface INotificationPermission
    {
        bool IsEnabled { get; }
        void SetEnabled(bool enabled);
        void RequestPermission(Action<bool> onFinished);
    }
}
