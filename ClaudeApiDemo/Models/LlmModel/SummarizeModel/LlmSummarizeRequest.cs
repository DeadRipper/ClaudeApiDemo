namespace ClaudeApiDemo.Models.LlmModel.SummarizeModel
{
    public class LlmSummarizeRequest
    {
        /// <summary>The text to summarize.</summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>Brief | Detailed | Bullet points</summary>
        public string Style { get; set; } = "Brief";
    }
}