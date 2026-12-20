using CodeMate.Api.Configurations;
using Microsoft.Extensions.Options;

namespace CodeMate.Api.Services
{
    public class WorkspaceFileService : IWorkspaceFileService
    {
        private readonly string _workspaceRoot;
        private readonly long _maximumFileSize;
        private readonly ILogger<WorkspaceFileService> _logger;

        public WorkspaceFileService(IOptions<CodeMateWorkspaceOptions> options,
            ILogger<WorkspaceFileService> logger)
        {
            var settings = options.Value;

            if (string.IsNullOrWhiteSpace(settings.WorkspaceRoot))
            {
                throw new InvalidOperationException(
                    "CodeMate workspace root is not configured.");
            }

            _workspaceRoot = Path.GetFullPath(
                settings.WorkspaceRoot);
            _maximumFileSize = settings.MaximumFileSizeInBytes;
            _logger = logger;
           Directory.CreateDirectory(_workspaceRoot);
        }

        // -------------------------------------------
        // Validate and resolve a C# file path
        // -------------------------------------------

        public string GetSafeCSharpFilePath(string relativeFilePath)
        {
            if (string.IsNullOrWhiteSpace(relativeFilePath))
            {
                throw new ArgumentException(
                    "File path cannot be empty.");
            }

            if (Path.IsPathRooted(relativeFilePath))
            {
                throw new UnauthorizedAccessException(
                    "Absolute paths are not allowed.");
            }

            if (!string.Equals(Path.GetExtension(relativeFilePath),
                ".cs",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Only C# files are allowed.");
            }

            string fullPath = Path.GetFullPath(
                Path.Combine(_workspaceRoot, relativeFilePath));

            string rootWithSeparator =
                Path.TrimEndingDirectorySeparator(_workspaceRoot)
                + Path.DirectorySeparatorChar;

            StringComparison comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

            if (!fullPath.StartsWith(
                rootWithSeparator,
                comparison))
            {
                throw new UnauthorizedAccessException(
                    "Access outside workspace is not allowed.");
            }

            return fullPath;
        }

        // -------------------------------------------
        // Read existing C# file
        // -------------------------------------------

        public async Task<string> ReadCSharpFileAsync(
            string relativeFilePath,
            CancellationToken cancellationToken = default)
        {
            string fullPath =
                GetSafeCSharpFilePath(relativeFilePath);

            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException(
                    "C# file was not found.",
                    relativeFilePath);
            }

            var fileInfo = new FileInfo(fullPath);

            if (fileInfo.Length > _maximumFileSize)
            {
                throw new InvalidOperationException(
                    "File exceeds the maximum allowed size.");
            }

            _logger.LogInformation(
                "Reading workspace file: {FilePath}",
                relativeFilePath);

            return await File.ReadAllTextAsync(
                fullPath,
                cancellationToken);
        }

        // -------------------------------------------
        // Check whether target file already exists
        // -------------------------------------------

        public bool FileExists(string relativeFilePath)
        {
            string fullPath =
                GetSafeCSharpFilePath(relativeFilePath);

            return File.Exists(fullPath);
        }

        public string GetSafeProjectFilePath(string relativeProjectFilePath)
        {
            if (string.IsNullOrWhiteSpace(relativeProjectFilePath))
                throw new ArgumentException("Project path is required.");

            if (Path.IsPathRooted(relativeProjectFilePath))
                throw new ArgumentException("Absolute paths are not allowed.");

            if (!relativeProjectFilePath.EndsWith(
                ".csproj",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Only .csproj files are allowed.");
            }

            var fullPath = Path.GetFullPath(
                Path.Combine(_workspaceRoot, relativeProjectFilePath));

            var rootPath = Path.GetFullPath(_workspaceRoot);

            var rootWithSeparator = Path.EndsInDirectorySeparator(rootPath)
                ? rootPath
                : rootPath + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(
                rootWithSeparator,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Project path is outside the workspace.");
            }

            if (!File.Exists(fullPath))
                throw new FileNotFoundException("Project file not found.", fullPath);

            return fullPath;
        }

    }

}
