using System.Collections;
using Electron.Eject;
using UnityEngine;
using Games.Core.Services;
using Games.Core.Ui;

namespace Games.Modules.DailyBonus
{
    public class DailyBonusStep : HomeEntryStepComponent
    {
        [SerializeField] private DailyBonusConfig dailyBonusConfig;

        [Inject] private readonly IPlayerActivityLog _activity;

        private DailyBonusPresenter _presenter;

        private DailyBonusPresenter Presenter =>
            _presenter ??= new DailyBonusPresenter(new DailyBonusService(dailyBonusConfig, _activity));

        public override IEnumerator Run()
        {
            yield return Presenter.CheckAndShow();
        }
    }
}
