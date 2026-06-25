using MNV;
using System;
using UnityEngine;

namespace BallSort.OutGame
{
    public class HomePage : SlidePage
    {
        [SerializeField] private PlayButton playButton;
        [SerializeField] private LevelChainController levelChain;
        [SerializeField] private float sceneEntryDelay = 3f;

        public event Action OnPlayClicked;

        public void ShowSceneEntry()
        {
            if (levelChain != null)
            {
                levelChain.Show(sceneEntryDelay);
            }
        }

        public override void Show(bool fromRight)
        {
            base.Show(fromRight);
            if (levelChain != null)
            {
                levelChain.Show(0f);
            }
        }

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
