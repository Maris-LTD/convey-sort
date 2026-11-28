using System;
using Electron.Eject;
using Games.Core.Services;
using Games.Core.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class SettingsProfilePanel : MonoBehaviour
    {
        [Serializable]
        public class AvatarOptionSlot
        {
            public int id;
            public Button button;
            public Image avatarImage;
            public GameObject selectedHighlight;
            public GameObject lockOverlay;
        }

        [SerializeField] private Image currentAvatarImage;
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private TMP_Text counterText;
        [SerializeField] private Button saveNameButton;
        [SerializeField] private AvatarOptionSlot[] avatarSlots;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IAvatarProvider _avatars;
        [Inject] private readonly IGameToast _toast;
        [Inject] private readonly IUiFeedback _uiFeedback;

        private bool _bound;

        private void Awake()
        {
            Bind();
        }

        private void OnEnable()
        {
            Bind();
            if (_gameUserData != null)
            {
                _gameUserData.OnAvatarChange += HandleAvatarChanged;
                _gameUserData.OnNameChange += HandleNameChanged;
            }
            Refresh();
        }

        private void OnDisable()
        {
            if (_gameUserData != null)
            {
                _gameUserData.OnAvatarChange -= HandleAvatarChanged;
                _gameUserData.OnNameChange -= HandleNameChanged;
            }
        }

        private void Bind()
        {
            if (_bound)
                return;
            _bound = true;

            if (nameInput != null)
            {
                nameInput.characterLimit = UsernameValidator.MaxLength;
                nameInput.onValueChanged.AddListener(OnNameInputChanged);
            }

            if (saveNameButton != null)
                saveNameButton.onClick.AddListener(OnSaveNameClicked);

            if (avatarSlots == null)
                return;

            for (int i = 0; i < avatarSlots.Length; i++)
            {
                var slot = avatarSlots[i];
                if (slot?.button == null)
                    continue;
                int capturedId = slot.id;
                slot.button.onClick.AddListener(() => OnAvatarSlotClicked(capturedId));
            }
        }

        public void Refresh()
        {
            if (_gameUserData == null)
                return;

            if (currentAvatarImage != null && _avatars != null)
            {
                Sprite current = _avatars.GetAvatar(_gameUserData.AvatarId);
                if (current != null)
                    currentAvatarImage.sprite = current;
            }

            if (nameInput != null)
            {
                string currentName = _gameUserData.UserName ?? string.Empty;
                nameInput.SetTextWithoutNotify(currentName);
                UpdateCounter(currentName.Length);
            }

            RefreshAvatarSlots(_gameUserData.AvatarId);
        }

        private void RefreshAvatarSlots(int selectedId)
        {
            if (avatarSlots == null)
                return;

            for (int i = 0; i < avatarSlots.Length; i++)
            {
                var slot = avatarSlots[i];
                if (slot == null)
                    continue;

                if (slot.avatarImage != null && _avatars != null)
                {
                    Sprite spr = _avatars.GetAvatar(slot.id);
                    if (spr != null)
                        slot.avatarImage.sprite = spr;
                }

                bool unlocked = _gameUserData == null || _gameUserData.IsAvatarUnlocked(slot.id);
                if (slot.lockOverlay != null)
                    slot.lockOverlay.SetActive(!unlocked);
                if (slot.selectedHighlight != null)
                    slot.selectedHighlight.SetActive(slot.id == selectedId);
            }
        }

        private void OnAvatarSlotClicked(int id)
        {
            if (_gameUserData == null)
                return;

            if (!_gameUserData.IsAvatarUnlocked(id))
                return;

            _uiFeedback?.PlayClickSound();
            Sprite spr = _avatars != null ? _avatars.GetAvatar(id) : null;
            _gameUserData.ChangeProfile(id, spr, _gameUserData.UserName);
            RefreshAvatarSlots(id);
            if (currentAvatarImage != null && spr != null)
                currentAvatarImage.sprite = spr;
        }

        private void OnNameInputChanged(string value)
        {
            string filtered = UsernameValidator.Filter(value);
            if (filtered != value && nameInput != null)
                nameInput.SetTextWithoutNotify(filtered);

            UpdateCounter(filtered != null ? filtered.Length : 0);
        }

        private void UpdateCounter(int length)
        {
            if (counterText != null)
                counterText.text = $"{length}/{UsernameValidator.MaxLength}";
        }

        private void OnSaveNameClicked()
        {
            if (_gameUserData == null || nameInput == null)
                return;

            _uiFeedback?.PlayClickSound();
            string username = nameInput.text;
            if (!UsernameValidator.IsValid(username, out string error))
            {
                _toast?.Show(error);
                return;
            }

            if (username != _gameUserData.UserName)
            {
                Sprite spr = _avatars != null ? _avatars.GetAvatar(_gameUserData.AvatarId) : null;
                _gameUserData.ChangeProfile(_gameUserData.AvatarId, spr, username);
            }
        }

        private void HandleAvatarChanged(Sprite spr)
        {
            if (currentAvatarImage != null && spr != null)
                currentAvatarImage.sprite = spr;
            if (_gameUserData != null)
                RefreshAvatarSlots(_gameUserData.AvatarId);
        }

        private void HandleNameChanged(string newName)
        {
            if (nameInput != null && !nameInput.isFocused)
            {
                string safe = newName ?? string.Empty;
                nameInput.SetTextWithoutNotify(safe);
                UpdateCounter(safe.Length);
            }
        }
    }
}
