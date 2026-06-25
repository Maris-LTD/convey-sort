using System.Collections.Generic;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>
    /// One map check. Implement this (with a parameterless constructor) and it is auto-discovered by the
    /// validator window — no registration needed. Delete the class to remove the check.
    /// </summary>
    public interface IMapValidator
    {
        /// <summary>Short display name for the check.</summary>
        string Name { get; }

        /// <summary>Returns the issues found (empty = passed).</summary>
        IEnumerable<ValidationIssue> Validate(MapAuthoringContext context);
    }
}
