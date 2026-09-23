using Games.Core.Singletons;
using Sirenix.OdinInspector;

namespace MNV
{
    public class ViewUserData : SingletonDontDestroy<ViewUserData>
    {
        public UserDataModel userData;

        private void Start()
        {
            userData = UserData.Data;
        }

        [Button]
        public void SaveUserData()
        {
            UserData.Save();
        }
    }
}