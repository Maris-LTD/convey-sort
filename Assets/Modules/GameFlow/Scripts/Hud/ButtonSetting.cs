using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    public class ButtonSetting : MyButton
    {
        protected void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                GameFlowAnalytics.Click(
                    GameFlowAnalytics.BtnSettings);
                PopupManager.Instance.Show<PopupSettings>();
            });
        }
    }
}