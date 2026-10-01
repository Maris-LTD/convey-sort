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
        [SerializeField] private RectTransform keyFlySource;
        [SerializeField] private BattlePassRingProgress stageProgress;

        [Inject] private readonly BattlePassService _service;
        [Inject] private readonly BattlePassNavigator _navigator;
        [Inject] private readonly BattlePassKeyFlyStep _keyFlyStep;

        private void Awake()
        {
            if (button == null)
                button = GetComponent<Button>();
            if (button != null)
                button.onClick.AddListener(() => _navigator?.OpenFromHome());
            if (keyFlySource != null)
                _keyFlyStep?.SetSource(keyFlySource);
            if (stageProgress != null)
                _keyFlyStep?.SetProgressView(stageProgress);
        }

        private void OnDestroy()
        {
            _keyFlyStep?.ClearSource(keyFlySource);
            _keyFlyStep?.ClearProgressView(stageProgress);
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
            if (!visible)
                return;
            RefreshNumber();
            RefreshProgress();
        }

        void IUiSlotContent.PlayEnter()
        {
        }

        private void RefreshProgress()
        {
            if (stageProgress != null)
                stageProgress.SetProgress(_service.DisplayedStageProgress, true);
        }

        private void RefreshNumber()
        {
            int claimable = _service.DisplayedClaimableCount;
            if (numberBase != null)
                numberBase.SetActive(claimable > 0);
            if (numberText != null)
                numberText.text = claimable.ToString();
        }
    }
}
