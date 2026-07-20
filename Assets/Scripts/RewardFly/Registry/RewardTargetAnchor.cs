using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace MNV.RewardFly
{
    public class RewardTargetAnchor : MonoBehaviour
    {
        [SerializeField] private RewardTargetId id;
        [SerializeField] private RectTransform anchor;
        [SerializeField] private List<MonoBehaviour> arrivalHandlers = new();
        [SerializeField] private UnityEvent onEachArrived;
        
        private readonly List<IRewardArrivalHandler> _handlers = new();

        public RewardTargetId Id => id;
        public RectTransform Rect => anchor != null ? anchor : (RectTransform)transform;

        private void Awake()
        {
            foreach (var mb in arrivalHandlers)
                if (mb.TryGetComponent<IRewardArrivalHandler>(out var arrivalHandler))
                    _handlers.Add(arrivalHandler);
        }

        private void OnEnable()
        {
            GameServices.RewardTargets.Register(id, this);
        }

        private void OnDisable()
        {
            GameServices.RewardTargets.Unregister(id, this);
        }

        public void NotifyArrived(string rewardId)
        {
            for (int i = 0; i < _handlers.Count; i++)
            {
                _handlers[i].OnRewardArrived(rewardId);
            }
            onEachArrived?.Invoke();
        }

        public void NotifyAllArrived(string rewardId)
        {
            for (int i = 0; i < _handlers.Count; i++)
                _handlers[i].OnAllArrived(rewardId);
        }
    }
}
