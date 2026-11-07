using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public static class BoosterAvailability
    {
        private static readonly BoosterType[] _activeBoosters =
        {
            BoosterType.AddSlot,
            BoosterType.RemoveColor
        };

        private static readonly HashSet<BoosterType> _activeSet = new(_activeBoosters);

        public static IReadOnlyList<BoosterType> ActiveBoosters => _activeBoosters;

        public static bool IsEnabled(BoosterType type) => _activeSet.Contains(type);

        public static bool IsActive(BoosterType type) => _activeSet.Contains(type);

        public static List<BoosterType> FilterEnabled(IEnumerable<BoosterType> types)
        {
            var result = new List<BoosterType>();
            if (types == null)
                return result;

            foreach (var type in types)
            {
                if (IsEnabled(type))
                    result.Add(type);
            }

            return result;
        }
    }
}

