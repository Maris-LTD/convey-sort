using MNV;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace VcGame.OutGame
{
    public class HomePage : SlidePage
    {
        [SerializeField] private Button playButton;

        public event Action OnPlayClicked;

        protected override void Awake()
        {
            base.Awake();
            if (playButton != null)
            {
                playButton.onClick.AddListener(HandlePlayButtonClicked);
            }
        }

        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(HandlePlayButtonClicked);
            }
        }

        private void HandlePlayButtonClicked()
        {
            OnPlayClicked?.Invoke();
        }
    }
}
