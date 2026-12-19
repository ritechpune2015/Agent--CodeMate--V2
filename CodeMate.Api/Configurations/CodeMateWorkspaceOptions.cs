namespace CodeMate.Api.Configurations
{
    public class CodeMateWorkspaceOptions
    {
        public string WorkspaceRoot { get; set; } = string.Empty;
        public long MaximumFileSizeInBytes { get; set; } = 1048576;

    }
}
