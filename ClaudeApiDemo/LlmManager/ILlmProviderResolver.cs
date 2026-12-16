using System.Diagnostics.CodeAnalysis;

namespace ClaudeApiDemo.LlmManager
{
    public interface ILlmProviderResolver
    {
        ILlmProvider Resolve(string? requested);
    }
}