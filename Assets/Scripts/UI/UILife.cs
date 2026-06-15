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

        private Coroutine timerCoroutine;

        private void OnEnable()
        {
            UserData.OnLifeChange += Refresh;

            Refresh();

            timerCoroutine = StartCoroutine(CoUpdateTimer());
        }

        private void Awake()
        {
            if (!isPopup)
            {
                Button btn = GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.AddListener(() => PopupManager.Instance.Show<MoreLivesPopup>());
                }
            }
        }

        private void OnDisable()
        {
            UserData.OnLifeChange -= Refresh;

            if (timerCoroutine != null)
                StopCoroutine(timerCoroutine);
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
            txtLife.text =
                $"{UserData.Data.life}";

            UpdateTimer();
        }

        private void UpdateTimer()
        {
            TimeSpan remain = UserData.GetLifeCountdown();

            if (isPopup)
            {
                txtTimer.text =
                    remain == TimeSpan.Zero
                        ? "You already have Max Lives."
                        : $"Time to next life: \n{remain.Minutes:D2}:{remain.Seconds:D2}";
            }
            else
            {
                txtTimer.text =
                   remain == TimeSpan.Zero
                       ? "FULL"
                       : $"{remain.Minutes:D2}:{remain.Seconds:D2}";
            }
        }
    }
}