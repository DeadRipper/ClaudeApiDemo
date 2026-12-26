namespace ClaudeApiDemo.Helpers.ExceptionHelpers
{
    public class LlmProviderNotConfiguredException(string? message) : Exception(message)
    {
    }
}