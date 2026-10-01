using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace Games.Core.Ui
{
    public class SfxPlay :MonoBehaviour
    {
        [Inject] private readonly IGameAudio _gameAudio;
        [SerializeField, SfxId] private int sfxId;

        public void PlaySfx()
        {
            _gameAudio.PlaySfx(sfxId);
        }
    }
}
