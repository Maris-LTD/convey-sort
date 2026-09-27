using Electron.Eject;
using Games.Core.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    public class BattlePassHomeButton : MonoBehaviour, IUiSlotContent
    {
        [SerializeField] private Button button;
        [SerializeField] private GameObject numberBase;
        [SerializeField] private TextMeshProUGUI numberText;

        [Inject] private readonly BattlePassService _service;
        [Inject] private readonly BattlePassNavigator _navigator;

        private void Awake()
        {
            if (button == null)
                button = GetComponent<Button>();
            if (button != null)
                button.onClick.AddListener(() => _navigator?.OpenFromHome());
        }

        private void OnEnable()
        {
            if (_service != null)
                _service.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (_service != null)
                _service.Changed -= Refresh;
        }

        public void Refresh()
        {
            BattlePassState state = _service?.State ?? BattlePassState.Locked;
            bool visible = state == BattlePassState.Active || state == BattlePassState.Eligible;
            gameObject.SetActive(visible);
            if (visible)
                RefreshNumber();
        }

        void IUiSlotContent.PlayEnter()
        {
        }

        private void RefreshNumber()
        {
            int claimable = _service.ClaimableCount;
            if (numberBase != null)
                numberBase.SetActive(claimable > 0);
            if (numberText != null)
                numberText.text = claimable.ToString();
        }
    }
}
