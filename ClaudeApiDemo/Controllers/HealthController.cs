using ClaudeApiDemo.LlmManager;
using ClaudeApiDemo.Options;
using ClaudeApiDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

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
        public IActionResult IsAlive([FromServices] IOptions<LlmOptions> options)
        {
            var hasKey = !string.IsNullOrEmpty(options.Value.Providers["Claude"].ApiKey) || !string.IsNullOrEmpty(options.Value.Providers["OpenAi"].ApiKey);
            return Ok(new
            {
                status = "ok",
                apiKey = hasKey ? "configured" : "MISSING",
                model = options.Value.Providers["Claude"].Model ?? options.Value.Providers["OpenAi"].Model,
                version = "1.0.0",
            });
        }
    }
}