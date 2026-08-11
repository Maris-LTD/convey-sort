using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay.Events;
using DG.Tweening;
using Electron.Eject;
using MNV;

namespace BallSort.Gameplay
{
    public class RemoveColorBooster : ABaseBooster
    {
        private const float RemoveAnimationDuration = 1f;
        private const float CompactStagger = 0.08f;
        private const float CompactTimeout = 1.5f;

        [Inject] private readonly IEventBus _eventBus;
        private readonly HolderCompactService _compactService = new();
        public override BoosterType BoosterType => BoosterType.RemoveColor;
        public override BoosterTargetKind TargetKind => BoosterTargetKind.None;

        public override bool IsValidTarget(in BoosterTarget t) => true;

        public override BoosterResult Apply(in BoosterTarget t, System.Action onComplete)
        {
            var holderService = Ctx?.HolderService;
            if (holderService == null)
            {
                onComplete?.Invoke();
                return BoosterResult.Fail("Holder service is not available.");
            }

            var holders = holderService.Holders;

            // Camo ball bị loại khỏi cả hai tally: TrueColorId của nó lúc chưa lột là màu NGỤY TRANG,
            // gom vào đây sẽ loại nhầm màu thật cùng số ra khỏi booster.
            var completedColors = holders
                .Where(h => h.IsCompleted)
                .SelectMany(h => h.Movers)
                .Where(m => m != null && !CamouflageMoverModifier.IsCamouflagedMover(m))
                .Select(m => m.TrueColorId)
                .Distinct()
                .ToHashSet();

            var frozenColors = holders
                .SelectMany(h => h.Movers)
                .Where(m => m != null && IsMoverFrozen(m) && !CamouflageMoverModifier.IsCamouflagedMover(m))
                .Select(m => m.TrueColorId)
                .Distinct()
                .ToHashSet();

            var accessibleHolders = holders
                .Where(h => !h.IsCompleted && !IsHolderLocked(h))
                .ToList();

            var roadMovers = holderService.GetMoversOnSplines();

            // Camo ball bị loại khỏi tally: lớp ngụy trang che màu thật nên booster không được chọn
            // theo chúng, và Holder.RemoveMoversByColor cũng bỏ qua chúng lúc xoá.
            var allMovers = accessibleHolders
                .SelectMany(h => h.Movers)
                .Concat(roadMovers)
                .Where(m => m != null
                    && !completedColors.Contains(m.TrueColorId)
                    && !frozenColors.Contains(m.TrueColorId)
                    && !CamouflageMoverModifier.IsCamouflagedMover(m))
                .ToList();

            if (allMovers.Count == 0)
            {
                onComplete?.Invoke();
                return BoosterResult.Fail("No active sheeps to remove.");
            }

            int colorId = allMovers
                .GroupBy(m => m.TrueColorId)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;

            int maxCount = allMovers.GroupBy(m => m.TrueColorId)
                .OrderByDescending(g => g.Count())
                .First()
                .Count();

            if (maxCount < 8)
            {
                onComplete?.Invoke();
                return BoosterResult.Fail("No active sheeps to remove.");
            }
            // Tiếng KHÔNG phát ở đây: đây mới là lúc tool bắt đầu bay khỏi nút. Nó được phát trong
            // RemoveColorBoosterAnimation, đúng mốc tool chạm giữa màn hình.
            _eventBus.Publish(new PlayRemoveColorBoosterAnimationEvent()
            {
                FromRect = t.sourceRect,
                OnComplete = () =>
                {
                    bool anyRemoved = false;
                    var touchedHolders = new List<Holder>();
                    foreach (var holder in accessibleHolders)
                    {
                        if (holder.RemoveMoversByColor(colorId))
                        {
                            anyRemoved = true;
                            touchedHolders.Add(holder);
                        }
                    }

                    if (holderService.RemoveMoversOnSplinesByColor(colorId))
                    {
                        anyRemoved = true;
                    }

                    if (anyRemoved)
                    {
                        _eventBus.Publish(new HolderCompletedEvent { Holder = null, CompletedColor = colorId });
                    }

                    // Compact only after the removed sheeps finished vanishing, otherwise the survivors
                    // would slide down through the ones still playing their remove animation.
                    DOVirtual.DelayedCall(RemoveAnimationDuration, () => CompactThenComplete(touchedHolders, onComplete));
                }
            });

            return BoosterResult.Ok;
        }

        private void CompactThenComplete(List<Holder> holders, System.Action onComplete)
        {
            bool completed = false;

            void CompleteOnce()
            {
                if (completed) return;
                completed = true;
                onComplete?.Invoke();
            }

            _compactService.CompactAll(holders, CompactStagger, CompleteOnce);
            // Safety net: a killed reposition tween (level unload, restart) must not swallow the callback.
            DOVirtual.DelayedCall(CompactTimeout, CompleteOnce);
        }

        private static bool IsHolderLocked(Holder holder)
        {
            foreach (var mod in holder.Modifiers)
            {
                if (mod is ILockableHolderModifier { IsUnlocked: false })
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsMoverFrozen(Mover mover)
        {
            foreach (var mod in mover.Modifiers)
            {
                if (mod is FrozenMoverModifier { IsFrozen: true })
                {
                    return true;
                }
            }
            return false;
        }
    }
}