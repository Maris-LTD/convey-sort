using BallSort.MagicStreak;
using Electron.Eject;
using UnityEngine;

namespace BallSort.OutGame.HomeEntry
{
    public class HomeMagicStreakSliderView : MonoBehaviour
    {
        [SerializeField] private UIMagicStreakSlider slider;

        [Inject] private readonly IMagicStreakController _controller;

        public void Refresh()
        {
            if (slider == null)
                return;

            bool shouldShow = _controller != null && _controller.IsEventActive;
            slider.gameObject.SetActive(shouldShow);

            // Giữ nguyên fill cũ; đợi transition xong (PlayEnterAnimation) mới tween tăng dần.
            if (shouldShow)
                slider.ShowKeepFill();
        }

        public void PlayEnterAnimation()
        {
            if (slider != null && slider.gameObject.activeSelf)
                slider.PlayEnterAnimation();
        }
    }
}
