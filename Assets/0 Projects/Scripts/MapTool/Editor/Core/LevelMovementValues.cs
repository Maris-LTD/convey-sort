using BallSort.GameData;
using BallSort.Gameplay;

namespace BallSort.MapTool.Editor
{
    // Mirror của LevelMovementApplier ở runtime: level chỉ được coi là có khai báo movement khi
    // defaultOutOfDuration > 0, còn lại dùng fallback cố định (không đọc MoverMovementData vì asset đó bị runtime
    // ghi đè theo từng level nên giá trị trong file có thể đã lệch).
    public readonly struct LevelMovementValues
    {
        public float Velocity { get; }
        public float Duration { get; }
        public bool Authored { get; }

        private LevelMovementValues(float velocity, float duration, bool authored)
        {
            Velocity = velocity;
            Duration = duration;
            Authored = authored;
        }

        public static LevelMovementValues Fallback => Resolve(0f, 0f);

        public static LevelMovementValues Resolve(float speedMoving, float defaultOutOfDuration)
        {
            bool authored = defaultOutOfDuration > 0f;
            float velocity = authored && speedMoving > 0f ? speedMoving : LevelMovementApplier.FallbackVelocity;
            float duration = authored ? defaultOutOfDuration : LevelMovementApplier.FallbackOutOfDuration;
            return new LevelMovementValues(velocity, duration, authored);
        }

        public static LevelMovementValues FromLevel(LevelData data)
        {
            return data == null ? Fallback : Resolve(data.speedMoving, data.defaultOutOfDuration);
        }

        public static LevelMovementValues FromContext(MapAuthoringContext context)
        {
            return context == null ? Fallback : Resolve(context.SpeedMoving, context.DefaultOutOfDuration);
        }
    }
}
