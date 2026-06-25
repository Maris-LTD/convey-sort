using System.Collections.Generic;

namespace BallSort.Gameplay
{
    public class ColorReservationService
    {
        private static ColorReservationService _instance;
        private readonly Dictionary<int, Holder> _reservedColors = new();

        public static ColorReservationService Instance
        {
            get
            {
                _instance ??= new ColorReservationService();
                return _instance;
            }
        }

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
