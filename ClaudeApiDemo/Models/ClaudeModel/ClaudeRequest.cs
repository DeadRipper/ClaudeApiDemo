using ClaudeApiDemo.Models.LlmModel.ChatModel;
using ClaudeApiDemo.Services;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.ClaudeModel
{
    internal class ClaudeRequest : LlmChatRequest
    {
        [JsonPropertyName("model")] 
        public string Model { get; set; } = string.Empty;
        [JsonPropertyName("max_tokens")] 
        public int MaxTokens { get; set; } = 1024;
        [JsonPropertyName("system")] 
        public string? System { get; set; }
        [JsonPropertyName("messages")] 
        public List<ClaudeMessage> Messages { get; set; } = new();
    }
}