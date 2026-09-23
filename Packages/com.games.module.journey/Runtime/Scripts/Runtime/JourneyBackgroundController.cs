using Electron.Eject;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Journey
{
    /// Thay đổi BG image dựa trên chapter image user chọn.
    /// Lắng nghe OnImageChange event để cập nhật khi user đổi ảnh.
    public class JourneyBackgroundController : MonoBehaviour
    {
        [SerializeField] private Image _backgroundImage;

        [Inject] private readonly IJourneyController _journeyController;
        private readonly JourneySave _save = new();

        private void OnEnable()
        {
            UpdateBackground();
            JourneyController.OnImageChange += UpdateBackground;
        }

        private void OnDisable()
        {
            JourneyController.OnImageChange -= UpdateBackground;
        }

        private void UpdateBackground()
        {
            // Image index = -1 là default, bỏ qua
            int imageIndex = _save.ImageIndex;
            if (imageIndex < 0)
                return;

            var reward = _journeyController.GetRewardJourney(imageIndex);
            if (reward is ChapterRewardJourney chapterReward)
            {
                var bgSprite = chapterReward.RewardBackgroundSprite;
                if (bgSprite != null)
                {
                    _backgroundImage.sprite = bgSprite;
                    _backgroundImage.enabled = true;
                }
            }
        }
    }
}