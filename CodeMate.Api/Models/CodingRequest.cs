using System.ComponentModel.DataAnnotations;

namespace CodeMate.Api.Models
{
    public class CodingRequest
    {
        [Required]
        [MinLength(5)]
        public string Task { get; set; } = string.Empty;
        public string Language { get; set; } = "C#";
        public string? FilePath { get; set; }
        public string? SourceCode { get; set; }

    }

}
