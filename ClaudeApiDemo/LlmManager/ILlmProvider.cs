using ClaudeApiDemo.Models;

namespace ClaudeApiDemo.LlmManager
{
    public interface ILlmProvider
    {
        Task<LlmResponse> CompleteAsync(LlmRequest request, CancellationToken cancellationToken);
    }
}