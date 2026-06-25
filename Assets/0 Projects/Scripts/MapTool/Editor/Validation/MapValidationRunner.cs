using System;
using System.Collections.Generic;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>Runs every registered validator and aggregates their issues.</summary>
    public class MapValidationRunner
    {
        public List<ValidationIssue> Run(MapAuthoringContext context)
        {
            var issues = new List<ValidationIssue>();

            if (context == null)
            {
                issues.Add(ValidationIssue.Error("No MapAuthoringContext found in the open scene."));
                return issues;
            }

            foreach (var validator in MapValidatorRegistry.GetAll())
            {
                try { issues.AddRange(validator.Validate(context)); }
                catch (Exception ex) { issues.Add(ValidationIssue.Error($"{validator.Name} threw: {ex.Message}")); }
            }

            return issues;
        }
    }
}
