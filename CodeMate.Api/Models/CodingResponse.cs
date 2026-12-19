namespace CodeMate.Api.Models
{
    public class CodingResponse
    {
        public bool Success { get; set; }
        public string Summary { get; set; } = string.Empty;

        public List<string> Findings { get; set; } = [];

        public string CorrectedCode { get; set; } = string.Empty;

        public string UnitTests { get; set; } = string.Empty;

        public string Review { get; set; } = string.Empty;
    }

}
