using BallSort.Adapter;

namespace BallSort.Gameplay
{
    public static class LevelMovementApplier
    {
        public const float FallbackVelocity = 8f;
        public const float FallbackOutOfDuration = 0.125f;

        public static void Apply(MoverMovementData data, float speedMoving, float defaultOutOfDuration)
        {
            if (data == null) return;

            bool authored = defaultOutOfDuration > 0f;
            var baseValue = authored && speedMoving > 0f ? speedMoving : FallbackVelocity;
            data.movingPointVelocity = baseValue + GameConfigAdapter.MovingSpeedBalance; 
            data.defaultOutOfHolderDuration = authored ? defaultOutOfDuration : FallbackOutOfDuration;
        }
    }
}
