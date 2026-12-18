using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.OpenAiModel
{
    public class OpenAiMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }
}