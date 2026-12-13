using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.OpenAiModel
{
    internal class OpenAiUsage
    {
        [JsonPropertyName("prompt_tokens")] 
        public int PromptTokens { get; set; }
        [JsonPropertyName("completion_tokens")] 
        public int CompletionTokens { get; set; }
    }
}