using CodeMate.Api.Services;
using System.Diagnostics;
using System.Text.Json;

namespace CodeMate.Api.Tools
{
    public class BuildAndTestTool
    {
        private readonly IWorkspaceFileService _fileService;
        private readonly ILogger<BuildAndTestTool> _logger;

        public BuildAndTestTool(IWorkspaceFileService fileService,
            ILogger<BuildAndTestTool> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }

        public async Task<string> RunBuildAndTest(string projectFilePath,
            string testProjectFilePath)
        {
            try
            {
                // Step 1: Validate project paths
                var projectFullPath =_fileService.GetSafeProjectFilePath(projectFilePath);

                var testProjectFullPath =_fileService.GetSafeProjectFilePath(testProjectFilePath);

                // Step 2: Build the main project
                var buildResult = await RunDotNetCommandAsync("build",projectFullPath);

                if (buildResult.ExitCode != 0)
                {
                    return JsonSerializer.Serialize(new
                    {
                        Success = false,
                        BuildPassed = false,
                        TestsExecuted = false,
                        Message = "Project build failed.",
                        BuildOutput = buildResult.Output
                    });
                }

                // Step 3: Execute unit tests
                var testResult = await RunDotNetCommandAsync("test",            testProjectFullPath);

                return JsonSerializer.Serialize(new
                {
                    Success = testResult.ExitCode == 0,
                    BuildPassed = true,
                    TestsExecuted = true,
                    TestsPassed = testResult.ExitCode == 0,
                    Message = testResult.ExitCode == 0
                        ? "Build and tests completed successfully."
                        : "Build succeeded, but unit tests failed.",
                    BuildOutput = buildResult.Output,
                    TestOutput = testResult.Output
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Build and test execution failed.");

                return JsonSerializer.Serialize(new
                {
                    Success = false,
                    BuildPassed = false,
                    TestsExecuted = false,
                    Message = ex.Message
                });
            }
        }

        private async Task<(int ExitCode, string Output)> RunDotNetCommandAsync(
                string command,
                string projectFullPath)
        {
            using var process = new Process();

            process.StartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                WorkingDirectory =
                    Path.GetDirectoryName(projectFullPath)!,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            process.StartInfo.ArgumentList.Add(command);
            process.StartInfo.ArgumentList.Add(projectFullPath);
            process.StartInfo.ArgumentList.Add("--verbosity");
            process.StartInfo.ArgumentList.Add("minimal");

            process.Start();

            // Read both streams concurrently to avoid blocking.
            var standardOutputTask =process.StandardOutput.ReadToEndAsync();

            var standardErrorTask =process.StandardError.ReadToEndAsync();

            using var timeout = new CancellationTokenSource(
                TimeSpan.FromMinutes(2));

            try
            {
                await process.WaitForExitAsync(timeout.Token);
            }
            catch (OperationCanceledException)
            {
                try
                {
                    process.Kill(entireProcessTree: true);
                }
                catch
                {
                    // Process may already have exited.
                }

                throw new TimeoutException(
                    $"dotnet {command} exceeded the 2-minute limit.");
            }

            var output = await standardOutputTask;
            var error = await standardErrorTask;

            var combinedOutput = output + Environment.NewLine + error;

            // Keep the returned output manageable.
            if (combinedOutput.Length > 15000)
            {
                combinedOutput = combinedOutput[..15000]
                    + Environment.NewLine
                    + "... Output truncated.";
            }

            return (process.ExitCode, combinedOutput);
        }
    }

}
