using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    public class BattlePassBonusBankView : MonoBehaviour
    {
        [SerializeField] private GameObject closedRoot;
        [SerializeField] private GameObject openRoot;
        [SerializeField] private Button activateButton;
        [SerializeField] private Slider keysSlider;
        [SerializeField] private TextMeshProUGUI keysText;
        [SerializeField] private GameObject coinsBadge;
        [SerializeField] private TextMeshProUGUI coinsText;

        private Action _onActivate;

        public float Height => ((RectTransform)transform).rect.height;

        private void Awake()
        {
            if (activateButton != null)
                activateButton.onClick.AddListener(() => _onActivate?.Invoke());
        }

        public void Refresh(BattlePassSnapshot snapshot, bool canActivate, Action onActivate)
        {
            _onActivate = onActivate;
            bool open = snapshot.IsPremium;
            SetActive(openRoot, open);
            SetActive(closedRoot, !open);

            if (activateButton != null)
                activateButton.interactable = canActivate;

            if (open)
                RefreshOpen(snapshot);
        }

        private void RefreshOpen(BattlePassSnapshot snapshot)
        {
            int perPayout = Mathf.Max(0, snapshot.BankKeysPerPayout);
            int leftover = perPayout > 0 ? snapshot.BankKeys % perPayout : 0;

            if (keysSlider != null)
            {
                keysSlider.minValue = 0f;
                keysSlider.maxValue = 1f;
                keysSlider.value = perPayout > 0 ? (float)leftover / perPayout : 0f;
            }

            if (keysText != null)
                keysText.text = $"{leftover}/{perPayout}";

            SetActive(coinsBadge, snapshot.BankCoins > 0);
            if (coinsText != null)
                coinsText.text = snapshot.BankCoins.ToString();
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null)
                target.SetActive(active);
        }
    }
}
