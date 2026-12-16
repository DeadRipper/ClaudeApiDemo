using ClaudeApiDemo.Models.LlmModel;
using ClaudeApiDemo.Services;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.OpenAiModel
{
    public class OpenAiChatCompletionResponse : LlmResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("object")]
        public string Object { get; set; }

        [JsonPropertyName("created")]
        public int Created { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("choices")]
        public List<OpenAiChoice> Choices { get; set; }

        [JsonPropertyName("usage")]
        public OpenAiUsage Usage { get; set; }

        [JsonPropertyName("system_fingerprint")]
        public object SystemFingerprint { get; set; }
    }
}