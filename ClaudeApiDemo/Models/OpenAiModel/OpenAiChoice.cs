using ClaudeApiDemo.Services;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.OpenAiModel
{
    internal class OpenAiChoice
    {
        [JsonPropertyName("index")]
        public int Index { get; set; }

        [JsonPropertyName("message")]
        public Message? Message { get; set; } = new();

        [JsonPropertyName("logprobs")]
        public object? Logprobs { get; set; } = null;

        [JsonPropertyName("finish_reason")]
        public string? FinishReason { get; set; } = null;
    }
}