using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Games.Modules.GameFlow
{
    public class UIInfo : MonoBehaviour
    {
        [SerializeField] private Image imgAvatar;
        [SerializeField] private TextMeshProUGUI txtName;
        [SerializeField] private TMP_InputField tMP_Input;
        public bool isClickable;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IAvatarProvider _avatars;

        private void OnEnable()
        {
            _gameUserData.OnAvatarChange += OnAvatarChange;
            imgAvatar.sprite = _avatars.GetAvatar(_gameUserData.AvatarId);
            if (txtName != null)
                txtName.text = _gameUserData.UserName;
            if (tMP_Input != null)
                tMP_Input.text = _gameUserData.UserName;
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

        private void OnAvatarChange(Sprite spr)
        {
            imgAvatar.sprite = spr;
            if (txtName != null)
                txtName.text = _gameUserData.UserName;
        }

        private void OnDisable()
        {
            _gameUserData.OnAvatarChange -= OnAvatarChange;
        }
    }
}
