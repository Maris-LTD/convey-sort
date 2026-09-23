using System.Collections;
using UnityEngine;
using Games.Core.Ui;

namespace BallSort.OutGame.HomeEntry.Steps
{
    public class PlayButtonIntroStep : HomeEntryStepComponent
    {
        [SerializeField] private PlayButton playButton;
        [SerializeField] private float entryDelay = 3f;
        [SerializeField] private float setUpAnimDelay = 1.8f;
        [SerializeField] private float idleDelay = 0.5f;

        public override IEnumerator Run()
        {
            yield return new WaitForSeconds(entryDelay);

            if (playButton != null && playButton.StartSetUpAnimation())
                yield return new WaitForSeconds(setUpAnimDelay);
            else
                yield return new WaitForSeconds(idleDelay);
        }
    }
}
