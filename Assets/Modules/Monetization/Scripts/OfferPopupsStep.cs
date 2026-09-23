using System.Collections;
using Electron.Eject;
using UnityEngine;
using Games.Core.Ui;

namespace Games.Modules.Monetization
{
    public class OfferPopupsStep : IHomeEntryStep
    {
        [Inject] private readonly HomeOfferPresenter _offerPresenter;

        public IEnumerator Run()
        {
            if (_offerPresenter == null)
                yield break;

            _offerPresenter.Present();
            yield return null;
            yield return new WaitUntil(() => !_offerPresenter.IsRunning);
        }

        public void Abort() { }
    }
}
