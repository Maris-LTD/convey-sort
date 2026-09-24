using Games.Core.Services;
using Games.Modules.GameFlow;
using UnityEngine;

namespace BallSort
{
    public class AvatarProviderAdapter : IAvatarProvider
    {
        public Sprite GetAvatar(int id)
        {
            return AvatarDatabase.GetAvatar(id);
        }

        public Sprite GetRandomAvatar()
        {
            return AvatarDatabase.RandomAvatar();
        }
    }
}
