using Games.Core.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class ButtonSetting : MyButton
    {
        protected void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                BallSort.Analytics.GameScreenAnalytics.Click(
                    VCGames.LiveOps.Analytics.Game.ElementId.BtnSettings);
                PopupManager.Instance.Show<PopupSettings>();
            });
        }
    }
}