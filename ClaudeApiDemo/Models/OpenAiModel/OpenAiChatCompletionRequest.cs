using ClaudeApiDemo.Models.ClaudeModel;
using ClaudeApiDemo.Models.LlmModel;
using ClaudeApiDemo.Services;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.OpenAiModel
{
    public class OpenAiChatCompletionRequest : LlmRequest
    {
        [JsonPropertyName("model")]
        public string? Model { get; set; } = null;
        [JsonPropertyName("messages")]
        public List<OpenAiMessage> Messages { get; set; } = new();
        [JsonPropertyName("max_completion_tokens")]
        public int MaxCompletionTokens { get; set; }

    }
}