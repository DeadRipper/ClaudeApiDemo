using ClaudeApiDemo.Models;
using ClaudeApiDemo.Models.LlmModel;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;
using System.Text.Json;

namespace ClaudeApiDemo.Helpers.ExceptionHelpers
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
            _logger.LogError(exception, "An error occurred in {Context}: {Message}", httpContext.Request.Path, exception.Message);

            var problemDetails = new ProblemDetails()
            {
                Title = "An error occurred while processing your request.",
                Detail = string.Empty
            };

            switch (exception)
            {                
                case LlmProviderNotConfiguredException:
                    httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                    problemDetails.Detail = "LLM provider not configured.";
                    break;
                case ResolveException:
                    httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                    problemDetails.Detail = "Service not found.";
                    break;
                case IncorrectResponseException:
                case HttpRequestException:
                case JsonException:
                    httpContext.Response.StatusCode = StatusCodes.Status502BadGateway;
                    problemDetails.Detail = "An error occurred while communicating with an external service.";
                    break;              
                case TaskCanceledException:
                    httpContext.Response.StatusCode = StatusCodes.Status504GatewayTimeout;
                    problemDetails.Detail = "The request took too long to complete and was canceled.";
                    problemDetails.Title = "The request was canceled.";
                    break;
                default:
                    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    problemDetails.Detail = "An unexpected error occurred.";
                    problemDetails.Title = "Error";
                    break;
            }
            
            problemDetails.Status = httpContext.Response.StatusCode;
            problemDetails.Instance = httpContext.Request.Path;

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}