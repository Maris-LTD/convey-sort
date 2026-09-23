using UnityEngine;

namespace Games.Core.Services
{
    public interface IAvatarProvider
    {
        Sprite GetAvatar(int id);
        Sprite GetRandomAvatar();
    }
}
