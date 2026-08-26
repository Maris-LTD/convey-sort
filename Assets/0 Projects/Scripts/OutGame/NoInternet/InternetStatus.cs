using BallSort.Adapter;
using UnityEngine;

namespace BallSort.OutGame
{
    public static class InternetStatus
    {
        public static bool IsOnline =>
            Application.internetReachability != NetworkReachability.NotReachable;

        public static bool ShouldBlock => GameConfigAdapter.BlockNoInternet && !IsOnline;
    }
}
