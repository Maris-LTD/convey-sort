using Games.Core.Services;
using MNV;

namespace BallSort
{
    public class UiFeedbackAdapter : IUiFeedback
    {
        public void PlayClickSound()
        {
            AudioManager.Instance.PlaySfx(SfxId.ButtonClick);
        }

        public void PlayTapHaptic()
        {
            HapticManager.Instance.Play(HapticType.LightImpact);
        }
    }
}
