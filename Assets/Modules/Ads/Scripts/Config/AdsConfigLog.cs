using UnityEngine;

namespace Games.Modules.Ads
{
    public static class AdsConfigLog
    {
        public static bool Enabled = false;

        private const string Prefix = "<color=#FFA000>[AdsConfig]</color> ";

        public static void Log(string message)
        {
            if (Enabled)
                Debug.Log(Prefix + message);
        }
    }
}
