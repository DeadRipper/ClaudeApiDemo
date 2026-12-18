using ClaudeApiDemo.LlmManager;
using ClaudeApiDemo.Models;
using ClaudeApiDemo.Models.ClaudeModel;
using ClaudeApiDemo.Models.LlmModel;
using ClaudeApiDemo.Models.LlmModel.ChatModel;
using ClaudeApiDemo.Models.LlmModel.ClassifyModel;
using ClaudeApiDemo.Models.LlmModel.SummarizeModel;
using ClaudeApiDemo.Models.OpenAiModel;
using ClaudeApiDemo.Options;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Services
{
    public class OpenAiProvider : ILlmProvider
    {
        private readonly ProviderOptions _providerOptions;
        private readonly HttpClient _http;
        private readonly ILogger<OpenAiProvider> _logger;
        private readonly string? _providerName;

        public OpenAiProvider(HttpClient http, IOptions<LlmOptions> llmOptions, ILogger<OpenAiProvider> logger)
        {
            if (!llmOptions.Value.Providers.TryGetValue("OpenAi", out var cfg) || string.IsNullOrWhiteSpace(cfg.ApiKey))
                throw new InvalidOperationException("Llm:Providers:OpenAi:ApiKey is not configured.");
            _providerOptions = cfg;
            _providerName = llmOptions.Value.DefaultProvider;

            _http = http;
            _logger = logger;
            // Set the base address for the OpenAI API
            _http.BaseAddress = new Uri("https://api.openai.com/v1/");
            // Add the API key to the default request headers
            _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _providerOptions.ApiKey);
        }

        public async Task<LlmChatResponse> ChatAsync(LlmChatRequest request, CancellationToken ct)
        {
            var completionResponse = await SendAsync(new OpenAiChatCompletionRequest
            {
                Messages = new List<OpenAiMessage>
                {
                    new OpenAiMessage
                    {
                        Role = "user",
                        Content = request.body
                    }
                }
            }, ct);

            return completionResponse.Choices.FirstOrDefault()?.Message?.Content is not null ? new LlmChatResponse { Reply = completionResponse.Choices.FirstOrDefault()?.Message?.Content ?? throw new InvalidOperationException("Empty response from OpenAI API.") } : throw new InvalidOperationException("Empty response from OpenAI API.");
        }

        public Task<LlmSummarizeResponse> SummarizeAsync(LlmSummarizeRequest request, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<LlmClassifyResponse> ClassifyAsync(LlmClassifyRequest request, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<OpenAiChatCompletionResponse> SendAsync(OpenAiChatCompletionRequest request, CancellationToken ct)
        {
            using var httpReq = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");

            string requestString = JsonSerializer.Serialize(request);
            httpReq.Content = new StringContent(requestString, Encoding.UTF8, "application/json");

            using HttpResponseMessage? httpResponse = await _http.SendAsync(httpReq);

            try
            {
                httpResponse.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "OpenAI API request failed with status {Status}: {Raw}", httpResponse.StatusCode, ex);
                return new OpenAiChatCompletionResponse
                {
                    Choices = new List<OpenAiChoice>
                    {
                        new OpenAiChoice
                        {
                            Message = new OpenAiMessage
                            {
                                Role = "assistant",
                                Content = $"OpenAI API request failed with status {httpResponse.StatusCode}: {ex}"
                            },
                            FinishReason = "error"
                        }
                    },
                };
            }

            var completionResponse = httpResponse.IsSuccessStatusCode ? JsonSerializer.Deserialize<OpenAiChatCompletionResponse>(await httpResponse.Content.ReadAsStringAsync()) : null;

            return completionResponse ?? throw new InvalidOperationException("Empty response from OpenAI API.");
        }

        public async Task<LlmResponse> CompleteAsync(LlmRequest request, CancellationToken ct)
        {
            OpenAiChatCompletionRequest completionRequest = new()
            {
                Model = _providerOptions.Model ?? throw new InvalidOperationException("Empty model"),
                MaxCompletionTokens = 1000,
                Messages = 
                [
                    new OpenAiMessage()
                    {
                        Role = request.Role ?? "user",
                        Content = request.Message ?? string.Empty
                    }
                ]
            };
            var completionResponse = await SendAsync(completionRequest, ct);

            if (completionResponse.Choices?.FirstOrDefault()?.FinishReason == "error")
            {
                return new LlmResponse
                {
                    Text = completionResponse.Choices.FirstOrDefault()?.Message?.Content ?? string.Empty,
                    InputTokens = completionResponse.Usage.PromptTokens,
                    OutputTokens = completionResponse.Usage.CompletionTokens,
                    StopReason = completionResponse.Choices.FirstOrDefault()?.FinishReason ?? string.Empty,
                    Provider = _providerName ?? "openai",
                    ErrorCode = ErrorCodes.InternalError
                };
            }

            return new LlmResponse
            {
                Text = completionResponse?.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty,
                InputTokens = completionResponse?.Usage?.PromptTokens ?? 0,
                OutputTokens = completionResponse?.Usage?.CompletionTokens ?? 0,
                StopReason = completionResponse?.Choices?.FirstOrDefault()?.FinishReason ?? string.Empty,
                Provider = _providerName ?? "openai"
            };
        }
    }
}