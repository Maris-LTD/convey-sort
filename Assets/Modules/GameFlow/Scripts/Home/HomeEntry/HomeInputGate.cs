using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.GameFlow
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
