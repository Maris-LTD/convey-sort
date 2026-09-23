using System;
using System.Collections.Generic;
using BallSort.GameData;
using Dreamteck;
using Electron.Eject;
using Games.Core.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    [Serializable]
    public class PlayButtonGroup
    {
        public LevelType levelType;
        public GameObject group;
    }
    
    public sealed class PlayButton : MonoBehaviour
    {
        private static readonly int _setUp = Animator.StringToHash("SetUp");
        [SerializeField] private Button[] playButton;
        [SerializeField] private List<PlayButtonGroup> playButtonGroups;
        [SerializeField] private List<TMP_Text> levelTexts;
        [SerializeField] private Animator animator;
        
        public event Action OnButtonClick;

        [Inject] private readonly IGameUserData _gameUserData;

        private int _lastLevelIndex;

        private void Awake()
        {
            playButton.ForEach(x => x.onClick?.AddListener(PlayButtonClick));
            SetUpLevel(_gameUserData.Level - 1);
        }

        private void OnDestroy()
        {
            playButton.ForEach(x => x.onClick?.RemoveListener(PlayButtonClick));
        }

        private void PlayButtonClick()
        {
            Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnPlay);
            OnButtonClick?.Invoke();
        }

        public bool StartSetUpAnimation()
        {
            int currentLevelIndex = _gameUserData.Level;
            if (_lastLevelIndex == currentLevelIndex)
            {
                return false;
            }

            if (_lastLevelIndex == 0)
            {
                SetUpLevel(_gameUserData.Level - 1);
            }
            animator.SetTrigger(_setUp);
            return true;
        }

        public void SetUp()
        {
            SetUpLevel(_gameUserData.Level);
        }

        public void SetUpLevel(int levelIndex)
        {
            _lastLevelIndex = levelIndex;
            var levelType = GetLevelType(levelIndex);
            
            foreach (var playButtonGroup in playButtonGroups)
            {
                playButtonGroup.group.SetActive(playButtonGroup.levelType == levelType);
            }
            
            levelTexts.ForEach(x => x.text = "Level " + levelIndex);
        }

        public void SetInteract(bool interact)
        {
            playButton.ForEach(x => x.interactable = interact);
        }
        
        private LevelType GetLevelType(int levelIndex)
        {
            var data = LevelLoader.Load(levelIndex);
            return data?.levelType ?? LevelType.Normal;
        }
    }
}