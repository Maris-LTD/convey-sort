using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.Events;

namespace Games.Core.Ui
{
    public class RewardFlyTarget : MonoBehaviour, IRewardFlyTarget
    {
        [SerializeField] private string targetId;
        [SerializeField] private RectTransform anchor;
        [SerializeField] private UnityEvent onEachArrived;

        [Inject] private readonly IRewardFly _rewardFly;

        public RectTransform Rect => anchor != null ? anchor : (RectTransform)transform;

        private void OnEnable()
        {
            _rewardFly.RegisterTarget(targetId, this);
        }

        private void OnDisable()
        {
            _rewardFly?.UnregisterTarget(targetId, this);
        }

        public void NotifyArrived()
        {
            onEachArrived?.Invoke();
        }
    }
}
