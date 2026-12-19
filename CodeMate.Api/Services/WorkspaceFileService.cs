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
                throw new InvalidOperationException("CodeMate workspace root is not configured.");
            }
            _workspaceRoot = Path.GetFullPath(settings.WorkspaceRoot);
            _maximumFileSize = settings.MaximumFileSizeInBytes;
            _logger = logger;
            Directory.CreateDirectory(_workspaceRoot);
        }

        public async Task<string> ReadCSharpFileAsync(string relativeFilePath, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(relativeFilePath))
            {
                throw new ArgumentException("File path cannot be empty.");
            }
            // Do not accept absolute paths.
            if (Path.IsPathRooted(relativeFilePath))
            {
                throw new UnauthorizedAccessException("Only relative workspace paths are allowed.");
            }

            // Only C# files are allowed.
            if (!string.Equals(Path.GetExtension(relativeFilePath), ".cs", StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Only .cs files can be analyzed.");
            }
            
            string fullPath = Path.GetFullPath(
                Path.Combine(_workspaceRoot, relativeFilePath));

            string rootWithSeparator =
                Path.TrimEndingDirectorySeparator(_workspaceRoot)
                + Path.DirectorySeparatorChar;
            StringComparison comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

            // Prevent directory traversal.
            if (!fullPath.StartsWith(rootWithSeparator, comparison))
            {
                throw new UnauthorizedAccessException(
                    "Access outside the CodeMate workspace is not allowed.");
            }
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException("C# source file was not found.",
                    relativeFilePath);
            }
            var fileInfo = new FileInfo(fullPath);
            if (fileInfo.Length > _maximumFileSize)
            {
                throw new InvalidOperationException("File exceeds the maximum allowed size.");
            }
            _logger.LogInformation("Reading C# file: {FilePath}", relativeFilePath);
            return await File.ReadAllTextAsync(fullPath, cancellationToken);
        }
    }

}
