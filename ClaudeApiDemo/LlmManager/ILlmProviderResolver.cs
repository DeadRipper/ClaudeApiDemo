using System.Diagnostics.CodeAnalysis;

namespace ClaudeApiDemo.LlmManager
{
    public interface ILlmProviderResolver
    {
        Task<ILlmProvider> Resolve(string? requested);
    }
}