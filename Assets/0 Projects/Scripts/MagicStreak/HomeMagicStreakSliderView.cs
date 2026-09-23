using BallSort.MagicStreak;
using Electron.Eject;
using Games.Core.Ui;
using UnityEngine;

namespace BallSort.OutGame.HomeEntry
{
    public class HomeMagicStreakSliderView : MonoBehaviour, IUiSlotContent
    {
        [SerializeField] private UIMagicStreakSlider slider;

        [Inject] private readonly IMagicStreakController _controller;

        public bool IsFillAnimating => slider != null && slider.IsFillAnimating;

        public int PendingProgress =>
            _controller != null && _controller.IsEventActive ? _controller.PendingProgress : 0;

        public void Refresh()
        {
            if (slider == null)
                return;

            bool shouldShow = _controller != null && _controller.IsEventActive;
            slider.gameObject.SetActive(shouldShow);

            if (!shouldShow)
                return;

            // Giữ nguyên fill cũ; đợi transition xong (PlayEnterAnimation) mới tween tăng dần.
            slider.ShowKeepFill();

            // Progress đã được cộng từ lúc thắng level (scene gameplay) nên Awake của slider đã
            // snap thẳng vào giá trị mới. Ghim lại để bar còn chỗ chạy khi crown bay tới.
            slider.HoldProgress(PendingProgress);
        }

        /// <summary>Crown đã đáp vào icon: nhả phần đang ghim cho bar chạy.</summary>
        public void ReleasePendingProgress()
        {
            if (_controller != null)
                _controller.ConsumePendingProgress();

            if (slider != null)
                slider.ReleaseProgress();
        }

        void IUiSlotContent.PlayEnter() => PlayEnterAnimation();

        public void PlayEnterAnimation()
        {
            if (slider != null && slider.gameObject.activeSelf)
                slider.PlayEnterAnimation();
        }
    }
}
