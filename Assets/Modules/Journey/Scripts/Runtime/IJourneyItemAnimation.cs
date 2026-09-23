using System.Collections;

namespace Games.Modules.Journey
{
    public interface IJourneyItemAnimation
    {
        IEnumerator DoSliderAnimation(float value);
    }
}