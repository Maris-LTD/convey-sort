using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class LevelNode : MonoBehaviour
    {
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Sprite defaultSprite;
        [SerializeField] private Sprite nextSprite;
        [SerializeField] private RectTransform rect;
        [SerializeField] private GameObject highlightObject;
        [SerializeField] private GameObject completedGroup;
        [SerializeField] private GameObject currentGroup;
        [SerializeField] private GameObject lockedGroup;
        [SerializeField] private TMP_Text[] stateLevelTexts;
        
        public RectTransform Rect => rect;

        public void Clear()
        {
            
        }
        
        public void Setup(int levelIndex, int currentLevel)
        {
            if (completedGroup != null || currentGroup != null || lockedGroup != null)
            {
                if (completedGroup != null) completedGroup.SetActive(levelIndex < currentLevel);
                if (currentGroup != null) currentGroup.SetActive(levelIndex == currentLevel);
                if (lockedGroup != null) lockedGroup.SetActive(levelIndex > currentLevel);
                if (stateLevelTexts != null)
                {
                    string text = levelIndex.ToString();
                    for (int i = 0; i < stateLevelTexts.Length; i++)
                    {
                        if (stateLevelTexts[i] != null) stateLevelTexts[i].text = text;
                    }
                }
                return;
            }

            bool isNextOrPassed = levelIndex <= currentLevel;
            levelText.text = levelIndex.ToString();
            backgroundImage.sprite = isNextOrPassed ? nextSprite : defaultSprite;
            highlightObject.SetActive(levelIndex == currentLevel);
        }
    }
}