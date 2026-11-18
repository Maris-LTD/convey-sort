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
        
        public RectTransform Rect => rect;

        public void Clear()
        {
            
        }
        
        public void Setup(int levelIndex, int currentLevel)
        {
            bool isNextOrPassed = levelIndex <= currentLevel;
            levelText.text = levelIndex.ToString();
            backgroundImage.sprite = isNextOrPassed ? nextSprite : defaultSprite;
            highlightObject.SetActive(levelIndex == currentLevel);
        }
    }
}