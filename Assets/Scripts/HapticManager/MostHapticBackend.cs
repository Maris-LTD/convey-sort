using Solo.MOST_IN_ONE;

namespace MNV
{
    public class MostHapticBackend : IHapticBackend
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private readonly AndroidPrimitiveHaptic _primitives = new AndroidPrimitiveHaptic();
#endif

        private bool _supportedResolved;
        private bool _supported;

        public bool IsSupported
        {
            get
            {
                if (!_supportedResolved)
                {
                    _supported = MOST_HapticFeedback.IsSupported();
                    _supportedResolved = true;
                }

                return _supported;
            }
        }

        public void Play(HapticType type)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // Primitive do OEM tune sẵn cho motor của máy → cảm giác đồng đều nhất.
            // Máy không hỗ trợ thì rơi xuống waveform của pack với bộ số trong HapticProfile.
            if (_primitives.TryPlay(type))
                return;

            MOST_HapticFeedback.Generate(MostHapticTypeMap.ToAndroidPattern(type));
#else
            // iOS: preset của pack đi thẳng vào UIFeedbackGenerator — Apple đã chuẩn hoá,
            // ms/amplitude của ta không có ý nghĩa gì trên nền tảng này.
            MOST_HapticFeedback.Generate(MostHapticTypeMap.ToPack(type));
#endif
        }
    }
}
