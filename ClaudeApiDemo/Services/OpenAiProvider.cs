using ClaudeApiDemo.Models;
using ClaudeApiDemo.Models.OpenAiModel;
using ClaudeApiDemo.Options;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Services
{
    public class OpenAiProvider
    {
        private readonly ProviderOptions _providerOptions;
        private readonly HttpClient _http;
        private readonly ILogger<OpenAiProvider> _logger;
        private static readonly JsonSerializerOptions _json = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };

        public OpenAiProvider(HttpClient http, IOptions<LlmOptions> llmOptions, ILogger<OpenAiProvider> logger)
        {
            if (!llmOptions.Value.Providers.TryGetValue("OpenAi", out var cfg) || string.IsNullOrWhiteSpace(cfg.ApiKey))
                throw new InvalidOperationException("Llm:Providers:OpenAi:ApiKey is not configured.");
            _providerOptions = cfg;

            _http = http;
            _logger = logger;
            // Set the base address for the OpenAI API
            _http.BaseAddress = new Uri("https://api.openai.com/v1/");
            // Add the API key to the default request headers
            _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _providerOptions.ApiKey);
        }

        public async Task<string> GetChatCompletionAsync(string question)
        {
            OpenAiChatCompletionRequest completionRequest = new()
            {
                Model = _providerOptions.Model,
                MaxTokens = 1000,
                Messages = [
                    new OpenAiMessage()
                    {
                        Role = "user",
                        Content = question
                    }]
            };


            using var httpReq = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");            

            string requestString = JsonSerializer.Serialize(completionRequest);
            httpReq.Content = new StringContent(requestString, Encoding.UTF8, "application/json");

            using HttpResponseMessage? httpResponse = await _http.SendAsync(httpReq);
            httpResponse.EnsureSuccessStatusCode();

            var completionResponse = httpResponse.IsSuccessStatusCode ? JsonSerializer.Deserialize<OpenAiChatCompletionResponse>(await httpResponse.Content.ReadAsStringAsync()) : null;

            return completionResponse.Choices?[0]?.Message?.Content;

        }
    }
}