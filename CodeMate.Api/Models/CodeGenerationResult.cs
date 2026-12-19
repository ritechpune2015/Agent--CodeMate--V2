namespace CodeMate.Api.Models
{
    public class CodeGenerationResult
    {
        public bool Success { get; set; }

        public bool IsValid { get; set; }

        public bool TargetFileExists { get; set; }

        public string TargetFilePath { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public string GeneratedCode { get; set; } = string.Empty;

        public string ValidationStatus { get; set; } = string.Empty;

        public List<string> ValidationErrors { get; set; } = [];

        public List<string> GeneratedTypes { get; set; } = [];

        public string Message { get; set; } = string.Empty;
    }
}
