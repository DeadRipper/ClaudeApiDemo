using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.LlmModel
{
    public class LlmRequest
    {
        [JsonPropertyName("system")]
        public string System { get; set; } = string.Empty;
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
        [JsonPropertyName("max_tokens")]
        public int MaxTokens { get; set; } = 100;
        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;
    }
}