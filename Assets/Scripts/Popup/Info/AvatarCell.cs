using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class AvatarCell : MonoBehaviour
    {
        [SerializeField] private int id;
        [SerializeField] private GameObject tickDone;
        [SerializeField] private GameObject imgLock;
        [SerializeField] private Image img;
        private EditInfoPopup popup;

        private void Awake()
        {
            Button btn = GetComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                Debug.Log($"AvatarCell Clicked: {id}");
                if (UserData.IsAvatarUnlocked(id))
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
            Refersh(UserData.Data.avatarId);
        }

        public void Refersh(int idClick)
        {
            imgLock.SetActive(!UserData.IsAvatarUnlocked(id));

            tickDone.SetActive(idClick == id);
        }
    }
}
