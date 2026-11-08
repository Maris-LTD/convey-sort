using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyReward
{
    public class DailyRewardButton : MonoBehaviour, IUiSlotContent
    {
        [SerializeField] private Button button;
        [SerializeField] private GameObject availableState;
        [SerializeField] private GameObject lockedState;
        [SerializeField] private TMP_Text levelUnlockText;

        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IDailyRewardController _dailyRewardController;

        public GameObject AvailableState => availableState;
        public GameObject LockedState => lockedState;
        public TMP_Text LevelUnlockText => levelUnlockText;

        private void Awake()
        {
            BindButton();
        }

        private void OnEnable()
        {
            RefreshButtonState();
        }

        public void Configure(GameObject available, GameObject locked, TMP_Text unlockText, Button targetButton = null)
        {
            availableState = available;
            lockedState = locked;
            levelUnlockText = unlockText;
            if (targetButton != null)
                button = targetButton;

            BindButton();
        }

        public void Refresh()
        {
            RefreshButtonState();
        }

        public void PlayEnter()
        {
        }

        public void RefreshButtonState()
        {
            int level = _userData?.Level ?? 0;
            int startAtLevel = _dailyRewardController?.GetStartAtLevel() ?? 0;

            bool isLocked = level < startAtLevel;
            if (availableState != null)
                availableState.SetActive(!isLocked);

            if (lockedState != null)
                lockedState.SetActive(isLocked);

            if (levelUnlockText != null)
            {
                levelUnlockText.gameObject.SetActive(isLocked);
                levelUnlockText.text = $"Lv.{startAtLevel}";
            }
        }

        public void OnButtonClick()
        {
            int level = _userData?.Level ?? 0;
            int startAtLevel = _dailyRewardController?.GetStartAtLevel() ?? 0;
            if (level < startAtLevel)
                return;

            if (_gamePopup == null || _gamePopup.IsVisible<DailyRewardPopup>() || _gamePopup.IsShowing<DailyRewardPopup>())
                return;

            _gamePopup.Show<DailyRewardPopup>();
        }

        private void BindButton()
        {
            if (button == null)
                button = GetComponent<Button>();

            if (button == null)
                return;

            button.onClick.RemoveListener(OnButtonClick);
            button.onClick.AddListener(OnButtonClick);
        }
    }
}
