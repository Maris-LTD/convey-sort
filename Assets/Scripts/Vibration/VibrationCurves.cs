using System.Collections.Generic;
using Solo.MOST_IN_ONE;
using UnityEngine;

namespace Electron.Vibration
{
    public static class VibrationCurves
    {
        public static void Play(VibrationLevel level)
        {
            if (s_levelCurves.TryGetValue(level, out var curve))
                MOST_HapticFeedback.Generate(curve);
            else
                MOST_HapticFeedback.Generate(MapLevel(level)); // Success/Failure: preset đa nhịp
        }

        public static void PlayWithCooldown(VibrationLevel level, float cooldown)
        {
            if (s_levelCurves.TryGetValue(level, out var curve))
                MOST_HapticFeedback.GenerateCurveWithCooldown(curve, cooldown);
            else
                MOST_HapticFeedback.GenerateWithCooldown(MapLevel(level), cooldown); // Success/Failure
        }

        // Bảng rung theo level dùng HapticCurve chạy chung 1 định nghĩa cho cả 2 platform.
        // - Android: curve phẳng 1.0 × maxAmplitude, cùng duration → tái tạo ĐÚNG waveform
        //   preset cũ (Android không đổi cảm giác so với bản đang trên store).
        // - iOS: Core Haptics continuous cùng duration → kéo cường độ/thời lượng lên cho
        //   khớp Android, thay vì tick ngắn của UIImpactFeedbackGenerator.
        // Muốn tinh chỉnh cảm giác iOS: chỉ sửa 2 cột iosIntensity / iosSharpness.
        // Success/Failure là chuỗi đa nhịp nên KHÔNG nằm ở đây — vẫn đi đường preset
        // (iOS dùng UINotificationFeedbackGenerator vốn đã đủ mạnh).
        private static readonly Dictionary<VibrationLevel, MOST_HapticFeedback.HapticCurve> s_levelCurves = new()
        {
            //                                            durMs  ampAndroid  iosIntensity  iosSharpness  fallback
            { VibrationLevel.Selection, BuildLevelCurve(   20f,   80,         0.5f,        0.60f, MOST_HapticFeedback.HapticTypes.Selection) },
            { VibrationLevel.Light,     BuildLevelCurve(   50f,   100,        0.56f,        0.50f, MOST_HapticFeedback.HapticTypes.LightImpact) },
            { VibrationLevel.Medium,    BuildLevelCurve(  100f,   180,        0.76f,        0.50f, MOST_HapticFeedback.HapticTypes.MediumImpact) },
            { VibrationLevel.Heavy,     BuildLevelCurve(  200f,   255,        0.95f,        0.55f, MOST_HapticFeedback.HapticTypes.HeavyImpact) },
            { VibrationLevel.Warning,   BuildLevelCurve(  200f,   200,        0.81f,        0.50f, MOST_HapticFeedback.HapticTypes.Warning) },
            { VibrationLevel.Rigid,     BuildLevelCurve(   25f,   255,        0.95f,        0.90f, MOST_HapticFeedback.HapticTypes.RigidImpact) },
            { VibrationLevel.Soft,      BuildLevelCurve(   80f,   80,         0.50f,        0.15f, MOST_HapticFeedback.HapticTypes.SoftImpact) },
        };

        private static MOST_HapticFeedback.HapticCurve BuildLevelCurve(
            float durationMs, int androidAmplitude, float iosIntensity, float iosSharpness,
            MOST_HapticFeedback.HapticTypes fallback)
        {
            // iOS: intensity nâng sàn (Core Haptics ở mức thấp rất khó cảm nhận).
            var ios = new MOST_HapticFeedback.iOSHapticCurve(
                durationMs, iosSharpness,
                AnimationCurve.Constant(0f, 1f, iosIntensity),
                samples: 8, fallbackType: fallback);

            // Android: curve phẳng 1.0 × maxAmplitude = đúng waveform preset cũ.
            var android = new MOST_HapticFeedback.AndroidHapticCurve(
                (long)durationMs,
                AnimationCurve.Constant(0f, 1f, 1f),
                samples: 2, maxAmplitude: androidAmplitude, fallbackType: fallback);

            return new MOST_HapticFeedback.HapticCurve(ios, android);
        }

        public static MOST_HapticFeedback.HapticTypes MapLevel(VibrationLevel level) => level switch
        {
            VibrationLevel.Light => MOST_HapticFeedback.HapticTypes.LightImpact,
            VibrationLevel.Medium => MOST_HapticFeedback.HapticTypes.MediumImpact,
            VibrationLevel.Heavy => MOST_HapticFeedback.HapticTypes.HeavyImpact,
            VibrationLevel.Selection => MOST_HapticFeedback.HapticTypes.Selection,
            VibrationLevel.Success => MOST_HapticFeedback.HapticTypes.Success,
            VibrationLevel.Warning => MOST_HapticFeedback.HapticTypes.Warning,
            VibrationLevel.Failure => MOST_HapticFeedback.HapticTypes.Failure,
            VibrationLevel.Rigid => MOST_HapticFeedback.HapticTypes.RigidImpact,
            VibrationLevel.Soft => MOST_HapticFeedback.HapticTypes.SoftImpact,
            _ => MOST_HapticFeedback.HapticTypes.LightImpact,
        };

        // iOS không cho set strength tuỳ ý — map theo ngưỡng strength sang HapticTypes gần nhất.
        private static MOST_HapticFeedback.HapticTypes MapStrengthToIOS(float strength)
        {
            if (strength <= 0.33f) return MOST_HapticFeedback.HapticTypes.LightImpact;
            if (strength <= 0.66f) return MOST_HapticFeedback.HapticTypes.MediumImpact;
            return MOST_HapticFeedback.HapticTypes.HeavyImpact;
        }

        public static MOST_HapticFeedback.CustomHapticPattern BuildMostPattern(params VibrationBeat[] beats)
        {
            var iosBeats = new List<MOST_HapticFeedback.IOS_Haptic>(beats.Length);
            var androidBeats = new List<MOST_HapticFeedback.Android_Haptic>(beats.Length);

            foreach (var beat in beats)
            {
                var strength = Mathf.Clamp01(beat.Strength);

                iosBeats.Add(new MOST_HapticFeedback.IOS_Haptic(
                    MapStrengthToIOS(strength),
                    Mathf.Max(0, beat.Delay)
                ));

                androidBeats.Add(new MOST_HapticFeedback.Android_Haptic(
                    (long)Mathf.Max(0, beat.Delay),
                    (long)Mathf.Max(1, beat.Duration),
                    Mathf.Clamp(Mathf.RoundToInt(strength * 255f), 1, 255)
                ));
            }

            return new MOST_HapticFeedback.CustomHapticPattern(iosBeats.ToArray(), androidBeats.ToArray());
        }
    }
}
