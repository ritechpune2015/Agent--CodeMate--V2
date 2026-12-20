using CodeMate.Api.Models;
using CodeMate.Api.Services;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CodeMate.Api.Agents
{
    public class CodingAgent
    {
        private readonly IAIService _aiService;

        private readonly ILogger<CodingAgent> _logger;

        public CodingAgent(IAIService aiService, ILogger<CodingAgent> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        public async Task<CodingResponse> ProcessAsync(
            CodingRequest request,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "Processing CodeMate request: {Task}",
                request.Task);

            string prompt = $"""
        DEVELOPER REQUEST:

        {request.Task}

        PROGRAMMING LANGUAGE:

        {request.Language}

        SOURCE FILE PATH:

        {request.FilePath ?? "Not provided"}

        TARGET FILE PATH:

        {request.TargetFilePath ?? "Not provided"}

        CONTEXT FILE PATH:

        {request.ContextFilePath ?? "Not provided"}

        SUPPLIED SOURCE CODE:

        {request.SourceCode ?? "Not provided"}

        TOOL SELECTION RULES:

        CODE ANALYSIS:

        - Call AnalyzeFile.
        - Pass FilePath as the source file.
        - Explain actual Roslyn findings.

        CODE FIX:

        - Call AnalyzeFile first.
        - Call GenerateFix.
        - Pass FilePath and the developer's requested fix.
        - Return the proposed corrected source.

        CODE GENERATION:

        - Call GenerateCode.
        - Pass TargetFilePath as the output file.
        - Pass ContextFilePath when available.
        - Pass the developer's generation requirement.
        - Return the complete proposed C# source.

        UNIT TEST GENERATION:

        - Call GenerateUnitTests.
        - Pass FilePath as the source C# file.
        - Pass TargetFilePath as the proposed test file.
        - Pass Task as the test requirements.
        - Examine the generated test methods.
        - Examine syntax validation results.
        - Return complete generated xUnit source code.

        IMPORTANT:

        - Ask for a missing source or target path when required.
        - Do not invent file paths.
        - Never automatically create or overwrite files.
        - Never execute submitted source code.
        - Never claim tests passed unless executed.
        - Never claim project compilation succeeded
          unless a build was actually performed.
        - Syntax validation is not project compilation.

        Return the final response using the JSON structure
        defined in your system instructions.
        """;

            string aiResponse =
                await _aiService.GenerateResponseAsync(
                    prompt,
                    cancellationToken);

            try
            {
                string json = ExtractJson(aiResponse);

                var result =
                    JsonSerializer.Deserialize<CodingResponse>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (result == null)
                {
                    throw new JsonException(
                        "AI response could not be converted.");
                }

                result.Success = true;

                return result;
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Could not parse CodeMate response.");

                return new CodingResponse
                {
                    Success = false,
                    Summary = aiResponse
                };
            }
        }

        private static string ExtractJson(string response)
        {
            if (string.IsNullOrWhiteSpace(response))
            {
                throw new JsonException(
                    "AI response is empty.");
            }

            try
            {
                using var document = JsonDocument.Parse(response);

                if (document.RootElement.ValueKind ==
                    JsonValueKind.Object)
                {
                    return response;
                }
            }
            catch (JsonException)
            {
                // Try extracting JSON below.
            }

            var match = Regex.Match(
                response,
                @"\{[\s\S]*\}");

            if (!match.Success)
            {
                throw new JsonException(
                    "No JSON object was found.");
            }

            return match.Value;
        }

    }
}
