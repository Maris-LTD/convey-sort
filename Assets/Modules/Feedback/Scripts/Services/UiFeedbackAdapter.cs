using Games.Core.Services;

namespace Games.Modules.Feedback
{
    public class UiFeedbackAdapter : IUiFeedback
    {
        public void PlayClickSound()
        {
            AudioManager.Instance.PlaySfx(FeedbackSfx.ButtonClick);
        }

        public void PlayTapHaptic()
        {
            HapticManager.Instance.Play(HapticType.LightImpact);
        }
    }
}
