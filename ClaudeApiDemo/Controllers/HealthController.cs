using ClaudeApiDemo.LlmManager;
using ClaudeApiDemo.Options;
using ClaudeApiDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace ClaudeApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly ILlmProviderResolver _resolver;

        public HealthController(ILlmProviderResolver resolver)
        {
            _resolver = resolver;
        }
        // ── GET /api/health/isAlive ───────────────────────────────────────────────────
        /// <summary>Quick health check — confirms the API key is configured.</summary>
        [HttpGet("isAlive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult IsAlive([FromServices] IOptions<LlmOptions> options, [FromHeader(Name = "X-LLM-Provider")] string? providerName)
        {
            if (!_resolver.TryResolve(providerName, out var llm, out var name))
                return Problem(statusCode: 400, title: "Unknown LLM provider",
                               detail: $"'{name}' is not supported. Supported: claude, openai.");

            var o = options.Value;
            return Ok(new
            {
                status = "ok",
                defaultProvider = o.DefaultProvider,
                providers = o.Providers.ToDictionary(
                    p => p.Key,
                    p => new
                    {
                        configured = !string.IsNullOrWhiteSpace(p.Value.ApiKey),
                        model = p.Value.Model
                    }),
                version = typeof(HealthController).Assembly.GetName().Version?.ToString() ?? "unknown"
            });
        }
    }
}