using UnityEngine;
using Object = UnityEngine.Object;

namespace BallSort.Global
{
    // LogError luôn hiển thị để không nuốt lỗi nghiêm trọng.
    public static class GameLogger
    {
        [HideInCallstack]
        public static void Log(object message, Object context = null)
        {
            if (!GlobalService.LoggingEnabled) return;
            Debug.Log(message, context);
        }

        [HideInCallstack]
        public static void LogWarning(object message, Object context = null)
        {
            if (!GlobalService.LoggingEnabled) return;
            Debug.LogWarning(message, context);
        }

        [HideInCallstack]
        public static void LogError(object message, Object context = null)
        {
            Debug.LogError(message, context);
        }
    }
}
