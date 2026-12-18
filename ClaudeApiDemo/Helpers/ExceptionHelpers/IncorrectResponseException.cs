namespace ClaudeApiDemo.Helpers.ExceptionHelpers
{
    public class IncorrectResponseException(string? message) : Exception(message)
    {
    }
}