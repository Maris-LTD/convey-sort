using Electron.Eject;
using UnityEngine;

namespace Electron.Eject.Samples.KeyedUsage
{
    // Mỗi AudioBank đăng ký AudioClip với key = name.
    // Multi instance — mỗi instance là 1 entry trong EjectService<string, AudioClip>.
    [RequireComponent(typeof(AudioSource))]
    public class AudioBank : MonoBehaviour, IEjectable
    {
        [SerializeField] private string m_key = "default";
        [SerializeField] private AudioClip m_clip;

        public void Register(IScope scope) => scope.Register<string, AudioClip>(m_key, m_clip);
        public void Unregister(IScope scope) => scope.Unregister<string, AudioClip>(m_key);
    }
}
