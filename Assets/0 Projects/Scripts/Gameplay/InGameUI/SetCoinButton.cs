using Electron.Eject;
using Games.Core.Services;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class SetCoinButton : MonoBehaviour
    {
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private Button setButton;

        [Inject] private readonly IGameCoinData _coinData;

        private void Awake()
        {
            setButton.onClick.AddListener(HandleSetCoin);
        }

        private void OnDestroy()
        {
            setButton.onClick.RemoveListener(HandleSetCoin);
        }

        private void HandleSetCoin()
        {
            if (!int.TryParse(inputField.text, out int target))
                return;

            target = Mathf.Max(0, target);

            _coinData.ReleaseCache(_coinData.CachedCoin);
            _coinData.AddCoin(target - UserData.Data.coin);
        }
    }
}
