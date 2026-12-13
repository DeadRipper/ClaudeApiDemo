using ClaudeApiDemo.LlmManager;
using ClaudeApiDemo.Options;
using ClaudeApiDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClaudeApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        // ── GET /api/health/isAlive ───────────────────────────────────────────────────
        /// <summary>Quick health check — confirms the API key is configured.</summary>
        [HttpGet("isAlive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult IsAlive([FromServices] LlmOptions llmOptions, [FromServices] ProviderOptions providerOptions)
        {
            var hasKey = !string.IsNullOrEmpty(llmOptions.Providers["Anthropic"].ApiKey) || !string.IsNullOrEmpty(llmOptions.Providers["OpenAI"].ApiKey);
            return Ok(new
            {
                status = "ok",
                apiKey = hasKey ? "configured" : "MISSING",
                model = providerOptions.Model,
                version = "1.0.0",
            });
        }
    }
}