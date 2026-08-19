namespace MNV
{
    public static class HapticProfile
    {
        private static readonly int[] Ms = { 80, 55, 200, 320, 160, 260, 320 };
        private static readonly int[] Amplitude = { 170, 130, 255, 255, 230, 255, 255 };

        // Nhịp pattern dạng {delay, rung, nghỉ, rung, ...} — chỉ là TỈ LỆ.
        // GetPatternTimings scale lại cho tổng khớp đúng Ms, nên chỉ cần chỉnh Ms/Amplitude ở trên.
        private static readonly int[] WarningShape = { 0, 53, 93, 54 };
        private static readonly int[] FailureShape = { 0, 54, 45, 53, 45, 53 };

        public static int GetMs(HapticType type) => Ms[(int)type];

        public static int GetAmplitude(HapticType type) => Amplitude[(int)type];

        public static bool IsPattern(HapticType type) =>
            type == HapticType.Warning || type == HapticType.Failure;

        public static long[] GetPatternTimings(HapticType type)
        {
            int[] shape = Shape(type);
            int total = 0;
            for (int i = 0; i < shape.Length; i++)
                total += shape[i];

            int target = GetMs(type);
            var result = new long[shape.Length];
            if (total <= 0)
                return result;

            int used = 0;
            for (int i = 0; i < shape.Length; i++)
            {
                if (shape[i] <= 0)
                    continue;

                long value = (long)shape[i] * target / total;
                if (value < 1)
                    value = 1;

                result[i] = value;
                used += (int)value;
            }

            // Dồn sai số làm tròn vào đoạn rung cuối để tổng khớp đúng target.
            for (int i = shape.Length - 1; i >= 0; i--)
            {
                if (result[i] <= 0)
                    continue;

                long adjusted = result[i] + (target - used);
                result[i] = adjusted < 1 ? 1 : adjusted;
                break;
            }

            return result;
        }

        public static int[] GetPatternAmplitudes(HapticType type)
        {
            int[] shape = Shape(type);
            int amp = GetAmplitude(type);
            var result = new int[shape.Length];

            for (int i = 0; i < shape.Length; i++)
                result[i] = i % 2 == 1 ? amp : 0;

            return result;
        }

        private static int[] Shape(HapticType type) =>
            type == HapticType.Failure ? FailureShape : WarningShape;
    }
}
