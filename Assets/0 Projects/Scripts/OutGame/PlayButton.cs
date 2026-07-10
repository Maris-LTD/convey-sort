using System;
using System.Collections.Generic;
using Dreamteck;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    public enum LevelType
    {
        Normal,
        Hard,
        SuperHard
    }

    [Serializable]
    public class PlayButtonGroup
    {
        public LevelType levelType;
        public GameObject group;
    }
    
    public sealed class PlayButton : MonoBehaviour
    {
        [SerializeField] private Button[] playButton;
        [SerializeField] private List<PlayButtonGroup> playButtonGroups;
        [SerializeField] private List<TMP_Text> levelTexts;
        
        public event Action OnButtonClick;

        private void Awake()
        {
            playButton.ForEach(x => x.onClick?.AddListener(PlayButtonClick));
        }

        private void OnDestroy()
        {
            playButton.ForEach(x => x.onClick?.RemoveListener(PlayButtonClick));
        }

        private void PlayButtonClick()
        {
            OnButtonClick?.Invoke();
        }

        public void SetUp(int levelIndex)
        {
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
        
        private int testing;
        
        private LevelType GetLevelType(int levelIndex)
        {
            if (levelIndex < 14) return LevelType.Normal;
            
            testing = levelIndex % 10;
            return testing switch
            {
                4 => LevelType.Hard,
                9 => LevelType.SuperHard,
                _ => LevelType.Normal
            };
        }
    }
}