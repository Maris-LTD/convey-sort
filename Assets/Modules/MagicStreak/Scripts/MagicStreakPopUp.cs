using Electron.Eject;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.MagicStreak
{
    [PopupPath("MagicStreak/Popups/MagicStreakPopup")]
    public class MagicStreakPopUp : PopupBase
    {
        [Header("Event Start")]
        [SerializeField] private GameObject _eventStart;
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _hideButton;

        [Inject] private readonly IGamePopup _gamePopup;

        public override void Init()
        {
            _playButton.onClick.AddListener(StartEvent);
            _hideButton.onClick.AddListener(StartEvent);
        }

        private void StartEvent()
        {
            _gamePopup.Hide(this);
            _gamePopup.Show<MagicStreakInfoPopup>().SetOnHideComplete(() =>
            {
                _gamePopup.Show<MagicStreakEventPopup>();
            });
        }

        public override void Refresh()
        {
            _eventStart.SetActive(true);
        }
    }
}
