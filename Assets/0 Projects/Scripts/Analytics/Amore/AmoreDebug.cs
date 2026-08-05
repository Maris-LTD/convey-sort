using UnityEngine;

namespace BallSort.Analytics.Amore
{
    /// <summary>
    /// Echo log cho hệ Amore, prefix [Amore] để phân biệt rõ với [Analytics] của hệ LiveOps.
    /// Chỉ chạy ở Editor/Dev build.
    /// </summary>
    public static class AmoreDebug
    {
        public static bool Enabled = true;

        public static void Log(string message)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!Enabled) return;
            Debug.Log($"[Amore] {message}");
#endif
        }
    }
}
