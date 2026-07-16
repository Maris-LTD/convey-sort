using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Electron.Eject;
using BallSort;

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
        [Inject] private readonly IGameToast _toast;

        private void OnEnable()
        {
            idClicked = UserData.Data.avatarId;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            foreach (var cell in cells)
            {
                cell.Init(this);
            }

            usernameInput.characterLimit = 16;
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
            if (string.IsNullOrEmpty(username))
            {
                _toast.Show("Username cannot be empty!");
                return;
            }
            if (username.Length > 16)
            {
                _toast.Show("Username cannot exceed 16 characters!");
                return;
            }

            if (idClicked != UserData.Data.avatarId || usernameInput.text != UserData.Data.playerName)
                UserData.UserChange(idClicked, img.sprite, usernameInput.text);

            base.Hide();
        }

        public override void Hide()
        {
            if (idClicked != UserData.Data.avatarId || usernameInput.text != UserData.Data.playerName)
            {
                Debug.Log($"Avatar changed to {idClicked}");
                PopupManager.Instance.Show<NotifyPopup>().Setup("Unsaved Changes", "You have unsaved changes. Do you want to save them?", base.Hide, OnClickSave, "Discard", "Save");
                return;
            }
            base.Hide();
        }

        private void OnUsernameChanged(string value)
        {
            string filtered = Regex.Replace(value, @"[^a-zA-Z0-9_]", "");

            if (filtered != value)
            {
                usernameInput.SetTextWithoutNotify(filtered);
            }
        }
    }
}