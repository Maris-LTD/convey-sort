using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class UILife : MonoBehaviour
    {
        [SerializeField] private TMP_Text txtLife;
        [SerializeField] private TMP_Text txtTimer;
        [SerializeField] private bool isPopup;
        [SerializeField] private GameObject timeLives;
        [SerializeField] private GameObject numberLives;
        
        private Coroutine timerCoroutine;

        private void Awake()
        {
            if (!isPopup)
            {
                Button btn = GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.AddListener(() =>
                        PopupManager.Instance.Show<MoreLivesPopup>());
                }
            }
        }

        private void OnEnable()
        {
            UserData.OnLifeChange += Refresh;

            Refresh();

            timerCoroutine = StartCoroutine(CoUpdateTimer());
        }

        private void OnDisable()
        {
            UserData.OnLifeChange -= Refresh;

            if (timerCoroutine != null)
            {
                StopCoroutine(timerCoroutine);
                timerCoroutine = null;
            }
        }

        private IEnumerator CoUpdateTimer()
        {
            WaitForSeconds wait = new WaitForSeconds(1);

            while (true)
            {
                UpdateTimer();
                yield return wait;
            }
        }

        private void Refresh()
        {
            if (UserData.IsUnlimitedLife)
            {
                // txtLife.text = "∞";
                numberLives.SetActive(false);
                timeLives.SetActive(true);
            }
            else
            {
                numberLives.SetActive(true);
                timeLives.SetActive(false);
                txtLife.text = $"{UserData.Data.life}";
            }

            UpdateTimer();
        }

        private void UpdateTimer()
        {
            if (UserData.IsUnlimitedLife)
            {
                TimeSpan remain = UserData.GetUnlimitedLifeRemaining();

                if (isPopup)
                {
                    txtTimer.text =
                        $"Unlimited Lives:\n{remain.Minutes:D2}:{remain.Seconds:D2}";
                }
                else
                {
                    txtTimer.text =
                        $"{remain.Minutes:D2}:{remain.Seconds:D2}";
                }

                return;
            }

            TimeSpan lifeRemain = UserData.GetLifeCountdown();

            if (isPopup)
            {
                txtTimer.text =
                    lifeRemain == TimeSpan.Zero
                        ? "You already have Max Lives."
                        : $"Time to next life:\n{lifeRemain.Minutes:D2}:{lifeRemain.Seconds:D2}";
            }
            else
            {
                txtTimer.text =
                    lifeRemain == TimeSpan.Zero
                        ? "FULL"
                        : $"{lifeRemain.Minutes:D2}:{lifeRemain.Seconds:D2}";
            }
        }
    }
}