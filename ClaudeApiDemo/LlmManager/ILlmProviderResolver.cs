using System.Diagnostics.CodeAnalysis;

namespace ClaudeApiDemo.LlmManager
{
    public interface ILlmProviderResolver
    {
        bool TryResolve(string? requested, [NotNullWhen(true)] out ILlmProvider? provider, out string name);
    }
}