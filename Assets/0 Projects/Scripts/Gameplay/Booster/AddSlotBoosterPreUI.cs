using Electron.Eject;
using Games.Core.Ui;
using MNV;
using TMPro;
using UnityEngine;

namespace BallSort.Gameplay
{
    [PopupPath("UI/Popups/AddSlotPreUse")]
    public class AddSlotBoosterPreUI : BoosterPreUseAnimatedUI
    {
        [SerializeField] private TMP_Text text;

        [Inject] private readonly IHolderService _holderService;

        protected override string FocusObjectType => "InSplines,LightView";

        protected override void OnBeforeShow()
        {
            SetSlotText();
        }

        private void SetSlotText()
        {
            if (text == null) return;

            if (_holderService != null)
            {
                text.text = $"{_holderService.GetActiveMoversOnSplinesCount()}/{_holderService.MaxMoversOnSplines}";
                return;
            }

            var lightView = FindAnyObjectByType<LightView>(findObjectsInactive: FindObjectsInactive.Exclude);
            if (lightView != null && lightView.NumberText != null)
            {
                text.text = lightView.NumberText.text;
            }
        }
    }
}
