using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Models.ClaudeModel
{
    public record ClaudeMessage(
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("content")] string Content);
}