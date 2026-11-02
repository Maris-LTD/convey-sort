using Games.Core.Services;
using Games.Core.Singletons;
using UnityEngine;

namespace Games.Modules.Feedback
{
    public class HapticManager : SingletonDontDestroy<HapticManager>
    {
        public HapticSettings Settings { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            if (!IsInstance) return;
            Settings = new HapticSettings();
        }

        public void Play(HapticType type)
        {
        }
    }
}
