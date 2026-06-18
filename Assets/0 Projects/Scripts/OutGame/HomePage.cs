using MNV;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace VcGame.OutGame
{
    public class HomePage : SlidePage
    {
        [SerializeField] private PlayButton playButton;

        public event Action OnPlayClicked;

        protected override void Awake()
        {
            base.Awake();
            if (playButton != null)
            {
                playButton.OnButtonClick += (HandlePlayButtonClicked);
            }
        }

        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.OnButtonClick -= (HandlePlayButtonClicked);
            }
        }

        private void OnEnable()
        {
            playButton.SetUp(UserData.Level);
        }

        private void HandlePlayButtonClicked()
        {
            OnPlayClicked?.Invoke();
        }
    }
}
