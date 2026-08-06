using System;
using System.Collections.Generic;
using BallSort.GameData;
using Dreamteck;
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
            Analytics.GameScreenAnalytics.Click(VCGames.LiveOps.Analytics.Game.ElementId.BtnPlay);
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
        
        private LevelType GetLevelType(int levelIndex)
        {
            var data = LevelLoader.Load(levelIndex);
            return data?.levelType ?? LevelType.Normal;
        }
    }
}