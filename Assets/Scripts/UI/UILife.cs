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
        [SerializeField] private GameObject plusIcon;
        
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
                if (plusIcon != null)
                {
                    plusIcon.SetActive(false);   
                }
            }
            else
            {
                numberLives.SetActive(true);
                timeLives.SetActive(false);
                txtLife.text = $"{UserData.Data.life}";
                if (plusIcon != null)
                {
                    plusIcon.SetActive(UserData.Data.life < UserData.MAX_LIFE);
                }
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
                        $"Unlimited Lives:\n{FormatRemain(remain)}";
                }
                else
                {
                    txtTimer.text = FormatRemain(remain);
                }

                return;
            }

            TimeSpan lifeRemain = UserData.GetLifeCountdown();

            if (isPopup)
            {
                txtTimer.text =
                    lifeRemain <= TimeSpan.Zero
                        ? "You already have Max Lives."
                        : $"Time to next life:\n{FormatRemain(lifeRemain)}";
            }
            else
            {
                txtTimer.text =
                    lifeRemain <= TimeSpan.Zero
                        ? "FULL"
                        : FormatRemain(lifeRemain);
            }
        }

        private static string FormatRemain(TimeSpan t)
        {
            if (t < TimeSpan.Zero)
                t = TimeSpan.Zero;

            if (t.Days > 0)
                return $"{t.Days}d{t.Hours:00}h";

            if (t.Hours > 0)
                return $"{t.Hours}h{t.Minutes:00}m";

            return $"{t.Minutes:D2}:{t.Seconds:D2}";
        }
    }
}