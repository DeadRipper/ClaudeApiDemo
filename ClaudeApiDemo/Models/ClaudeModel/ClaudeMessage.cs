using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.ClaudeModel
{
    internal record ClaudeMessage(
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("content")] string Content);
}