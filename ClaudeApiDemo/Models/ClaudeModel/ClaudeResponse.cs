using ClaudeApiDemo.Models.LlmModel;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.ClaudeModel
{
    internal class ClaudeResponse : LlmResponse
    {
        [JsonPropertyName("content")] 
        public List<ClaudeContentBlock> Content { get; set; } = new();
        [JsonPropertyName("usage")] 
        public ClaudeUsage Usage { get; set; } = new();
        [JsonPropertyName("stop_reason")] 
        public string StopReason { get; set; } = string.Empty;
    }
}