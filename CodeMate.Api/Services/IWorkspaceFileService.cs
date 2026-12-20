namespace CodeMate.Api.Services
{
    public interface IWorkspaceFileService
    {
        Task<string> ReadCSharpFileAsync(string relativeFilePath,
            CancellationToken cancellationToken = default);

        string GetSafeCSharpFilePath(string relativeFilePath);
        bool FileExists(string relativeFilePath);

        string GetSafeProjectFilePath(string relativeProjectFilePath);

    }
}
