using UnityEngine;

namespace Games.Modules.GameFlow
{
    public static class RatePopupGate
    {
        private const int MinLevel = 16;
        private const string ShownKey = "ratePopupShown";

        public static bool ShouldShow(int level)
        {
            return level >= MinLevel && PlayerPrefs.GetInt(ShownKey, 0) == 0;
        }

        public static void MarkShown()
        {
            PlayerPrefs.SetInt(ShownKey, 1);
            PlayerPrefs.Save();
        }
    }
}
