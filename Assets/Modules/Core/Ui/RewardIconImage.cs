using Electron.Eject;
using Games.Core.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Core.Ui
{
    [RequireComponent(typeof(Image))]
    public class RewardIconImage : MonoBehaviour
    {
        [SerializeField] private ItemType itemType;

        [Inject] private readonly IRewardIconProvider _icons;

        private void Awake()
        {
            if (_icons != null)
                GetComponent<Image>().sprite = _icons.GetIcon(itemType);
        }
    }
}
