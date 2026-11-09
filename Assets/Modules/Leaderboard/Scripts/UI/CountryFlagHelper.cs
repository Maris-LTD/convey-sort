using UnityEngine;

namespace Games.Modules.Leaderboard
{
    public static class CountryFlagHelper
    {
        private const string DatabaseResourcePath = "Leaderboard/CountryFlags";
        private static CountryFlagDatabase database;

        public static Sprite GetFlag(string countryCode)
        {
            if (string.IsNullOrEmpty(countryCode)) return null;

            if (database == null)
            {
                database = Resources.Load<CountryFlagDatabase>(DatabaseResourcePath);
            }

            return database != null ? database.GetFlag(countryCode) : null;
        }

        public static void SetDatabase(CountryFlagDatabase customDatabase)
        {
            database = customDatabase;
        }
    }
}
