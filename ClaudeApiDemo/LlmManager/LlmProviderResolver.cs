using ClaudeApiDemo.Helpers.ExceptionHelpers;
using ClaudeApiDemo.Options;
using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;

namespace ClaudeApiDemo.LlmManager
{
    public sealed class LlmProviderResolver(IServiceProvider sp, IOptions<LlmOptions> options) : ILlmProviderResolver
    {
        public ILlmProvider Resolve(string? requested)
        {
            var name = (string.IsNullOrWhiteSpace(requested) ? options.Value.DefaultProvider : requested)
                       .Trim().ToLowerInvariant();
            return sp.GetKeyedService<ILlmProvider>(name) 
                ?? throw new ResolveException($"No LLM provider registered for '{name}'.");
        }
    }
}