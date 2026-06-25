using System;
using System.Collections;
using System.Collections.Generic;
using BallSort.Common.Command;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class MoverReleaseBatcher : IDisposable
    {
        private readonly MonoBehaviour _runner;
        private readonly IHolderService _holderService;
        private readonly IGameplayRegistry _registry;

        [Inject] private readonly ICommandManager _commandManager;
        [Inject] private readonly IEventBus _eventBus;

        private readonly List<ReleaseInfo> _pendingReleases = new();
        private Holder _pendingReleaseHolder;
        private bool _releaseBatchScheduled;
        private IDisposable _subscription;

        public MoverReleaseBatcher(MonoBehaviour runner, IHolderService holderService, IGameplayRegistry registry)
        {
            _runner = runner;
            _holderService = holderService;
            _registry = registry;

            _subscription = _eventBus.SubscribeAsDisposable<MoverReleasedFromHolderEvent>(HandleMoverReleasedEvent);
        }

        private void HandleMoverReleasedEvent(MoverReleasedFromHolderEvent evt)
        {
            // Batch releases
            _pendingReleaseHolder = evt.Holder;
            _pendingReleases.Add(new ReleaseInfo(evt.Mover, evt.SlotIndex));

            if (!_releaseBatchScheduled && _runner != null && _runner.gameObject.activeInHierarchy)
            {
                _releaseBatchScheduled = true;
                _runner.StartCoroutine(CoProcessReleaseBatch());
            }
        }

        private IEnumerator CoProcessReleaseBatch()
        {
            yield return new WaitForEndOfFrame();

            if (_commandManager != null && _pendingReleaseHolder != null && _pendingReleases.Count > 0)
            {
                var command = new ReleaseMoverCommand(_pendingReleaseHolder, new List<ReleaseInfo>(_pendingReleases),
                    _holderService, _registry);
                _commandManager.ExecuteCommand(command);
            }

            _pendingReleases.Clear();
            _pendingReleaseHolder = null;
            _releaseBatchScheduled = false;
        }

        public void Dispose()
        {
            _subscription?.Dispose();
            _subscription = null;
        }
    }
}
