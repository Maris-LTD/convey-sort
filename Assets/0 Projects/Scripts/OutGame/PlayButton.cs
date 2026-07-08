using System;
using System.Collections.Generic;
using Dreamteck;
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
        }

        public void SetInteract(bool interact)
        {
            playButton.ForEach(x => x.interactable = interact);
        }
        
        private int testing = 0;
        
        private LevelType GetLevelType(int levelIndex)
        {
            testing = (testing + 1) % 3;
            return testing switch
            {
                0 => LevelType.Normal,
                1 => LevelType.Hard,
                2 => LevelType.SuperHard,
                _ => LevelType.Normal
            };
        }
    }
}