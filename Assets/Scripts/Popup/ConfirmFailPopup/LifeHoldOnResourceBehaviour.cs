using System;
using Games.Core.Ui;

namespace MNV
{
    [Serializable]
    public class LifeHoldOnResourceBehaviour : IHoldOnResourceBehaviour
    {
        public void OnShow() { }

        public void OnSetup(bool willShow) { }

        public bool ShouldShow()
        {
            // By default, life is always shown when we are in hold on (i.e. retry popup is shown).
            return true;
        }

        public string GetQuantityText() { return "-1"; }
    }
}