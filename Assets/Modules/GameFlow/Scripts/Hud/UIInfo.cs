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
        [SerializeField] private TextMeshProUGUI txtDays;
        [SerializeField] private TMP_InputField tMP_Input;
        public bool isClickable;

        [Header("Golden Profile")] [SerializeField]
        private GameObject goldenFrame;

        [SerializeField] private GameObject normalFrame;
        [SerializeField] private TextMeshProUGUI txtGoldenName;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IAvatarProvider _avatars;
        [Inject] private readonly IPlayerActivityLog _activityLog;

        private void OnEnable()
        {
            _gameUserData.OnAvatarChange += OnAvatarChange;
            _gameUserData.OnNameChange += OnNameChange;
            _gameUserData.OnProfileStyleChange += RefreshProfileStyle;
            if (imgAvatar != null && _avatars != null)
                imgAvatar.sprite = _avatars.GetAvatar(_gameUserData.AvatarId);
            RefreshName();
            RefreshDays();
            RefreshProfileStyle();
        }

        private void Awake()
        {
            if (isClickable && TryGetComponent<Button>(out var button))
            {
                button.onClick.AddListener(OnProfileClicked);
            }
        }

        private void OnProfileClicked()
        {
            if (SettingsPage.ActiveScreenMode == SettingsScreenMode.ProfileAndSettings &&
                !PageManager.IsNullUnchecked &&
                PageManager.Instance != null)
            {
                PageManager.Instance.Open(PageIds.Settings, force: true);
                return;
            }

            PopupManager.Instance.Show<InfoPopup>();
        }

        private void OnAvatarChange(Sprite spr)
        {
            if (imgAvatar != null && spr != null)
                imgAvatar.sprite = spr;
            RefreshName();
        }

        private void OnNameChange(string _)
        {
            RefreshName();
        }

        private void RefreshName()
        {
            if (txtName != null)
                txtName.text = _gameUserData.UserName;
            if (txtGoldenName != null)
                txtGoldenName.text = _gameUserData.UserName;
        }

        private void RefreshDays()
        {
            if (txtDays == null)
                return;

            int days = _activityLog != null ? _activityLog.DaysSinceInstall : 0;
            txtDays.text = $"{days} Days";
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
            _gameUserData.OnNameChange -= OnNameChange;
            _gameUserData.OnProfileStyleChange -= RefreshProfileStyle;
        }
    }
}