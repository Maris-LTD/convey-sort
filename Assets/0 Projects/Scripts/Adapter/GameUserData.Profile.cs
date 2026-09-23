using System;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort
{
    public partial class GameUserData
    {
        public int MaxLife => UserData.MAX_LIFE;

        public TimeSpan GetUnlimitedLifeRemaining()
        {
            return UserData.GetUnlimitedLifeRemaining();
        }

        public bool IsAvatarUnlocked(int avatarId)
        {
            return UserData.IsAvatarUnlocked(avatarId);
        }

        public void ChangeProfile(int avatarId, Sprite avatar, string userName)
        {
            UserData.UserChange(avatarId, avatar, userName);
        }

        public void NotifyResourcesChanged()
        {
            UserData.CallALlEvent();
        }
    }
}
