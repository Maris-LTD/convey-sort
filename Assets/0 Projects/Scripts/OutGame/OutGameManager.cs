using MNV;
using UnityEngine;

namespace VcGame.OutGame
{
    public class OutGameManager : MonoBehaviour
    {
        [SerializeField] private PageManager pageManager;
        
        public void GotoHome()
        {
            pageManager.Open(PageType.Home);
        }
    }
}