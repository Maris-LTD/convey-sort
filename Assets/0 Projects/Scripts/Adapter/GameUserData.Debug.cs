using MNV;

namespace BallSort
{
    public partial class GameUserData : IUserDataDebug
    {
        public void SetLevel(int level)
        {
            UserData.Data.level = level;
        }
    }
}
