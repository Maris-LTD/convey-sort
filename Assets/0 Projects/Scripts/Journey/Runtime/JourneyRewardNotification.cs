using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort.Journey
{
    /// Track reward pending status từ JourneyController.
    /// SetActive object khi có reward nhận được, deactivate khi hết.
    public class JourneyRewardNotification : MonoBehaviour
    {
        [Inject] private readonly IJourneyController _journeyController;
        
        [SerializeField] private GameObject _notificationObject;

        private void OnEnable()
        {
            JourneyController.OnRewardClaimed += UpdateNotification;
            // OnLevelCompleted -> RefreshPendingRewards -> OnRewardClaimed
            // Nhưng cũng subscribe trực tiếp để safe nếu cần
            UpdateNotification();
        }

        private void OnDisable()
        {
            JourneyController.OnRewardClaimed -= UpdateNotification;
        }

        private void UpdateNotification()
        {
            bool hasPendingReward = _journeyController.PendingChapterReward || _journeyController.PendingLevelReward;
            _notificationObject.SetActive(hasPendingReward);
        }
    }
}