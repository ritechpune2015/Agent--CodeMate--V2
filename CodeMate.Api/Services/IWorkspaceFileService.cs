namespace CodeMate.Api.Services
{
    public interface IWorkspaceFileService
    {
        Task<string> ReadCSharpFileAsync(string relativeFilePath,
            CancellationToken cancellationToken = default);
        
    }
}
