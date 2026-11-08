using System.Collections.Generic;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.DailyReward
{
    public class DailyRewardPopup : PopupBase
    {
        [SerializeField] private List<DailyRewardItem> items;

        public override void Init()
        {
            base.Init();
        }
    }
}