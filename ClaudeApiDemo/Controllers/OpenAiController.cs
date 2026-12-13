using ClaudeApiDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClaudeApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpenAiController : ControllerBase
    {
        private readonly OpenAiProvider _gpt;
        private readonly ILogger<OpenAiController> _logger;

        public OpenAiController(OpenAiProvider gpt, ILogger<OpenAiController> logger)
        {
            _gpt = gpt;
            _logger = logger;
        }
    }
}