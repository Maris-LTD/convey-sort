using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Leaderboard
{
    public class RandomAvatar : MonoBehaviour
    {
        [SerializeField] private Image avatar;

        [Inject] private readonly IAvatarProvider _avatarProvider;

        private void OnEnable()
        {
            avatar.sprite = _avatarProvider.GetRandomAvatar();
        }
    }
}
