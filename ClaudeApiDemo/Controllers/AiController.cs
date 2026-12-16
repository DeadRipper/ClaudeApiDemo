using ClaudeApiDemo.LlmManager;
using ClaudeApiDemo.Models;
using ClaudeApiDemo.Models.LlmModel.ChatModel;
using ClaudeApiDemo.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ClaudeApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiController(ILlmProviderResolver _resolver, ILogger<AiController> _logger, ILlmProvider _llmProvider) : ControllerBase
    {
        [HttpPost("chat")]
        [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Chat(
        [FromBody] LlmChatRequest request,
        CancellationToken ct)
        {
            if (request.Messages is not { Count: > 0 })
                return BadRequest("At least one message is required.");

            _logger.LogInformation("Chat request: {Count} messages", request.Messages.Count);
            var result = await _llmProvider.ChatAsync(request, ct);
            return Ok(result);
        }
    }
}