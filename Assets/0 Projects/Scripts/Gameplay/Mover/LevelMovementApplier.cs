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
            data.movingPointVelocity = authored && speedMoving > 0f ? speedMoving : FallbackVelocity;
            data.defaultOutOfHolderDuration = authored ? defaultOutOfDuration : FallbackOutOfDuration;
        }
    }
}
