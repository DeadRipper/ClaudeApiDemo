using System.Net;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.LlmModel
{
    public class LlmResponse
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;
        [JsonPropertyName("input_tokens")]
        public int InputTokens { get; set; } = 0;
        [JsonPropertyName("output_tokens")]
        public int OutputTokens { get; set; } = 0;
        [JsonPropertyName("stop_reason")]
        public string StopReason { get; set; } = string.Empty;
        [JsonPropertyName("provider")]
        public string Provider { get; set; } = string.Empty;
        [JsonPropertyName("error_code")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public HttpStatusCode? ErrorCode { get; set; }
    }
}