namespace BallSort.Gameplay.Modifiers
{
    public interface IColorReservationService
    {
        void RegisterColor(int colorId, Holder holder);
        void UnregisterColor(int colorId);
        bool IsColorReservedByOtherHolder(int colorId, Holder currentHolder);
        void Reset();
    }
}

