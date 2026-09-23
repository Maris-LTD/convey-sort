using System.Collections;
using UnityEngine;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class ReleaseInputStep : HomeEntryStepComponent
    {
        [SerializeField] private HomeInputGate inputGate;

        public override IEnumerator Run()
        {
            if (inputGate != null)
                inputGate.SetBlocked(false);

            yield break;
        }
    }
}
