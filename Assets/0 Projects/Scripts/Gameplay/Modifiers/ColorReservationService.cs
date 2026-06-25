using System.Collections.Generic;
using BallSort.Gameplay.Modifiers;

namespace BallSort.Gameplay
{
    public class ColorReservationService : IColorReservationService
    {
        private readonly Dictionary<int, Holder> _reservedColors = new();

        public void RegisterColor(int colorId, Holder holder)
        {
            _reservedColors[colorId] = holder;
        }

        public void UnregisterColor(int colorId)
        {
            _reservedColors.Remove(colorId);
        }

        public bool IsColorReservedByOtherHolder(int colorId, Holder currentHolder)
        {
            if (_reservedColors.TryGetValue(colorId, out var reservingHolder))
            {
                return reservingHolder != currentHolder;
            }
            return false;
        }

        public void Reset()
        {
            _reservedColors.Clear();
        }
    }
}

