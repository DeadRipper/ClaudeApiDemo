namespace ClaudeApiDemo.Models.LlmModel.ChatModel
{
    public class LlmChatResponse
    {
        public string Reply { get; set; } = string.Empty;
        public int InputTokens { get; set; }
        public int OutputTokens { get; set; }
        public string StopReason { get; set; } = string.Empty;
    }
}