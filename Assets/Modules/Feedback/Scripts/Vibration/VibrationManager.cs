using Electron.Eject;
using UnityEngine;

namespace Electron.Vibration
{
    public sealed class VibrationManager : MonoBehaviour, IVibrationManager, IEjectable
    {
        public bool IsEnabled { get; set; }
        public bool IsInitialized => false;
        public bool IsSupported => false;

        public void Register(IScope scope) => scope.Register<IVibrationManager>(this);
        public void Unregister(IScope scope) => scope.Unregister<IVibrationManager>();

        public void Vibrate(VibrationLevel level) { }
        public void VibrateWithCooldown(VibrationLevel level, float cooldown = -1f) { }
        public void VibratePattern(params VibrationBeat[] beats) { }
        public void Stop() { }
    }
}
