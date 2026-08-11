#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;

namespace MNV
{
    public class AndroidPrimitiveHaptic
    {
        private readonly AndroidHapticCapabilities _caps = new AndroidHapticCapabilities();

        public bool TryPlay(HapticType type)
        {
            _caps.EnsureInit();

            if (!_caps.HasPrimitives || _caps.Vibrator == null)
                return false;

            using var effect = BuildComposition(type);
            if (effect == null)
                return false;

            _caps.Vibrator.Call("vibrate", effect);
            return true;
        }

        private AndroidJavaObject BuildComposition(HapticType type)
        {
            using var effectClass = new AndroidJavaClass("android.os.VibrationEffect");
            var composition = effectClass.CallStatic<AndroidJavaObject>("startComposition");
            if (composition == null)
                return null;

            using (composition)
            {
                int primitive = PrimitiveFor(type);
                float scale = Mathf.Clamp01(HapticProfile.GetAmplitude(type) / 255f);

                if (HapticProfile.IsPattern(type))
                {
                    // Primitive tự có độ dài riêng, nên chỉ các khoảng NGHỈ (index chẵn) làm delay.
                    long[] timings = HapticProfile.GetPatternTimings(type);
                    for (int i = 1; i < timings.Length; i += 2)
                        AddPrimitive(composition, primitive, scale, (int)timings[i - 1]);
                }
                else
                {
                    AddPrimitive(composition, primitive, scale, 0);
                }

                return composition.Call<AndroidJavaObject>("compose");
            }
        }

        // addPrimitive trả về chính nó; wrapper mới phải Dispose để khỏi rò local ref.
        private static void AddPrimitive(AndroidJavaObject composition, int primitive, float scale, int delayMs)
        {
            composition.Call<AndroidJavaObject>("addPrimitive", primitive, scale, delayMs)?.Dispose();
        }

        private int PrimitiveFor(HapticType type) =>
            type == HapticType.Selection || type == HapticType.LightImpact
                ? _caps.PrimitiveTick
                : _caps.PrimitiveClick;
    }
}
#endif
