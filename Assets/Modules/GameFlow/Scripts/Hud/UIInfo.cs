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

        [Header("Golden Profile")] [SerializeField]
        private GameObject goldenFrame;

        [SerializeField] private GameObject normalFrame;
        [SerializeField] private TextMeshProUGUI txtGoldenName;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IAvatarProvider _avatars;

        private void OnEnable()
        {
            _gameUserData.OnAvatarChange += OnAvatarChange;
            _gameUserData.OnProfileStyleChange += RefreshProfileStyle;
            imgAvatar.sprite = _avatars.GetAvatar(_gameUserData.AvatarId);
            RefreshName();
            if (tMP_Input != null)
                tMP_Input.text = _gameUserData.UserName;
            RefreshProfileStyle();
        }

        private void Awake()
        {
            if (isClickable)
            {
                GetComponent<Button>().onClick.AddListener(() => { PopupManager.Instance.Show<InfoPopup>(); });
            }
        }

        private void OnAvatarChange(Sprite spr)
        {
            imgAvatar.sprite = spr;
            RefreshName();
        }

        private void RefreshName()
        {
            if (txtName != null)
                txtName.text = _gameUserData.UserName;
            if (txtGoldenName != null)
                txtGoldenName.text = _gameUserData.UserName;
        }

        private void RefreshProfileStyle()
        {
            bool golden = _gameUserData.HasGoldenProfile;
            SetActive(goldenFrame, golden);
            SetActive(normalFrame, !golden);

            if (txtGoldenName == null)
                return;

            txtGoldenName.gameObject.SetActive(golden);
            if (txtName != null)
                txtName.gameObject.SetActive(!golden);

            if (tMP_Input != null && txtGoldenName != null && txtName != null)
            {
                tMP_Input.textComponent = golden ? txtGoldenName : txtName;
            }
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null)
                target.SetActive(active);
        }

        private void OnDisable()
        {
            _gameUserData.OnAvatarChange -= OnAvatarChange;
            _gameUserData.OnProfileStyleChange -= RefreshProfileStyle;
        }
    }
}