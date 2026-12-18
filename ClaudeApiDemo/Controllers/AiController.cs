using ClaudeApiDemo.LlmManager;
using ClaudeApiDemo.Models;
using ClaudeApiDemo.Models.LlmModel;
using ClaudeApiDemo.Models.LlmModel.ChatModel;
using ClaudeApiDemo.Models.LlmModel.ClassifyModel;
using ClaudeApiDemo.Models.LlmModel.SummarizeModel;
using ClaudeApiDemo.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using System.Net;

namespace ClaudeApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiController(ILlmProviderResolver _resolver, ILogger<AiController> _logger) : ControllerBase
    {
        [HttpPost("chat")]
        [ProducesResponseType(typeof(LlmResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> Chat([FromBody] LlmRequest request, CancellationToken ct, [FromHeader(Name = "X-LLM-Provider")] string? provider)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("At least one message is required.");

            ILlmProvider llmProvider;

            try
            {
                llmProvider = _resolver.Resolve(provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error resolving LLM provider: {provider}");
                return Problem(
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Service Unavailable"
                );
            }

            var result = await llmProvider.CompleteAsync(request, ct);

            if (result.ErrorCode.HasValue)
            {
                return Problem(
                    statusCode: (int)result.ErrorCode.Value,
                    title: "LLM Request Failed"
                );
            }

            return Ok(result);
        }

        [HttpPost("summarize")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Summarize([FromBody] LlmSummarizeRequest request, CancellationToken ct, [FromHeader(Name = "X-LLM-Provider")] string? provider)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest("Text is required.");

            //var summary = await _resolver.Resolve(provider).SummarizeAsync(request, ct);
            //return Ok(new { summary });
            return Ok();
        }

        [HttpPost("classify")]
        [ProducesResponseType(typeof(ClassifyResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Classify([FromBody] LlmClassifyRequest request, CancellationToken ct, [FromHeader(Name = "X-LLM-Provider")] string? provider)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest("Text is required.");

            if (request.Labels is not { Count: > 1 })
                return BadRequest("At least two labels are required.");

            //var result = await _resolver.Resolve(provider).ClassifyAsync(request, ct);
            //return Ok(result);
            return Ok();
        }
    }
}