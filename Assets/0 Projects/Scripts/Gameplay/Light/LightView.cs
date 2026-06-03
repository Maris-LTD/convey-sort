using TMPro;
using UnityEngine;

namespace VcGame.Gameplay
{
    public class LightView : MonoBehaviour
    {
        [SerializeField] private TMP_Text numberText;

        private void OnEnable()
        {
            HolderManager.OnMoversCountChanged += UpdateMoversCount;
        }

        private void OnDisable()
        {
            HolderManager.OnMoversCountChanged -= UpdateMoversCount;
        }

        private void UpdateMoversCount(int activeCount, int maxCount)
        {
            if (numberText != null)
            {
                numberText.text = $"{activeCount}/{maxCount}";
            }
        }

        public void Bind()
        {
            
        }
        
        public void SetNumber(int number)
        {
            
        }
    }
}