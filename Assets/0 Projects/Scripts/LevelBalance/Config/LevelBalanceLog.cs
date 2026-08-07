using UnityEngine;

namespace BallSort.LevelBalance
{
    public static class LevelBalanceLog
    {
        public static bool Enabled = true;

        private const string Prefix = "<color=#2ECC40>[LevelBalance]</color> ";
        private const string WarnPrefix = "<color=#FFD700>[LevelBalance]</color> ";

        public static void Log(string message)
        {
            if (Enabled) Debug.Log(Prefix + message);
        }

        public static void Warn(string message)
        {
            if (Enabled) Debug.Log(WarnPrefix + message);
        }
    }
}
