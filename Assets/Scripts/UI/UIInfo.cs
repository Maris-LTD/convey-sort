using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MNV
{
    public class UIInfo : MonoBehaviour
    {
        [SerializeField] private Image imgAvatar;
        [SerializeField] private TextMeshProUGUI txtName;
        [SerializeField] private TMP_InputField tMP_Input;
        public bool isClickable;

        private void OnEnable()
        {
            UserData.OnAvatarChange += OnAvatarChange;
        }

        private void Awake()
        {
            if (isClickable)
            {
                GetComponent<Button>().onClick.AddListener(() =>
                {
                    PopupManager.Instance.Show<InfoPopup>();
                });
            }
        }

        private void Start()
        {
            imgAvatar.sprite = AvatarDatabase.GetAvatar(UserData.Data.avatarId);
            if (txtName != null)
                txtName.text = UserData.UserName;
            if (tMP_Input != null)
                tMP_Input.text = UserData.UserName;
        }

        private void OnAvatarChange(Sprite spr)
        {
            imgAvatar.sprite = spr;
            if (txtName != null)
                txtName.text = UserData.UserName;
        }

        private void OnDisable()
        {
            UserData.OnAvatarChange -= OnAvatarChange;
        }
    }
}
