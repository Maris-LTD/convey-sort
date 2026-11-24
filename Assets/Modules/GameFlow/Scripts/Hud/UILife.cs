using System;
using System.Collections;
using Electron.Eject;
using Games.Core.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class UILife : MonoBehaviour
    {
        [SerializeField] private TMP_Text txtLife;
        [SerializeField] private TMP_Text txtTimer;
        [SerializeField] private TMP_Text txtUnlimitedTimer;
        [SerializeField] private bool isPopup;
        [SerializeField] private GameObject timeLives;
        [SerializeField] private GameObject numberLives;
        [SerializeField] private GameObject plusIcon;
        
        [Inject] private readonly IGameLiveData _lives;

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
            _lives.OnLifeChange += Refresh;

            Refresh();

            timerCoroutine = StartCoroutine(CoUpdateTimer());
        }

        private void OnDisable()
        {
            _lives.OnLifeChange -= Refresh;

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
            if (_lives.IsUnlimitedLive)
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
                txtLife.text = $"{_lives.Life}";
                if (plusIcon != null)
                {
                    plusIcon.SetActive(_lives.Life < _lives.MaxLife);
                }
            }

            UpdateTimer();
        }

        private void UpdateTimer()
        {
            if (_lives.IsUnlimitedLive)
            {
                TimeSpan remain = _lives.GetUnlimitedLifeRemaining();

                string formatted = isPopup
                    ? $"Unlimited Lives:\n{FormatRemain(remain)}"
                    : FormatRemain(remain);

                if (txtTimer != null)
                    txtTimer.text = formatted;
                if (txtUnlimitedTimer != null)
                    txtUnlimitedTimer.text = formatted;

                return;
            }

            TimeSpan lifeRemain = _lives.GetLifeCountdown();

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

        private static string FormatRemain(TimeSpan t) => LifeTimeText.Format(t);
    }
}