using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Feedback
{
    public class GameHaptic : MonoBehaviour, IGameHaptic, IEjectable
    {
        private HapticManager _hapticManager;

        private void Awake()
        {
            _hapticManager = HapticManager.Instance;
        }

        public void Register(IScope scope)
        {
            scope.Register<IGameHaptic>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGameHaptic>();
        }

        public void Play(HapticType type)
        {
            _hapticManager.Play(type);
        }
    }
}
