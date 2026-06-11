using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VcGame.Gameplay.Services;

namespace VcGame.Gameplay
{
    public class InGameUIManager : MonoBehaviour
    {
        [SerializeField] private BoosterButtonContainer boosterButtonContainer;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private Button settingButton;

        public void Initialize(BoosterManager boosterManager, IBoosterInventory boosterInventory, GameStatusService gameStatusService)
        {
            if (boosterButtonContainer != null)
            {
                boosterButtonContainer.Initialize(boosterManager, boosterInventory, gameStatusService);
            }
        }

        public void SetUp(int level)
        {
            levelText.text = $"Level {level}";
        }
    }
}