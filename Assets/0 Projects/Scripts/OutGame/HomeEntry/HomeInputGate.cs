using Games.Core.Ui;
using MNV;
using UnityEngine;

namespace BallSort.OutGame.HomeEntry
{
    public class HomeInputGate : PageInputGate
    {
        [SerializeField] private PlayButton playButton;

        public override void SetBlocked(bool blocked)
        {
            base.SetBlocked(blocked);

            if (playButton != null)
                playButton.SetInteract(!blocked);
        }
    }
}
