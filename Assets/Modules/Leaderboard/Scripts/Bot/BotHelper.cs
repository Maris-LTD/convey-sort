using System;
using System.Collections.Generic;

namespace Games.Modules.Leaderboard
{
    public static class BotHelper
    {
        private static readonly string[] FirstNames = {
            "Alex", "Jordan", "Taylor", "Morgan", "Sam", "Chris", "Pat", "Terry", "Jamie", "Casey",
            "Robin", "Jesse", "Dana", "Kelly", "Skyler", "John", "David", "James", "Robert", "Michael",
            "William", "Emma", "Olivia", "Ava", "Isabella", "Sophia", "Mia", "Charlotte", "Amelia", "Harper",
            "Liam", "Noah", "Oliver", "Elijah", "Lucas", "Mason", "Logan", "Ethan", "Aiden", "Jameson",
            "Sofia", "Camila", "Aria", "Scarlett", "Victoria", "Madison", "Luna", "Grace", "Chloe", "Penelope"
        };

        private static readonly string[] Suffixes = {
            "99", "77", "88", "123", "pro", "gamer", "master", "boss", "hero", "king", "queen", "xx", "cool",
            "01", "07", "09", "10", "11", "90", "95", "98", "2026", "sort", "sheep", "wool", "run", "jump"
        };

        public static string GenerateName(Random rng)
        {
            string first = FirstNames[rng.Next(FirstNames.Length)];
            if (rng.Next(100) < 60)
            {
                string suffix = Suffixes[rng.Next(Suffixes.Length)];
                bool before = rng.Next(100) < 20;
                return before ? $"{suffix}_{first}" : $"{first}_{suffix}";
            }
            return first;
        }

        public static void Shuffle<T>(List<T> list, Random rng)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (list[k], list[n]) = (list[n], list[k]);
            }
        }
    }
}
