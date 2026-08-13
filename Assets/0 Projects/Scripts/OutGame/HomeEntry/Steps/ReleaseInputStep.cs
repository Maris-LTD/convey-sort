using System.Collections;
using UnityEngine;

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
