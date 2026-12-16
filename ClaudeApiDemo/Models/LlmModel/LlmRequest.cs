namespace ClaudeApiDemo.Models.LlmModel
{
    public class LlmRequest
    {
        public string system { get; set; } = string.Empty;
        public string message { get; set; } = string.Empty;
        public int max_tokens { get; set; } = 100;
        public string role { get; set; } = string.Empty;
    }
}