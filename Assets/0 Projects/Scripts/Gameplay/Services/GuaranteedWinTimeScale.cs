using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Gameplay.Services
{
    public class GuaranteedWinTimeScale : MonoBehaviour
    {
        [SerializeField] private float winTimeScale = 2f;

        [Inject] private readonly IEventBus _eventBus;

        private readonly List<IDisposable> _subscriptions = new();

        private void Start()
        {
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<GuaranteedWinEvent>(OnGuaranteedWin));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<GameWonEvent>(_ => Restore()));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<GuaranteedWinCancelledEvent>(_ => Restore()));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<LevelSetUpEvent>(_ => Restore()));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<GameRetryEvent>(_ => Restore()));
        }

        private void OnGuaranteedWin(GuaranteedWinEvent evt)
        {
            Time.timeScale = Mathf.Max(1f, winTimeScale);
        }

        private void Restore()
        {
            Time.timeScale = 1f;
        }

        private void OnDisable()
        {
            Restore();
        }

        private void OnDestroy()
        {
            foreach (var sub in _subscriptions) sub.Dispose();
            _subscriptions.Clear();
            Restore();
        }
    }
}
