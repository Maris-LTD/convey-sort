using System.Linq;
using UnityEngine;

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
            
            // Gather all non-null movers from all holders to calculate the most frequent color
            var allMovers = holders.SelectMany(h => h.Movers).Where(m => m != null).ToList();
            if (allMovers.Count == 0)
            {
                onComplete?.Invoke();
                return BoosterResult.Fail("No sheeps found on the board.");
            }

            // Find the most frequent color ID on the board
            int colorId = allMovers
                .GroupBy(m => m.ColorId)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;

            Debug.Log($"[Booster] Applied RemoveColorBooster. Automatically calculated most frequent color to remove: {colorId}");

            foreach (var holder in holders)
            {
                holder.RemoveMoversByColor(colorId);
            }

            onComplete?.Invoke();
            return BoosterResult.Ok;
        }
    }
}
