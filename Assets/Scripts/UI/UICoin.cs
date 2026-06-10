using System;
using UnityEngine;
using TMPro;

namespace MNV
{
    public class UICoin : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI txtCoin;
        [SerializeField] private bool isOpenShop;
        private void OnEnable()
        {
            UserData.OnCoinChange += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            UserData.OnCoinChange -= Refresh;
        }

        private void Start()
        {
            if (isOpenShop)
            {
                GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
                {
                    PageManager.Instance.Open(PageType.Shop);
                });
            }
        }

        private void Refresh()
        {
            txtCoin.text = FormatNumber(UserData.Data.coin);
        }

        public string FormatNumber(long value)
        {
            if (value < 10000)
                return value.ToString();

            if (value < 1000000)
                return Format(value / 1000f, "K");

            if (value < 1000000000)
                return Format(value / 1000000f, "M");

            if (value < 1000000000000)
                return Format(value / 1000000000f, "B");

            return Format(value / 1000000000000f, "T");
        }

        private string Format(float value, string suffix)
        {
            if (value >= 100)
                return Mathf.Floor(value).ToString("0") + suffix;

            if (value >= 10)
                return value.ToString("0.#") + suffix;

            return value.ToString("0.##") + suffix;
        }
    }
}