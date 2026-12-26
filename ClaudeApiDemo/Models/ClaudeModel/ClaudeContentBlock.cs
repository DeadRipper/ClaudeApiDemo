using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.ClaudeModel
{
    internal class ClaudeContentBlock
    {
        [JsonPropertyName("type")] 
        public string Type { get; set; } = string.Empty;
        [JsonPropertyName("text")] 
        public string Text { get; set; } = string.Empty;
    }
}