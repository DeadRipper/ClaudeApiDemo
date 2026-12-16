namespace ClaudeApiDemo.Models.LlmModel
{
    public class LlmResponse
    {
        public string text { get; set; } = string.Empty;
        public int inputtokens { get; set; } = 0;
        public int outputtokens { get; set; } = 0;
        public string stopreason { get; set; } = string.Empty;
        public string provider { get; set; } = string.Empty;
    }
}