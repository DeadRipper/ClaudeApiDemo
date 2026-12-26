using ClaudeApiDemo.Models.ClaudeModel;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.LlmModel.ChatModel
{
    public class LlmChatRequest
    {
        public string body { get; set; } = string.Empty;
        [JsonPropertyName("max_tokens")]
        public int MaxTokens { get; set; } = 1024;
        [JsonPropertyName("system")]
        public string? System { get; set; }
        [JsonPropertyName("messages")]
        public List<ClaudeMessage> Messages { get; set; } = new();
    }
}