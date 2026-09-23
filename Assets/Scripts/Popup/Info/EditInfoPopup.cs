using Games.Core.Ui;
using Games.Core.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Electron.Eject;
using BallSort;
using Games.Core.Services;

namespace MNV
{
    [PopupPath("UI/Popups/EditInfoPopup")]
    public class EditInfoPopup : PopupBase
    {
        [SerializeField] private Image img;
        [SerializeField] private TMP_InputField usernameInput;
        [SerializeField] private AvatarCell[] cells;
        [SerializeField] private Button btnSave;
        private int idClicked;
        private bool forceRename;
        [Inject] private readonly IGameToast _toast;

        private void OnEnable()
        {
            RestoreSavedAvatar();
            forceRename = UsernameValidator.IsDefaultName(UserData.Data.playerName);

            usernameInput.SetTextWithoutNotify(forceRename ? string.Empty : UserData.Data.playerName);
            RefreshCloseButtons();
        }

        private void RestoreSavedAvatar()
        {
            idClicked = UserData.Data.avatarId;

            Sprite saved = AvatarDatabase.GetAvatar(idClicked);
            if (saved != null)
                img.sprite = saved;

            if (cells == null)
                return;

            foreach (var cell in cells)
            {
                if (cell != null)
                    cell.Refersh(idClicked);
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            foreach (var cell in cells)
            {
                cell.Init(this);
            }

            usernameInput.characterLimit = UsernameValidator.MaxLength;
            usernameInput.onValueChanged.AddListener(OnUsernameChanged);

            btnSave.onClick.AddListener(OnClickSave);
        }

        public void CellClick(int id, Sprite spr)
        {
            img.sprite = spr;
            idClicked = id;
            foreach (var cell in cells)
            {
                cell.Refersh(id);
            }
        }

        public void OnClickSave()
        {
            string username = usernameInput.text;
            if (!UsernameValidator.IsValid(username, out string error))
            {
                _toast.Show(error);
                return;
            }

            if (idClicked != UserData.Data.avatarId || username != UserData.Data.playerName)
                UserData.UserChange(idClicked, img.sprite, username);

            forceRename = false;
            base.Hide();
        }

        public override void Hide()
        {
            if (forceRename)
            {
                _toast.Show("Please choose a username before continuing!");
                return;
            }

            if (idClicked != UserData.Data.avatarId || usernameInput.text != UserData.Data.playerName)
            {
                PopupManager.Instance.Show<NotifyPopup>().Setup("Unsaved Changes", "You have unsaved changes. Do you want to save them?", base.Hide, OnClickSave, "Discard", "Save");
                return;
            }
            base.Hide();
        }

        private void RefreshCloseButtons()
        {
            if (closeButtons == null)
                return;

            foreach (var button in closeButtons)
            {
                if (button != null)
                    button.gameObject.SetActive(!forceRename);
            }
        }

        private void OnUsernameChanged(string value)
        {
            string filtered = UsernameValidator.Filter(value);

            if (filtered != value)
            {
                usernameInput.SetTextWithoutNotify(filtered);
            }
        }
    }
}