using MNV;

namespace BallSort.Adapter
{
    public static class GameDataAdapter
    {
        public static bool IsLiveRemain()
        {
            return UserData.Data.life > 0;
        }
    }
}