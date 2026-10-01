using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class GlassConveyorManager : IGlassConveyorService, IDisposable
    {
        private const string ViewPath = "Mechanics/GlassConveyor";

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IBoardService _boardService;
        [Inject] private readonly IHolderService _holderService;

        private readonly IEventBus _eventBus;
        private readonly List<Tunnel> _tunnels = new();
        private GameObject _prefab;

        private class Tunnel
        {
            public GlassConveyorGate gate;
            public GlassConveyorView view;
        }

        public GlassConveyorManager(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public void LoadLevel(List<GlassConveyorData> conveyors)
        {
            Clear();

            _eventBus.Subscribe<HolderCompletedEvent>(OnHolderCompleted);

            if (conveyors == null || conveyors.Count == 0) return;

            var road = new RoadSampler(_boardService?.GetOrderedTracks());
            if (!road.IsValid)
            {
                Debug.LogError("[GlassConveyor] The board has no usable path; tunnels skipped.");
                return;
            }

            foreach (var data in conveyors)
            {
                if (data == null) continue;
                Build(data, road);
            }
        }

        private void Build(GlassConveyorData data, RoadSampler road)
        {
            var gate = new GlassConveyorGate(data.requiredCompletions);

            if (gate.IsOpen) return;

            var tunnel = new Tunnel { gate = gate };

            SealCoveredHolders(gate, road, data.startDistance, data.endDistance);

            tunnel.view = SpawnView(road, data);
            tunnel.view?.SetUp(gate.RemainingCompletions);

            _tunnels.Add(tunnel);
        }

        private void SealCoveredHolders(GlassConveyorGate gate, RoadSampler road,
            double startDistance, double endDistance)
        {
            var holders = _holderService?.Holders;
            if (holders == null) return;

            foreach (var holder in holders)
            {
                if (holder?.Data?.position == null) continue;

                var position = new Vector3(holder.Data.position.x, holder.Data.position.y,
                    holder.Data.position.z);

                if (!road.Contains(startDistance, endDistance, road.Project(position))) continue;

                gate.AddBlockedHolder(holder);
                holder.AddModifier(new GlassConveyorBlockModifier(gate));

                // The holder was already built and had StartLevel run, so re-evaluate it under the new seal.
                holder.StartLevel();
                holder.RaiseLayerChanged();
            }
        }

        private GlassConveyorView SpawnView(RoadSampler road, GlassConveyorData data)
        {
            if (_prefab == null) _prefab = Resources.Load<GameObject>(ViewPath);
            if (_prefab == null)
            {
                Debug.LogError($"[GlassConveyor] Missing prefab at Resources/{ViewPath}.");
                return null;
            }

            double span = GlassConveyorFitter.SpanOf(road, data.startDistance, data.endDistance);
            road.TryEvaluate(data.startDistance + span * 0.5, out Vector3 anchor);

            var go = _spawner.Spawn(_prefab, anchor, Quaternion.identity, null);
            var view = go.GetComponent<GlassConveyorView>();
            if (view == null)
            {
                Debug.LogError($"[GlassConveyor] '{ViewPath}' has no GlassConveyorView component.", go);
                _spawner.Return(go);
                return null;
            }

            view.Fit(road, data.startDistance, data.endDistance, data.nodeCount, data.widthScale,
                data.depthOffset, data.lateralOffset);
            return view;
        }

        private void OnHolderCompleted(HolderCompletedEvent evt)
        {
            // Iterate by index: opening a tunnel does not modify the list, but a completion can land while
            // several tunnels are still counting.
            for (int i = 0; i < _tunnels.Count; i++)
            {
                var tunnel = _tunnels[i];
                if (tunnel.gate.IsOpen) continue;

                // A sealed park cannot complete (ModifyIsCompleted gates it), so any completion that gets
                // here is by definition another park.
                if (!tunnel.gate.RegisterCompletion())
                {
                    tunnel.view?.UpdateCompletions(tunnel.gate.RemainingCompletions);
                    continue;
                }

                Open(tunnel);
            }
        }

        private void Open(Tunnel tunnel)
        {
            tunnel.gate.RefreshBlockedHolders();

            var view = tunnel.view;
            if (view == null) return;

            // Keep the reference on the tunnel until the animation finishes, so a level teardown mid-open
            // still returns the instance to the pool instead of orphaning it. The identity check stops the
            // callback from returning it a second time if Clear already did.
            view.Open(() =>
            {
                if (tunnel.view != view) return;
                tunnel.view = null;
                ReturnView(view);
            });
        }

        private void ReturnView(GlassConveyorView view)
        {
            if (view == null) return;
            _spawner?.Return(view.gameObject);
        }

        public void Clear()
        {
            _eventBus.Unsubscribe<HolderCompletedEvent>(OnHolderCompleted);

            foreach (var tunnel in _tunnels)
            {
                var view = tunnel.view;
                tunnel.view = null;
                ReturnView(view);
            }
            _tunnels.Clear();
        }

        public void Dispose() => Clear();
    }
}
