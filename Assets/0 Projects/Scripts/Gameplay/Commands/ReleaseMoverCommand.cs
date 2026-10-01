using System;
using System.Collections.Generic;
using BallSort.Common.Command;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;
using DG.Tweening;
using BallSort.Utils;

namespace BallSort.Gameplay
{
    public class ReleaseInfo
    {
        public Mover Mover { get; }
        public int SlotIndex { get; }

        public ReleaseInfo(Mover mover, int slotIndex)
        {
            Mover = mover;
            SlotIndex = slotIndex;
        }
    }

    public class ReleaseMoverCommand : ICommand
    {
        public Holder SourceHolder { get; }
        public event Action OnUndoComplete;
        private List<ReleaseInfo> ReleasedMovers { get; }
        
        private readonly IGameplayRegistry _registry;
        [Inject] private readonly IHolderService _holderService;
        [Inject] private readonly IEventBus _eventBus;

        public ReleaseMoverCommand(Holder sourceHolder, List<ReleaseInfo> releasedMovers, IGameplayRegistry registry)
        {
            SourceHolder = sourceHolder;
            ReleasedMovers = releasedMovers ?? new List<ReleaseInfo>();
            _registry = registry;
        }

        public void Execute()
        {
            if (SourceHolder == null) return;

            foreach (var info in ReleasedMovers)
            {
                if (info.SlotIndex >= 0 && info.SlotIndex < SourceHolder.Movers.Count)
                {
                    SourceHolder.UnregisterMover(info.Mover);
                    SourceHolder.Movers[info.SlotIndex] = null;
                }
            }

            // Notify modifiers AFTER removing movers (e.g., Tunnel dequeues next mover)
            foreach (var info in ReleasedMovers)
            {
                foreach (var mod in SourceHolder.Modifiers)
                {
                    mod.OnMoverReleased(info.SlotIndex);
                }
            }

            SourceHolder.UpdateClickableMovers();
        }

        public bool Undo()
        {
            if (SourceHolder == null) return false;

            int count = 0;
            var seq = DOTween.Sequence();

            int restored = 0;
            bool aborted = false;

            for (; restored < ReleasedMovers.Count; restored++)
            {
                var info = ReleasedMovers[restored];
                if (info.Mover == null) continue;

                // 1. Find if the mover is currently in any holder (destination holder)
                Holder destHolder = null;

                if (_holderService != null)
                {
                    foreach (var h in _holderService.Holders)
                    {
                        int idx = h.Movers.IndexOf(info.Mover);
                        if (idx != -1)
                        {
                            destHolder = h;
                            break;
                        }
                    }
                }

                // 2. If it's in a destination holder, remove it model-wise and view-wise
                if (destHolder != null)
                {
                    aborted = true;
                    break;
                }

                if (SourceHolder.Movers[info.SlotIndex] != null)
                {
                    aborted = true;
                    break;
                }

                // If it is still on the spline (not in any holder), stop spline movement
                var moverView = _registry?.GetMoverView(info.Mover);
                if (moverView != null)
                {
                    moverView.movement.StopMoving();
                }

                // 3. Put it back to the source holder
                SourceHolder.RegisterMover(info.Mover);
                SourceHolder.Movers[info.SlotIndex] = info.Mover;
                info.Mover.LinkedTrack = SourceHolder.Data.linkedTrack;

                // 4. Handle Visual Undo
                var sourceView = _holderService?.GetHolderView(SourceHolder);
                var mView = _registry?.GetMoverView(info.Mover);

                if (sourceView != null && mView != null)
                {
                    var targetSlot = sourceView.GetSlot(info.SlotIndex);
                    
                    // Stop target follow
                    mView.movement.TargetObject = null;

                    // Cache current world position
                    Vector3 startWorldPos = mView.transform.position;

                    // Parent to the original slot and reset rotation relative to parent
                    mView.transform.SetParent(targetSlot);
                    mView.transform.rotation = Quaternion.Euler(0, 0, 0);
                    sourceView.SetMoverView(info.SlotIndex, mView);

                    // Restore world position to begin tween
                    mView.transform.position = startWorldPos;

                    // Play clean jump/move visual back to the slot
                    float duration = 0.3f;
                    seq.Insert(0, mView.transform.DOJumpCustom(targetSlot.position, -Vector3.forward, 5, 1, duration).SetEase(Ease.Linear).SetDelay((count++) * 0.1f));

                    // Revert scale to inScale
                    float inScale = mView.movement.MovementData != null ? mView.movement.MovementData.inScale : 1f;
                    seq.Insert(0,mView.transform.DOScale(inScale, duration).SetDelay((count++) * 0.1f));
                }
            }

            for (int i = 0; i < restored; i++)
            {
                var info = ReleasedMovers[i];
                if (info.Mover == null) continue;

                _eventBus.Publish(new MoverArrivedInHolderEvent()
                {
                    Holder =  SourceHolder,
                    Mover = info.Mover,
                    SlotIndex = info.SlotIndex,
                });
            }

            SourceHolder.UpdateClickableMovers();

            if (aborted) return false;

            seq.OnComplete(() =>
            {
                foreach (var info in ReleasedMovers)
                {
                    if (info.Mover != null)
                    {
                        var mView = _registry?.GetMoverView(info.Mover);
                        if (mView != null)
                        {
                            int inHolderLayer = LayerMask.NameToLayer("InHolder");
                            if (inHolderLayer != -1)
                            {
                                mView.SetLayerRecursively(inHolderLayer);
                            }
                        }
                    }
                }
                OnUndoComplete?.Invoke();
            });

            return true;
        }
    }
}
