using System.Collections.Generic;
using BallSort.MapTool.Modifiers;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>Lock holders and key movers must pair up by color: every lock needs a matching key and vice versa.</summary>
    public class LockKeyValidator : IMapValidator
    {
        public string Name => "Lock / Key";

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            var keyColors = new HashSet<int>();
            var lockColors = new HashSet<int>();

            foreach (var entry in context.Holders)
            {
                if (entry == null) continue;
                if (entry.view != null && entry.modifier is LockHolderConfig lockCfg && lockCfg.lockColorId >= 0)
                {
                    lockColors.Add(lockCfg.lockColorId);
                }
                if (entry.movers == null) continue;
                foreach (var mover in entry.movers)
                {
                    if (mover?.modifier is LockMoverConfig key && key.keyColorId >= 0) keyColors.Add(key.keyColorId);
                }
            }

            // Lock -> must have a matching key.
            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || entry.modifier is not LockHolderConfig lockCfg) continue;

                if (lockCfg.lockColorId < 0)
                {
                    yield return ValidationIssue.Warning(
                        $"Holder {context.IndexOf(entry.view)}: lock holder has no lock color set.");
                }
                else if (!keyColors.Contains(lockCfg.lockColorId))
                {
                    yield return ValidationIssue.Error(
                        $"Lock color {lockCfg.lockColorId} has no matching key mover on the map.");
                }
            }

            // Key -> must have a matching lock (reported once per color).
            foreach (int keyColor in keyColors)
            {
                if (!lockColors.Contains(keyColor))
                {
                    yield return ValidationIssue.Warning(
                        $"Key color {keyColor} has no matching lock holder on the map.");
                }
            }
        }
    }
}
