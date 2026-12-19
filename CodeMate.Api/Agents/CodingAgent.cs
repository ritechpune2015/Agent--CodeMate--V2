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

        public CodingAgent(
            IAIService aiService,
            ILogger<CodingAgent> logger)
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

        WORKSPACE FILE PATH:

        {request.FilePath ?? "Not provided"}

        SUPPLIED SOURCE CODE:

        {request.SourceCode ?? "Not provided"}

        INSTRUCTIONS:

        1. Understand the developer's requirement.

        2. If a workspace file path is provided,
           use the appropriate registered tool.

        3. For analysis requests, call AnalyzeFile.

        4. For code-fix requests:
           - Call AnalyzeFile first.
           - Call GenerateFix.
           - Provide the relative file path.
           - Provide the requested correction.
           - Examine the validation status.
           - Return the proposed code and diff.

        5. Never claim that the original file
           was modified.

        6. Never claim that code was compiled
           or executed.

        7. Do not invent tool results.

        Return the final response using the
        JSON format defined in your system instructions.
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
                    "Could not parse CodeMate JSON response.");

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