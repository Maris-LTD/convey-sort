using System.Collections;

namespace BallSort.Journey
{
    public interface IJourneyItemAnimation
    {
        IEnumerator DoSliderAnimation(float value);
    }
}