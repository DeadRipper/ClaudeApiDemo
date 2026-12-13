using ClaudeApiDemo.Services;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.OpenAiModel
{
    internal class OpenAiChatCompletionRequest
    {
        [JsonPropertyName("model")]
        public string? Model { get; set; } = null;
        [JsonPropertyName("messages")]
        public List<Message> Messages { get; set; } = new();
        [JsonPropertyName("max_tokens")]
        public int MaxTokens { get; set; }

    }
}