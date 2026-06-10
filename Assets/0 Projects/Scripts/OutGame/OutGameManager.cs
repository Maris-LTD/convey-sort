using MNV;
using System;
using UnityEngine;

namespace VcGame.OutGame
{
    public class OutGameManager : MonoBehaviour
    {
        [SerializeField] private PageManager pageManager;
        [SerializeField] private HomePage homePage;

        public event Action OnPlayClicked;

        private void Start()
        {
            if (homePage != null)
            {
                homePage.OnPlayClicked += HandlePlayClicked;
            }
        }

        private void OnDestroy()
        {
            if (homePage != null)
            {
                homePage.OnPlayClicked -= HandlePlayClicked;
            }
        }

        private void HandlePlayClicked()
        {
            OnPlayClicked?.Invoke();
        }

        public void GotoHome()
        {
            pageManager.Open(PageType.Home);
        }
    }
}