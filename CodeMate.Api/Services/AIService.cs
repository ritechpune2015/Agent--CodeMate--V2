using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace CodeMate.Api.Services
{
    public class AIService : IAIService
    {
        private readonly ILogger<AIService> _logger;
        private readonly AIAgent _agent;

        public AIService(AIAgent agent,ILogger<AIService> logger)
        {
            _agent = agent;
            _logger = logger;
        }


        public async Task<string> GenerateResponseAsync(
    string prompt,
    CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "Sending request to CodeMate AI Agent");

            var response = await _agent.RunAsync(prompt,
                cancellationToken: cancellationToken);

            _logger.LogInformation(
                "CodeMate AI Agent generated a response");

            return response.Text;
        }
    }
}


