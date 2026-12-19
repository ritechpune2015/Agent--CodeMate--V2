using CodeMate.Api.Agents;
using CodeMate.Api.Experiments;
using CodeMate.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeMate.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CodingAgentController : ControllerBase
    {
        private readonly CodingAgent _codingAgent;
        private readonly ILogger<CodingAgentController> _logger;

        public CodingAgentController(CodingAgent codingAgent,
            ILogger<CodingAgentController> logger)
        {
            _codingAgent = codingAgent;
            _logger = logger;
        }

        [HttpPost("analyze")]
        public async Task<ActionResult<CodingResponse>> Analyze(
            [FromBody] CodingRequest request,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Received coding analysis request");

            var response = await _codingAgent.ProcessAsync(
                request,
                cancellationToken);

            return Ok(response);
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            RoslynDemo dm = new RoslynDemo();
            dm.Analyze();
            return Ok();
        }
    }
}
