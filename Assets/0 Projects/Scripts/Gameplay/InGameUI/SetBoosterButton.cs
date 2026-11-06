using Electron.Eject;
using Games.Core.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class SetBoosterButton : MonoBehaviour
    {
        private static readonly BoosterType[] AllBoosterTypes =
        {
            BoosterType.Undo,
            BoosterType.Shuffle,
            BoosterType.AddSlot,
            BoosterType.RemoveColor,
        };

        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private Button setButton;

        [Inject] private readonly IBallSortBoosterData _boosterData;

        private void Awake()
        {
            setButton.onClick.AddListener(HandleSetBooster);
        }

        private void OnDestroy()
        {
            setButton.onClick.RemoveListener(HandleSetBooster);
        }

        private void HandleSetBooster()
        {
            if (inputField == null || _boosterData == null)
                return;

            if (!int.TryParse(inputField.text, out int target))
                return;

            target = Mathf.Max(0, target);

            var activeBoosters = BoosterAvailability.ActiveBoosters;
            for (int i = 0; i < activeBoosters.Count; i++)
            {
                BoosterType type = activeBoosters[i];
                int current = _boosterData.GetBoosterAmount(type);

                if (target > current)
                    _boosterData.AddQuantity(type, target - current);
                else if (target < current)
                    _boosterData.SpendBooster(type, current - target);
            }
        }
    }
}
