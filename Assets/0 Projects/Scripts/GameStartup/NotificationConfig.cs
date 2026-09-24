using System;
using UnityEngine;

namespace MNV.Notification
{
    [CreateAssetMenu(
        fileName = "NotificationConfig",
        menuName = "MNV/Notification/Notification Config")]
    public class NotificationConfig : ScriptableObject
    {
        [Header("Android Channel")]
        public string androidChannelId = "game_notification_channel";
        public string androidChannelName = "Game Notifications";

        [TextArea]
        public string androidChannelDescription =
            "Game reminder notifications";

        [Header("Notifications")]
        public ScheduledNotification[] notifications;
    }

    [Serializable]
    public class ScheduledNotification
    {
        [Header("Content")]
        public string title;

        [TextArea(2, 4)]
        public string message;

        [Header("Schedule")]
        [Tooltip("0 = Today, 1 = Tomorrow, 2 = After 2 days...")]
        [Min(0)]
        public int afterDays;

        [Range(0, 23)]
        public int hour;

        [Range(0, 59)]
        public int minute;
    }
}