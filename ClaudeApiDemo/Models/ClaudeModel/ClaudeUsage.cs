using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.ClaudeModel
{
    internal class ClaudeUsage
    {
        [JsonPropertyName("input_tokens")] 
        public int InputTokens { get; set; }
        [JsonPropertyName("output_tokens")] 
        public int OutputTokens { get; set; }
    }
}