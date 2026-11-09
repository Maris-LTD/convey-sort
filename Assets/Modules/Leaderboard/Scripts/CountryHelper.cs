using UnityEngine;

namespace Games.Modules.Leaderboard
{
    public static class CountryHelper
    {
        public const string DefaultCountry = "US";

        public static string GetCountryFromLanguage(SystemLanguage language)
        {
            switch (language)
            {
                case SystemLanguage.Vietnamese:
                    return "VN";
                case SystemLanguage.English:
                    return "US";
                case SystemLanguage.Japanese:
                    return "JP";
                case SystemLanguage.Korean:
                    return "KR";
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional:
                    return "CN";
                case SystemLanguage.French:
                    return "FR";
                case SystemLanguage.German:
                    return "DE";
                case SystemLanguage.Spanish:
                    return "ES";
                case SystemLanguage.Portuguese:
                    return "BR";
                case SystemLanguage.Russian:
                    return "RU";
                case SystemLanguage.Italian:
                    return "IT";
                case SystemLanguage.Thai:
                    return "TH";
                case SystemLanguage.Indonesian:
                    return "ID";
                case SystemLanguage.Turkish:
                    return "TR";
                case SystemLanguage.Polish:
                    return "PL";
                case SystemLanguage.Ukrainian:
                    return "UA";
                case SystemLanguage.Czech:
                    return "CZ";
                default:
                    return DefaultCountry;
            }
        }

        public static string GetCurrentCountry()
        {
            return GetCountryFromLanguage(Application.systemLanguage);
        }
    }
}
