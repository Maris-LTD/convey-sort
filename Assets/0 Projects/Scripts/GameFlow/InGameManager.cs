using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using VcGame.Gameplay.Events;

namespace VcGame.GameFlow
{
    public class InGameManager : MonoBehaviour
    {
        [SerializeField] private Button continueButton;
        [SerializeField] private Button nextButton;

        public event System.Action OnGameWon;
        public event System.Action OnGameLost;

        private bool _isGameLost;
        private int _currentLevelIndex = 1;

        public void StartLevel(int levelIndex)
        {
            GameplayEventBus.Publish(new PlayLevelEvent { LevelIndex = levelIndex });
        }

        private void Awake()
        {
            Application.targetFrameRate = 60;
        }

        private void Start()
        {
            GameplayEventBus.Subscribe<GameWonEvent>(HandleGameWonEvent);
            GameplayEventBus.Subscribe<GameLostEvent>(HandleGameLostEvent);
            GameplayEventBus.Subscribe<LevelSetUpEvent>(HandleLevelSetUpEvent);
            GameplayEventBus.Subscribe<PlayLevelEvent>(HandlePlayLevelEvent);

            if (continueButton != null)
            {
                continueButton.onClick.AddListener(HandleContinueButtonClicked);
                continueButton.gameObject.SetActive(false);
            }

            if (nextButton != null)
            {
                nextButton.onClick.AddListener(HandleNextButtonClicked);
                nextButton.gameObject.SetActive(false);
            }

            StartCoroutine(CoStartFirstLevel());
        }

        private IEnumerator CoStartFirstLevel()
        {
           yield return new WaitForEndOfFrame();
           StartLevel(1);
        }

        private void OnDestroy()
        {
            GameplayEventBus.Unsubscribe<GameWonEvent>(HandleGameWonEvent);
            GameplayEventBus.Unsubscribe<GameLostEvent>(HandleGameLostEvent);
            GameplayEventBus.Unsubscribe<LevelSetUpEvent>(HandleLevelSetUpEvent);
            GameplayEventBus.Unsubscribe<PlayLevelEvent>(HandlePlayLevelEvent);

            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(HandleContinueButtonClicked);
            }

            if (nextButton != null)
            {
                nextButton.onClick.RemoveListener(HandleNextButtonClicked);
            }
        }

        private void Update()
        {
            if (_isGameLost)
            {
#if ENABLE_INPUT_SYSTEM
                if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.cKey.wasPressedThisFrame)
#else
                if (Input.GetKeyDown(KeyCode.C))
#endif
                {
                    Debug.Log("[InGameManager] Continue key pressed.");
                    HandleContinueButtonClicked();
                }
            }
        }

        private void HandleContinueButtonClicked()
        {
            _isGameLost = false;
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(false);
            }
            GameplayEventBus.Publish(new ContinueGameEvent());
        }

        private void HandleNextButtonClicked()
        {
            if (nextButton != null)
            {
                nextButton.gameObject.SetActive(false);
            }
            
            var nextLevel = _currentLevelIndex + 1;
            if (nextLevel > 3)
            {
                nextLevel = 1;
            }
            StartLevel(nextLevel);
        }

        private void HandleGameWonEvent(GameWonEvent evt)
        {
            Debug.Log("[InGameManager] Level Won Flow started.");
            if (nextButton != null)
            {
                nextButton.gameObject.SetActive(true);
            }
            OnGameWon?.Invoke();
        }

        private void HandleGameLostEvent(GameLostEvent evt)
        {
            Debug.Log("[InGameManager] Level Lost Flow started.");
            _isGameLost = true;
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(true);
            }
            OnGameLost?.Invoke();
        }

        private void HandleLevelSetUpEvent(LevelSetUpEvent evt)
        {
            _isGameLost = false;
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(false);
            }
            if (nextButton != null)
            {
                nextButton.gameObject.SetActive(false);
            }
        }

        private void HandlePlayLevelEvent(PlayLevelEvent evt)
        {
            _currentLevelIndex = evt.LevelIndex;
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(false);
            }
            if (nextButton != null)
            {
                nextButton.gameObject.SetActive(false);
            }
        }
    }
}