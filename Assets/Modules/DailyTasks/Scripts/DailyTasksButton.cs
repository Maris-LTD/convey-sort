using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.DailyTasks
{
    public class DailyTasksButton : MonoBehaviour, IUiSlotContent
    {
        [SerializeField] private Button button;
        [SerializeField] private GameObject availableState;
        [SerializeField] private GameObject lockedState;
        [SerializeField] private TMP_Text levelUnlockText;
        [SerializeField] private GameObject notificationBadge;

        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IDailyTasksController _dailyTasksController;

        public GameObject AvailableState => availableState;
        public GameObject LockedState => lockedState;
        public TMP_Text LevelUnlockText => levelUnlockText;
        public GameObject NotificationBadge => notificationBadge;

        private IGameUserData UserData => _userData ?? EjectService<IGameUserData>.Value;
        private IGamePopup GamePopup => _gamePopup ?? EjectService<IGamePopup>.Value;
        private IDailyTasksController Controller => _dailyTasksController ?? EjectService<IDailyTasksController>.Value;

        private void Awake()
        {
            BindButton();
        }

        private void OnEnable()
        {
            RefreshButtonState();
        }

        public void Configure(GameObject available, GameObject locked, TMP_Text unlockText, GameObject badge = null, Button targetButton = null)
        {
            availableState = available;
            lockedState = locked;
            levelUnlockText = unlockText;
            notificationBadge = badge;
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
            int level = UserData?.Level ?? 0;
            int startAtLevel = Controller?.GetStartAtLevel() ?? 0;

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

            if (notificationBadge != null)
            {
                bool showBadge = !isLocked && HasAnyClaimable();
                notificationBadge.SetActive(showBadge);
            }
        }

        public void OnButtonClick()
        {
            int level = UserData?.Level ?? 0;
            int startAtLevel = Controller?.GetStartAtLevel() ?? 0;
            if (level < startAtLevel)
                return;

            IGamePopup popup = GamePopup;
            if (popup == null || popup.IsVisible<DailyTasksPopup>() || popup.IsShowing<DailyTasksPopup>())
                return;

            popup.Show<DailyTasksPopup>();
        }

        public bool HasAnyClaimable()
        {
            IDailyTasksController controller = Controller;
            return controller != null && controller.HasAnyClaimable();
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
