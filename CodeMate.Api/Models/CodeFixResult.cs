namespace CodeMate.Api.Models
{
    public class CodeFixResult
    {
        public bool Success { get; set; }

        public bool IsValid { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public string OriginalCode { get; set; } = string.Empty;

        public string ProposedCode { get; set; } = string.Empty;

        public string Diff { get; set; } = string.Empty;

        public string ValidationStatus { get; set; } = string.Empty;

        public List<string> ValidationErrors { get; set; } = [];

        public string Message { get; set; } = string.Empty;
    }
}
