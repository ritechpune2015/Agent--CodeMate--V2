namespace CodeMate.Api.Models
{
    public class UnitTestGenerationResult
    {
        public bool Success { get; set; }

        public bool IsValid { get; set; }

        public bool TargetFileExists { get; set; }

        public string SourceFilePath { get; set; } = string.Empty;

        public string TargetFilePath { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public string GeneratedTestCode { get; set; } = string.Empty;

        public string ValidationStatus { get; set; } = string.Empty;

        public List<string> ValidationErrors { get; set; } = [];

        public List<string> TestMethods { get; set; } = [];

        public string Message { get; set; } = string.Empty;
    }

}
