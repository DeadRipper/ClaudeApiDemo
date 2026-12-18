using ClaudeApiDemo.Models;
using ClaudeApiDemo.Models.LlmModel;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ClaudeApiDemo.Helpers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {

            if (exception is InvalidOperationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            }
            if (exception is HttpRequestException || exception is JsonException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status502BadGateway;
            }
            if (exception is TaskCanceledException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status504GatewayTimeout;
            }

            var problemDetails = new ProblemDetails
            {
                Title = "An error occurred while processing your request.",
                Status = httpContext.Response.StatusCode,
                Detail = exception.Message,
                Instance = httpContext.Request.Path
            };

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}