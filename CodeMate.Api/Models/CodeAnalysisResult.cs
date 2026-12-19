namespace CodeMate.Api.Models
{
    public class CodeAnalysisResult
    {
        public bool Success { get; set; }
        public string FileName { get; set; } = string.Empty;
        public int TotalLines { get; set; }

        public List<CodeStructureInfo> Classes { get; set; } = [];
        public List<CodeDiagnosticInfo> Diagnostics { get; set; } = [];
        public List<CodeFinding> Findings { get; set; } = [];
        public string Message { get; set; } = string.Empty;
    }
}
