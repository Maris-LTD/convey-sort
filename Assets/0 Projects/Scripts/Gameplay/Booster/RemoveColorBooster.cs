using System.Linq;
using DG.Tweening;
using UnityEngine;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class RemoveColorBooster : ABaseBooster
    {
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

            var completedColors = holders
                .Where(h => h.IsCompleted)
                .SelectMany(h => h.Movers)
                .Where(m => m != null)
                .Select(m => m.TrueColorId)
                .Distinct()
                .ToHashSet();

            var allMovers = holders
                .SelectMany(h => h.Movers)
                .Where(m => m != null && !completedColors.Contains(m.TrueColorId))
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

            bool anyRemoved = false;
            foreach (var holder in holders)
            {
                // Never remove from or update completed holders
                if (holder.IsCompleted) continue;

                if (holder.RemoveMoversByColor(colorId))
                {
                    anyRemoved = true;
                }
            }

            if (anyRemoved)
            {
                GameplayEventBus.Publish(new HolderCompletedEvent { Holder = null, CompletedColor = colorId });
            }

            DOVirtual.DelayedCall(1, () => onComplete?.Invoke());
            return BoosterResult.Ok;
        }
    }
}