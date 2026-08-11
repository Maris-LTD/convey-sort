namespace BallSort.Gameplay
{
    public class GarageHolderModifier : GlassRoomHolderModifier, IHolderCoverModifier
    {
        public MoverCoverMode CoverMode => MoverCoverMode.Hide;

        public GarageHolderModifier(string mechanicData) : base(mechanicData)
        {
        }
    }
}