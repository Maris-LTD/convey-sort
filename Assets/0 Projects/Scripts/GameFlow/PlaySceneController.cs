using System.Collections;
using UnityEngine;
using VcGame.OutGame;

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

            int currentLevel = MNV.UserData.Level;
            if (currentLevel < forcePlayLevel)
            {
                StartInGame(currentLevel);
            }
            else
            {
                StartOutGame();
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
            int currentLevel = MNV.UserData.Level;
            StartInGame(currentLevel);
        }

        private void StartInGame(int level)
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

        private IEnumerator CoStartLevel(int level)
        {
            yield return new WaitForEndOfFrame();
            if (inGameManager != null)
            {
                inGameManager.StartLevel(level);
            }
        }

        private void StartOutGame()
        {
            if (inGameManager != null)
            {
                inGameManager.gameObject.SetActive(false);
            }

            if (outGameManager != null)
            {
                outGameManager.gameObject.SetActive(true);
                outGameManager.GotoHome();
            }
        }
    }
}