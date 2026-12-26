namespace ClaudeApiDemo.Options
{
    public sealed class LlmOptions
    {
        public string DefaultProvider { get; set; } = "claude";
        public Dictionary<string, ProviderOptions> Providers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }
}