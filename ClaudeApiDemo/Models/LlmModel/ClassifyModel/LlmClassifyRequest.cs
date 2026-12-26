namespace ClaudeApiDemo.Models.LlmModel.ClassifyModel
{
    public class LlmClassifyRequest
    {
        public string Text { get; set; } = string.Empty;

        /// <summary>Candidate labels to classify into.</summary>
        public List<string> Labels { get; set; } = new();
    }
}