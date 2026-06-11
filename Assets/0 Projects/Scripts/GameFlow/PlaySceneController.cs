using System.Collections;
using UnityEngine;
using VcGame.OutGame;
using MNV;

namespace VcGame.GameFlow
{
    public class PlaySceneController : MonoBehaviour
    {
        [SerializeField] private OutGameManager outGameManager;
        [SerializeField] private InGameManager inGameManager;
        [SerializeField] private int forcePlayLevel = 10;

        private void Start()
        {
            if (outGameManager != null)
            {
                outGameManager.OnPlayClicked += HandlePlayClicked;
            }

            int currentLevel = UserData.Level;
            if (currentLevel < forcePlayLevel)
            {
                StartInGame(currentLevel, false);
            }
            else
            {
                StartOutGame(false);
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
            StartInGame(currentLevel);
        }

        private void StartInGame(int level, bool useTransition = true)
        {
            if (useTransition)
            {
                StartCoroutine(CoTransitionToInGame(level));
            }
            else
            {
                ToggleInGame(level);
            }
        }

        private void ToggleInGame(int level)
        {
            if (outGameManager != null)
            {
                outGameManager.gameObject.SetActive(false);
            }

            if (inGameManager != null)
            {
                bool wasActive = inGameManager.gameObject.activeSelf;
                inGameManager.gameObject.SetActive(true);

                if (!wasActive)
                {
                    StartCoroutine(CoStartLevel(level));
                }
                else
                {
                    inGameManager.StartLevel(level);
                }
            }
        }

        private IEnumerator CoTransitionToInGame(int level)
        {
            var loadingPopup = PopupManager.Instance.Show<LoadingPopup>();
            if (loadingPopup != null)
            {
                loadingPopup.StartManualLoading();
                yield return new WaitForSeconds(1.2f);
                
                loadingPopup.TweenProgress(1f, 1.0f);
                yield return new WaitForSeconds(1.0f);
            }

            ToggleInGame(level);

            yield return new WaitForSeconds(0.3f);

            if (loadingPopup != null)
            {
                loadingPopup.FinishManualLoading();
            }
        }

        private IEnumerator CoStartLevel(int level)
        {
            yield return new WaitForEndOfFrame();
            if (inGameManager != null)
            {
                inGameManager.StartLevel(level);
            }
        }

        private void StartOutGame(bool useTransition = true)
        {
            if (useTransition)
            {
                StartCoroutine(CoTransitionToOutGame());
            }
            else
            {
                ToggleOutGame();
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

        private IEnumerator CoTransitionToOutGame()
        {
            var loadingPopup = PopupManager.Instance.Show<LoadingPopup>();
            if (loadingPopup != null)
            {
                loadingPopup.StartManualLoading();
                yield return new WaitForSeconds(1.2f);
                
                loadingPopup.TweenProgress(1f, 1.0f);
                yield return new WaitForSeconds(1.0f);
            }

            ToggleOutGame();

            yield return new WaitForSeconds(0.3f);

            if (loadingPopup != null)
            {
                loadingPopup.FinishManualLoading();
            }
        }
    }
}