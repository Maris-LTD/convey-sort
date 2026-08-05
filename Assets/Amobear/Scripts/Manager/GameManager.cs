using DG.Tweening;

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ColorAMBPuzzle
{
    public enum GameState
    {
        MainMenu = 0,
        Playing = 1,
        Paused = 2,
        Win = 3,
        Lose = 4,
    }

    public class GameManager : SingletonMono<GameManager>
    {

        private static GameState gameState = GameState.MainMenu;
        public static event Action<GameState> OnGameStateChange;
        public static GameState GameState { get => gameState; }

        private void Awake()
        {
            DOTween.SetTweensCapacity(1500, 500);
        }

        private void Init()
        {
            //Debug.unityLogger.logEnabled = false;
            SetGameState(GameState.MainMenu);
        }

        public void SetGameState(GameState newState)
        {
            if (gameState == newState) return;
            gameState = newState;
            OnGameStateChange?.Invoke(gameState);
        }
    }
}
