using ClaudeApiDemo.Options;
using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;

namespace ClaudeApiDemo.LlmManager
{
    public sealed class LlmProviderResolver(IServiceProvider sp, IOptions<LlmOptions> options) : ILlmProviderResolver
    {
        public bool TryResolve(string? requested, [NotNullWhen(true)] out ILlmProvider? provider, out string name)
        {
            name = (string.IsNullOrWhiteSpace(requested) ? options.Value.DefaultProvider : requested)
                   .Trim().ToLowerInvariant();          // keys is keyed DI are sensetive, so we normalize to lower case here
            provider = sp.GetKeyedService<ILlmProvider>(name);
            return provider is not null;
        }
    }
}