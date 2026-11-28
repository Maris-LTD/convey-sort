using Games.Core.Ui;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.Events;

namespace Games.Modules.GameFlow
{
    public class RewardTargetAnchor : MonoBehaviour
    {
        [SerializeField] private RewardTargetId id;
        [SerializeField] private RectTransform anchor;
        [SerializeField] private List<MonoBehaviour> arrivalHandlers = new();
        [SerializeField] private UnityEvent onEachArrived;
        [SerializeField, SfxId] private int rewardSfxId;
        [SerializeField] private HapticType rewardHapticType = HapticType.LightImpact;

        private readonly List<IRewardArrivalHandler> _handlers = new();

        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _gameHaptic;

        public RewardTargetId Id => id;
        public RectTransform Rect => anchor != null ? anchor : (RectTransform)transform;

        private void Awake()
        {
            foreach (var mb in arrivalHandlers)
                if (mb != null && mb.TryGetComponent<IRewardArrivalHandler>(out var arrivalHandler))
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

        public void PlayReceiveSfx()
        {
            _gameAudio.PlaySfx(rewardSfxId);
        }

        /// <summary>
        /// Rung khi reward đáp vào target. Nên nối vào cùng UnityEvent với PlayReceiveSfx
        /// (FXSpawner.onSpawnFx) để ăn theo throttle của FXSpawner — nối vào onEachArrived
        /// sẽ rung một lần mỗi coin, quá dày.
        /// </summary>
        public void PlayReceiveHaptic()
        {
            _gameHaptic.Play(rewardHapticType);
        }
    }
}
