using ClaudeApiDemo.Models;
using ClaudeApiDemo.Models.LlmModel;
using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;

namespace ClaudeApiDemo.Helpers
{
    public class ExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ExceptionHandler> _logger;
        public ExceptionHandler(ILogger<ExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An error occurred in {Context}: {Message}", httpContext.Request.Path, exception.Message);

            if (exception is InvalidOperationException || exception is JsonException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                return true;
            }
            if (exception is HttpRequestException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                return true;
            }
            //split if needed
            if (exception is TaskCanceledException || exception is Exception)
            {
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                return true;
            }

            return false;
        }

    //    if (result.ErrorCode.HasValue)
    //        {
    //            return Problem(
    //                statusCode: (int) result.ErrorCode.Value,
    //                title: "LLM Request Failed"
    //            );
    //}

    //        catch (HttpRequestException ex)
    //            {
    //                _logger.LogError(ex, "OpenAI API request failed");
    //                return new LlmResponse
    //                {
    //            ErrorCode = ex.StatusCode
    //        };
    //    }
    //            catch (Exception ex)
    //            {
    //                if (ex is TaskCanceledException || ex is JsonException)
    //                {
    //                    _logger.LogError(ex, "OpenAI API request failed");
    //                    return new LlmResponse
    //                    {
    //        ErrorCode = System.Net.HttpStatusCode.InternalServerError
    //    };
    //}
    //            }

    //                catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error resolving LLM provider: {Provider}", provider);
    //            return Problem(
    //                statusCode: StatusCodes.Status503ServiceUnavailable,
    //                title: "Service Unavailable"
    //            );
    //}
}
}