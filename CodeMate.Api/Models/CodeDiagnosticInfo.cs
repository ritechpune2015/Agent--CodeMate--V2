namespace CodeMate.Api.Models
{
    public class CodeDiagnosticInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int LineNumber { get; set; }
    }
}
