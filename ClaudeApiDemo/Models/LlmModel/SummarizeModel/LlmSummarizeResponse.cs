using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.LlmModel.SummarizeModel
{
    public class LlmSummarizeResponse
    {
        [JsonPropertyName("summary")]
        public string Summary { get; set; } = string.Empty;
    }
}