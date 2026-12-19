namespace CodeMate.Api.Models
{
    public class MethodInfo
    {
        public string Name { get; set; } = string.Empty;
        public string ReturnType { get; set; } = string.Empty;
        public int LineNumber { get; set; }
        public List<string> Parameters { get; set; } = [];
    }
}
