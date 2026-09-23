using UnityEngine;

namespace Games.Modules.GameFlow
{
    public static class InternetStatus
    {
        public static bool IsOnline =>
            Application.internetReachability != NetworkReachability.NotReachable;

        public static bool ShouldBlock => GameFlowConfig.BlockNoInternet && !IsOnline;
    }
}
