using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class MoverViewStack : MonoBehaviour
    {
        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _haptic;

        private readonly List<MoverView> _movers = new();

        private HolderView _holderView;
        private MoverContainer _moverContainer;
        private IGameplayRegistry _registry;
        private HolderAnimator _animator;

        public void Initialize(HolderView holderView, MoverContainer moverContainer, IGameplayRegistry registry,
            HolderAnimator animator)
        {
            _holderView = holderView;
            _moverContainer = moverContainer;
            _registry = registry;
            _animator = animator;
        }

        public MoverView Get(int i)
        {
            return (i >= 0 && i < _movers.Count) ? _movers[i] : null;
        }

        public void Set(int index, MoverView moverView)
        {
            if (index >= 0 && index < _movers.Count)
            {
                _movers[index] = moverView;
            }
        }

        public void Spawn(Holder holder, bool spawnMovers = true)
        {
            int slotCount = _holderView.SlotCount;
            int moversToSpawn = spawnMovers ? Mathf.Min(holder.Movers.Count, slotCount) : 0;

            for (int i = 0; i < moversToSpawn; i++)
            {
                var mover = holder.Movers[i];
                if (mover == null)
                {
                    _movers.Add(null);
                    continue;
                }

                var moverView = SpawnInstance(i);
                moverView.Bind(mover, _registry);
                _movers.Add(moverView);
            }

            // Pad remaining slots with null to keep the list size matching the slot count.
            for (int i = moversToSpawn; i < slotCount; i++)
            {
                _movers.Add(null);
            }
        }

        public void ReturnAll()
        {
            foreach (var moverView in _movers)
            {
                if (moverView != null)
                {
                    moverView.Unbind(_registry);
                    if (_spawner != null)
                    {
                        _spawner.Return(moverView.gameObject);
                    }
                }
            }
            _movers.Clear();
        }

        public void PlayPopIn(float startDelay)
        {
            _animator.AnimatePopIn(_movers, startDelay);
        }

        public void OnReleased(int index, float delay)
        {
            if (index < 0 || index >= _movers.Count) return;
            var moverView = _movers[index];
            if (moverView == null) return;

            // Snap an unfinished start-of-level pop to its rest scale before the travel tweens take over.
            moverView.transform.DOComplete();

            int inSplinesLayer = LayerMask.NameToLayer("InSplines");
            if (inSplinesLayer != -1)
            {
                moverView.SetLayerRecursively(inSplinesLayer);
            }

            if (_moverContainer != null)
            {
                _moverContainer.ReleaseMover(index, moverView, delay);
            }
            else
            {
                moverView.movement.StartMoving();
            }

            _movers[index] = null;
        }

        public void OnReceived(int index, Mover mover)
        {
            if (_registry == null) return;
            var moverView = _registry.GetMoverView(mover);
            if (moverView == null) return;
            if (index < 0 || index >= _movers.Count) return;

            _movers[index] = moverView;
            moverView.transform.SetParent(_holderView.GetSlot(index));
            moverView.transform.rotation = Quaternion.Euler(0, 0, 0);

            if (_moverContainer != null)
            {
                _moverContainer.ReceiveMover(index, moverView);
            }
            else
            {
                moverView.movement.StopMoving();
                int layerId = LayerMask.NameToLayer(HolderLayers.Name(_holderView.Holder));
                if (layerId != -1)
                {
                    moverView.SetLayerRecursively(layerId);
                }
            }
        }

        public void OnRemoved(int index, Mover mover)
        {
            if (index < 0 || index >= _movers.Count) return;
            var moverView = _movers[index];
            if (moverView == null) return;

            _animator.AnimateRemove(moverView, index, _registry);
            _movers[index] = null;
        }

        public void OnReposition(Action onComplete) => Reposition(onComplete, true);

        public void OnCompact(Action onComplete) => Reposition(onComplete, false);

        private void Reposition(Action onComplete, bool sideStep)
        {
            var holder = _holderView.Holder;
            var moves = new List<(MoverView view, Transform slot)>();

            _movers.Clear();
            for (int i = 0; i < holder.Movers.Count; i++)
            {
                var mover = holder.Movers[i];
                if (mover == null)
                {
                    _movers.Add(null);
                    continue;
                }

                var moverView = _registry.GetMoverView(mover);
                _movers.Add(moverView);
                if (moverView != null)
                {
                    moves.Add((moverView, _holderView.GetSlot(i)));
                }
            }

            _gameAudio.Play(SfxId.Shuffle);
            _haptic.Play(HapticType.Success);
            _animator.AnimateReposition(moves, holder, onComplete, sideStep);
        }

        private MoverView SpawnInstance(int index)
        {
            Transform slot = _holderView.GetSlot(index);
            var prefab = _holderView.MoverViewPrefab;

            if (_spawner != null)
            {
                var go = _spawner.Spawn(prefab.gameObject, slot.position, Quaternion.identity, slot);
                return go.GetComponent<MoverView>();
            }

            return Instantiate(prefab, slot.position, Quaternion.identity, slot);
        }
    }
}
