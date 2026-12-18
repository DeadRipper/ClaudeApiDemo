using ClaudeApiDemo.Models.ClaudeModel;
using ClaudeApiDemo.Models.LlmModel;
using ClaudeApiDemo.Models.LlmModel.ChatModel;
using ClaudeApiDemo.Models.LlmModel.ClassifyModel;
using ClaudeApiDemo.Models.LlmModel.SummarizeModel;

namespace ClaudeApiDemo.LlmManager
{
    public interface ILlmProvider
    {
        //public Task<LlmChatResponse> ChatAsync(LlmChatRequest request, CancellationToken ct);
        //public Task<LlmSummarizeResponse> SummarizeAsync(LlmSummarizeRequest request, CancellationToken ct);
        //public Task<LlmClassifyResponse> ClassifyAsync(LlmClassifyRequest request, CancellationToken ct);
        public Task<LlmResponse> CompleteAsync(LlmRequest request, CancellationToken ct);
    }
}