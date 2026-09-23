using System.Collections;
using Electron.Eject;
using MNV.Monetization;
using UnityEngine;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class OfferPopupsStep : HomeEntryStepComponent
    {
        [Inject] private readonly HomeOfferPresenter _offerPresenter;

        public override IEnumerator Run()
        {
            if (_offerPresenter == null)
                yield break;

            _offerPresenter.Present();
            yield return null;
            yield return new WaitUntil(() => !_offerPresenter.IsRunning);
        }
    }
}
