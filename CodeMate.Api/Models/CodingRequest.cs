using System.ComponentModel.DataAnnotations;

namespace CodeMate.Api.Models
{
    public class CodingRequest
    {
        [Required]
        [MinLength(5)]
        public string Task { get; set; } = string.Empty;
        public string Language { get; set; } = "C#";

        // Existing source file.
        public string? FilePath { get; set; }

        // New output file for code generation or unit tests.
        public string? TargetFilePath { get; set; }

        // Optional existing file for additional context.
        public string? ContextFilePath { get; set; }

        // Optional source code supplied directly by developer.
        public string? SourceCode { get; set; }
    }

}
