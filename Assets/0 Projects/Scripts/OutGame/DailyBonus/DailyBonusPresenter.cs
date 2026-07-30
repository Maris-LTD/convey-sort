using System.Collections;
using BallSort.OutGame;
using MNV;
using UnityEngine;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    public class DailyBonusPresenter
    {
        private readonly DailyBonusService _service;
        
        public DailyBonusPresenter(DailyBonusService service)
        {
            _service = service;
        }

        public IEnumerator CheckAndShow()
        {
            DailyBonusResult result = _service.TryBuild();
            if (result == null)
                yield break;
            var popup = PopupManager.Instance.Get<DailyBonusPopup>();
            popup.Setup(result, () => _service.Claim((result)));

            PopupManager.Instance.Show<DailyBonusPopup>();

            yield return null;

            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<DailyBonusPopup>());
        }
    }
}