using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class AvatarCell : MonoBehaviour
    {
        [SerializeField] private int id;
        [SerializeField] private GameObject tickDone;
        [SerializeField] private GameObject imgLock;
        [SerializeField] private Image img;
        private EditInfoPopup popup;

        [Inject] private readonly IGameUserData _gameUserData;

        private void Awake()
        {
            Button btn = GetComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                Debug.Log($"AvatarCell Clicked: {id}");
                if (_gameUserData.IsAvatarUnlocked(id))
                {
                    popup.CellClick(id, img.sprite);
                }
                else
                {
                    Debug.Log($"Failed AvatarCell Clicked: {id}");
                }
            });
        }

        public void Init(EditInfoPopup popup)
        {
            this.popup = popup;
            Refersh(_gameUserData.AvatarId);
        }

        public void Refersh(int idClick)
        {
            imgLock.SetActive(!_gameUserData.IsAvatarUnlocked(id));

            tickDone.SetActive(idClick == id);
        }
    }
}
