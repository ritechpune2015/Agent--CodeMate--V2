namespace CodeMate.Api.Models
{
    public class CodeFinding
    {
        public string RuleId { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int LineNumber { get; set; }
    }
}
