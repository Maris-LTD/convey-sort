using Solo.MOST_IN_ONE;

namespace MNV
{
    public static class MostHapticTypeMap
    {
        private const int HapticTypeCount = 7;

        private static MOST_HapticFeedback.CustomHapticPattern[] _cache;

        // Enum của pack KHÁC thứ tự enum của ta (pack: Selection,Success,Warning,Failure,Light,...),
        // nên phải map tường minh — ép kiểu số sẽ sai âm thầm.
        public static MOST_HapticFeedback.HapticTypes ToPack(HapticType type)
        {
            switch (type)
            {
                case HapticType.Selection: return MOST_HapticFeedback.HapticTypes.Selection;
                case HapticType.LightImpact: return MOST_HapticFeedback.HapticTypes.LightImpact;
                case HapticType.MediumImpact: return MOST_HapticFeedback.HapticTypes.MediumImpact;
                case HapticType.HeavyImpact: return MOST_HapticFeedback.HapticTypes.HeavyImpact;
                case HapticType.Success: return MOST_HapticFeedback.HapticTypes.Success;
                case HapticType.Warning: return MOST_HapticFeedback.HapticTypes.Warning;
                case HapticType.Failure: return MOST_HapticFeedback.HapticTypes.Failure;
                default: return MOST_HapticFeedback.HapticTypes.LightImpact;
            }
        }

        // Preset Android của pack là số cứng của họ; ta dựng pattern từ HapticProfile
        // để giữ bộ số đã tune. Cache sẵn vì Selection/Success bắn rất dày.
        public static MOST_HapticFeedback.CustomHapticPattern ToAndroidPattern(HapticType type)
        {
            int index = (int)type;
            if (_cache == null)
                _cache = new MOST_HapticFeedback.CustomHapticPattern[HapticTypeCount];

            if (_cache[index].Android_HapticPattern == null)
                _cache[index] = BuildPattern(type);

            return _cache[index];
        }

        private static MOST_HapticFeedback.CustomHapticPattern BuildPattern(HapticType type)
        {
            var ios = new[] { new MOST_HapticFeedback.IOS_Haptic(ToPack(type)) };
            return new MOST_HapticFeedback.CustomHapticPattern(ios, BuildAndroidPulses(type));
        }

        private static MOST_HapticFeedback.Android_Haptic[] BuildAndroidPulses(HapticType type)
        {
            if (!HapticProfile.IsPattern(type))
                return new[]
                {
                    new MOST_HapticFeedback.Android_Haptic(0, HapticProfile.GetMs(type), HapticProfile.GetAmplitude(type))
                };

            // timings = {delay, rung, nghỉ, rung, ...} → mỗi pulse của pack là (nghỉ trước nó, độ dài rung).
            long[] timings = HapticProfile.GetPatternTimings(type);
            int amplitude = HapticProfile.GetAmplitude(type);
            var pulses = new MOST_HapticFeedback.Android_Haptic[timings.Length / 2];

            for (int i = 0; i < pulses.Length; i++)
            {
                int on = i * 2 + 1;
                pulses[i] = new MOST_HapticFeedback.Android_Haptic(timings[on - 1], timings[on], amplitude);
            }

            return pulses;
        }
    }
}
