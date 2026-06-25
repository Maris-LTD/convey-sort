namespace BallSort.MapTool.Editor.Validation
{
    public enum ValidationSeverity
    {
        Info,
        Warning,
        Error,
    }

    /// <summary>One problem (or note) reported by a validator.</summary>
    public readonly struct ValidationIssue
    {
        public readonly ValidationSeverity Severity;
        public readonly string Message;

        public ValidationIssue(ValidationSeverity severity, string message)
        {
            Severity = severity;
            Message = message;
        }

        public static ValidationIssue Error(string message) => new(ValidationSeverity.Error, message);
        public static ValidationIssue Warning(string message) => new(ValidationSeverity.Warning, message);
        public static ValidationIssue Info(string message) => new(ValidationSeverity.Info, message);
    }
}
