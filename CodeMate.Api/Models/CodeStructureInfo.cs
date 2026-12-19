using System.Reflection;

namespace CodeMate.Api.Models
{
    public class CodeStructureInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Kind { get; set; } = string.Empty;
        public int LineNumber { get; set; }
        public List<MethodInfo> Methods { get; set; } = [];
        public List<string> Properties { get; set; } = [];
    }
}
