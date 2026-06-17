using System;
using MNV;
using UnityEngine;
using VcGame.Adapter;
using VcGame.OutGame;

namespace VcGame.GameFlow
{
    public class PlaySceneController : MonoBehaviour
    {
        [SerializeField] private OutGameManager outGameManager;
        [SerializeField] private InGameManager inGameManager;
        [SerializeField] private int forcePlayLevel = 10;

        private void Awake()
        {
            forcePlayLevel = GameConfigAdapter.levelForcePlay;
        }

        private void Start()
        {
            if (outGameManager != null)
            {
                outGameManager.OnPlayClicked += HandlePlayClicked;
            }

            int currentLevel = UserData.Level;
            if (currentLevel < forcePlayLevel)
            {
                GotoInGame(currentLevel);
            }
            else
            {
                GotoOutGame();
            }
        }

        private void OnDestroy()
        {
            if (outGameManager != null)
            {
                outGameManager.OnPlayClicked -= HandlePlayClicked;
            }
        }

        private void HandlePlayClicked()
        {
            int currentLevel = UserData.Level;
            GotoInGame(currentLevel);
        }

        public void AfterLevel()
        {
            int currentLevel = UserData.Level;
            if (currentLevel < forcePlayLevel)
            {
                GotoInGame(currentLevel);
            }
            else
            {
                GotoOutGame();
            }
        }

        public void GotoInGame(int levelIndex)
        {
            ToggleInGame(levelIndex);
        }

        public void GotoOutGame()
        {
            ToggleOutGame();
        }

        public void GotoHome()
        {
            GotoOutGame();
        }

        private void ToggleInGame(int levelIndex)
        {
            if (outGameManager != null)
            {
                outGameManager.gameObject.SetActive(false);
            }

            if (inGameManager != null)
            {
                inGameManager.gameObject.SetActive(true);
                inGameManager.StartLevel(levelIndex);
            }
        }

        private void ToggleOutGame()
        {
            if (inGameManager != null)
            {
                inGameManager.gameObject.SetActive(false);
            }

            if (outGameManager != null)
            {
                outGameManager.gameObject.SetActive(true);
            }
        }
    }
}