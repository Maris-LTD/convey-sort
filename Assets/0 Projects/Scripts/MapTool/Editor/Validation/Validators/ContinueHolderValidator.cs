using System.Collections.Generic;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>Warns when the map has no continue holder defined.</summary>
    public class ContinueHolderValidator : IMapValidator
    {
        public string Name => "Continue Holder";

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            foreach (var entry in context.Holders)
            {
                if (entry != null && entry.isContinue) yield break; // found one -> ok
            }

            yield return ValidationIssue.Warning("No continue holder defined (mark one holder as 'Is Continue').");
        }
    }
}
