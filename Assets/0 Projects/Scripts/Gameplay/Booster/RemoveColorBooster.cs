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

            // Find all colors that have already completed a holder
            var completedColors = holders
                .Where(h => h.IsCompleted)
                .SelectMany(h => h.Movers)
                .Where(m => m != null)
                .Select(m => m.ColorId)
                .Distinct()
                .ToHashSet();
            
            // Gather all non-null movers from all holders, excluding sheeps of completed colors
            var allMovers = holders
                .SelectMany(h => h.Movers)
                .Where(m => m != null && !completedColors.Contains(m.ColorId))
                .ToList();

            if (allMovers.Count == 0)
            {
                onComplete?.Invoke();
                return BoosterResult.Fail("No active sheeps to remove.");
            }

            // Find the most frequent non-completed color ID on the board
            int colorId = allMovers
                .GroupBy(m => m.ColorId)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;

            Debug.Log($"[Booster] Applied RemoveColorBooster. Automatically calculated most frequent active color to remove: {colorId}");

            foreach (var holder in holders)
            {
                // Never remove from or update completed holders
                if (!holder.IsCompleted)
                {
                    if (holder.RemoveMoversByColor(colorId))
                    {
                        GameplayEventBus.Publish(new HolderCompletedEvent { Holder = holder, CompletedColor = colorId });
                    }
                }
            }

            DOVirtual.DelayedCall(1, () => onComplete?.Invoke());
            return BoosterResult.Ok;
        }
    }
}
