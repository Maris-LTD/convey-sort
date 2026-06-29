using System.Linq;
using MNV;

namespace BallSort
{
    public class GameAdsUserContext : IAdsUserContext
    {
        // TODO: build the real composite segment ("E1,B2,C3,D4") from user data.
        public string Segment => "";

        public bool IsIapUser
        {
            get
            {
                var bought = UserData.Data.productBuyeds;
                return bought != null && bought.Any();
            }
        }

        public int Level => UserData.Level;
    }
}
