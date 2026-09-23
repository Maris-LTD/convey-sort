using Games.Core.Services;
using UnityEngine;
using TMPro;
using BallSort;
using Electron.Eject;

namespace MNV
{
    public class UICoin : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI txtCoin;
        [SerializeField] private GameObject plusIcon;
        [SerializeField] private bool isOpenShop;

        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IGamePopup _gamePopup;

        private void OnEnable()
        {
            UserData.OnCoinChange += Refresh;
            Refresh();

            if (plusIcon != null)
            {
                plusIcon.SetActive(isOpenShop);
            }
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
                    if (PageManager.Instance.gameObject.activeInHierarchy)
                    {
                        PageManager.Instance.Open(PageType.Shop);
                    }
                    else
                    {
                        _gamePopup.Show<MiniShopPopup>();
                    }
                });
            }
        }

        public void Refresh()
        {
            int coin = _gameCoinData != null ? _gameCoinData.DisplayCoin : UserData.Data.coin;
            txtCoin.text = FormatNumber(coin);
        }

        private string FormatNumber(long value)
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