using System.Collections;
using BallSort.UserSegment;
using Electron.Eject;
using UnityEngine;
using _0_Projects.Scripts.OutGame.DailyBonus;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class DailyBonusStep : HomeEntryStepComponent
    {
        [SerializeField] private DailyBonusConfig dailyBonusConfig;

        [Inject] private readonly ISegmentTrackingStore _segmentStore;

        private DailyBonusPresenter _presenter;

        private DailyBonusPresenter Presenter =>
            _presenter ??= new DailyBonusPresenter(new DailyBonusService(dailyBonusConfig, _segmentStore));

        public override IEnumerator Run()
        {
            yield return Presenter.CheckAndShow();
        }
    }
}
