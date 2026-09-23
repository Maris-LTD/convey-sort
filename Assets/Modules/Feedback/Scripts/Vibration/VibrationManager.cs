using Electron.Eject;
using Electron.Infrastructure;
using Solo.MOST_IN_ONE;
using UnityEngine;

namespace Electron.Vibration
{
    [DefaultExecutionOrder(-2000)]
    public sealed class VibrationManager : MonoBehaviour, IVibrationManager, IService, IEjectable
    {
        [SerializeField, Tooltip("Cooldown mặc định giữa 2 lần Vibrate liên tiếp (giây)")]
        private float m_defaultCooldown = 0.1f;

        public string Name => "Vibration Manager";

        // Theo yêu cầu: luôn trả về true để ServiceLoading không bị treo trên các thiết bị
        // không cho phép truy cập rung (vibration không phải là dependency bắt buộc).
        public bool IsCompleted() => true;

        // Query trực tiếp MOST mỗi lần — KHÔNG cache. Lý do: MOST.Initialize() chạy
        // ở RuntimeInitializeLoadType.AfterSceneLoad, sau Awake() của các component.
        // Nếu cache trong Awake thì lần đầu vào game sẽ luôn false → mọi call rung
        // bị gate chặn, đến scene 2 mới hoạt động.
        public bool IsInitialized => MOST_HapticFeedback.IsSupported();
        public bool IsSupported => MOST_HapticFeedback.IsSupported();

        public bool IsEnabled
        {
            get => MOST_HapticFeedback.HapticsEnabled;
            set => MOST_HapticFeedback.HapticsEnabled = value;
        }

        public void Register(IScope scope) => scope.Register<IVibrationManager>(this);
        public void Unregister(IScope scope) => scope.Unregister<IVibrationManager>();

        public void Register(IServiceRegistry registry) => registry.Add(this);
        public void Unregister(IServiceRegistry registry) => registry.Remove(this);

        public void Vibrate(VibrationLevel level) => VibrationCurves.Play(level);

        public void VibrateWithCooldown(VibrationLevel level, float cooldown = -1f) =>
            VibrationCurves.PlayWithCooldown(level, cooldown > 0 ? cooldown : m_defaultCooldown);

        public void VibratePattern(params VibrationBeat[] beats)
        {
            if (beats == null || beats.Length == 0) return;
            MOST_HapticFeedback.GeneratePattern(VibrationCurves.BuildMostPattern(beats));
        }

        public void Stop()
        {
            MOST_HapticFeedback.Stop();
        }
    }
}
