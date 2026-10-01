using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [Serializable]
    public class PlayButtonGroup
    {
        public LevelDifficulty levelType;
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
        [Inject] private readonly ILevelSession _levelSession;

        private int _lastLevelIndex;

        private void Awake()
        {
            foreach (Button button in playButton)
                button.onClick?.AddListener(PlayButtonClick);
            SetUpLevel(_gameUserData.Level - 1);
        }

        private void OnDestroy()
        {
            foreach (Button button in playButton)
                button.onClick?.RemoveListener(PlayButtonClick);
        }

        private void PlayButtonClick()
        {
            GameFlowAnalytics.Click(GameFlowAnalytics.BtnPlay);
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
            foreach (Button button in playButton)
                button.interactable = interact;
        }
        
        private LevelDifficulty GetLevelType(int levelIndex)
        {
            return _levelSession?.GetDifficulty(levelIndex) ?? LevelDifficulty.Normal;
        }
    }
}