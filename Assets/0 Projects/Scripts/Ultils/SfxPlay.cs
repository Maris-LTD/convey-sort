using Electron.Eject;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort.Utils
{
    public class SfxPlay :MonoBehaviour
    {
        [Inject] private readonly IGameAudio _gameAudio;
        [SerializeField] private SfxId sfxId;

        public void PlaySfx()
        {
            _gameAudio.Play(sfxId);
        }
    }
}